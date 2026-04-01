using System;
using exam_4_SQL_Dapper_asybc.Models;

namespace exam_4_SQL_Dapper_asybc.Interface;

public interface ICustomerService
{
    Task AddCustomer(string Fullname);
    Task<Customer> GetCustomerById(int id);
    Task<List<Customer>> GetAllByCustomer();
    Task DeleteCustomer(int id);
}
