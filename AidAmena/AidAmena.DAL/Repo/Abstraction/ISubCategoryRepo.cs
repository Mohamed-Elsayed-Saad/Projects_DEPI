using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface ISubCategoryRepo
    {
        (bool, string?) Create(SubCategory subCategory);

        (bool, string?) Edit(SubCategory newSubCategory, int oldSubCategoryId);

        (bool, string?, List<SubCategory>?) GetAll();

        (bool, string?, SubCategory?) GetById(int subCategoryId);

        (bool, string?) Delete(int subCategoryId);
    }
}