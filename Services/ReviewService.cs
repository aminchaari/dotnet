using AspCoreFirstApp.Models;
using MongoDB.Driver;

namespace AspCoreFirstApp.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDb:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDb:DatabaseName"]);
            _reviews = database.GetCollection<Review>("Reviews");
        }

        public async Task<List<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _reviews
                .Find(r => r.MovieId == movieId)
                .ToListAsync();
        }

        public async Task AddAsync(Review review)
        {
            await _reviews.InsertOneAsync(review);
        }

        public async Task<double> GetAverageRatingAsync(int movieId)
        {
            var ratings = await _reviews
                .Find(r => r.MovieId == movieId)
                .Project(r => r.Rating)
                .ToListAsync();

            return ratings.Count == 0 ? 0 : ratings.Average();
        }
    }
}