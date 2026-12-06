using AidAmena.DAL.Entities;
namespace AidAmena.DAL.Repo.Abstraction
{
    public interface IComplaintRepo
    {

        (bool, string?) Create(Complaint complaint);
        (bool, string?) Delete(int id);
        (bool, string?) Edit(Complaint newComplaint, int oldId);
        (bool, string?, List<Complaint>?) GetAll();
        (bool, string?, Complaint?) GetById(int id);
        (bool, string?, List<Complaint>?) GetByCustomer(string customerId);
    }
}