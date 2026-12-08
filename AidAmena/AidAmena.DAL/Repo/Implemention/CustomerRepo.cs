
using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.DAL.Repo.Implemention
{
    public class CustomerRepo : ICustomerRepo
    {
        private readonly AidAmenaDbContext _context;

        public CustomerRepo(AidAmenaDbContext context)
        {
            _context = context;
        }

        public (bool, string?) Create(Customer customer)
{
    try
    {
        if (customer.User == null)
            return (false, "Customer User data is required");

        // Link Customer with the new User
        customer.UserId = customer.User.Id;

        // EF Core will insert User and Customer together
        _context.Customers.Add(customer);

        // SaveChanges uses a transaction for relational databases
        _context.SaveChanges();

        return (true, "Customer created successfully");
    }
    catch (Exception ex)
    {
        return (false, ex.Message);
    }
}

        public (bool, string?) Edit(Customer newCustomer, string oldCustomerId)
        {
            try
            {
                var customer = _context.Customers
                    .Include(c => c.User)
                    .FirstOrDefault(c => c.Id == oldCustomerId);

                if (customer == null)
                    return (false, "Customer not found");

                if (newCustomer.User == null)
                    return (false, "Customer User data is required");

                customer.User.Name = newCustomer.User.Name;
                customer.User.Phone = newCustomer.User.Phone;
                customer.User.Email = newCustomer.User.Email;

                _context.SaveChanges();

                return (true, "Customer updated successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<Customer>?) GetAll()
{
    try
    {
        var customers = _context.Customers
            .Include(c => c.User)
            .Include(c => c.ServiceRequests)
            .AsNoTracking()
            .ToList();

        return (true, null, customers);
    }
    catch (Exception ex)
    {
        return (false, ex.Message, null);
    }
}

        public (bool, string?, Customer?) GetById(string customerId)
        {
            try
            {
                var customer = _context.Customers
                    .Include(c => c.User)
                    .Include(c => c.ServiceRequests)
                    .AsNoTracking()
                    .FirstOrDefault(c => c.Id == customerId);

                if (customer == null)
                    return (false, "Customer not found", null);

                return (true, null, customer);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?) Delete(string customerId)
        {
            try
            {
                var customer = _context.Customers
                    .Include(c => c.ServiceRequests)
                    .FirstOrDefault(c => c.Id == customerId);

                if (customer == null)
                    return (false, "Customer not found");

                if (customer.ServiceRequests.Any())
                    return (false, "Cannot delete Customer because it has ServiceRequests");

                _context.Customers.Remove(customer);
                _context.SaveChanges();

                return (true, "Customer deleted successfully");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
