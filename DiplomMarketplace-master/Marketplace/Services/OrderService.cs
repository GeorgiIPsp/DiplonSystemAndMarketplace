using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Marketplace.Models;

namespace Marketplace.Services
{
    public interface IOrderService
    {
        Task<List<int>> GetUserOrderIdsAsync(string byerEmail);
        Task<int> CreateOrderAsync(string byerEmail, List<CartItem> cartItems, decimal totalAmount);
        Task<List<OrderWithStatus>> GetCurrentOrdersAsync(string byerEmail);
        Task<List<OrderWithStatus>> GetCompletedOrdersAsync(string byerEmail);
        Task<List<OrderStatusHistory>> GetOrderStatusHistoryAsync(int orderId);
        Task<List<OrderStatusHistory>> GetOrderItemStatusHistoryAsync(int orderId, int productId);
        Task<bool> CancelOrderAsync(int orderId);
        Task<string> GetOrderItemStatusAsync(int orderId, int presentCardId);
        Task<bool> CancelOrderItemAsync(int orderId, int presentCardId, string reason);
        Task<decimal> RecalculateAndFixOrderTotalAsync(int orderId);
        Task<bool> IsOrderFullyCancelledAsync(int orderId);
        Task<bool> CanCancelFullOrderAsync(int orderId);
        Task<bool> CanCancelOrderItemAsync(int orderId, int presentCardId);
    }

    public class OrderService : IOrderService
    {
        private readonly AutoSystemForMarketplaceContext _context;

        public OrderService(AutoSystemForMarketplaceContext context)
        {
            _context = context;
        }
        public async Task<List<int>> GetUserOrderIdsAsync(string byerEmail)
        {
            return await _context.Orders
                .Where(o => o.ByerId == byerEmail)
                .Select(o => o.OrderId)
                .ToListAsync();
        }
        public async Task<int> CreateOrderAsync(string byerEmail, List<CartItem> cartItems, decimal totalAmount)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = new Order
                {
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    ByerId = byerEmail
                };

                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();

                var оформленStatus = await _context.DictionaryStatusHistories
                    .FirstOrDefaultAsync(d => d.StatusName == "Оформлен");
                var acceptStatus = await _context.DictionaryStatusHistories
                    .FirstOrDefaultAsync(d => d.StatusName == "Подтвержден");
                var paymentStatus = await _context.DictionaryStatusHistories
                    .FirstOrDefaultAsync(d => d.StatusName == "Оплачен");

                foreach (var cartItem in cartItems)
                {
                    // Получаем информацию о товаре на складе
                    var productPlace = await _context.ProductPlaces
                        .Include(pp => pp.PresentCard)
                        .FirstOrDefaultAsync(pp => pp.PresentCardId == cartItem.PresentCardId);

                    if (productPlace == null)
                    {
                        throw new Exception($"Товар с ID {cartItem.PresentCardId} не найден на складе");
                    }

                    if (productPlace.Quantity < cartItem.Quantity)
                    {
                        throw new Exception($"Недостаточно товара \"{productPlace.PresentCard?.Name}\" на складе. Доступно: {productPlace.Quantity}, заказано: {cartItem.Quantity}");
                    }

                    // Вычитаем заказанное количество со склада
                    productPlace.Quantity -= cartItem.Quantity;

                    // Создаем запись в OrderItem
                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        PresentCardId = cartItem.PresentCardId,
                        Count = cartItem.Quantity,
                        ReasonCancellation = null,
                    };

                    await _context.OrderItems.AddAsync(orderItem);
                    await _context.SaveChangesAsync();

                    // Добавляем статусы в историю
                    var statusHistory1 = new StatusHistoryOrder
                    {
                        OrderItemsId = orderItem.OrderItemsId,
                        DictionaryStatusHistoryId = оформленStatus.DictionaryStatusHistoryId,
                        DataEdit = DateTime.Now
                    };
                    await _context.StatusHistoryOrders.AddAsync(statusHistory1);

