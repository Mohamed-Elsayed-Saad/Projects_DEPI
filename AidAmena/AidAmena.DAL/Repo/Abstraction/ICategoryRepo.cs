using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface ICategoryRepo
    {
        (bool, string?) Create(Category category);
        (bool, string?) Edit(Category newCategory, int oldCategoryId);
        (bool, string?, List<Category>?) GetAll();
        (bool, string?, Category?) GetById(int categoryId);
        (bool, string?) Delete(int categoryId);
    }
}