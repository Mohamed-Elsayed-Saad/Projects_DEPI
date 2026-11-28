using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface IGovernorateService
    {
        (bool, string?, List<GovernorateDto>?) GetAll();

        (bool, string?, GovernorateDto?) GetById(int id);

        (bool, string?) Create(GovernorateDto governorateDto);

        (bool, string?) Update(GovernorateDto governorateDto);

        (bool, string?) Delete(int id);
    }
}