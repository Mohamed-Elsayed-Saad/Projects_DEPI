using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface IUsedMaterialService
    {
        (bool, string?) Create(UsedMaterialDto dto);
        (bool, string?) Delete(int serviceRequestId, int materialNo);
        (bool, string?) Edit(UsedMaterialDto dto, int serviceRequestId, int materialNo);
        (bool, string?, List<UsedMaterialDto>?) GetAll();
        (bool, string?, UsedMaterialDto?) GetById(int serviceRequestId, int materialNo);
    }
}
