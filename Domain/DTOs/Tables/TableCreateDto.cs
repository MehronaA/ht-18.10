using System;

namespace Domain.DTOs.Tables;

public class TableCreateDto
{
    public int Number { get; set; }
    public int Seats { get; set; }
    public bool IsReserved { get; set; } = true;
}   
