
using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IVillageRepo
    {
        (bool, string?) Create(Village village);
        (bool, string?) Edit(Village newVillage, int oldVillageId);
        (bool, string?, List<Village>?) GetAll();
        (bool, string?, Village?) GetById(int villageId);
        (bool, string?, List<Village>?) GetByCityId(int cityId);
        (bool, string?) Delete(int villageId);
    }
}
