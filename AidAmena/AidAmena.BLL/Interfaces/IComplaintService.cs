using AidAmena.BLL.DTOs;

namespace AidAmena.BLL.Interfaces
{
    public interface IComplaintService
    {
        (bool, string?) Create(ComplaintDto dto);
        (bool, string?) Delete(int id);
        (bool, string?) Edit(ComplaintDto dto, int oldId);
        (bool, string?, List<ComplaintDto>?) GetAll();
        (bool, string?, ComplaintDto?) GetById(int id);
        (bool, string?, List<ComplaintDto>?) GetByCustomer(string customerId);
    }
}
