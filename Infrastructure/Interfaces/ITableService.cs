using System;
using Domain.DTOs.Tables;
using Domain.Filters;
using Infrastructure.APIResult;

namespace Infrastructure.Interfaces;

public interface ITableService
{
    public Task<PagedResult<List<TableGetDto>>> GetItemsAsync(TableFilter filter);
    public Task<Result<TableGetDto>> GetItemByIdAsync(int id);
    public Task<Result<TableGetDto>> CreateItemAsync(TableCreateDto dto);
    public Task<Result<TableGetDto>> UpdateItemAsync(int id,TableUpdateDto dto);
    public Task<Result<string>> DeleteItemAsync(int id);
}
