using System;
using Dapper;
using exam_4_SQL_Dapper_asybc.Data;
using exam_4_SQL_Dapper_asybc.Interface;
using exam_4_SQL_Dapper_asybc.Models;

namespace exam_4_SQL_Dapper_asybc.Service;

public class OrderService : IOrderService
{
    Application context = new Application();
    public async Task AddOrderaysnc(int customerId, decimal amount)
    {
        using var conn = context.Connect();
        string sql = @"insert into orders(customer_id, amount) values (@customerId, @amount)";
        await conn.ExecuteAsync(sql, new { customerId, amount });
    }
    public async Task<Order> GetOrderById(int id)
    {
        using var conn = context.Connect();
        string sql = "select * from orders where id=@id";
        return await conn.QueryFirstOrDefaultAsync<Order>(sql, new { id });
    }
    public async Task<IEnumerable<Order>> GetOrdersByCustomer(int customerId)
    {
        using var conn = context.Connect();
        string sql = "select * from orders where customer_id=@customerId";
        var result = await conn.QueryAsync<Order>(sql, new { customerId });
        return result;
    }
    public async Task DeleteOrder(int id)
    {
        using var conn = context.Connect();
        string sql = "delete from orders where id=@id";
        await conn.ExecuteAsync(sql, new { id });
    }

}
