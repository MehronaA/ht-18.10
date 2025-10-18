using System;
using Domain.DTOs.Reservations;
using Domain.Filters;
using Infrastructure.APIResult;

namespace Infrastructure.Interfaces;

public interface IReservationService
{
    public Task<PagedResult<List<ReservationGetDto>>> GetItemsAsync(ReservationFilter filter);
    public Task<Result<ReservationGetDto>> GetItemByIdAsync(int id);
    public Task<Result<ReservationGetDto>> CreateItemAsync(ReservationCreateDto dto);
    public Task<Result<ReservationGetDto>> UpdateItemAsync(int id,ReservationUpdateDto dto);
    public Task<Result<string>> DeleteItemAsync(int id);
}
