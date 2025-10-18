using System;

namespace Domain.DTOs.Customers;

public class CustomerGetDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}
