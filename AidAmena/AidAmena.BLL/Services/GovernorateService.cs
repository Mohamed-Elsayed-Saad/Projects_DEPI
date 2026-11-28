using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class GovernorateService : IGovernorateService
    {
        private readonly IGovernorateRepo _governorateRepo;

        public GovernorateService(IGovernorateRepo governorateRepo)
        {
            _governorateRepo = governorateRepo;
        }

        public (bool, string?, List<GovernorateDto>?) GetAll()
        {
            var (success, message, governorates) = _governorateRepo.GetAll();

            if (!success || governorates == null)
                return (false, message, null);

            var governorateDtos = governorates.Select(g => new GovernorateDto
            {
                Id = g.Id,
                Name = g.Name
            }).ToList();

            return (true, message, governorateDtos);
        }

        public (bool, string?, GovernorateDto?) GetById(int id)
        {
            var (success, message, governorate) =
                _governorateRepo.GetById(id);

            if (!success || governorate == null)
                return (false, message, null);

            var governorateDto = new GovernorateDto
            {
                Id = governorate.Id,
                Name = governorate.Name
            };

            return (true, message, governorateDto);
        }

        public (bool, string?) Create(GovernorateDto governorateDto)
        {
            if (string.IsNullOrWhiteSpace(governorateDto.Name))
                return (false, "Governorate name is required");

            var governorate = new Governorate
            {
                Name = governorateDto.Name.Trim()
            };

            return _governorateRepo.Create(governorate);
        }

        public (bool, string?) Update(GovernorateDto governorateDto)
        {
            if (governorateDto.Id <= 0)
                return (false, "Invalid Governorate ID");

            if (string.IsNullOrWhiteSpace(governorateDto.Name))
                return (false, "Governorate name is required");

            var governorate = new Governorate
            {
                Id = governorateDto.Id,
                Name = governorateDto.Name.Trim()
            };

            return _governorateRepo.Edit(governorate, governorateDto.Id);
        }

        public (bool, string?) Delete(int id)
        {
            if (id <= 0)
                return (false, "Invalid Governorate ID");

            return _governorateRepo.Delete(id);
        }
    }
}