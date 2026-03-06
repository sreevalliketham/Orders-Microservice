using AutoMapper;
using BusinessAccessLayer.DTOs;
using BusinessAccessLayer.HttpClients;
using BusinessAccessLayer.ServiceContracts;
using DataAccess_Layer.Entities;
using DataAccess_Layer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using ValidationResult = FluentValidation.Results.ValidationResult;
namespace BusinessAccessLayer.Services
{
    public class OrderServices : IOrdersService
    {
        private readonly IValidator<OrderAddRequest> _orderAddRequestValidator;
        private readonly IValidator<OrderItemAddRequest> _orderItemAddRequestValidator;
        private readonly IValidator<OrderUpdateRequest> _orderUpdateRequestValidator;
        private readonly IValidator<OrderItemUpdateRequest> _orderItemUpdateRequestValidator;

        private readonly IMapper _mapper;
        private IOrdersRepository _ordersRepository;
        private UsersMicroserviceClient _usersMicroserviceClient;
        private ProductsMicroserviceClient _productsMicroserviceClient;


        public OrderServices(IOrdersRepository ordersRepository, IMapper mapper, IValidator<OrderAddRequest> orderAddRequestValidator, IValidator<OrderItemAddRequest> orderItemAddRequestValidator, IValidator<OrderUpdateRequest> orderUpdateRequestValidator, IValidator<OrderItemUpdateRequest> orderItemUpdateRequestValidator, UsersMicroserviceClient usersMicroserviceClient, ProductsMicroserviceClient productsMicroserviceClient)
        {
            _orderAddRequestValidator = orderAddRequestValidator;
            _orderItemAddRequestValidator = orderItemAddRequestValidator;
            _orderUpdateRequestValidator = orderUpdateRequestValidator;
            _orderItemUpdateRequestValidator = orderItemUpdateRequestValidator;
            _mapper = mapper;
            _ordersRepository = ordersRepository;
            _usersMicroserviceClient = usersMicroserviceClient;
            _productsMicroserviceClient = productsMicroserviceClient;
        }

        public async Task<OrderResponse?> AddOrder(OrderAddRequest orderAddRequest)
        {
            //Check for null parameter
            if (orderAddRequest == null)
            {
                throw new ArgumentNullException(nameof(orderAddRequest));
            }
            //Validate OrderAddRequest using Fluent Validations
            ValidationResult orderAddRequestValidationResult = await _orderAddRequestValidator.ValidateAsync(orderAddRequest);
            if (!orderAddRequestValidationResult.IsValid)
            {
                string errors = string.Join(", ", orderAddRequestValidationResult.Errors.Select(temp => temp.ErrorMessage));
                throw new ArgumentException(errors);
            }
            List<ProductDTO?> products = new List<ProductDTO?>();
            //Validate order items using Fluent Validation
            foreach (OrderItemAddRequest orderItemAddRequest in orderAddRequest.OrderItems)
            {
                ValidationResult orderItemAddRequestValidationResult = await _orderItemAddRequestValidator.ValidateAsync(orderItemAddRequest);

                if (!orderItemAddRequestValidationResult.IsValid)
                {
                    string errors = string.Join(", ", orderItemAddRequestValidationResult.Errors.Select(temp => temp.ErrorMessage));
                    throw new ArgumentException(errors);
                }

                ProductDTO? product = await _productsMicroserviceClient.GetProductByProductID(orderItemAddRequest.ProductID);
                if (product == null)
                {
                    throw new ArgumentException("Invalid Product ID");
                }
                products.Add(product);  
            }

            //TO DO: Add logic for checking if UserID exists in Users microservice
            UserDTO? user = await _usersMicroserviceClient.GetUserByUserID(orderAddRequest.UserID);
            if (user == null)
            {
                throw new ArgumentException("Invalid User ID");
            }


            //Convert data from OrderAddRequest to Order
            Orders orderInput = _mapper.Map<Orders>(orderAddRequest); //Map OrderAddRequest to 'Order' type (it invokes OrderAddRequestToOrderMappingProfile class)

            //Generate values
            foreach (OrderItem orderItem in orderInput.OrderItems)
            {
                orderItem.TotalPrice = orderItem.Quantity * orderItem.UnitPrice;
            }
            orderInput.TotalBill = orderInput.OrderItems.Sum(temp => temp.TotalPrice);


            //Invoke repository
            Orders? addedOrder = await _ordersRepository.AddOrder(orderInput);

            if (addedOrder == null)
            {
                return null;
            }

            OrderResponse addedOrderResponse = _mapper.Map<OrderResponse>(addedOrder); //Map addedOrder ('Order' type) into 'OrderResponse' type (it invokes OrderToOrderResponseMappingProfile).
               
            // To Do: Load ProductName and Category in OrderItem
            if (addedOrderResponse != null)
            {
                foreach (OrderItemResponse orderItemResponse in addedOrderResponse.OrderItems)
                {
                    ProductDTO? productDTO = products
                        .Where(temp => temp.ProductID == orderItemResponse.ProductID)
                        .FirstOrDefault();

                    if (productDTO == null)
                        continue;

                    _mapper.Map<ProductDTO, OrderItemResponse>(productDTO, orderItemResponse);
                }
            }

            //TO DO: Load UserPersonName and Email from Users Microservice
            if (addedOrderResponse != null)
            {
                
                if (user != null)
                {
                    _mapper.Map<UserDTO, OrderResponse>(user, addedOrderResponse);
                }
            }
            return addedOrderResponse;
        }

