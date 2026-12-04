using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface ICityService
    {
        (bool, string?, List<CityDto>?) GetAll();

        (bool, string?, CityDto?) GetById(int id);

        (bool, string?, List<CityDto>?) GetByGovernorateId(int governorateId);

        (bool, string?) Create(CityDto cityDto);

        (bool, string?) Update(CityDto cityDto);

        (bool, string?) Delete(int id);
    }
}