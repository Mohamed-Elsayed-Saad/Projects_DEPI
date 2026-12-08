
using AidAmena.BLL.DTOs;
using AidAmena.BLL.Interfaces;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Repo.Abstraction;

namespace AidAmena.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepo _customerRepo;

        public CustomerService(ICustomerRepo customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public (bool, string?) Create(CustomerDto customerDto)
{
    try
    {
        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Name = customerDto.Name,
            Phone = customerDto.Phone,
            Email = customerDto.Email,
            Role = "Customer",
            Stauts = "Active",
            CreatedAt = DateTime.Now
        };

        var customer = new Customer
        {
            Id = Guid.NewGuid().ToString(),
            UserId = user.Id,
            User = user
        };

        return _customerRepo.Create(customer);
    }
    catch (Exception ex)
    {
        return (false, ex.Message);
    }
}

        public (bool, string?) Edit(CustomerDto customerDto, string customerId)
        {
            try
            {
                var customer = new Customer
                {
                    User = new User
                    {
                        Name = customerDto.Name,
                        Phone = customerDto.Phone,
                        Email = customerDto.Email
                    }
                };

                return _customerRepo.Edit(customer, customerId);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string?, List<CustomerDto>?) GetAll()
        {
            try
            {
                var result = _customerRepo.GetAll();

                if (!result.Item1 || result.Item3 == null)
                    return (false, result.Item2, null);

                var customers = result.Item3.Select(c => new CustomerDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    Name = c.User?.Name ?? string.Empty,
                    Phone = c.User?.Phone ?? string.Empty,
                    Email = c.User?.Email ?? string.Empty,
                    ServiceRequestsCount = c.ServiceRequests?.Count ?? 0
                }).ToList();

                return (true, null, customers);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, CustomerDto?) GetById(string customerId)
        {
            try
            {
                var result = _customerRepo.GetById(customerId);

                if (!result.Item1 || result.Item3 == null)
                    return (false, result.Item2, null);

                var customer = result.Item3;

                var customerDto = new CustomerDto
                {
                    Id = customer.Id,
                    UserId = customer.UserId,
                    Name = customer.User?.Name ?? string.Empty,
                    Phone = customer.User?.Phone ?? string.Empty,
                    Email = customer.User?.Email ?? string.Empty,
                    ServiceRequestsCount = customer.ServiceRequests?.Count ?? 0
                };

                return (true, null, customerDto);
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
                return _customerRepo.Delete(customerId);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
