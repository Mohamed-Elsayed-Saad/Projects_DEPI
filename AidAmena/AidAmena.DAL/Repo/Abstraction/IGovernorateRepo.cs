using AidAmena.DAL.Entities;

namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IGovernorateRepo
    {
        (bool, string?) Create(Governorate governorate);

        (bool, string?) Edit(Governorate newGovernorate, int oldGovernorateId);

        (bool, string?, List<Governorate>?) GetAll();

        (bool, string?, Governorate?) GetById(int governorateId);

        (bool, string?) Delete(int governorateId);
    }
}