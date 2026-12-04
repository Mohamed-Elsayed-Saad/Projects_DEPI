using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly ISubCategoryRepo _subCategoryRepo;

        public SubCategoryService(ISubCategoryRepo subCategoryRepo)
        {
            _subCategoryRepo = subCategoryRepo;
        }

        public (bool, string?, List<SubCategoryDto>?) GetAll()
        {
            var (success, message, subCategories) =
                _subCategoryRepo.GetAll();

            if (!success || subCategories == null)
                return (false, message, null);

            var subCategoryDtos = subCategories.Select(s => new SubCategoryDto
            {
                Id = s.Id,
                Name = s.Name,
                CategoryId = s.CategoryId,
                CategoryName = s.Category?.Name
            }).ToList();

            return (true, null, subCategoryDtos);
        }

        public (bool, string?, SubCategoryDto?) GetById(int id)
        {
            if (id <= 0)
                return (false, "Invalid SubCategory ID", null);

            var (success, message, subCategory) =
                _subCategoryRepo.GetById(id);

            if (!success || subCategory == null)
                return (false, message, null);

            var subCategoryDto = new SubCategoryDto
            {
                Id = subCategory.Id,
                Name = subCategory.Name,
                CategoryId = subCategory.CategoryId,
                CategoryName = subCategory.Category?.Name
            };

            return (true, null, subCategoryDto);
        }

        public (bool, string?) Create(SubCategoryDto subCategoryDto)
        {
            if (string.IsNullOrWhiteSpace(subCategoryDto.Name))
                return (false, "SubCategory name is required");

            if (subCategoryDto.Name.Trim().Length > 100)
                return (false, "SubCategory name cannot exceed 100 characters");

            if (subCategoryDto.CategoryId <= 0)
                return (false, "Please select a valid Category");

            var subCategory = new SubCategory
            {
                Name = subCategoryDto.Name.Trim(),
                CategoryId = subCategoryDto.CategoryId
            };

            return _subCategoryRepo.Create(subCategory);
        }

        public (bool, string?) Update(SubCategoryDto subCategoryDto)
        {
            if (subCategoryDto.Id <= 0)
                return (false, "Invalid SubCategory ID");

            if (string.IsNullOrWhiteSpace(subCategoryDto.Name))
                return (false, "SubCategory name is required");

            if (subCategoryDto.Name.Trim().Length > 100)
                return (false, "SubCategory name cannot exceed 100 characters");

            if (subCategoryDto.CategoryId <= 0)
                return (false, "Please select a valid Category");

            var subCategory = new SubCategory
            {
                Id = subCategoryDto.Id,
                Name = subCategoryDto.Name.Trim(),
                CategoryId = subCategoryDto.CategoryId
            };

            return _subCategoryRepo.Edit(subCategory, subCategoryDto.Id);
        }

        public (bool, string?) Delete(int id)
        {
            if (id <= 0)
                return (false, "Invalid SubCategory ID");

            return _subCategoryRepo.Delete(id);
        }
    }
}