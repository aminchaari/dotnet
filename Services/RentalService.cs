using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services
{
    public class RentalService : IRentalService
    {
        private readonly IGenericRepository<Rental,RentalDbContext> _rentalRepo;
        private readonly IMovieRepository _movieRepo;
        private readonly IGenericRepository<Customer,RentalDbContext> _customerRepo;

        public RentalService(IGenericRepository<Rental,RentalDbContext> rentalRepo , IMovieRepository movieRepo , IGenericRepository<Customer,RentalDbContext> customerRepo)
        {
            _rentalRepo = rentalRepo;
            _movieRepo = movieRepo;
            _customerRepo = customerRepo;
        }

        public async Task<IEnumerable<Rental>> GetLastRentalsAsync(int customerId, int n) {
            return await _rentalRepo.Query()
                .AsNoTracking()
                .Where(m => m.CustomerId == customerId)
                .OrderByDescending(m => m.RentedAt)
                .Take(n)
                .ToListAsync();
        }

        public async Task<IEnumerable<MostRentedMoviesViewModel>> GetMostRentedMoviesAsync(int top) {

            var topRentals = await _rentalRepo.Query()
                .AsNoTracking()
                .GroupBy(m => m.MovieId)
                .Select(g => new {
                    MovieId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending( x => x.Count)
                .Take(top)
                .ToListAsync();

            var ids = topRentals.Select(c => c.MovieId).ToList();

            var topMovies = await _movieRepo.Query()
                .AsNoTracking()
                .Where(g => ids.Contains(g.Id) )
                .ToListAsync();

            var result = topRentals.Select(
                r => new MostRentedMoviesViewModel {
                    MovieName = topMovies.FirstOrDefault( m => m.Id == r.MovieId)?.Name ?? "(film supprimé)",
                    RentCount = r.Count
                })
                .ToList();

            return result;
        }

        public async Task<IEnumerable<Movie>> GetNeverRentedMoviesAsync(){
            var ids = await _rentalRepo.Query()
                    .Select(m => m.MovieId)
                    .Distinct()
                    .ToListAsync();

            return await _movieRepo.Query()
                .AsNoTracking()
                .Include(g => g.genre)
                .Where(m => !ids.Contains(m.Id))
                .ToListAsync();
        }

        public async Task<double> GetAverageRentalsPerCustomerAsync()
        {
            var counts = await _customerRepo.Query()
                .Select(c => c.Rentals.Count())
                .ToListAsync();

            return counts.Count == 0 ? 0 : counts.Average();
        }

        public async Task<IEnumerable<RentalHistoryItemViewModel>> GetRentalHistoryAsync(int customerId)
        {
            var rentals = await _rentalRepo.Query()
                .AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .Select(g => new { MovieId = g.MovieId , RentedAt = g.RentedAt})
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

            return result;
        }

        public async Task<RentResult> RentMovieAsync(int customerId, int movieId)
        {
            var movie = await _movieRepo.GetByIdAsync(movieId);
            if (movie == null)
                return new RentResult(false, "Film introuvable.");

            if (!movie.IsAvailable)
            {
                var already = await _rentalRepo.Query()
                    .AnyAsync(r => r.CustomerId == customerId && r.MovieId == movieId);
                return new RentResult(false, already
                    ? "Vous avez déjà loué ce film."
                    : "Ce film n'est pas disponible.");
            }

            movie.IsAvailable = false;
            try
            {
                await _movieRepo.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return new RentResult(false, "Ce film vient d'être loué par un autre client.");
            }

            try
            {
                await _rentalRepo.AddAsync(new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.UtcNow
                });
                await _rentalRepo.SaveChangesAsync();
            }
            catch
            {
                movie.IsAvailable = true;
                await _movieRepo.SaveChangesAsync();
                return new RentResult(false, "Location impossible, réessayez.");
            }

            return new RentResult(true, "Location créée.");
        }

        public async Task<IEnumerable<RentalDetailsViewModel>> GetMyRentalsAsync(int customerId)
        {
            var rentals = await _rentalRepo.Query()
                .AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Select(r => new { r.Id, r.CustomerId, r.MovieId, r.RentedAt })
                .ToListAsync();

            var ids = rentals.Select(r => r.MovieId).ToList();

            var movies = await _movieRepo.Query()
                .AsNoTracking()
                .Where(m => ids.Contains(m.Id))
                .ToListAsync();

            return rentals.Select(r => new RentalDetailsViewModel
            {
                Id = r.Id,
                CustomerId = r.CustomerId,
                MovieName = movies.FirstOrDefault(m => m.Id == r.MovieId)?.Name ?? "(film supprimé)",
                RentedAt = r.RentedAt
            }).ToList();
        }

        public async Task<RentalDetailsViewModel?> GetRentalDetailsInsecureAsync(int rentalId)
        {
            var rental = await _rentalRepo.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == rentalId);
            return await ToDetailsAsync(rental);
        }

        public async Task<RentalDetailsViewModel?> GetRentalDetailsAsync(int rentalId, int customerId)
        {
            var rental = await _rentalRepo.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId);
            return await ToDetailsAsync(rental);
        }

        private async Task<RentalDetailsViewModel?> ToDetailsAsync(Rental? rental)
        {
            if (rental == null) return null;

            var movie = await _movieRepo.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == rental.MovieId);

            return new RentalDetailsViewModel
            {
                Id = rental.Id,
                CustomerId = rental.CustomerId,
                MovieName = movie?.Name ?? "(film supprimé)",
                RentedAt = rental.RentedAt
            };
        }
    }
}