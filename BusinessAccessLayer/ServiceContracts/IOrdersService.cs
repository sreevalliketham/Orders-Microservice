using BusinessAccessLayer.DTOs;
using DataAccess_Layer.Entities;
using System.Linq.Expressions;


namespace BusinessAccessLayer.ServiceContracts;

public interface IOrdersService
{
    public Task<List<OrderResponse?>> GetOrders();
    /// Retrieves all Orders based on the specified condition asynchronously
    public Task<List<OrderResponse?>> GetOrdersByCondition(Expression<Func<Orders, bool>> conditionExpression);
    /// Retrieves a single order based on the specified condition asynchronously
    public Task<OrderResponse?> GetOrderByCondition(Expression<Func<Orders, bool>> conditionExpression);
    public Task<OrderResponse?> AddOrder(OrderAddRequest orderAddRequest);
    public Task<OrderResponse?> UpdateOrder(OrderUpdateRequest orderUpdateRequest);
    public Task<bool> DeleteOrder(Guid orderID);
}