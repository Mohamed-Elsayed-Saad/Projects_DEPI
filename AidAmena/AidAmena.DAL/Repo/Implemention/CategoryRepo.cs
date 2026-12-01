using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention
{
    public class CategoryRepo : ICategoryRepo
    {
        private readonly AidAmenaDbContext _context;

        public CategoryRepo(AidAmenaDbContext context)
        {
            _context = context;
        }

        public (bool, string?) Create(Category category)
        {
            try
            {
                _context.Categories.Add(category);
                _context.SaveChanges();

                return (true, "Category created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(Category newCategory, int oldCategoryId)
        {
            try
            {
                var category = _context.Categories.Find(oldCategoryId);

                if (category == null)
                    return (false, "Category not found");

                category.Name = newCategory.Name;
                category.Icon = newCategory.Icon;

                _context.SaveChanges();

                return (true, "Category updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<Category>?) GetAll()
        {
            try
            {
                var categories = _context.Categories
                    .Include(c => c.SubCategories)
                    .AsNoTracking()
                    .ToList();

                return (true, null, categories);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, Category?) GetById(int categoryId)
        {
            try
            {
                var category = _context.Categories
                    .Include(c => c.SubCategories)
                    .AsNoTracking()
                    .FirstOrDefault(c => c.Id == categoryId);

                if (category == null)
                    return (false, "Category not found", null);

                return (true, null, category);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(int categoryId)
        {
            try
            {
                var category = _context.Categories
                    .Include(c => c.SubCategories)
                    .FirstOrDefault(c => c.Id == categoryId);

                if (category == null)
                    return (false, "Category not found");

                if (category.SubCategories != null &&
                    category.SubCategories.Any())
                {
                    return (false,
                        "Cannot delete Category because it has SubCategories");
                }

                _context.Categories.Remove(category);
                _context.SaveChanges();

                return (true, "Category deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}