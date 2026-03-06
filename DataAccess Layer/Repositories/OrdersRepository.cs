using DataAccess_Layer.Context;
using DataAccess_Layer.Entities;

using DataAccess_Layer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccess_Layer.Repositories
{
    public  class OrdersRepository : IOrdersRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public OrdersRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Orders?>> GetOrdersByCondition(Expression<Func<Orders, bool>> conditionExpression)
        {
            return await _dbContext.Orders.Where(conditionExpression).ToListAsync();
        }


        public async Task<Orders?> GetOrderByCondition(Expression<Func<Orders, bool>> conditionExpression)
        {
            return await _dbContext.Orders.FirstOrDefaultAsync(conditionExpression);

        }

        public async Task<IEnumerable<Orders>> GetOrders()
        {
            return await _dbContext.Orders.ToListAsync();
        }
               
        public async Task<Orders?> AddOrder(Orders order)
        {
            //orderid exists ?or not
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
            return order;
        }
       
        public async Task<Orders?> UpdateOrder(Orders order)
        {
            //FilterDefinition<Order> filter = Builders<Order>.Filter.Eq(temp => temp.OrderID, order.OrderID);
            Orders? existingOrder = await _dbContext.Orders.FirstOrDefaultAsync(o => o.OrderID == order.OrderID);
            if (existingOrder == null)
            {
                return null;
            }
            
            _dbContext.Orders.Update(existingOrder);
            _dbContext.SaveChanges();
            return existingOrder;
        }
       public async Task<bool> DeleteOrder(Guid orderID)
        {
            Orders? existingOrder = await _dbContext.Orders.FirstOrDefaultAsync(temp => temp.OrderID == orderID);
            if (existingOrder == null)
            {
                return false;
            }

            _dbContext.Orders.Remove(existingOrder);
            int affectedRowsCount = await _dbContext.SaveChangesAsync();
            return affectedRowsCount > 0;
        }
    }
}
