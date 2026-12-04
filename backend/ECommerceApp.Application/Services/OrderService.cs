using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace ECommerceApp.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly ILogger<OrderService> _logger;

        public OrderService(IUnitOfWork unitOfWork, IEmailService emailService, ILogger<OrderService> logger)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<OrderDto> GetByIdAsync(Guid id)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(id);
            return MapToDto(order);
        }

        public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(Guid userId)
        {
            var orders = await _unitOfWork.Orders.GetUserOrdersAsync(userId);
            return orders.Select(MapToDto);
        }

        public async Task<PaginatedList<OrderDto>> GetAllOrdersAsync(int pageIndex = 1, int pageSize = 10)
        {
            var orders = await _unitOfWork.Orders.GetAllOrdersAsync();
            var orderDtos = orders.Select(MapToDto).ToList();

            return new PaginatedList<OrderDto>
            {
                Items = orderDtos.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList(),
                PageIndex = pageIndex,
                TotalCount = orderDtos.Count,
                TotalPages = (int)Math.Ceiling(orderDtos.Count / (double)pageSize)
            };
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto createOrderDto)
        {
            if (createOrderDto.OrderItems == null || createOrderDto.OrderItems.Count == 0)
            {
                throw new Exception("الطلب يجب أن يحتوي على منتج واحد على الأقل");
            }

            // 1. التحقق من توفر المنتجات وقراءة الأسعار من قاعدة البيانات فقط.
            // سعر unitPrice القادم من العميل غير موثوق ويُتجاهل تماماً.
            var pricedItems = new List<(Product Product, int Quantity, decimal UnitPrice)>();
            foreach (var orderItem in createOrderDto.OrderItems)
            {
                if (orderItem.Quantity <= 0)
                {
                    throw new Exception($"الكمية غير صالحة للمنتج: {orderItem.ProductId}");
                }

                var product = await _unitOfWork.Products.GetByIdAsync(orderItem.ProductId);
                if (product == null)
                {
                    throw new Exception($"المنتج غير موجود: {orderItem.ProductId}");
                }

                if (!product.IsAvailable)
                {
                    throw new Exception($"المنتج غير متاح: {product.Name}");
                }

                if (product.StockQuantity < orderItem.Quantity)
                {
                    throw new Exception($"الكمية المطلوبة غير متوفرة للمنتج: {product.Name}. الكمية المتاحة: {product.StockQuantity}");
                }

                pricedItems.Add((product, orderItem.Quantity, product.DiscountedPrice ?? product.BasePrice));
            }

            // لا يمكن لتكرار المنتج في أكثر من سطر تجاوز المخزون المتاح.
            foreach (var group in pricedItems.GroupBy(item => item.Product.Id))
            {
                var requestedQuantity = group.Sum(item => item.Quantity);
                if (group.First().Product.StockQuantity < requestedQuantity)
                {
                    throw new Exception($"الكمية المطلوبة غير متوفرة للمنتج: {group.First().Product.Name}. الكمية المتاحة: {group.First().Product.StockQuantity}");
                }
            }

            // 2. حساب إجمالي السعر من أسعار الخادم
            decimal baseTotal = pricedItems.Sum(item => item.Quantity * item.UnitPrice);

            // 3. التحقق من الخصومات
            Discount? discount = null;
            //if (!string.IsNullOrWhiteSpace(createOrderDto.DiscountCode))
            //{
            //    discount = await _unitOfWork.Discounts.GetByCodeAsync(createOrderDto.DiscountCode);
            //    if (discount == null || !IsValidDiscount(discount, baseTotal))
            //        return OrderResult.Failed("Coupon is invalid or expired.");
            //}

            // 4. حساب الخصم
            decimal discountAmount = 0;
            if (discount != null)
            {
                discountAmount = CalculateDiscount(discount, baseTotal);
            }

            // 5. خصم الكمية من المخزون
            foreach (var pricedItem in pricedItems)
            {
                pricedItem.Product.StockQuantity -= pricedItem.Quantity;

                // التحقق من المخزون المنخفض وإرسال تنبيه
                await CheckLowStockAndNotifyAsync(pricedItem.Product);
            }

            // 6. إنشاء الطلب
            var order = new Order
            {
                UserId = createOrderDto.UserId,
                ShippingAddressId = createOrderDto.ShippingAddressId,
                OrderNumber = GenerateOrderNumber(),
                Status = OrderStatus.Pending,
                PaymentMethod = createOrderDto.PaymentMethod,
                TotalAmount = baseTotal - discountAmount,
                DiscountAmount = discountAmount,
                Discount = discount,
                DiscountId = discount?.Id,
                Items = pricedItems.Select(item => new OrderItem
                {
                    ProductId = item.Product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            // إرسال بريد تأكيد الطلب للعميل
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(order.UserId);
                if (user != null)
                {
                    await _emailService.SendOrderConfirmationEmailAsync(
                        user.Email, 
                        user.FirstName, 
                        order.OrderNumber);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send order confirmation email for order {OrderNumber}", order.OrderNumber);
            }

            // إرسال إشعار للمدير بالطلب الجديد
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(order.UserId);
                if (user != null)
                {
                    await _emailService.SendNewOrderNotificationToAdminAsync(
                        order.OrderNumber,
                        user.FirstName,
                        order.TotalAmount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send new order notification to admin for order {OrderNumber}", order.OrderNumber);
            }

            return MapToDto(order);
        }

        private bool IsValidDiscount(Discount discount, decimal orderAmount)
        {
            var now = DateTime.UtcNow;
            return discount.IsActive &&
                   now >= discount.StartDate &&
                   now <= discount.EndDate &&
                   orderAmount >= discount.MinimumOrderAmount;
        }

        private decimal CalculateDiscount(Discount discount, decimal total)
        {
            return discount.Type switch
            {
                DiscountType.Percentage => Math.Round((total * discount.Value) / 100, 2),
                DiscountType.FixedAmount => Math.Min(discount.Value, total),
                _ => 0
            };
        }

        public async Task<OrderDto> UpdateStatusAsync(Guid id, OrderStatus status)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(id);
            if (order == null) return null;

            var oldStatus = order.Status;
            order.Status = status;
            await _unitOfWork.SaveChangesAsync();

            // إرسال بريد تحديث حالة الطلب للعميل
            if (oldStatus != status)
            {
                try
                {
                    var user = await _unitOfWork.Users.GetByIdAsync(order.UserId);
                    if (user != null)
                    {
                        await _emailService.SendOrderStatusUpdateEmailAsync(
                            user.Email,
                            user.FirstName,
                            order.OrderNumber,
                            status);

                        // إرسال رسائل خاصة حسب الحالة
                        switch (status)
                        {
                            case OrderStatus.Shipped:
                                await _emailService.SendOrderShippedEmailAsync(
                                    user.Email,
                                    user.FirstName,
                                    order.OrderNumber);
                                break;
                            case OrderStatus.Delivered:
                                await _emailService.SendOrderDeliveredEmailAsync(
                                    user.Email,
                                    user.FirstName,
                                    order.OrderNumber);
                                break;
                            case OrderStatus.Cancelled:
                                await _emailService.SendOrderCancelledEmailAsync(
                                    user.Email,
                                    user.FirstName,
                                    order.OrderNumber);
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send order status update email for order {OrderNumber}", order.OrderNumber);
                }
            }

            return MapToDto(order);
        }

        public async Task<OrderDto> UpdatePaymentStatusAsync(Guid id, PaymentStatus status)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(id);
            if (order == null) return null;

            var amount = order.Items?.Sum(item => item.Quantity * item.UnitPrice) ?? 0;
            var payment = order.PaymentDetails;

            if (payment == null)
            {
                payment = new Payment
                {
                    OrderId = order.Id,
                    TransactionId = $"COD-{order.OrderNumber}",
                    Amount = amount,
                    Status = status,
                    Method = order.PaymentMethod ?? PaymentMethod.CashOnDelivery,
                    Currency = "OMR",
                    ProcessedAt = status == PaymentStatus.Completed ? DateTime.UtcNow : null
                };
                await _unitOfWork.Payments.AddAsync(payment);
                order.PaymentDetails = payment;
            }
            else
            {
                payment.Status = status;
                if (status == PaymentStatus.Completed)
                {
                    payment.ProcessedAt ??= DateTime.UtcNow;
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return MapToDto(order);
        }

        public async Task<bool> CancelOrderAsync(Guid id)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(id);
            if (order == null) return false;

            if (order.Status == OrderStatus.Delivered
                || order.Status == OrderStatus.Shipped)
            {
                return false;
            }

            // استرداد الكمية للمخزون
            if (order.Items != null)
            {
                foreach (var orderItem in order.Items)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(orderItem.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += orderItem.Quantity;
                    }
                }
            }

            order.Status = OrderStatus.Cancelled;
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8)}".ToUpper();
        }

        private static OrderDto MapToDto(Order order)
        {
            if (order == null) return null;

            if (order.Items == null || order.Items.Count <= 0)
            {
                return null;
            }

            var resDto = new OrderDto();

            resDto.Id = order.Id;
            resDto.OrderNumber = order.OrderNumber;
            resDto.UserId = order.UserId;
            resDto.ShippingAddress = order.ShippingAddress != null ? new AddressDto()
            {
                Id = order.ShippingAddress.Id,
                Street = order.ShippingAddress.Street,
                Governorate = order.ShippingAddress.Governorate,
                Description = order.ShippingAddress.Description,
                Phone = order.ShippingAddress.Phone,
                City = order.ShippingAddress.City,
                PostalCode = order.ShippingAddress.PostalCode,
                Country = order.ShippingAddress.Country,
                CreatedAt = order.ShippingAddress.CreatedAt,
                IsDefault = order.ShippingAddress.IsDefault,
                UpdatedAt = order.ShippingAddress.UpdatedAt,
            } : null;

            resDto.User = order.User != null ? new UserDto
            {
                Id = order.User.Id,
                FirstName = order.User.FirstName,
                Email = order.User.Email,
                PhoneNumber = order.User.PhoneNumber,
            } : null;

            resDto.TotalAmount = order.Items != null ? order.Items.Sum(item => item.Quantity * item.UnitPrice) : 0;
            resDto.Status = order.Status;
            resDto.OrderItems = order.Items != null ? order.Items.Select(item => new OrderItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                Product = item.Product != null ? new ProductDto
                {
                    Id = item.Product.Id,
                    Name = item.Product.Name,
                    NameAr = item.Product.NameAr ?? item.Product.Name,
                    NameEn = item.Product.NameEn ?? item.Product.Name,
                    Description = item.Product.Description,
                    DescriptionAr = item.Product.DescriptionAr ?? item.Product.Description,
                    DescriptionEn = item.Product.DescriptionEn ?? item.Product.Description,
                    Slug = SlugHelper.Resolve(item.Product.NameEn, item.Product.Name, item.Product.Id, "product"),
                    CategorySlug = item.Product.Category != null
                        ? SlugHelper.Resolve(item.Product.Category.NameEn, item.Product.Category.Name, item.Product.Category.Id, "category")
                        : string.Empty,
                    DiscountedPrice = item.Product.DiscountedPrice,
                    ImageUrls = item.Product.Images?.Select(img => img.Url).ToList(),
                    BasePrice = item.Product.BasePrice,
                    CategoryId = item.Product.CategoryId.Value,
                    CategoryName = item.Product.Category?.Name,
                    CategoryNameAr = item.Product.Category?.NameAr ?? item.Product.Category?.Name,
                    CategoryNameEn = item.Product.Category?.NameEn ?? item.Product.Category?.Name,
                    StockQuantity = item.Product.StockQuantity,
                    IsAvailable = item.Product.IsAvailable,

                    Images = item.Product.Images?.Select(img => new ImageDto
                    {
                        Id = img.Id,
                        FilePath = img.Url,
                        FileName = img.FileName,
                    }).ToList(),
                } : null,

                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
            }).ToList() : null;

            resDto.CreatedAt = order.CreatedAt;
            resDto.UpdatedAt = order.UpdatedAt;

            // إضافة معلومات الدفع
            resDto.Payment = order.PaymentDetails != null ? new PaymentDto
            {
                Id = order.PaymentDetails.Id,
                OrderId = order.PaymentDetails.OrderId.Value,
                TransactionId = order.PaymentDetails.TransactionId,
                Amount = order.PaymentDetails.Amount,
                Status = order.PaymentDetails.Status,
                Method = order.PaymentDetails.Method,
                Currency = order.PaymentDetails.Currency,
                ProcessedAt = order.PaymentDetails.ProcessedAt,
                ErrorMessage = order.PaymentDetails.ErrorMessage
            } : null;

            resDto.PaymentStatus = order.PaymentDetails?.Status ?? PaymentStatus.Pending;
            resDto.PaymentMethod = order.PaymentMethod
                ?? order.PaymentDetails?.Method
                ?? PaymentMethod.DirectTransfer;

            return resDto;
        }
        
        private async Task CheckLowStockAndNotifyAsync(Product product)
        {
            try
            {
                // الحصول على حد المخزون المنخفض من الإعدادات (افتراضي: 2)
                var lowStockThreshold = 2;

                if (product.StockQuantity <= lowStockThreshold)
                {
                    // إرسال تنبيه المخزون المنخفض
                    await _emailService.SendLowStockAlertEmailAsync(product.Name, product.StockQuantity, lowStockThreshold);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send low stock alert for product {ProductName}", product.Name);
            }
        }
    }
}