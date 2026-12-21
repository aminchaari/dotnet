# Compte Rendue TP4 : Architecture en couches, Repository générique et Identity 

**Captures d'écran :** elles sont dans le dossier `images/`. Le nom donne la question concernée (`q09-...` pour Q9). Les parties sans capture sont signalées dans le texte.

## Partie I : Services et Repository

### Q1

Au premier lancement, on a une `InvalidOperationException` : `Unable to resolve service for type 'Microsoft.EntityFrameworkCore.DbContext'`.

- **Pourquoi :** le repository générique demande un `DbContext`, mais mon projet en a deux (`ApplicationDbContext` et `RentalDbContext`). Le conteneur ne sait pas lequel donner.
- **Solution :** j'ai ajouté un deuxième paramètre de type : `IGenericRepository<T, TContext>`. Chaque service dit quel contexte il veut, par exemple `IGenericRepository<Rental, RentalDbContext>`.
- **Pourquoi ce choix :** l'autre solution est de faire un repository par contexte. Ça demande plus de classes et plus de code qui se répète. Avec `TContext`, j'écris le repository une seule fois.

### Q2

J'appelle `SaveChangesAsync()` dans le **service**, à travers une méthode du repository.

- Le service sait quand l'opération métier est finie. Il peut donc enregistrer plusieurs changements d'un coup.
- Si on l'appelait dans chaque méthode du repository, on ne pourrait pas grouper les changements.
- Une classe Unit of Work unique ne marcherait pas ici, car j'ai deux contextes (deux bases).

### Q3

`IReviewRepository` ne doit pas hériter de `IGenericRepository<T, TContext>`.

- `IGenericRepository` est fait pour Entity Framework (`DbContext`, `IQueryable`, `SaveChangesAsync`, `GetByIdAsync(int id)`).
- Les avis sont dans MongoDB. Leur `Id` est une chaîne (`ObjectId`), pas un `int`, et il n'y a pas de `DbContext`.
- J'ai donc créé une interface à part (`Repositories/IReviewRepository.cs`) avec `GetByMovieIdAsync`, `AddAsync` et `GetAverageRatingAsync`, implémentée par `ReviewRepository` avec `MongoDB.Driver`. Elle est enregistrée dans `Program.cs`.

### Requête n°4 : films disponibles d'un genre (tri + pagination)

Code : `Where`, `OrderBy`, `ThenBy`, `Skip`, `Take`, puis `ToListAsync`.

**Requête 1 :** `GET /Movie/Available/3` (page 1, 10 films par page par défaut)

```sql
SELECT [t].[Id], [t].[GenreId], [t].[IsAvailable], [t].[Name], [g].[Id], [g].[Name]
FROM (
    SELECT [m].[Id], [m].[GenreId], [m].[IsAvailable], [m].[Name]
    FROM [Movies] AS [m]
    WHERE [m].[GenreId] = @__genreId_0 AND [m].[IsAvailable] = CAST(1 AS bit)
    ORDER BY [m].[Name], [m].[Id]
    OFFSET @__p_1 ROWS FETCH NEXT @__p_2 ROWS ONLY
) AS [t]
INNER JOIN [Genres] AS [g] ON [t].[GenreId] = [g].[Id]
ORDER BY [t].[Name], [t].[Id]
```

**Requête 2 :** `GET /Movie/Available/3?page=1&pageSize=1` (on saute 0, on prend 1)

```sql
SELECT [t].[Id], [t].[GenreId], [t].[IsAvailable], [t].[Name], [g].[Id], [g].[Name]
FROM (
    SELECT [m].[Id], [m].[GenreId], [m].[IsAvailable], [m].[Name]
    FROM [Movies] AS [m]
    WHERE [m].[GenreId] = @__genreId_0 AND [m].[IsAvailable] = CAST(1 AS bit)
    ORDER BY [m].[Name], [m].[Id]
    OFFSET @__p_1 ROWS FETCH NEXT @__p_2 ROWS ONLY
) AS [t]
INNER JOIN [Genres] AS [g] ON [t].[GenreId] = [g].[Id]
ORDER BY [t].[Name], [t].[Id]
```

