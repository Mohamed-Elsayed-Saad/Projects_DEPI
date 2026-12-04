
using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface ICityRepo
    {
        (bool, string?) Create(City city);

        (bool, string?) Edit(City newCity, int oldCityId);

        (bool, string?, List<City>?) GetAll();

        (bool, string?, City?) GetById(int cityId);

        (bool, string?, List<City>?) GetByGovernorateId(int governorateId);

        (bool, string?) Delete(int cityId);
    }
}
