using System;
using Npgsql;

namespace exam_4_SQL_Dapper_asybc.Data;

public class Application
{
    private readonly string connection="Host=localhost;Port=5432;Database=lesson9sqlcrm;Username=postgres;Password=4004jj01";
    public NpgsqlConnection Connect()=>new NpgsqlConnection(connection);
}
