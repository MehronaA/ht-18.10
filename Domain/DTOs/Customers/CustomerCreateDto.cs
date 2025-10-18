using System;

namespace Domain.DTOs.Customers;

public class CustomerCreateDto
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}
