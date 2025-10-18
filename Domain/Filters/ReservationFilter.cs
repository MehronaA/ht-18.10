using System;

namespace Domain.Filters;

public class ReservationFilter
{
    public int? SeatNumber { get; set; }
    public DateOnly? Day { get; set; }
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;

}
