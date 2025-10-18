using System;

namespace Domain.DTOs.Tables;

public class TableUpdateDto
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Seats { get; set; }
    public bool IsReserved { get; set; }
}