**Requête 3 :** `GET /Movie/Available/3?page=2&pageSize=1` (on saute 1, on prend 1)

```sql
SELECT [t].[Id], [t].[GenreId], [t].[IsAvailable], [t].[Name], [g].[Id], [g].[Name]
FROM (
    SELECT [m].[Id], [m].[GenreId], [m].[IsAvailable], [m].[Name]
    FROM [Movies] AS [m]
    WHERE [m].[GenreId] = @__genreId_0 AND [m].[IsAvailable] = CAST(1 AS bit)
    ORDER BY [m].[Name], [m].[Id]
    OFFSET @__p_1 ROWS FETCH NEXT @__p_1 ROWS ONLY
) AS [t]
INNER JOIN [Genres] AS [g] ON [t].[GenreId] = [g].[Id]
ORDER BY [t].[Name], [t].[Id]
```

**Ce qu'on voit :**

- `Skip` devient `OFFSET` et `Take` devient `FETCH NEXT`. C'est dans la sous-requête du milieu.
- EF Core filtre, trie et coupe la page sur `Movies` d'abord. Ensuite il fait le `INNER JOIN` avec `Genres`, seulement pour les films de la page.
- Dans la requête 3, `@__p_1` sert deux fois, car Skip et Take valent tous les deux 1.
- Dans le terminal, les valeurs des paramètres sont cachées (`'?'`). C'est normal, EF Core les cache dans les logs.

### Requête n°4 : version avec `ToList()` trop tôt

**Bonne version :** `GET /Movie/Available/3?page=2&pageSize=1`

```sql
SELECT [t].[Id], [t].[GenreId], [t].[IsAvailable], [t].[Name], [g].[Id], [g].[Name]
FROM (
    SELECT [m].[Id], [m].[GenreId], [m].[IsAvailable], [m].[Name]
    FROM [Movies] AS [m]
    WHERE [m].[GenreId] = @__genreId_0 AND [m].[IsAvailable] = CAST(1 AS bit)
    ORDER BY [m].[Name], [m].[Id]
    OFFSET @__p_1 ROWS FETCH NEXT @__p_1 ROWS ONLY
) AS [t]
INNER JOIN [Genres] AS [g] ON [t].[GenreId] = [g].[Id]
ORDER BY [t].[Name], [t].[Id]
```

**Mauvaise version :** `GET /Movie/AvailableBad/3?page=2&pageSize=1`

```sql
SELECT [m].[Id], [m].[GenreId], [m].[IsAvailable], [m].[Name], [g].[Id], [g].[Name]
FROM [Movies] AS [m]
INNER JOIN [Genres] AS [g] ON [m].[GenreId] = [g].[Id]
```

**Ce qui change :**

L'écran affiche le même film (Interstellar), mais le SQL n'est pas le même.

- **Bonne version (exécution différée) :** `Where`, `OrderBy`, `Skip` et `Take` sont ajoutés à une requête qui n'est pas encore lancée. Elle part seulement au `ToListAsync()`, avec un seul SQL qui contient le filtre, le tri et la pagination. La base ne renvoie que la ligne de la page.
- **Mauvaise version (exécution immédiate) :** `ToListAsync()` est appelé au début, donc le SQL part tout de suite, sans `WHERE`, sans `ORDER BY` et sans `OFFSET`. Tous les films sont chargés en mémoire. Le filtre, le tri et la pagination se font ensuite en C#, et SQL Server ne les voit jamais.
- **Conséquence :** avec 3 films, on ne voit pas la différence. Avec des milliers de films, la mauvaise version charge toute la table pour en afficher un seul.
- **Règle :** `ToList()` va à la fin de la chaîne.

### Q4

`Rental` est dans `RentalDbContext` (base `RentalDb`) et `Movie` dans `ApplicationDbContext` (base `CinemaDb`).

**Pourquoi un seul SQL est impossible :** une requête LINQ est envoyée par un seul contexte, à une seule base. `RentalDbContext` ne connaît pas la table `Movies`, et `ApplicationDbContext` ne connaît pas la table `Rentals`. EF Core ne peut pas faire un `JOIN` entre les deux.

**Ma solution en deux requêtes :**

