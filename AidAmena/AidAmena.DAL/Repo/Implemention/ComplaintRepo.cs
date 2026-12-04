using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;
namespace AidAmena.DAL.Repo.Implementation
{
    public class ComplaintRepo : IComplaintRepo
    {
        private readonly AidAmenaDbContext _context;
        public ComplaintRepo(AidAmenaDbContext context) => _context = context;

        public (bool, string?) Create(Complaint complaint)
        {
            try
            {
                _context.Complaints.Add(complaint);
                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?) Delete(int id)
        {
            try
            {
                var complaint = _context.Complaints.Find(id);
                if (complaint == null) return (false, "Complaint not found");
                _context.Complaints.Remove(complaint);
                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?) Edit(Complaint newComplaint, int oldId)
        {
            try
            {
                var old = _context.Complaints.Find(oldId);
                if (old == null) return (false, "Complaint not found");

                old.IssueType = newComplaint.IssueType;
                old.Description = newComplaint.Description;
                old.Status = newComplaint.Status;
                old.Attachments = newComplaint.Attachments;
                old.Resolution = newComplaint.Resolution;
                old.AdminNote = newComplaint.AdminNote;
                old.ResolvedAt = newComplaint.ResolvedAt;
                old.AdminId = newComplaint.AdminId;

                _context.SaveChanges();
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        public (bool, string?, List<Complaint>?) GetAll()
        {
            try
            {
                var list = _context.Complaints.Include(c => c.Customer).ToList();
                return (true, null, list);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }

        public (bool, string?, Complaint?) GetById(int id)
        {
            try
            {
                var complaint = _context.Complaints
                    .Include(c => c.Customer)
                    .FirstOrDefault(c => c.Id == id);
                if (complaint == null) return (false, "Complaint not found", null);
                return (true, null, complaint);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }

        public (bool, string?, List<Complaint>?) GetByCustomer(string customerId)
        {
            try
            {
                var list = _context.Complaints.Where(c => c.CustomerId == customerId).ToList();
                return (true, null, list);
            }
            catch (Exception ex) { return (false, ex.Message, null); }
        }
    }
}
