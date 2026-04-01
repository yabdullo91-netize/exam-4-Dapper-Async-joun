using System;
using Dapper;
using exam_4_SQL_Dapper_asybc.Data;
using exam_4_SQL_Dapper_asybc.Models;

namespace exam_4_SQL_Dapper_asybc.Service;

public class JoinService
{
    Application context = new Application();
 
    public async Task<List<OrderWithCustom>> GetOrdersWithCustomerAsync()
    {
        using var conn = context.Connect();
        string sql = @"
                SELECT o.id AS OrderId, c.fullname AS CustomerName, o.amount, o.created_at AS CreatedAt
                FROM orders o
                JOIN customers c ON o.customer_id = c.id";
        var a=await conn.QueryAsync<OrderWithCustom>(sql);
        return a.ToList();
    }
}