1. Je lis les locations du client dans `RentalDbContext` (seulement `MovieId` et `RentedAt`).
2. Je lis les films concernés en **une seule requête** dans `ApplicationDbContext`, avec `ids.Contains(m.Id)`.
3. Je relie chaque location à son film en mémoire, en C#.

**Le risque N+1 :** si je cherchais chaque film dans une boucle `foreach`, je ferais 1 requête pour les locations plus 1 par location. Avec 100 locations, ça ferait 101 requêtes. Avec ma solution, il y en a toujours 2.

**Code :** `RentalService.GetRentalHistoryAsync(customerId)`

```csharp
var rentals = await _rentalRepo.Query()
    .AsNoTracking()
    .Where(r => r.CustomerId == customerId)
    .Select(g => new { MovieId = g.MovieId, RentedAt = g.RentedAt })
    .OrderByDescending(r => r.RentedAt)
    .ToListAsync();

var ids = rentals.Select(c => c.MovieId).ToList();

var movies = await _movieRepo.Query()
    .AsNoTracking()
    .Where(m => ids.Contains(m.Id))
    .ToListAsync();

var result = rentals.Select(
    r => new RentalHistoryItemViewModel {
        MovieName = movies.FirstOrDefault(m => m.Id == r.MovieId)?.Name ?? "(film supprimé)",
        RentedAt = r.RentedAt
    })
    .ToList();
```

**SQL généré** pour `GET /Rental/History/1` :

Requête 1 (`RentalDbContext`) :

```sql
SELECT [r].[MovieId], [r].[RentedAt]
FROM [rental].[Rentals] AS [r]
WHERE [r].[CustomerId] = @__customerId_0
ORDER BY [r].[RentedAt] DESC
```

Requête 2 (`ApplicationDbContext`) :

```sql
SELECT [m].[Id], [m].[GenreId], [m].[IsAvailable], [m].[Name]
FROM [Movies] AS [m]
WHERE [m].[Id] IN (
    SELECT [i].[value]
    FROM OPENJSON(@__ids_0) WITH ([value] int '$') AS [i]
)
```

Il y a bien 2 requêtes pour toute la page. La liste des ids part en un seul paramètre (`OPENJSON`), donc pas de N+1.

### Q5

Si j'enregistre `MovieService` en singleton (`AddSingleton<IMovieService, MovieService>()`), l'application plante **au démarrage** :

```
Unhandled exception. System.AggregateException: Some services are not able to be constructed
(Error while validating the service descriptor 'ServiceType: AspCoreFirstApp.Services.IMovieService
Lifetime: Singleton ImplementationType: AspCoreFirstApp.Services.MovieService':
Cannot consume scoped service 'AspCoreFirstApp.Repositories.IMovieRepository'
from singleton 'AspCoreFirstApp.Services.IMovieService'.)
```

**Pourquoi :** `MovieService` a besoin de `IMovieRepository`, qui a besoin de `ApplicationDbContext`. Ces deux-là sont *scoped* : il y en a un nouveau à chaque requête HTTP. Un singleton est créé une seule fois et vit aussi longtemps que l'application. .NET vérifie ça au démarrage en mode Development et refuse.

**Captive dependency :** c'est quand un service qui vit longtemps (singleton) garde prisonnier un service qui doit vivre peu de temps (scoped). Ici, le `DbContext` ne serait jamais libéré.

**Si l'erreur n'était pas vérifiée** (en production, cette vérification est désactivée) :

- le même `DbContext` serait partagé entre toutes les requêtes ;
- un `DbContext` ne supporte pas deux requêtes en même temps. On aurait l'erreur *"A second operation was started on this context instance"* ;
- les objets suivis par le contexte s'accumuleraient et on pourrait lire des données périmées.

**Règle :** un service ne doit dépendre que de services qui vivent aussi longtemps que lui, ou plus longtemps.

**Solution :** garder `AddScoped<IMovieService, MovieService>()`.

## Partie II : Identity

### Q6

