using AspCoreFirstApp.Models;
using MongoDB.Driver;

namespace AspCoreFirstApp.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewRepository(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDb:ConnectionString"]);
            var db = client.GetDatabase(config["MongoDb:DatabaseName"]);
            _reviews = db.GetCollection<Review>("reviews");
        }

        public async Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _reviews.Find(r => r.MovieId == movieId).ToListAsync();
        }

        public async Task AddAsync(Review review)
        {
            await _reviews.InsertOneAsync(review);
        }

        public async Task<double> GetAverageRatingAsync(int movieId)
        {
            var ratings = await _reviews.Find(r => r.MovieId == movieId)
                .Project(r => r.Rating)
                .ToListAsync();
            return ratings.Count == 0 ? 0 : ratings.Average();
        }
    }
}