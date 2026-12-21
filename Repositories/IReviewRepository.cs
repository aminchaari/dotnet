using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Repositories
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId);
        Task AddAsync(Review review);
        Task<double> GetAverageRatingAsync(int movieId);
    }
}