J'ai choisi un troisième contexte, `AppIdentityDbContext`. Chaque contexte a un seul rôle : `ApplicationDbContext` gère le catalogue (films et genres), `RentalDbContext` gère les locations (clients, abonnements, locations), et Identity gère la sécurité (comptes, mots de passe, rôles). Mélanger la sécurité avec le reste rendrait un contexte trop gros. Avec un contexte séparé, les tables `AspNet*` et les migrations restent à part, et on peut changer la base de sécurité sans toucher au catalogue ni aux locations.

### II.1 point 2 : pourquoi `CustomerId` n'a pas de clé étrangère

`ApplicationUser.CustomerId` pointe vers un `Customer`, qui est dans la base `RentalDb`. Les utilisateurs, eux, sont dans `IdentityDb`. Une clé étrangère SQL ne peut pas relier deux bases différentes. C'est donc mon code (celui qui crée le client) qui garde le lien correct, pas la base de données.

### II.1 point 6 : règles du mot de passe

Dans `Program.cs`, avec `Configure<IdentityOptions>` : au moins 8 caractères, un chiffre, une majuscule et une minuscule. Un symbole n'est pas obligatoire. J'ai aussi mis la longueur minimale de 8 dans le formulaire d'inscription pour que les deux soient d'accord.

### II.1 point 7 : migration et base `IdentityDb`

Commandes utilisées :

```bash
dotnet ef migrations add InitialIdentity --context AppIdentityDbContext --output-dir Migrations/Identity
dotnet ef database update --context AppIdentityDbContext
```

**Tables créées dans `IdentityDb`** :

