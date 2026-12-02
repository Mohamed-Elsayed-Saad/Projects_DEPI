
using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface IVillageService
    {
        (bool, string?, List<VillageDto>?) GetAll();

        (bool, string?, VillageDto?) GetById(int id);

        (bool, string?, List<VillageDto>?) GetByCityId(int cityId);

        (bool, string?) Create(VillageDto villageDto);

        (bool, string?) Update(VillageDto villageDto);

        (bool, string?) Delete(int id);
    }
}
