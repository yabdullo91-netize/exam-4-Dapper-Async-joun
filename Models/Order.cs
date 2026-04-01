using System;

namespace exam_4_SQL_Dapper_asybc.Models;

public class Order
{
    public int Id { get; set;}
    public int Customer_Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Created_At { get; set; }
}
