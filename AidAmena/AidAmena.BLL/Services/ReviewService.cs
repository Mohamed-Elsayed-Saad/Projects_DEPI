using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepo _reviewRepo;

        public ReviewService(IReviewRepo reviewRepo)
        {
            _reviewRepo = reviewRepo;
        }

        public (bool, string?) Create(ReviewDto dto)
        {
            var review = ToEntity(dto);
            review.CreatedAt = DateTime.UtcNow;

            return _reviewRepo.Create(review);
        }

        public (bool, string?) Delete(int reviewId)
        {
            return _reviewRepo.Delete(reviewId);
        }

        public (bool, string?) Edit(ReviewDto dto, int oldReviewId)
        {
            return _reviewRepo.Edit(ToEntity(dto), oldReviewId);
        }

        public (bool, string?, List<ReviewDto>?) GetAll()
        {
            var (success, message, reviews) = _reviewRepo.GetAll();
            if (!success || reviews == null)
                return (false, message, null);

            var list = new List<ReviewDto>();
            foreach (var r in reviews)
                list.Add(ToDto(r));

            return (true, null, list);
        }

        public (bool, string?, ReviewDto?) GetById(int reviewId)
        {
            var (success, message, review) = _reviewRepo.GetById(reviewId);
            if (!success || review == null)
                return (false, message, null);

            return (true, null, ToDto(review));
        }

        private Review ToEntity(ReviewDto dto)
        {
            var review = new Review();
            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.Quality = dto.Quality;
            review.Price = dto.Price;
            review.Punctuality = dto.Punctuality;
            review.Communication = dto.Communication;
            review.ServiceRequestId = dto.ServiceRequestId;
            review.CustomerId = dto.CustomerId!;
            review.ArtisanId = dto.ArtisanId!;
            return review;
        }

        private ReviewDto ToDto(Review r)
        {
            var dto = new ReviewDto();
            dto.Id = r.Id;
            dto.Rating = r.Rating;
            dto.Comment = r.Comment;
            dto.Quality = r.Quality;
            dto.Price = r.Price;
            dto.Punctuality = r.Punctuality;
            dto.Communication = r.Communication;
            dto.CreatedAt = r.CreatedAt;
            dto.ServiceRequestId = r.ServiceRequestId;
            dto.CustomerId = r.CustomerId;
            dto.ArtisanId = r.ArtisanId;
            return dto;
        }
    }
}
