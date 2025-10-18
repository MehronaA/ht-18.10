using System;

namespace Domain.Entities;

public class Reservation
{
    public int Id { get; set; }
    public int TableId { get; set; }
    public int CustomerId { get; set; }
    public DateTime ReservationDate { get; set; }
    public DateTime ReservationEnd { get; set; }
    public int Hours { get; set; }

    public Table Tables { get; set; } = new();
    public Customer Customers { get; set; } = new();

}
