using System;

namespace Domain.Filters;

public class TableFilter
{
    public int? Number { get; set; }
    public int? Seats { get; set; }
    public bool? IsReserved{ get; set; }
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;

}
