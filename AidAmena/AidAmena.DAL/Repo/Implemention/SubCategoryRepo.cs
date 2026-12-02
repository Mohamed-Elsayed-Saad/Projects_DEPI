using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention
{
    public class SubCategoryRepo : ISubCategoryRepo
    {
        private readonly AidAmenaDbContext _context;

        public SubCategoryRepo(AidAmenaDbContext context)
        {
            _context = context;
        }

        public (bool, string?) Create(SubCategory subCategory)
        {
            try
            {
                var categoryExists = _context.Categories
                    .Any(c => c.Id == subCategory.CategoryId);

                if (!categoryExists)
                    return (false, "Category not found");

                _context.SubCategories.Add(subCategory);
                _context.SaveChanges();

                return (true, "SubCategory created successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?) Edit(SubCategory newSubCategory, int oldSubCategoryId)
        {
            try
            {
                var subCategory = _context.SubCategories
                    .Find(oldSubCategoryId);

                if (subCategory == null)
                    return (false, "SubCategory not found");

                var categoryExists = _context.Categories
                    .Any(c => c.Id == newSubCategory.CategoryId);

                if (!categoryExists)
                    return (false, "Category not found");

                subCategory.Name = newSubCategory.Name;
                subCategory.CategoryId = newSubCategory.CategoryId;

                _context.SaveChanges();

                return (true, "SubCategory updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<SubCategory>?) GetAll()
        {
            try
            {
                var subCategories = _context.SubCategories
                    .Include(s => s.Category)
                    .AsNoTracking()
                    .ToList();

                return (true, null, subCategories);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, SubCategory?) GetById(int subCategoryId)
        {
            try
            {
                var subCategory = _context.SubCategories
                    .Include(s => s.Category)
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Id == subCategoryId);

                if (subCategory == null)
                    return (false, "SubCategory not found", null);

                return (true, null, subCategory);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(int subCategoryId)
        {
            try
            {
                var subCategory = _context.SubCategories
                    .Include(s => s.ServiceRequests)
                    .FirstOrDefault(s => s.Id == subCategoryId);

                if (subCategory == null)
                    return (false, "SubCategory not found");

                if (subCategory.ServiceRequests != null &&
                    subCategory.ServiceRequests.Any())
                {
                    return (false,
                        "Cannot delete SubCategory because it has ServiceRequests");
                }

                _context.SubCategories.Remove(subCategory);
                _context.SaveChanges();

                return (true, "SubCategory deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}