- `AspNetUsers`
- `AspNetRoles`
- `AspNetUserRoles`
- `AspNetUserClaims`
- `AspNetUserLogins`
- `AspNetUserTokens`
- `AspNetRoleClaims`
- `__EFMigrationsHistory` (table d'EF Core qui garde la liste des migrations déjà faites)

**Colonnes de `AspNetUsers` :** il y a 17 colonnes. Les 15 colonnes normales d'Identity, plus les deux que j'ai ajoutées avec `ApplicationUser` :

- `City` (nvarchar) : la ville de l'utilisateur
- `CustomerId` (int) : l'identifiant du client dans l'autre base

<img src="images/command1.png" alt="command1" width="49%" /> <img src="images/command2.png" alt="command2" width="49%" />

### Q7

Si on met `UseAuthorization()` avant `UseAuthentication()`, la connexion ne marche plus : après avoir envoyé le bon e-mail et le bon mot de passe, je reviens toujours sur la page de connexion, et `/Home/Secret` me renvoie vers `/Identity/Account/Login?ReturnUrl=%2FHome%2FSecret`, en boucle.

**Pourquoi :** les middlewares s'exécutent dans l'ordre où on les déclare. `UseAuthentication()` lit le cookie de connexion et remplit l'utilisateur (`HttpContext.User`). `UseAuthorization()` vérifie ensuite si cet utilisateur a le droit d'accéder à la page. Si l'autorisation passe en premier, l'utilisateur n'est pas encore identifié, donc il est vu comme anonyme, même avec un cookie valide. `[Authorize]` refuse et redirige vers la connexion.

**Règle :** d'abord savoir qui est l'utilisateur (authentification), puis vérifier ce qu'il a le droit de faire (autorisation).

**Preuve :** dans les outils du navigateur (Application, Cookies), le cookie `.AspNetCore.Identity.Application` existait bien après la connexion. La connexion fonctionnait donc, mais avec le mauvais ordre le cookie n'était pas lu avant l'autorisation, et l'utilisateur restait anonyme. J'ai ensuite remis `UseAuthentication()` avant `UseAuthorization()`.

### II.1 point 8 : pages Identity et ville

J'ai créé les pages Register, Login et Logout avec `dotnet aspnet-codegenerator identity`. J'ai ajouté `City` dans `InputModel`, dans la vue `Register.cshtml`, et dans `OnPostAsync` (`user.City = Input.City`). Toutes les références utilisent `ApplicationUser`.

### II.2 / Q8 : inscription liée au client

À l'inscription, l'utilisateur est créé dans `IdentityDb`, puis un `Customer` est créé dans `RentalDb`. Ce sont deux bases, donc il n'y a pas de transaction commune. Si la deuxième écriture échoue, on aurait un utilisateur sans client.

**Stratégie 1, compensation :** on crée l'utilisateur, puis le client. Si le client échoue, on supprime l'utilisateur qu'on vient de créer.

**Stratégie 2, création paresseuse :** à l'inscription, on crée seulement l'utilisateur. Le client est créé à la première location, si `CustomerId` est vide.

**Mon choix :** la compensation, dans `Register.cshtml.cs` (un `try / catch` qui supprime le client si besoin, puis l'utilisateur). Les deux bases restent d'accord dès l'inscription. Limite : si la suppression échoue aussi, il reste un utilisateur sans client. La création paresseuse peut servir de filet de sécurité.

**Vérification :** après l'inscription de `amin@gmail.com`, la table `AspNetUsers` contient l'utilisateur avec `City = tunis` et `CustomerId = 2001`, et la table `rental.Customers` contient la ligne `Id = 2001` avec le même e-mail.

### II.3 : rôles et administrateur

Au démarrage, `Program.cs` crée les rôles `Admin` et `Customer` s'ils n'existent pas, puis un compte administrateur (`admin@cinema.com`, ville Sfax).

Le mot de passe de l'admin n'est pas dans le code ni dans `appsettings.json`. Il est dans les **User Secrets** :

```bash
dotnet user-secrets init
dotnet user-secrets set "Admin:Email" "admin@cinema.com"
dotnet user-secrets set "Admin:Password" "<mot de passe>"
```

Et je le lis avec : `builder.Configuration["Admin:Password"]`. Les User Secrets sont stockés sur mon ordinateur, hors du projet, donc ils ne vont pas sur Git.

### II.4 : autorisation

| Ressource | Règle appliquée |
|---|---|
| Liste et détails des films | `[AllowAnonymous]` sur `MovieController` |
| Genre (actions `Create`, `Deletable`) | `[Authorize(Roles = "Admin")]` |
| Louer un film, Mes locations | `[Authorize]` |
| Liste des utilisateurs (e-mail, ville) | `[Authorize(Roles = "Admin")]` sur `UserManagementController`, avec `UserManager` |

### Q9

**Utilisateur non connecté** (`curl -i http://localhost:5228/Genre/Deletable/1`) : réponse `302 Found` avec `Location: /Identity/Account/Login?ReturnUrl=%2FGenre%2FDeletable%2F1`. Il est renvoyé vers la page de connexion.

![q09-1](images/scenario/q09-1.png)

**Utilisateur connecté sans le rôle Admin** (`amin@gmail.com`) : la première réponse est `302` (redirection) vers `/Identity/Account/AccessDenied?ReturnUrl=%2FGenre%2FDeletable%2F1`. Cette page répond ensuite `200` et affiche « You do not have access to this resource. ». La capture montre aussi la liste des requêtes du navigateur.

![q09-2](images/scenario/q09-2.png)

**Administrateur** (`admin@cinema.com`) : `/Genre/Deletable/1` répond directement avec le résultat `False` (le genre 1 contient des films, donc il ne peut pas être supprimé), et `/UserManagement` affiche les e-mails et les villes.

![q09-3](images/scenario/q09-3.png)
![q09-4](images/scenario/q09-4.png)

**Différence :** le premier cas est un problème d'**authentification** (le serveur ne sait pas qui est l'utilisateur, il demande de se connecter). Le second est un problème d'**autorisation** (le serveur sait qui est l'utilisateur, mais il n'a pas le droit d'accéder à la ressource). Dans les deux cas c'est une redirection `302`, mais vers deux pages différentes (`Login` ou `AccessDenied`).

### II.5 : louer un film

`POST /Rental/Louer/{movieId}` (`[Authorize]`, `[ValidateAntiForgeryToken]`) :

1. L'utilisateur courant est obtenu avec `_userManager.GetUserId(User)`, puis son `CustomerId`.
2. Le service `RentMovieAsync` vérifie que le film existe et que `IsAvailable` est vrai. Sinon il renvoie un message (« Ce film n'est pas disponible. », ou « Vous avez déjà loué ce film. » si ce client l'a déjà loué).
3. Il passe `IsAvailable` à `false` dans `CinemaDb`, puis crée la `Rental` dans `RentalDb`. Si la création de la location échoue, le film est remis disponible.
4. On redirige vers `Rental/MesLocations`, qui affiche seulement les locations du client connecté.