                    var statusHistory2 = new StatusHistoryOrder
                    {
                        OrderItemsId = orderItem.OrderItemsId,
                        DictionaryStatusHistoryId = acceptStatus.DictionaryStatusHistoryId,
                        DataEdit = DateTime.Now
                    };
                    await _context.StatusHistoryOrders.AddAsync(statusHistory2);

                    var statusHistory3 = new StatusHistoryOrder
                    {
                        OrderItemsId = orderItem.OrderItemsId,
                        DictionaryStatusHistoryId = paymentStatus.DictionaryStatusHistoryId,
                        DataEdit = DateTime.Now
                    };
                    await _context.StatusHistoryOrders.AddAsync(statusHistory3);
                }

                await _context.SaveChangesAsync();

                // Создаем задачи ДЛЯ КАЖДОГО товара
                await CreateTasksForOrder(order.OrderId, cartItems);

                await transaction.CommitAsync();

                return order.OrderId;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CanCancelOrderItemAsync(int orderId, int presentCardId)
        {
            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PresentCardId == presentCardId);

            if (orderItem == null) return false;

            var currentStatus = await _context.StatusHistoryOrders
                .Include(sh => sh.DictionaryStatusHistory)
                .Where(sh => sh.OrderItemsId == orderItem.OrderItemsId)
                .OrderByDescending(sh => sh.DataEdit)
                .FirstOrDefaultAsync();

            if (currentStatus?.DictionaryStatusHistory?.StatusName == "Отменен" ||
                currentStatus?.DictionaryStatusHistory?.StatusName == "Доставлен")
            {
                return false;
            }

            var orderDate = orderItem.Order?.OrderDate ?? DateTime.Now;
            var minutesPassed = (DateTime.Now - orderDate).TotalMinutes;

