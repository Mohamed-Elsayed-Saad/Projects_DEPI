using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;
namespace AidAmena.DAL.Repo.Impelementation
{
    public class ReviewRepo :IReviewRepo
        {

        private readonly AidAmenaDbContext _context;
        public ReviewRepo(AidAmenaDbContext context) => _context = context;

        public (bool, string?) Create(Review review)
        {
            try
            {
                _context.Reviews.Add(review);
                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?) Delete(int reviewId)
        {
            try
            {
                var review = _context.Reviews.Find(reviewId);
                if (review == null) return (false, "Review not found");
                _context.Reviews.Remove(review);
                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?) Edit(Review newReview, int oldReviewId)
        {
            try
            {
                var old = _context.Reviews.Find(oldReviewId);
                if (old == null) return (false, "Review not found");

                old.Rating = newReview.Rating;
                old.Comment = newReview.Comment;
                old.Communication = newReview.Communication;
                old.Quality = newReview.Quality;
                old.Price = newReview.Price;
                old.Punctuality = newReview.Punctuality;

                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?, List<Review>?) GetAll()
        {
            try
            {
                var list = _context.Reviews
                    .Include(r => r.Customer)
                    .Include(r => r.Artisan)
                    .ToList();
                return (true, null, list);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }

        public (bool, string?, Review?) GetById(int reviewId)
        {
            try
            {
                var review = _context.Reviews
                    .Include(r => r.Customer)
                    .Include(r => r.Artisan)
                    .FirstOrDefault(r => r.Id == reviewId);
                if (review == null) return (false, "Review not found", null);
                return (true, null, review);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }
    }
}
