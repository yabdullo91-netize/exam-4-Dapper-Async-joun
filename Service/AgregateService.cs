using System;
using Dapper;
using exam_4_SQL_Dapper_asybc.Data;

namespace exam_4_SQL_Dapper_asybc.Service;

public class AgregateService
{
    Application context = new Application();
    public async Task<decimal> GetTotalAmountAsync()
    {
        using var conn = context.Connect();
        string sql = "SELECT SUM(amount) FROM orders";
        return await conn.ExecuteScalarAsync<decimal>(sql);
    }
}
