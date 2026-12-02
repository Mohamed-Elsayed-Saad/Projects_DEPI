using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepo _cityRepo;

        public CityService(ICityRepo cityRepo)
        {
            _cityRepo = cityRepo;
        }

        public (bool, string?, List<CityDto>?) GetAll()
        {
            var (success, message, cities) = _cityRepo.GetAll();

            if (!success || cities == null)
                return (false, message, null);

            var cityDtos = cities.Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                GovernorateId = c.GovernorateId,
                GovernorateName = c.Governorate?.Name
            }).ToList();

            return (true, message, cityDtos);
        }

        public (bool, string?, CityDto?) GetById(int id)
        {
            var (success, message, city) = _cityRepo.GetById(id);

            if (!success || city == null)
                return (false, message, null);

            var cityDto = new CityDto
            {
                Id = city.Id,
                Name = city.Name,
                GovernorateId = city.GovernorateId,
                GovernorateName = city.Governorate?.Name
            };

            return (true, message, cityDto);
        }

        public (bool, string?, List<CityDto>?) GetByGovernorateId(int governorateId)
        {
            if (governorateId <= 0)
                return (false, "Invalid Governorate ID", null);

            var (success, message, cities) =
                _cityRepo.GetByGovernorateId(governorateId);

            if (!success || cities == null)
                return (false, message, null);

            var cityDtos = cities.Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                GovernorateId = c.GovernorateId,
                GovernorateName = c.Governorate?.Name
            }).ToList();

            return (true, message, cityDtos);
        }

        public (bool, string?) Create(CityDto cityDto)
        {
            if (string.IsNullOrWhiteSpace(cityDto.Name))
                return (false, "City name is required");

            if (cityDto.GovernorateId <= 0)
                return (false, "Invalid Governorate ID");

            var city = new City
            {
                Name = cityDto.Name.Trim(),
                GovernorateId = cityDto.GovernorateId
            };

            return _cityRepo.Create(city);
        }

        public (bool, string?) Update(CityDto cityDto)
        {
            if (cityDto.Id <= 0)
                return (false, "Invalid City ID");

            if (string.IsNullOrWhiteSpace(cityDto.Name))
                return (false, "City name is required");

            if (cityDto.GovernorateId <= 0)
                return (false, "Invalid Governorate ID");

            var city = new City
            {
                Id = cityDto.Id,
                Name = cityDto.Name.Trim(),
                GovernorateId = cityDto.GovernorateId
            };

            return _cityRepo.Edit(city, cityDto.Id);
        }

        public (bool, string?) Delete(int id)
        {
            if (id <= 0)
                return (false, "Invalid City ID");

            return _cityRepo.Delete(id);
        }
    }
}