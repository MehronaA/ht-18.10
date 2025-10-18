using System;
using System.Security.Cryptography.X509Certificates;
using Domain.DTOs.Tables;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.APIResult;
using Infrastructure.Data;
using Infrastructure.Enum;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class TableService(DataContext context) : ITableService
{
    public async Task<PagedResult<List<TableGetDto>>> GetItemsAsync(TableFilter filter)
    {
         var validFilter = new ValidationFilter(filter.Page, filter.Size);

            var query = context.Tables.AsQueryable();

            if (filter.Number != 0)
                query = query.Where(t => t.Number == filter.Number);
            if (filter.Seats != 0)
                query = query.Where(t => t.Seats == filter.Seats);

            if (filter.IsReserved.HasValue)
                query = query.Where(t => t.IsReserved == filter.IsReserved.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(t => t.Number)
                .Skip((validFilter.PageNumber - 1) * validFilter.PageSize)
                .Take(validFilter.PageSize)
                .Select(t => new TableGetDto
                {
                    Id = t.Id,
                    Number = t.Number,
                    Seats = t.Seats,
                    IsReserved = t.IsReserved
                })
                .ToListAsync();

            return PagedResult<List<TableGetDto>>.Ok(items, validFilter.PageNumber, validFilter.PageSize, totalCount);
    }
    public async Task<Result<TableGetDto>> GetItemByIdAsync(int id)
    {
        var tableExist = await context.Tables.FindAsync(id);

        if (tableExist == null)
            return Result<TableGetDto>.Fail("Table with given id not found", ErrorType.NotFound);

        var table = new TableGetDto
        {
            Id = tableExist.Id,
            Number = tableExist.Number,
            Seats = tableExist.Seats,
            IsReserved = tableExist.IsReserved
        };
        return Result<TableGetDto>.Ok(table);


    }

    public async Task<Result<TableGetDto>> CreateItemAsync(TableCreateDto dto)
    {
        if (dto == null)
            return Result<TableGetDto>.Fail("Invalid payload", ErrorType.Validation);

        if (dto.Number < 1 || dto.Number > 1000)
            return Result<TableGetDto>.Fail("Wrong table number", ErrorType.Validation);

        if (dto.Seats < 1 || dto.Seats > 50)
            return Result<TableGetDto>.Fail("Wrong seat number", ErrorType.Validation);

        var tableExist = await context.Tables.FirstOrDefaultAsync(t => t.Number == dto.Number);
        if (tableExist != null)
            return Result<TableGetDto>.Fail("Table already exists", ErrorType.Conflict);

        var newTable = new Table
        {
            Number = dto.Number,
            Seats = dto.Seats,
            IsReserved = dto.IsReserved
        };

        await context.Tables.AddAsync(newTable);
        await context.SaveChangesAsync();

        var result = new TableGetDto
        {
            Id = newTable.Id,
            Number = newTable.Number,
            Seats = newTable.Seats,
            IsReserved = newTable.IsReserved
        };
        return Result<TableGetDto>.Ok(result, "Table created");
    }
    


    public async Task<Result<TableGetDto>> UpdateItemAsync(int id, TableUpdateDto dto)
    {
        if (dto == null)
                return Result<TableGetDto>.Fail("Invalid payload", ErrorType.Validation);

            if (dto.Number < 1 || dto.Number > 1000)
                return Result<TableGetDto>.Fail("Wrong table number", ErrorType.Validation);

            if (dto.Seats < 1 || dto.Seats > 50)
                return Result<TableGetDto>.Fail("Wrong seat number", ErrorType.Validation);

            var tableExist = await context.Tables.FindAsync(id);
            if (tableExist == null)
                return Result<TableGetDto>.Fail("Table doesn't exist", ErrorType.NotFound);

            if (tableExist.Number != dto.Number)
            {
                var other = await context.Tables.FirstOrDefaultAsync(t => t.Number == dto.Number && t.Id != id);
                if (other != null)
                    return Result<TableGetDto>.Fail("Another table with this number already exists", ErrorType.Conflict);
            }

            var noChange = tableExist.Number == dto.Number
                           && tableExist.Seats == dto.Seats
                           && tableExist.IsReserved == dto.IsReserved;

            if (noChange)
                return Result<TableGetDto>.Fail("No changes were made", ErrorType.NoChange);

            tableExist.Number = dto.Number;
            tableExist.Seats = dto.Seats;
            tableExist.IsReserved = dto.IsReserved;

            await context.SaveChangesAsync();

            var dtoResult = new TableGetDto
            {
                Id = tableExist.Id,
                Number = tableExist.Number,
                Seats = tableExist.Seats,
                IsReserved = tableExist.IsReserved
            };
            return Result<TableGetDto>.Ok(dtoResult, "Table updated");
        

        
    }
    public async Task<Result<string>> DeleteItemAsync(int id)
    {
        try
        {
            var table = await context.Tables.FindAsync(id);
            if (table == null)
                return Result<string>.Fail("Table doesn't exist", ErrorType.NotFound);

            var now = DateTime.UtcNow;

            var hasActiveOrFutureReservation = await context.Reservations
                .AnyAsync(r => r.TableId == id && r.ReservationEnd > now);

            if (hasActiveOrFutureReservation)
                return Result<string>.Fail("Table has active or future reservations and cannot be deleted", ErrorType.Conflict);

            context.Tables.Remove(table);
            await context.SaveChangesAsync();

            return Result<string>.Ok("Deleted successfully");
        }
        catch (Exception)
        {
            return Result<string>.Fail("Internal server error", ErrorType.Internal);
        }
            
    }


}
