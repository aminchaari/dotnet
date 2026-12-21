using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;

namespace AspCoreFirstApp.Services
{
    public interface IRentalService
    {
        Task<IEnumerable<Rental>> GetLastRentalsAsync(int customerId, int n);

        Task<IEnumerable<MostRentedMoviesViewModel>> GetMostRentedMoviesAsync(int top);

        Task<IEnumerable<Movie>> GetNeverRentedMoviesAsync();

        Task<double> GetAverageRentalsPerCustomerAsync();

        Task<IEnumerable<RentalHistoryItemViewModel>> GetRentalHistoryAsync(int customerId);

        Task<RentResult> RentMovieAsync(int customerId, int movieId);

        Task<IEnumerable<RentalDetailsViewModel>> GetMyRentalsAsync(int customerId);

        Task<RentalDetailsViewModel?> GetRentalDetailsInsecureAsync(int rentalId);

        Task<RentalDetailsViewModel?> GetRentalDetailsAsync(int rentalId, int customerId);
    }
}