        public async Task<OrderResponse?> UpdateOrder(OrderUpdateRequest orderUpdateRequest)
        {
            //Check for null parameter
            if (orderUpdateRequest == null)
            {
                throw new ArgumentNullException(nameof(orderUpdateRequest));
            }


            //Validate OrderAddRequest using Fluent Validations
            ValidationResult orderUpdateRequestValidationResult = await _orderUpdateRequestValidator.ValidateAsync(orderUpdateRequest);
            if (!orderUpdateRequestValidationResult.IsValid)
            {
                string errors = string.Join(", ", orderUpdateRequestValidationResult.Errors.Select(temp => temp.ErrorMessage));
                throw new ArgumentException(errors);
            }
            List<ProductDTO?> products = new List<ProductDTO?>();
            //Validate order items using Fluent Validation
            foreach (OrderItemUpdateRequest orderItemUpdateRequest in orderUpdateRequest.OrderItems)
            {
                ValidationResult orderItemUpdateRequestValidationResult = await _orderItemUpdateRequestValidator.ValidateAsync(orderItemUpdateRequest);

                if (!orderItemUpdateRequestValidationResult.IsValid)
                {
                    string errors = string.Join(", ", orderItemUpdateRequestValidationResult.Errors.Select(temp => temp.ErrorMessage));
                    throw new ArgumentException(errors);
                }
                ProductDTO? product = await _productsMicroserviceClient.GetProductByProductID(orderItemUpdateRequest.ProductID);
                if (product == null)
                {
                    throw new ArgumentException("Invalid Product ID");
                }
            }
            //TO DO: Add logic for checking if UserID exists in Users microservice
            UserDTO? user = await _usersMicroserviceClient.GetUserByUserID(orderUpdateRequest.UserID);
            if (user == null)
            {
                throw new ArgumentException("Invalid User ID");
            }

            //Convert data from OrderUpdateRequest to Order
            Orders orderInput = _mapper.Map<Orders>(orderUpdateRequest); //Map OrderUpdateRequest to 'Order' type (it invokes OrderUpdateRequestToOrderMappingProfile class)

            //Generate values
            foreach (OrderItem orderItem in orderInput.OrderItems)
            {
                orderItem.TotalPrice = orderItem.Quantity * orderItem.UnitPrice;
            }
            orderInput.TotalBill = orderInput.OrderItems.Sum(temp => temp.TotalPrice);


            //Invoke repository
            Orders? updatedOrder = await _ordersRepository.UpdateOrder(orderInput);

            if (updatedOrder == null)
            {
                return null;
            }

            OrderResponse updatedOrderResponse = _mapper.Map<OrderResponse>(updatedOrder); //Map updatedOrder ('Order' type) into 'OrderResponse' type (it invokes OrderToOrderResponseMappingProfile).
                 // To Do: Load ProductName and Category in OrderItem
            if (updatedOrderResponse != null)
            {
                foreach (OrderItemResponse orderItemResponse in updatedOrderResponse.OrderItems)
                {
                    ProductDTO? productDTO = products
                        .Where(temp => temp.ProductID == orderItemResponse.ProductID)
                        .FirstOrDefault();

                    if (productDTO == null)
                        continue;

                    _mapper.Map<ProductDTO, OrderItemResponse>(productDTO, orderItemResponse);
                }
            }

            //TO DO: Load UserPersonName and Email from Users Microservice
            if (updatedOrderResponse != null)
            {

                if (user != null)
                {
                    _mapper.Map<UserDTO, OrderResponse>(user, updatedOrderResponse);
                }
            }
            return updatedOrderResponse;
        }

