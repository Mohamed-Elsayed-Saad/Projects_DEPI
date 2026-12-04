using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface ISubCategoryService
    {
        (bool, string?, List<SubCategoryDto>?) GetAll();

        (bool, string?, SubCategoryDto?) GetById(int id);

        (bool, string?) Create(SubCategoryDto subCategoryDto);

        (bool, string?) Update(SubCategoryDto subCategoryDto);

        (bool, string?) Delete(int id);
    }
}