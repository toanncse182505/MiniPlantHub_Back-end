using MiniPlantHub.Data.DTOs.RequestDtos.Orders;
using MiniPlantHub.Data.DTOs.ResponseDtos.Orders;
using MiniPlantHub.Data.Entities;
using MiniPlantHub.Repositories.Orders;
using MiniPlantHub.Repositories.Products;
using MiniPlantHub.Services.Carts;

namespace MiniPlantHub.Services.Orders;

    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartService _cartService;
        private readonly IProductRepository _productRepository;

        public OrderService(
            IOrderRepository orderRepository, 
            ICartService cartService,
            IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _cartService = cartService;
            _productRepository = productRepository;
        }

        // Tạo order trực tiếp từ danh sách sản phẩm (Order Now)
        public async Task<OrderResponseDto> CreateOrderFromItemsAsync(int userId, CreateOrderFromItemsDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
            {
                throw new ArgumentException("Danh sách sản phẩm không được để trống");
            }

            // Validate products và stock
            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _productRepository.GetByIdsAsync(productIds);
            var productDict = products.ToDictionary(p => p.Id);

            foreach (var item in dto.Items)
            {
                if (!productDict.ContainsKey(item.ProductId))
                {
                    throw new ArgumentException($"Sản phẩm với ID {item.ProductId} không tồn tại");
                }

                var product = productDict[item.ProductId];
                if (!product.IsActive)
                {
                    throw new ArgumentException($"Sản phẩm '{product.Name}' đã ngừng kinh doanh");
                }

                if (product.StockQuantity < item.Quantity)
                {
                    throw new ArgumentException($"Sản phẩm '{product.Name}' chỉ còn {product.StockQuantity} trong kho");
                }
            }

            // Tính toán pricing
            decimal subTotal = 0;
            foreach (var item in dto.Items)
            {
                var product = productDict[item.ProductId];
                var price = product.SalePrice ?? product.Price;
                subTotal += price * item.Quantity;
            }

            decimal shippingFee = subTotal >= 500000 ? 0 : 30000; // Free ship >= 500k
            decimal totalAmount = subTotal + shippingFee;

            // Generate order number
            var orderNumber = await _orderRepository.GenerateOrderNumberAsync();

            // Create order
            var order = new Order
            {
                OrderNumber = orderNumber,
                UserId = userId,
                SubTotal = subTotal,
                ShippingFee = shippingFee,
                TotalAmount = totalAmount,
                OrderStatus = "Pending",
                ShippingAddress = dto.ShippingAddress,
                CustomerNotes = dto.CustomerNotes,
                OrderDate = DateTime.UtcNow
            };

            // Add order items với snapshot data
            foreach (var item in dto.Items)
            {
                var product = productDict[item.ProductId];
                var unitPrice = product.SalePrice ?? product.Price;
                
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = unitPrice * item.Quantity,
                    ProductName = product.Name, // Snapshot
                    ProductSKU = product.SKU    // Snapshot
                });

                // Update stock
                product.StockQuantity -= item.Quantity;
            }

            // Save order
            var savedOrder = await _orderRepository.AddAsync(order);

            // Return order details
            var orderWithDetails = await _orderRepository.GetByIdWithDetailsAsync(savedOrder.Id);
            return MapToOrderResponseDto(orderWithDetails);
        }

        //IMPORTANT NEED CHECK
        // Tạo order từ giỏ hàng hiện có
        public async Task<OrderResponseDto> CreateOrderFromCartAsync(int userId, string sessionId, CreateOrderFromCartDto dto)
        {
            // Get current cart
            var cart = await _cartService.GetCartAsync(sessionId, userId);
            if (!cart.Items.Any())
            {
                throw new ArgumentException("Giỏ hàng trống");
            }

            // Convert cart items to order items
            var orderItems = cart.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity
            }).ToList();

            // Create order using items approach
            var createOrderDto = new CreateOrderFromItemsDto
            {
                Items = orderItems,
                ShippingAddress = dto.ShippingAddress,
                CustomerNotes = dto.CustomerNotes
            };

            var order = await CreateOrderFromItemsAsync(userId, createOrderDto);

            // Clear cart after successful order creation
            //await _cartService.ClearCartAsync(sessionId, userId);
            await _cartService.ClearCartAsync(sessionId);
            return order;
        }

        public async Task<OrderResponseDto> GetOrderByIdAsync(int orderId, int userId)
        {
            var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);
            
            if (order == null || order.UserId != userId)
            {
                throw new KeyNotFoundException("Không tìm thấy đơn hàng");
            }

            return MapToOrderResponseDto(order);
        }

        public async Task<IEnumerable<OrderResponseDto>> GetOrdersByUserAsync(int userId)
        {
            var orders = await _orderRepository.GetByUserIdAsync(userId);
            var result = new List<OrderResponseDto>();

            foreach (var order in orders)
            {
                var orderWithDetails = await _orderRepository.GetByIdWithDetailsAsync(order.Id);
                result.Add(MapToOrderResponseDto(orderWithDetails));
            }

            return result;
        }

        public async Task<OrderResponseDto> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                throw new KeyNotFoundException("Không tìm thấy đơn hàng");
            }

            order.OrderStatus = dto.OrderStatus;
            if (!string.IsNullOrEmpty(dto.CustomerNotes))
            {
                order.CustomerNotes = dto.CustomerNotes;
            }

            // Set timestamps
            switch (dto.OrderStatus.ToLower())
            {
                case "confirmed":
                    order.ConfirmedDate = DateTime.UtcNow;
                    break;
                case "shipped":
                    order.ShippedDate = DateTime.UtcNow;
                    break;
                case "delivered":
                    order.DeliveredDate = DateTime.UtcNow;
                    break;
                case "cancelled":
                    order.CancelledDate = DateTime.UtcNow;
                    break;
            }

            await _orderRepository.UpdateAsync(order);

            var orderWithDetails = await _orderRepository.GetByIdWithDetailsAsync(orderId);
            return MapToOrderResponseDto(orderWithDetails);
        }

        public async Task<bool> CancelOrderAsync(int orderId, int userId)
        {
            var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);
            
            if (order == null || order.UserId != userId)
            {
                throw new KeyNotFoundException("Không tìm thấy đơn hàng");
            }

            if (order.OrderStatus == "Delivered" || order.OrderStatus == "Shipped")
            {
                throw new ArgumentException("Không thể hủy đơn hàng đã giao hoặc đang giao");
            }

            order.OrderStatus = "Cancelled";
            order.CancelledDate = DateTime.UtcNow;

            // Restore stock
            foreach (var item in order.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                }
            }

            await _orderRepository.UpdateAsync(order);
            return true;
        }

        private OrderResponseDto MapToOrderResponseDto(Order order)
        {
            return new OrderResponseDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                OrderStatus = order.OrderStatus,
                SubTotal = order.SubTotal,
                ShippingFee = order.ShippingFee,
                TotalAmount = order.TotalAmount,
                ShippingAddress = order.ShippingAddress,
                CustomerNotes = order.CustomerNotes,
                ConfirmedDate = order.ConfirmedDate,
                ShippedDate = order.ShippedDate,
                DeliveredDate = order.DeliveredDate,
                CancelledDate = order.CancelledDate,
                
                CustomerName = order.User?.FullName ?? "",
                CustomerEmail = order.User?.Email ?? "",
                CustomerPhone = order.User?.PhoneNumber ?? "",
                
                OrderItems = order.OrderItems.Select(oi => new OrderItemResponseDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.ProductName,
                    ProductSKU = oi.ProductSKU,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice,
                    ProductImage = oi.Product?.ProductImages?.FirstOrDefault(img => img.IsPrimary)?.ImageUrl ?? ""
                }).ToList()
            };
        }
    }
    