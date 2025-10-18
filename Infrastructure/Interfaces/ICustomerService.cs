using System;
using System.Runtime.InteropServices;
using Domain.DTOs.Customers;
using Domain.Filters;
using Infrastructure.APIResult;

namespace Infrastructure.Interfaces;

public interface ICustomerService
{
    public Task<PagedResult<List<CustomerGetDto>>> GetItemsAsync(CustomerFilter filter);
    public Task<Result<CustomerGetDto>> GetItemByIdAsync(int id);
    public Task<Result<CustomerGetDto>> CreateItemAsync(CustomerCreateDto dto);
    public Task<Result<CustomerGetDto>> UpdateItemAsync(int id,CustomerUpdateDto dto);
    public Task<Result<string>> DeleteItemAsync(int id);

}
