using System;

namespace Infrastructure.APIResult;

public class ValidationFilter(int page,int size)
{
    public int PageNumber { get; set; } = page  < 1 ? 1 : page;
    public int PageSize { get; set; } = size < 12 ? 12 : size;
    
}
