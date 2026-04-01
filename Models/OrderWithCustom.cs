using System;

namespace exam_4_SQL_Dapper_asybc.Models;

public class OrderWithCustom
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}
