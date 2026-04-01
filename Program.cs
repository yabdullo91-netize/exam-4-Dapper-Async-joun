


using System.Transactions;
using exam_4_SQL_Dapper_asybc.Models;
using exam_4_SQL_Dapper_asybc.Service;
using Npgsql.Internal;
AgregateService agregateService= new AgregateService();
CustomerService customerService = new CustomerService();
OrderService orderService = new OrderService(); 
JoinService joinService= new JoinService();
//1
// await customerService.AddCustomer("Ali Zabiry");
// var customers = await customerService.GetAllByCustomer(); 
// foreach (var c in customers)
// {
//     System.Console.WriteLine($"{c.Id} {c.Fullname}");
// }
//2
// var orders =await orderService.GetOrdersByCustomer(1);
// foreach (var o in orders)
// {
//     System.Console.WriteLine($"{o.Id} {o.Customer_Id} {o.Amount} {o.Created_At}");
// }
//3
// var a = await joinService.GetOrdersWithCustomerAsync();
// foreach (var item in a)
// {
//     System.Console.WriteLine($"{item.Amount} {item.CustomerName}");
// }
//4
var a= await agregateService.GetTotalAmountAsync();
System.Console.WriteLine(a);