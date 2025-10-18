using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Domain.DTOs.Reservations;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.APIResult;
using Infrastructure.Data;
using Infrastructure.Enum;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class ReservationService(DataContext context) : IReservationService
{
    public async Task<PagedResult<List<ReservationGetDto>>> GetItemsAsync(ReservationFilter filter)
    {

        var seatNumber = filter.SeatNumber;
        var day = filter.Day;

        var validFilter = new ValidationFilter(filter.Page, filter.Size);

        var query = context.Reservations.AsQueryable();

        if (filter.SeatNumber.HasValue)
                query = query.Where(r => r.TableId == filter.SeatNumber.Value);

        if (filter.Day.HasValue)
        {
            var start = filter.Day.Value.ToDateTime(TimeOnly.MinValue);
            var end = filter.Day.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(r => r.ReservationDate >= start && r.ReservationDate <= end);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(r => r.ReservationDate)
            .Skip((validFilter.PageNumber - 1) * validFilter.PageSize)
            .Take(validFilter.PageSize)
            .Select(r => new ReservationGetDto()
            {
                Id = r.Id,
                TableId = r.TableId,
                CustomerId = r.CustomerId,
                ReservationDate = r.ReservationDate,
                ReservationEnd = r.ReservationEnd
            })
            .ToListAsync();
        return PagedResult<List<ReservationGetDto>>.Ok(items, validFilter.PageNumber, validFilter.PageSize, totalCount);

    }
    public async Task<Result<ReservationGetDto>> GetItemByIdAsync(int id)
    {
        var reservation = await context.Reservations.FindAsync(id);
        if (reservation == null) 
            return Result<ReservationGetDto>.Fail("Бронирование не найдено", ErrorType.NotFound);
            
        return Result<ReservationGetDto>.Ok(new ReservationGetDto()
        {
            Id = reservation.Id,
                TableId =reservation.TableId,
                CustomerId = reservation.CustomerId,
                ReservationDate = reservation.ReservationDate,
                ReservationEnd = reservation.ReservationEnd
        });
    }

    public async Task<Result<ReservationGetDto>> CreateItemAsync(ReservationCreateDto dto)
    {
        if (dto == null)
            return Result<ReservationGetDto>.Fail("Неверные данные", ErrorType.Validation);

        var table = await context.Tables.FindAsync(dto.TableId);
        if (table == null)
            return Result<ReservationGetDto>.Fail("Стол не найден", ErrorType.NotFound);

        var customer = await context.Customers.FindAsync(dto.CustomerId);
        if (customer == null)
            return Result<ReservationGetDto>.Fail("Клиент не найден", ErrorType.NotFound);

        var start = dto.ReservationDate;
        var end = dto.ReservationEnd == default ? dto.ReservationDate.AddHours(dto.Hours) : dto.ReservationEnd;

        if (end <= start)
            return Result<ReservationGetDto>.Fail("Время окончания должно быть позже времени начала", ErrorType.Validation);

        var overlapExists = await context.Reservations
            .AnyAsync(r => r.TableId == dto.TableId
                           && r.ReservationDate < end
                           && r.ReservationEnd > start);

        if (overlapExists)
            return Result<ReservationGetDto>.Fail("Стол уже занят в выбранное время", ErrorType.Conflict);

        var entity = new Reservation()
        {
            TableId = dto.TableId,
            CustomerId = dto.CustomerId,
            ReservationDate = start,
            ReservationEnd = end,
            Hours = (int)(end - start).TotalHours
        };

        await context.Reservations.AddAsync(entity);

        var saved = await context.SaveChangesAsync();


        var reserv = new ReservationGetDto()
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            ReservationDate = entity.ReservationDate,
            ReservationEnd = entity.ReservationEnd,
            Hours = entity.Hours
        };
        return Result<ReservationGetDto>.Ok(reserv);
    }

    public async Task<Result<ReservationGetDto>> UpdateItemAsync(int id, ReservationUpdateDto dto)
    {
        if (dto == null)
            return Result<ReservationGetDto>.Fail("Неверные данные", ErrorType.Validation);

        var entity = await context.Reservations.FindAsync(id);
        if (entity == null)
            return Result<ReservationGetDto>.Fail("Бронирование не найдено", ErrorType.NotFound);

        if (entity.TableId != dto.TableId)
        {
            var table = await context.Tables.FindAsync(dto.TableId);
            if (table == null)
                return Result<ReservationGetDto>.Fail("Стол не найден", ErrorType.NotFound);
        }

        if (entity.CustomerId != dto.CustomerId)
        {
            var customer = await context.Customers.FindAsync(dto.CustomerId);
            if (customer == null)
                return Result<ReservationGetDto>.Fail("Клиент не найден", ErrorType.NotFound);
        }

        var newStart = dto.ReservationDate;
        var newEnd = dto.ReservationEnd == default ? newStart.AddHours(3) : dto.ReservationEnd;

        if (newEnd <= newStart) return Result<ReservationGetDto>.Fail("Время окончания должно быть позже времени начала", ErrorType.Validation);

        bool anyChange = entity.TableId != dto.TableId
                         || entity.CustomerId != dto.CustomerId
                         || entity.ReservationDate != newStart
                         || entity.ReservationEnd != newEnd;

        if (!anyChange)
            return Result<ReservationGetDto>.Fail("Изменений не обнаружено", ErrorType.NoChange);

        var conflict = await context.Reservations
            .AnyAsync(r => r.Id != id
                           && r.TableId == dto.TableId
                           && r.ReservationDate < newEnd
                           && r.ReservationEnd > newStart);

        if (conflict)
            return Result<ReservationGetDto>.Fail("Выбранный стол занят в указанный интервал", ErrorType.Conflict);

        entity.TableId = dto.TableId;
        entity.CustomerId = dto.CustomerId;
        entity.ReservationDate = newStart;
        entity.ReservationEnd = newEnd;
        entity.Hours = (int)(newEnd - newStart).TotalHours;

        await context.SaveChangesAsync();
        var reserv = new ReservationGetDto()
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            ReservationDate = entity.ReservationDate,
            ReservationEnd = entity.ReservationEnd,
            Hours = entity.Hours
        };

        return Result<ReservationGetDto>.Ok(reserv);
    }
            
    
    
    public async Task<Result<string>> DeleteItemAsync(int id)
    {
        try
        {
            var entity = await context.Reservations.FindAsync(id);
            if (entity == null)
                return Result<string>.Fail("Бронирование не найдено", ErrorType.NotFound);

            var now = DateTime.UtcNow;
            if (entity.ReservationDate <= now && now < entity.ReservationEnd)
                return Result<string>.Fail("Нельзя удалить активную бронь", ErrorType.Conflict);


            context.Reservations.Remove(entity);
            await context.SaveChangesAsync();
            return Result<string>.Ok("Бронирование успешно удалено");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail("Ошибка при удалении: " + ex.Message, ErrorType.Internal);
        }
    }


}
