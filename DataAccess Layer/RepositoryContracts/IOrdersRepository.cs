
using  DataAccess_Layer.Entities;
using System.Linq.Expressions;
namespace DataAccess_Layer.RepositoryContracts
{
    public interface IOrdersRepository
    {
        public Task<IEnumerable<Orders>> GetOrders();
        /// Retrieves all Orders based on the specified condition asynchronously
        public Task<IEnumerable<Orders?>> GetOrdersByCondition(Expression<Func<Orders , bool>> conditionExpression);
        /// Retrieves a single order based on the specified condition asynchronously
        public Task<Orders?> GetOrderByCondition(Expression<Func<Orders, bool>> conditionExpression);

        public  Task<Orders?> AddOrder(Orders order);
        public Task<Orders?> UpdateOrder(Orders order);
        public Task<bool> DeleteOrder(Guid orderID);
    }
}
