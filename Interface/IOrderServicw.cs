using System;
using exam_4_SQL_Dapper_asybc.Models;

namespace exam_4_SQL_Dapper_asybc.Interface;

public interface IOrderService
{
    Task AddOrderaysnc(int customerId, decimal amount);
    Task <Order> GetOrderById(int id);
    Task<IEnumerable<Order>> GetOrdersByCustomer(int customerId);
    Task DeleteOrder(int id);
}
