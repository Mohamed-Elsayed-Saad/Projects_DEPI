using AidAmena.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Interfaces
{
    public interface IReviewService
    {
        (bool, string?) Create(ReviewDto dto);
        (bool, string?) Delete(int reviewId);
        (bool, string?) Edit(ReviewDto dto, int oldReviewId);
        (bool, string?, List<ReviewDto>?) GetAll();
        (bool, string?, ReviewDto?) GetById(int reviewId);
    }
}
