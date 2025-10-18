using System;
using System.Diagnostics.Contracts;

namespace Domain.Filters;

public class CustomerFilter
{
    public string? Keyword { get; set; }
    public string? Phone { get; set; }
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
}
