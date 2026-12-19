using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        public RentalService(ApplicationDbContext catalogDb, RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }

        public async Task<(bool Success, string? Error)> RentMovieAsync(int movieId, int customerId)
        {
            var movie = await _catalogDb.Movies.FindAsync(movieId);
            if (movie == null)
                return (false, "Film introuvable.");

            if (!movie.IsAvailable)
                return (false, "Ce film n'est pas disponible.");

            var customerExists = await _rentalDb.Customers.FindAsync(customerId) != null;
            if (!customerExists)
                return (false, "Client introuvable.");

            movie.IsAvailable = false;
            await _catalogDb.SaveChangesAsync();

            _rentalDb.Rentals.Add(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rentalDb.SaveChangesAsync();

            return (true, null);
        }
    }
}