using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class VillageService : IVillageService
    {
        private readonly IVillageRepo _villageRepo;

        public VillageService(IVillageRepo villageRepo)
        {
            _villageRepo = villageRepo;
        }

        public (bool, string?, List<VillageDto>?) GetAll()
        {
            var (success, message, villages) = _villageRepo.GetAll();

            if (!success || villages == null)
                return (false, message, null);

            var villageDtos = villages.Select(v => new VillageDto
            {
                Id = v.Id,
                Name = v.Name,
                CityId = v.CityId,
                CityName = v.City?.Name,
                GovernorateId = v.City?.GovernorateId ?? 0,
                GovernorateName = v.City?.Governorate?.Name
            }).ToList();

            return (true, null, villageDtos);
        }

        public (bool, string?, VillageDto?) GetById(int id)
        {
            var (success, message, village) = _villageRepo.GetById(id);

            if (!success || village == null)
                return (false, message, null);

            var villageDto = new VillageDto
            {
                Id = village.Id,
                Name = village.Name,
                CityId = village.CityId,
                CityName = village.City?.Name,
                GovernorateId = village.City?.GovernorateId ?? 0,
                GovernorateName = village.City?.Governorate?.Name
            };

            return (true, null, villageDto);
        }

        public (bool, string?, List<VillageDto>?) GetByCityId(int cityId)
        {
            if (cityId <= 0)
                return (false, "Invalid City ID", null);

            var (success, message, villages) =
                _villageRepo.GetByCityId(cityId);

            if (!success || villages == null)
                return (false, message, null);

            var villageDtos = villages.Select(v => new VillageDto
            {
                Id = v.Id,
                Name = v.Name,
                CityId = v.CityId,
                CityName = v.City?.Name,
                GovernorateId = v.City?.GovernorateId ?? 0,
                GovernorateName = v.City?.Governorate?.Name
            }).ToList();

            return (true, null, villageDtos);
        }

        public (bool, string?) Create(VillageDto villageDto)
        {
            if (string.IsNullOrWhiteSpace(villageDto.Name))
                return (false, "Village name is required");

            if (villageDto.CityId <= 0)
                return (false, "Please select a valid City");

            var village = new Village
            {
                Name = villageDto.Name.Trim(),
                CityId = villageDto.CityId
            };

            return _villageRepo.Create(village);
        }

        public (bool, string?) Update(VillageDto villageDto)
        {
            if (villageDto.Id <= 0)
                return (false, "Invalid Village ID");

            if (string.IsNullOrWhiteSpace(villageDto.Name))
                return (false, "Village name is required");

            if (villageDto.CityId <= 0)
                return (false, "Please select a valid City");

            var village = new Village
            {
                Name = villageDto.Name.Trim(),
                CityId = villageDto.CityId
            };

            return _villageRepo.Edit(village, villageDto.Id);
        }

        public (bool, string?) Delete(int id)
        {
            if (id <= 0)
                return (false, "Invalid Village ID");

            return _villageRepo.Delete(id);
        }
    }
}