Le bouton « Louer » est dans la liste des films, visible seulement pour un utilisateur connecté.

### Q10

**Scénario :** Ali et Sara cliquent sur « Louer » pour le film 1 au même instant.

1. Ali lit le film : `IsAvailable = true`.
2. Sara lit le film : `IsAvailable = true`.
3. Ali passe le film à `false` et enregistre.
4. Sara, qui a déjà lu `true` avant l'étape 3, passe aussi le film à `false` et enregistre.

Résultat sans protection : deux locations pour un seul film.

**Protection :** j'ai ajouté `[Timestamp] byte[] RowVersion` dans `Movie` (migration `MovieRowVersion`). Le `UPDATE` devient `... WHERE Id = @id AND RowVersion = @ancienneValeur`. Le premier `UPDATE` change la `RowVersion`. Celui de Sara ne trouve plus la bonne valeur, il modifie 0 ligne, et EF Core lève `DbUpdateConcurrencyException`.

**Comportement attendu :** le service attrape l'exception, ne crée **pas** de location, et renvoie le message « Ce film vient d'être loué par un autre client. ». J'ai fait la modification du film **avant** la création de la location, donc le client perdant n'écrit rien.

**Limite :** je n'ai pas testé deux clics en même temps. La protection est vérifiée par le code et la migration, pas par un test de concurrence.

### Q11

**Faille :** l'action `Rental/DetailsBad/{id}` cherche la location seulement avec son identifiant (`GetRentalDetailsInsecureAsync`). Un client connecté qui change l'`id` dans l'URL peut lire la location d'un autre client, car rien ne vérifie à qui elle appartient.

**Correction :** `Rental/Details/{id}` appelle `GetRentalDetailsAsync(id, customerId)`, où `customerId` vient de l'utilisateur connecté. Le service filtre avec `r.Id == rentalId && r.CustomerId == customerId`. Si la location n'est pas à lui, on renvoie `404`.

**Nom de la vulnérabilité :** IDOR (Insecure Direct Object Reference), un contrôle d'accès défaillant (OWASP A01 : Broken Access Control).

**Limite :** je n'ai pas de capture de cette démonstration. La faille et la correction sont décrites d'après le code des deux actions.

## Partie III : scénario

| N° | Scénario | Résultat | Preuve |
|---|---|---|---|
| 1 | Anonyme ouvre le catalogue | Catalogue affiché sur `/Movie/Search` (Gladiator, Inception, Interstellar), aucun lien « Mes locations » dans la barre de navigation | ![s1](images/scenario/s1.png) |
| 2 | Anonyme tente `/Rental/MesLocations` | Redirection vers `/Identity/Account/Login?ReturnUrl=%2FRental%2FMesLocations` | ![s2](images/scenario/s2.png) |
| 3 | Inscription avec ville | Compte `testuser1@gmail.com` inscrit avec la ville `Sousse` ; redirection vers l'accueil avec `Hello testuser1@gmail.com!` et le lien « Mes locations » | ![s3](images/scenario/s3.png) |
| 4 | Client loue un film disponible | Location de **Gladiator** (Id 2) créée : redirection vers `/Rental/MesLocations` avec le message « Location créée. » | ![s4](images/scenario/s4.png) |
| 5 | Même client loue le même film | Refusé sur `/Rental/MesLocations` avec le message « Vous avez déjà loué ce film. » (aucun doublon créé) | ![s5](images/scenario/s5.png) |
| 6 | Client tente une page Admin | Accès refusé : `302` puis page « Access denied » | ![s6](images/scenario/q09-2.png) |
| 7 | Admin crée un genre | Genre **Horror** créé via `/Genre/Create` et affiché dans `/Genre/MovieCount` | ![s7](images/scenario/s7.png) |
| 8 | Admin ouvre la liste des utilisateurs | E-mails et villes affichés | ![s8](images/scenario/q09-4.png) |
