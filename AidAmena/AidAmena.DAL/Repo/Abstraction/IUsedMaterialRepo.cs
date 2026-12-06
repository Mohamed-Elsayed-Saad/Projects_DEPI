using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IUsedMaterialRepo
    {
        (bool, string?) Create(UsedMaterial material);
        (bool, string?) Delete(int serviceRequestId, int materialNo);
        (bool, string?) Edit(UsedMaterial newMaterial, int serviceRequestId, int materialNo);
        (bool, string?, List<UsedMaterial>?) GetAll();
        (bool, string?, UsedMaterial?) GetById(int serviceRequestId, int materialNo);

    }
}