            return minutesPassed <= 30;
        }

        private async System.Threading.Tasks.Task CreateTasksForOrder(int orderId, List<CartItem> cartItems)
        {
            try
            {
                Console.WriteLine($"=== СОЗДАНИЕ ЗАДАЧ ДЛЯ ЗАКАЗА #{orderId} ===");
                Console.WriteLine($"Количество товаров в заказе: {cartItems.Count}");

                // Получаем статус "Создана"
                var createdStatus = await _context.TaskCompletionStatuses
                    .FirstOrDefaultAsync(s => s.TitleStatus == "Создана");

                if (createdStatus == null)
                {
                    Console.WriteLine("Статус 'Создана' не найден");
                    return;
                }

                // Получаем тип задачи "Сборка"
                var collectionTaskType = await _context.TitleDescriptions
                    .FirstOrDefaultAsync(td => td.TitleDescription1 == "Сборка");

                if (collectionTaskType == null)
                {
                    Console.WriteLine("Тип задачи 'Сборка' не найден");
                    return;
                }

                foreach (var cartItem in cartItems)
                {
                    Console.WriteLine($"Обработка товара: PresentCardId={cartItem.PresentCardId}, Quantity={cartItem.Quantity}");

                    // Получаем склад ДЛЯ КАЖДОГО товара отдельно
                    var productPlace = await _context.ProductPlaces
                        .Include(pp => pp.IdWarehouseNavigation)
                        .FirstOrDefaultAsync(pp => pp.PresentCardId == cartItem.PresentCardId);

                    if (productPlace == null)
                    {
                        Console.WriteLine($"Товар {cartItem.PresentCardId} не найден на складе");
                        continue;
                    }

                    Console.WriteLine($"Товар {cartItem.PresentCardId} на складе: {productPlace.IdWarehouseNavigation?.Name} (ID={productPlace.IdWarehouse}, Type={productPlace.IdWarehouseNavigation?.Type})");

                    // Создаем задачу для КАЖДОГО товара
                    var task = new Marketplace.Models.Task
                    {
                        OrderId = orderId,
                        WarehouseId = productPlace.IdWarehouse,  // ← склад конкретного товара
                        Priority = 2,
                        ActualHourseWork = 0,
                        DateCreated = DateTime.Now,
                        DescriptionId = collectionTaskType.DescriptionId
                    };

                    await _context.Tasks.AddAsync(task);
                    await _context.SaveChangesAsync();

                    // Создаем историю задачи
                    var taskHistory = new TaskHistory
                    {
                        TaskId = task.TaskId,
                        StatusTaskId = createdStatus.StatusTaskId,
                        EmployeeMarketplaceId = null,
                        SellerId = null,
                        ChangedAt = DateTime.Now
                    };
                    await _context.TaskHistories.AddAsync(taskHistory);

                    Console.WriteLine($"Создана задача #{task.TaskId} для товара {cartItem.PresentCardId} на складе {productPlace.IdWarehouseNavigation?.Name}");
                }

                await _context.SaveChangesAsync();
                Console.WriteLine($"Создано задач: {cartItems.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания задач: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
            }
        }
        public async Task<string> GetOrderItemStatusAsync(int orderId, int presentCardId)
        {
            var orderItem = await _context.OrderItems
                .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PresentCardId == presentCardId);

            if (orderItem == null) return string.Empty;

            var lastStatus = await _context.StatusHistoryOrders
                .Include(sh => sh.DictionaryStatusHistory)
                .Where(sh => sh.OrderItemsId == orderItem.OrderItemsId)
                .OrderByDescending(sh => sh.DataEdit)
                .FirstOrDefaultAsync();

            return lastStatus?.DictionaryStatusHistory?.StatusName ?? "Оформлен";
        }

        public async Task<bool> CancelOrderItemAsync(int orderId, int presentCardId, string reason)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var orderItem = await _context.OrderItems
                    .Include(oi => oi.Order)
                    .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PresentCardId == presentCardId);

                if (orderItem == null) return false;

                var canCancel = await CanCancelOrderItemAsync(orderId, presentCardId);
                if (!canCancel) return false;

                var cancelStatus = await _context.DictionaryStatusHistories
                    .FirstOrDefaultAsync(d => d.StatusName == "Отменен");

                if (cancelStatus == null) return false;

                var productPrice = await _context.ProductPrices
                    .Where(pp => pp.PresentCardId == presentCardId)
                    .OrderByDescending(pp => pp.ProductPriceId)
                    .FirstOrDefaultAsync();

                if (productPrice == null) return false;

                decimal cancelledAmount = productPrice.Price * orderItem.Count;

                var statusHistory = new StatusHistoryOrder
                {
                    OrderItemsId = orderItem.OrderItemsId,
                    DictionaryStatusHistoryId = cancelStatus.DictionaryStatusHistoryId,
                    DataEdit = DateTime.Now
                };

                await _context.StatusHistoryOrders.AddAsync(statusHistory);
                orderItem.ReasonCancellation = reason;

                var order = await _context.Orders.FindAsync(orderId);
                if (order != null)
                {
                    order.TotalAmount -= cancelledAmount;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> CancelOrderAsync(int orderId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var orderItems = await _context.OrderItems
                    .Where(oi => oi.OrderId == orderId)
                    .ToListAsync();

                if (!orderItems.Any()) return false;

                bool allCanBeCancelled = true;

                foreach (var item in orderItems)
                {
                    var canCancel = await CanCancelOrderItemAsync(orderId, item.PresentCardId);
                    if (!canCancel)
                    {
                        allCanBeCancelled = false;
                        break;
                    }
                }

                if (!allCanBeCancelled) return false;

                var cancelStatus = await _context.DictionaryStatusHistories
                    .FirstOrDefaultAsync(d => d.StatusName == "Отменен");

                if (cancelStatus == null) return false;

                foreach (var item in orderItems)
                {
                    var statusHistory = new StatusHistoryOrder
                    {
                        OrderItemsId = item.OrderItemsId,
                        DictionaryStatusHistoryId = cancelStatus.DictionaryStatusHistoryId,
                        DataEdit = DateTime.Now
                    };
                    await _context.StatusHistoryOrders.AddAsync(statusHistory);
                    item.ReasonCancellation = "Заказ отменен полностью";
                }

                var order = await _context.Orders.FindAsync(orderId);
                if (order != null)
                {
                    order.TotalAmount = 0;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> CanCancelFullOrderAsync(int orderId)
        {
            var orderItems = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            foreach (var item in orderItems)
            {
                var canCancel = await CanCancelOrderItemAsync(orderId, item.PresentCardId);
                if (!canCancel) return false;
            }
            return true;
        }

        public async Task<bool> IsOrderFullyCancelledAsync(int orderId)
        {
            var orderItems = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            foreach (var item in orderItems)
            {
                var status = await GetOrderItemStatusAsync(orderId, item.PresentCardId);
                if (status != "Отменен") return false;
            }
            return true;
        }

        public async Task<decimal> RecalculateAndFixOrderTotalAsync(int orderId)
        {
            var orderItems = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            decimal correctTotal = 0;

            foreach (var item in orderItems)
            {
                // Получаем последний статус товара
                var lastStatus = await _context.StatusHistoryOrders
                    .Include(sh => sh.DictionaryStatusHistory)
                    .Where(sh => sh.OrderItemsId == item.OrderItemsId)
                    .OrderByDescending(sh => sh.DataEdit)
                    .FirstOrDefaultAsync();

                var statusName = lastStatus?.DictionaryStatusHistory?.StatusName ?? "Оформлен";

                // Если товар не отменен, добавляем его стоимость
                if (statusName != "Отменен")
                {
                    var productPrice = await _context.ProductPrices
                        .Where(pp => pp.PresentCardId == item.PresentCardId)
                        .OrderByDescending(pp => pp.ProductPriceId)
                        .FirstOrDefaultAsync();

                    if (productPrice != null)
                    {
                        correctTotal += productPrice.Price * item.Count;
                    }
                }
            }

            var order = await _context.Orders.FindAsync(orderId);
            if (order != null && order.TotalAmount != correctTotal)
            {
                Console.WriteLine($"ИСПРАВЛЕНИЕ: Заказ #{orderId} - было {order.TotalAmount}, правильно {correctTotal}");
                order.TotalAmount = correctTotal;
                await _context.SaveChangesAsync();
            }

            return correctTotal;
        }

        public async Task<List<OrderWithStatus>> GetCurrentOrdersAsync(string byerEmail)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.PresentCard)
                        .ThenInclude(pc => pc.ProductPrices)
                .Where(o => o.ByerId == byerEmail)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();

            var result = new List<OrderWithStatus>();

            foreach (var order in orders)
            {
                var orderWithStatus = new OrderWithStatus
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate ?? DateTime.Now,
                    TotalAmount = order.TotalAmount,
                    Status = "Активен",
                    StatusDate = order.OrderDate,
                    Products = new List<PresentCard>(),
                    Quantities = new List<int>(),
                    ItemStatuses = new List<string>(),
                    CanCancelItems = new List<bool>()
                };

                bool hasActiveItems = false;

                foreach (var orderItem in order.OrderItems)
                {
                    if (orderItem.PresentCard != null)
                    {
                        var product = orderItem.PresentCard;
                        product.Price = product.ProductPrices?.FirstOrDefault()?.Price ?? 0;
                        orderWithStatus.Products.Add(product);
                        orderWithStatus.Quantities.Add(orderItem.Count);

                        var itemStatus = await GetOrderItemStatusAsync(order.OrderId, orderItem.PresentCardId);
                        orderWithStatus.ItemStatuses.Add(itemStatus);

                        var canCancel = await CanCancelOrderItemAsync(order.OrderId, orderItem.PresentCardId);
                        orderWithStatus.CanCancelItems.Add(canCancel);

                        if (itemStatus != "Завершен" && itemStatus != "Отменен")
                        {
                            hasActiveItems = true;
                        }
                    }
                }

                if (hasActiveItems)
                {
                    result.Add(orderWithStatus);
                }
            }

            return result;
        }

        public async Task<List<OrderWithStatus>> GetCompletedOrdersAsync(string byerEmail)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.PresentCard)
                        .ThenInclude(pc => pc.ProductPrices)
                .Where(o => o.ByerId == byerEmail)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();

            var result = new List<OrderWithStatus>();

            foreach (var order in orders)
            {
                var orderWithStatus = new OrderWithStatus
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate ?? DateTime.Now,
                    TotalAmount = order.TotalAmount,
                    Status = "Завершен",
                    StatusDate = order.OrderDate,
                    Products = new List<PresentCard>(),
                    Quantities = new List<int>(),
                    ItemStatuses = new List<string>(),
                    CanCancelItems = new List<bool>()
                };

                bool allItemsCompleted = true;
                bool hasItems = false;

                foreach (var orderItem in order.OrderItems)
                {
                    if (orderItem.PresentCard != null)
                    {
                        hasItems = true;
                        var product = orderItem.PresentCard;
                        product.Price = product.ProductPrices?.FirstOrDefault()?.Price ?? 0;
                        orderWithStatus.Products.Add(product);
                        orderWithStatus.Quantities.Add(orderItem.Count);

                        var itemStatus = await GetOrderItemStatusAsync(order.OrderId, orderItem.PresentCardId);
                        orderWithStatus.ItemStatuses.Add(itemStatus);

                        if (itemStatus != "Завершен" && itemStatus != "Отменен")
                        {
                            allItemsCompleted = false;
                        }
                    }
                }

                if (hasItems && allItemsCompleted)
                {
                    result.Add(orderWithStatus);
                }
            }

            return result;
        }

        public async Task<List<OrderStatusHistory>> GetOrderStatusHistoryAsync(int orderId)
        {
            try
            {
                var statusHistory = new List<OrderStatusHistory>();

                var order = await _context.Orders.FindAsync(orderId);
                if (order != null)
                {
                    statusHistory.Add(new OrderStatusHistory
                    {
                        StatusName = "Заказ создан",
                        DataEdit = order.OrderDate,
                        Comment = null
                    });
                }

                var orderItems = await _context.OrderItems
                    .Include(oi => oi.PresentCard)
                    .Where(oi => oi.OrderId == orderId)
                    .ToListAsync();

                foreach (var item in orderItems)
                {
                    var itemHistory = await _context.StatusHistoryOrders
                        .Include(sh => sh.DictionaryStatusHistory)
                        .Where(sh => sh.OrderItemsId == item.OrderItemsId)
                        .OrderBy(sh => sh.DataEdit)
                        .Select(sh => new OrderStatusHistory
                        {
                            StatusName = $"{item.PresentCard.Name}: {sh.DictionaryStatusHistory.StatusName}",
                            DataEdit = sh.DataEdit,
                            Comment = item.ReasonCancellation
                        })
                        .ToListAsync();

                    statusHistory.AddRange(itemHistory);
                }

                return statusHistory.OrderBy(h => h.DataEdit).ToList();
            }
            catch (Exception ex)
            {
                return new List<OrderStatusHistory>();
            }
        }

        public async Task<List<OrderStatusHistory>> GetOrderItemStatusHistoryAsync(int orderId, int productId)
        {
            try
            {
                var orderItem = await _context.OrderItems
                    .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PresentCardId == productId);

                if (orderItem == null)
                    return new List<OrderStatusHistory>();

                var history = await _context.StatusHistoryOrders
                    .Include(sh => sh.DictionaryStatusHistory)
                    .Where(sh => sh.OrderItemsId == orderItem.OrderItemsId)
                    .OrderBy(sh => sh.DataEdit)
                    .Select(sh => new OrderStatusHistory
                    {
                        StatusName = sh.DictionaryStatusHistory.StatusName,
                        DataEdit = sh.DataEdit,
                        Comment = orderItem.ReasonCancellation
                    })
                    .ToListAsync();

                return history;
            }
            catch (Exception ex)
            {
                return new List<OrderStatusHistory>();
            }
        }
    }
}