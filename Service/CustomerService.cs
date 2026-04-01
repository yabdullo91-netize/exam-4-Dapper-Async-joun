using System;
using Dapper;
using exam_4_SQL_Dapper_asybc.Data;
using exam_4_SQL_Dapper_asybc.Interface;
using exam_4_SQL_Dapper_asybc.Models;

namespace exam_4_SQL_Dapper_asybc.Service;

public class CustomerService : ICustomerService
{
    Application context = new Application();
    public async Task AddCustomer(string Fullname)
    {
        using var conn=context.Connect();
        var sql = @"insert into customers(fullname) values (@fullname)";
        await conn.ExecuteAsync(sql,new { fullname = Fullname });

    }

    public async Task DeleteCustomer(int id)
    {
        using var conn=context.Connect();
        var sql = @"delete from customers where id=@id";
        await conn.ExecuteAsync(sql,new { id = id });
    }

    public async Task<Customer>GetCustomerById(int id)
    {
        using var conn = context.Connect();
        string sql = "select * from customers where id=@id";
        return await conn.QuerySingleOrDefaultAsync<Customer>(sql, new { id });
    }

    public async Task<List<Customer>> GetAllByCustomer()
    {
        using var conn = context.Connect();
        string sql = "select * from customers";
        var result = await conn.QueryAsync<Customer>(sql);
        return result.ToList();
    }
}

