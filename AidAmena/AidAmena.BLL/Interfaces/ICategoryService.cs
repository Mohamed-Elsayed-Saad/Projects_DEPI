using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface ICategoryService
    {
        (bool, string?, List<CategoryDto>?) GetAll();

        (bool, string?, CategoryDto?) GetById(int id);

        (bool, string?) Create(CategoryDto categoryDto);

        (bool, string?) Update(CategoryDto categoryDto);

        (bool, string?) Delete(int id);
    }
}