using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepo;

        public CategoryService(ICategoryRepo categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public (bool, string?, List<CategoryDto>?) GetAll()
        {
            var (success, message, categories) =
                _categoryRepo.GetAll();

            if (!success || categories == null)
                return (false, message, null);

            var categoryDtos = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Icon = c.Icon
            }).ToList();

            return (true, null, categoryDtos);
        }

        public (bool, string?, CategoryDto?) GetById(int id)
        {
            if (id <= 0)
                return (false, "Invalid Category ID", null);

            var (success, message, category) =
                _categoryRepo.GetById(id);

            if (!success || category == null)
                return (false, message, null);

            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Icon = category.Icon
            };

            return (true, null, categoryDto);
        }

        public (bool, string?) Create(CategoryDto categoryDto)
        {
            if (string.IsNullOrWhiteSpace(categoryDto.Name))
                return (false, "Category name is required");

            if (categoryDto.Name.Trim().Length > 100)
                return (false, "Category name cannot exceed 100 characters");

            var category = new Category
            {
                Name = categoryDto.Name.Trim(),
                Icon = categoryDto.Icon
            };

            return _categoryRepo.Create(category);
        }

        public (bool, string?) Update(CategoryDto categoryDto)
        {
            if (categoryDto.Id <= 0)
                return (false, "Invalid Category ID");

            if (string.IsNullOrWhiteSpace(categoryDto.Name))
                return (false, "Category name is required");

            if (categoryDto.Name.Trim().Length > 100)
                return (false, "Category name cannot exceed 100 characters");

            var category = new Category
            {
                Id = categoryDto.Id,
                Name = categoryDto.Name.Trim(),
                Icon = categoryDto.Icon
            };

            return _categoryRepo.Edit(category, categoryDto.Id);
        }

        public (bool, string?) Delete(int id)
        {
            if (id <= 0)
                return (false, "Invalid Category ID");

            return _categoryRepo.Delete(id);
        }
    }
}