        public async Task<bool> DeleteOrder(Guid orderID)
        {
            Orders? existingOrder = await _ordersRepository.GetOrderByCondition(temp => temp.OrderID == orderID);
            //Order? existingOrder = await _ordersRepository.GetOrderByCondition(orderID);

            if (existingOrder == null)
            {
                return false;
            }


            bool isDeleted = await _ordersRepository.DeleteOrder(orderID);
            return isDeleted;
        }

        public async Task<OrderResponse?> GetOrderByCondition(Expression<Func<Orders, bool>> conditionExpression)
        {
            Orders? order = await _ordersRepository.GetOrderByCondition(conditionExpression);
            if (order == null)
                return null;

            OrderResponse orderResponse = _mapper.Map<OrderResponse>(order);

          
                if (orderResponse != null)
                {
                    
               
                foreach (OrderItemResponse orderItemResponse in orderResponse.OrderItems)
                {
                    ProductDTO? productDTO = await
                        _productsMicroserviceClient.GetProductByProductID(orderItemResponse.ProductID);

                    if (productDTO == null)
                        continue;

                    _mapper.Map<ProductDTO, OrderItemResponse>(productDTO, orderItemResponse);
                }
                //TO DO: Load UserPersonName and Email from Users Microservice
                if (orderResponse != null)
                {
                    UserDTO? user = await _usersMicroserviceClient.GetUserByUserID(orderResponse.UserID);

                    if (user != null)
                    {
                        _mapper.Map<UserDTO, OrderResponse>(user, orderResponse);
                    }
                }
            }


            return orderResponse;
        }

        public async Task<List<OrderResponse?>> GetOrders()
        {
            IEnumerable<Orders?> orders = await _ordersRepository.GetOrders();


            IEnumerable<OrderResponse?> ordersResponses = _mapper.Map<IEnumerable<OrderResponse>>(orders); //Invokes ProductToProductResponseMappingProfile
            foreach (OrderResponse? orderResponse in ordersResponses)
            {
                if (orderResponse == null)
                {
                    continue;
                }

                foreach (OrderItemResponse orderItemResponse in orderResponse.OrderItems)
                {
                    ProductDTO? productDTO = await
                        _productsMicroserviceClient.GetProductByProductID(orderItemResponse.ProductID);

                    if (productDTO == null)
                        continue;

                    _mapper.Map<ProductDTO, OrderItemResponse>(productDTO, orderItemResponse);
                }

                //TO DO: Load UserPersonName and Email from Users Microservice
                UserDTO? user = await _usersMicroserviceClient.GetUserByUserID(orderResponse.UserID);

                if (user != null)
                {
                    _mapper.Map<UserDTO, OrderResponse>(user, orderResponse);
                }
            }
         
            return ordersResponses.ToList();
        }

        public async Task<List<OrderResponse?>> GetOrdersByCondition(Expression<Func<Orders, bool>> conditionExpression)
        {
            IEnumerable<Orders?> orders = await _ordersRepository.GetOrdersByCondition(conditionExpression);


            IEnumerable<OrderResponse?> orderResponses = _mapper.Map<IEnumerable<OrderResponse>>(orders);
            foreach (OrderResponse? orderResponse in orderResponses)
            {
                if (orderResponse == null)
                {
                    continue;
                }

                foreach (OrderItemResponse orderItemResponse in orderResponse.OrderItems)
                {
                    ProductDTO? productDTO = await
                        _productsMicroserviceClient.GetProductByProductID(orderItemResponse.ProductID);

                    if (productDTO == null)
                        continue;

                    _mapper.Map<ProductDTO, OrderItemResponse>(productDTO, orderItemResponse);
                }
                //TO DO: Load UserPersonName and Email from Users Microservice
                
                    UserDTO? user = await _usersMicroserviceClient.GetUserByUserID(orderResponse.UserID);

                    if (user != null)
                    {
                        _mapper.Map<UserDTO, OrderResponse>(user, orderResponse);
                    }
                
            }
            return orderResponses.ToList();
        }

        

    }
}
