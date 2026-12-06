using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IReviewRepo
    {
        (bool, string?) Create(Review review);
        (bool, string?) Delete(int reviewId);
        (bool, string?) Edit(Review newReview, int oldReviewId);
        (bool, string?, List<Review>?) GetAll();
        (bool, string?, Review?) GetById(int reviewId);

    }
}
