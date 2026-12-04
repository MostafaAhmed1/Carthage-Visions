using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMetaConversionsService _metaConversions;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, IMetaConversionsService metaConversions, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _metaConversions = metaConversions;
            _logger = logger;
        }

        // إضافة endpoint جديد لجلب جميع الطلبات للإدارة مع pagination
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PaginatedList<OrderDto>>> GetAllOrders([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var orders = await _orderService.GetAllOrdersAsync(pageIndex, pageSize);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return BadRequest(Result<PaginatedList<OrderDto>>.FailureResult($"Error retrieving all orders: {ex.Message}"));
            }
        }

        [HttpGet("{orderId}")]
        public async Task<ActionResult<Result<OrderDto>>> GetOrder(Guid orderId)
        {
            try
            {
                var order = await _orderService.GetByIdAsync(orderId);
                if (order == null) 
                    return NotFound(Result<OrderDto>.FailureResult("Order not found"));
                return Ok(Result<OrderDto>.SuccessResult(order));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<OrderDto>.FailureResult($"Error retrieving order: {ex.Message}"));
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<Result<List<OrderDto>>>> GetUserOrders(Guid userId)
        {
            try
            {
                var orders = await _orderService.GetUserOrdersAsync(userId);
                return Ok(Result<List<OrderDto>>.SuccessResult(orders.ToList()));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<List<OrderDto>>.FailureResult($"Error retrieving orders: {ex.Message}"));
            }
        }

        [HttpPost]
        public async Task<ActionResult<Result<OrderDto>>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            try
            {
                var order = await _orderService.CreateAsync(createOrderDto);
                // Server-side Purchase for Meta CAPI (deduplicated with the Pixel via order id).
                // Fire-and-forget: the service never throws and never blocks checkout.
                _ = _metaConversions.TrackPurchaseAsync(
                    order.OrderNumber,
                    order.TotalAmount,
                    "OMR",
                    eventId: order.Id.ToString(),
                    userEmail: order.User?.Email,
                    userPhone: order.User?.PhoneNumber,
                    fbp: createOrderDto.Attribution?.Fbp,
                    fbc: createOrderDto.Attribution?.Fbc);
                return CreatedAtAction(nameof(GetOrder), new { orderId = order.Id }, Result<OrderDto>.SuccessResult(order));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<OrderDto>.FailureResult($"Error creating order: {ex.Message}"));
            }
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<Result<OrderDto>>> UpdateOrderStatus(Guid id, OrderStatus status)
        {
            try
            {
                var order = await _orderService.UpdateStatusAsync(id, status);
                if (order == null) 
                    return NotFound(Result<OrderDto>.FailureResult("Order not found"));
                return Ok(Result<OrderDto>.SuccessResult(order));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<OrderDto>.FailureResult($"Error updating order status: {ex.Message}"));
            }
        }

        [HttpPut("{id}/payment-status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Result<OrderDto>>> UpdatePaymentStatus(Guid id, [FromQuery] PaymentStatus status)
        {
            try
            {
                var order = await _orderService.UpdatePaymentStatusAsync(id, status);
                if (order == null)
                    return NotFound(Result<OrderDto>.FailureResult("Order not found"));
                return Ok(Result<OrderDto>.SuccessResult(order));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<OrderDto>.FailureResult($"Error updating payment status: {ex.Message}"));
            }
        }

        [HttpPut("{id}/cancel")]
        public async Task<ActionResult<Result<bool>>> CancelOrder(Guid id)
        {
            try
            {
                var result = await _orderService.CancelOrderAsync(id);
                if (!result) 
                    return NotFound(Result<bool>.FailureResult("Order not found or cannot be cancelled"));
                return Ok(Result<bool>.SuccessResult(true));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<bool>.FailureResult($"Error cancelling order: {ex.Message}"));
            }
        }
    }
}