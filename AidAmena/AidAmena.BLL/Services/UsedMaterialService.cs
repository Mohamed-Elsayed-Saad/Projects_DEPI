using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class UsedMaterialService : IUsedMaterialService
    {
        private readonly IUsedMaterialRepo _usedMaterialRepo;

        public UsedMaterialService(IUsedMaterialRepo usedMaterialRepo)
        {
            _usedMaterialRepo = usedMaterialRepo;
        }

        public (bool, string?) Create(UsedMaterialDto dto)
        {
            // MaterialNo stays 0, the repo gives it the next number.
            return _usedMaterialRepo.Create(ToEntity(dto));
        }

        public (bool, string?) Delete(int serviceRequestId, int materialNo)
        {
            return _usedMaterialRepo.Delete(serviceRequestId, materialNo);
        }

        public (bool, string?) Edit(UsedMaterialDto dto, int serviceRequestId, int materialNo)
        {
            return _usedMaterialRepo.Edit(ToEntity(dto), serviceRequestId, materialNo);
        }

        public (bool, string?, List<UsedMaterialDto>?) GetAll()
        {
            var (success, message, materials) = _usedMaterialRepo.GetAll();
            if (!success || materials == null)
                return (false, message, null);

            var list = new List<UsedMaterialDto>();
            foreach (var m in materials)
                list.Add(ToDto(m));

            return (true, null, list);
        }

        public (bool, string?, UsedMaterialDto?) GetById(int serviceRequestId, int materialNo)
        {
            var (success, message, material) = _usedMaterialRepo.GetById(serviceRequestId, materialNo);
            if (!success || material == null)
                return (false, message, null);

            return (true, null, ToDto(material));
        }

        private UsedMaterial ToEntity(UsedMaterialDto dto)
        {
            var material = new UsedMaterial();
            material.ServiceRequestId = dto.ServiceRequestId;
            material.Name = dto.Name;
            material.Cost = dto.Cost;
            material.Quantity = dto.Quantity;
            return material;
        }

        private UsedMaterialDto ToDto(UsedMaterial m)
        {
            var dto = new UsedMaterialDto();
            dto.ServiceRequestId = m.ServiceRequestId;
            dto.MaterialNo = m.MaterialNo;
            dto.Name = m.Name;
            dto.Cost = m.Cost;
            dto.Quantity = m.Quantity;
            return dto;
        }
    }
}
