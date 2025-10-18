using System;
using System.ComponentModel.Design;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using Domain.DTOs.Customers;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.APIResult;
using Infrastructure.Data;
using Infrastructure.Enum;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CustomerService(DataContext context) : ICustomerService
{
    public async Task<PagedResult<List<CustomerGetDto>>> GetItemsAsync(CustomerFilter filter)
    {
        var keyword = filter.Keyword?.Trim();
            var phone = filter.Phone?.Trim();

            var validFilter = new ValidationFilter(filter.Page, filter.Size);

            var query = context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(c => EF.Functions.ILike(c.FullName, $"%{keyword}%"));

            if (!string.IsNullOrWhiteSpace(phone))
                query = query.Where(c => EF.Functions.ILike(c.Phone, $"%{phone}%"));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(c => c.FullName)
                .Skip((validFilter.PageNumber - 1) * validFilter.PageSize)
                .Take(validFilter.PageSize)
                .Select(c => new CustomerGetDto
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Phone = c.Phone
                })
                .ToListAsync();

            return PagedResult<List<CustomerGetDto>>.Ok(items, validFilter.PageNumber, validFilter.PageSize, totalCount);

    }
    public async Task<Result<CustomerGetDto>> GetItemByIdAsync(int id)
    {
        var customerExist = await context.Customers.FindAsync(id);

            if (customerExist == null)
                return Result<CustomerGetDto>.Fail("Customer with given id not found", ErrorType.NotFound);

            var customer = new CustomerGetDto
            {
                Id = customerExist.Id,
                FullName = customerExist.FullName,
                Phone = customerExist.Phone
            };
            return Result<CustomerGetDto>.Ok(customer);
    }

    public async Task<Result<CustomerGetDto>> CreateItemAsync(CustomerCreateDto dto)
    {
            if (dto == null)
                return Result<CustomerGetDto>.Fail("Invalid payload", ErrorType.Validation);

            var name = dto.FullName?.Trim();
            var phone = dto.Phone?.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return Result<CustomerGetDto>.Fail("FullName is required", ErrorType.Validation);
            if (string.IsNullOrWhiteSpace(phone))
                return Result<CustomerGetDto>.Fail("Phone number is required", ErrorType.Validation);
            if (name.Length > 250 || name.Length < 2)
                return Result<CustomerGetDto>.Fail("Full Name length is invalid", ErrorType.Validation);

            var nameExist = await context.Customers
                .FirstOrDefaultAsync(c => EF.Functions.ILike(c.FullName, name));

            if (nameExist != null)
                return Result<CustomerGetDto>.Fail("Customer already exists", ErrorType.Conflict);

            var phoneExist = await context.Customers
                .FirstOrDefaultAsync(c => EF.Functions.ILike(c.Phone, phone));

            if (phoneExist != null)
                return Result<CustomerGetDto>.Fail("Customer with this phone number already exists", ErrorType.Conflict);

            var newCustomer = new Customer
            {
                FullName = name,
                Phone = phone
            };

            await context.Customers.AddAsync(newCustomer);
            await context.SaveChangesAsync();

            var result = new CustomerGetDto
            {
                Id = newCustomer.Id,
                FullName = newCustomer.FullName,
                Phone = newCustomer.Phone
            };
             return Result<CustomerGetDto>.Ok(result);     
    }


    public async Task<Result<CustomerGetDto>> UpdateItemAsync(int id, CustomerUpdateDto dto)
    {
        if (dto == null)
                return Result<CustomerGetDto>.Fail("Invalid payload", ErrorType.Validation);

            var name = dto.FullName?.Trim();
            var phone = dto.Phone?.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return Result<CustomerGetDto>.Fail("FullName is required", ErrorType.Validation);
            if (string.IsNullOrWhiteSpace(phone))
                return Result<CustomerGetDto>.Fail("Phone number is required", ErrorType.Validation);
            if (name.Length > 250 || name.Length < 2)
                return Result<CustomerGetDto>.Fail("Full Name length is invalid", ErrorType.Validation);

            var customerExist = await context.Customers.FindAsync(id);
            if (customerExist == null)
                return Result<CustomerGetDto>.Fail("Customer doesn't exist", ErrorType.NotFound);

            var nameExist = await context.Customers
                .FirstOrDefaultAsync(c => c.Id != id && EF.Functions.ILike(c.FullName, name));
            if (nameExist != null)
                return Result<CustomerGetDto>.Fail("Another customer with this name already exists", ErrorType.Conflict);

            var phoneExist = await context.Customers
                .FirstOrDefaultAsync(c => c.Id != id && EF.Functions.ILike(c.Phone, phone));
            if (phoneExist != null)
                return Result<CustomerGetDto>.Fail("Another customer with this phone already exists", ErrorType.Conflict);

            bool anyChange = customerExist.FullName != name || customerExist.Phone != phone;
            if (!anyChange)
                return Result<CustomerGetDto>.Fail("No changes detected", ErrorType.NoChange);

            customerExist.FullName = name;
            customerExist.Phone = phone;
            await context.SaveChangesAsync();

            var dtoResult = new CustomerGetDto
            {
                Id = customerExist.Id,
                FullName = customerExist.FullName,
                Phone = customerExist.Phone
            };

            return Result<CustomerGetDto>.Ok(dtoResult);
    }
    public async Task<Result<string>> DeleteItemAsync(int id)
    {
        try
            {
                var customer = await context.Customers.FindAsync(id);
                if (customer == null)
                    return Result<string>.Fail("Customer doesn't exist", ErrorType.NotFound);

                var now = DateTime.UtcNow; 
                var activeReservation = await context.Reservations
                    .AnyAsync(r => r.CustomerId == id && r.ReservationEnd > now);

                if (activeReservation)
                    return Result<string>.Fail("Customer has active or future reservations and cannot be deleted", ErrorType.Conflict);

                context.Customers.Remove(customer);
                await context.SaveChangesAsync();

                return Result<string>.Ok("Deleted successfully");
            }
            catch (Exception )
            {
                return Result<string>.Fail("Internal server error", ErrorType.Internal);
            }
        
        
    }


}
