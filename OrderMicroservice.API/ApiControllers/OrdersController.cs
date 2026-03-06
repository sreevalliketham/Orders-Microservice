using BusinessAccessLayer.DTOs;
using BusinessAccessLayer.ServiceContracts;
using DataAccess_Layer.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly IOrdersService _ordersService;

    public OrdersController(IOrdersService ordersService)
    {
        _ordersService = ordersService;
    }


    //POST api/Orders
    [HttpPost]
    public async Task<IActionResult> Post(OrderAddRequest orderAddRequest)
    {
        if (orderAddRequest == null)
        {
            return BadRequest("Invalid order data");
        }

        OrderResponse? orderResponse = await _ordersService.AddOrder(orderAddRequest);

        if (orderResponse == null)
        {
            return Problem("Error in adding order");
        }


        return Created($"api/Orders/search/orderid/{orderResponse?.OrderID}", orderResponse);
    }


    //GET: /api/Orders/search/userid/{userID}
    [HttpGet("search/userid/{userID}")]
    public async Task<IEnumerable<OrderResponse?>> GetOrdersByUserID(Guid userID)
    {
        
        List<OrderResponse?> orders = await _ordersService.GetOrdersByCondition(p => p.UserID == userID);
        return orders;
    }


    // GET: api/orders
    [HttpGet]
    public async Task<IEnumerable<OrderResponse?>> Get()
    {
        return await _ordersService.GetOrders();
    }


    //GET: /api/Orders/search/orderid/{orderID}
    [HttpGet("search/orderid/{orderID}")]
    public async Task<OrderResponse?> GetOrderByOrderID(Guid orderID)
    {
        return await _ordersService.GetOrderByCondition(p => p.OrderID == orderID);
    }


    //GET: /api/Orders/search/productid/{productID}
    [HttpGet("search/productid/{productID}")]
    public async Task<List<OrderResponse?>> GetOrdersByProductId(Guid productID)
    {
        Expression<Func<Orders, bool>> predicate =
            o => o.OrderItems.Any(oi => oi.ProductID == productID);

        return await _ordersService.GetOrdersByCondition(predicate);
    }


    //GET: /api/Orders/search/orderDate/{orderDate}
    [HttpGet("/search/orderDate/{orderDate}")]
    public async Task<IEnumerable<OrderResponse?>> GetOrdersByOrderDate(DateTime orderDate)
    {
        DateTime startDate = orderDate.Date;
        DateTime endDate = startDate.AddDays(1);

        return await _ordersService.GetOrdersByCondition(
            o => o.OrderDate >= startDate && o.OrderDate < endDate
        );
    }

    //PUT api/Orders/{orderID}
    [HttpPut("{orderID}")]
    public async Task<IActionResult> Put(Guid orderID, OrderUpdateRequest orderUpdateRequest)
    {
        if (orderUpdateRequest == null)
        {
            return BadRequest("Invalid order data");
        }

        if (orderID != orderUpdateRequest.OrderID)
        {
            return BadRequest("OrderID in the URL doesn't match with the OrderID in the Request body");
        }

        OrderResponse? orderResponse = await _ordersService.UpdateOrder(orderUpdateRequest);

        if (orderResponse == null)
        {
            return Problem("Error in updating order");
        }


        return Ok(orderResponse);
    }

    //DELETE api/Orders/{orderID}
    [HttpDelete("{orderID}")]
    public async Task<IActionResult> Delete(Guid orderID)
    {
        if (orderID == Guid.Empty)
        {
            return BadRequest("Invalid order ID");
        }

        bool isDeleted = await _ordersService.DeleteOrder(orderID);

        if (!isDeleted)
        {
            return Problem("Error in deleting order");
        }

        return Ok(isDeleted);
    }


 
}