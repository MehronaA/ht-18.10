using System;

namespace Domain.DTOs.Reservations;

public class ReservationGetDto
{
    public int Id { get; set; }
    public int TableId { get; set; }
    public int CustomerId { get; set; }
    public DateTime ReservationDate { get; set; }
    public DateTime ReservationEnd { get; set; }
    public int Hours { get; set; }


}
