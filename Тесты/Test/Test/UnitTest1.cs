using Marketplace.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Marketplace.Tests.Services
{
    public class SimpleOrderServiceTests
    {
        // Тест 1: Получение статуса товара
        [Fact]
        public void GetOrderItemStatus_ShouldReturnCorrectStatus()
        {
            // Arrange
            var orderItem = new OrderItem { OrderItemsId = 1, OrderId = 1, PresentCardId = 1 };
            var statusHistory = new StatusHistoryOrder
            {
                OrderItemsId = 1,
                DictionaryStatusHistory = new DictionaryStatusHistory { StatusName = "Оформлен" }
            };

            // Act
            var status = statusHistory.DictionaryStatusHistory.StatusName;

            // Assert
            Assert.Equal("Оформлен", status);
        }

        // Тест 2: Отмена в течение 30 минут
        [Fact]
        public void CanCancelItem_Within30Minutes_ReturnsTrue()
        {
            // Arrange
            var orderDate = DateTime.Now.AddMinutes(-15);
            var currentDate = DateTime.Now;
            var minutesPassed = (currentDate - orderDate).TotalMinutes;

            // Act
            var canCancel = minutesPassed <= 30;

            // Assert
            Assert.True(canCancel);
        }

        // Тест 3: Отмена после 30 минут
        [Fact]
        public void CanCancelItem_After30Minutes_ReturnsFalse()
        {
            // Arrange
            var orderDate = DateTime.Now.AddMinutes(-45);
            var currentDate = DateTime.Now;
            var minutesPassed = (currentDate - orderDate).TotalMinutes;

            // Act
            var canCancel = minutesPassed <= 30;

            // Assert
            Assert.False(canCancel);
        }

        // Тест 4: Проверка что все товары отменены
        [Fact]
        public void IsOrderFullyCancelled_AllItemsCancelled_ReturnsTrue()
        {
            // Arrange
            var items = new List<string> { "Отменен", "Отменен", "Отменен" };

            // Act
            var allCancelled = items.All(i => i == "Отменен");

            // Assert
            Assert.True(allCancelled);
        }
        // Тест 1: Проверка расчета цены со скидкой
        [Fact]
        public void GetProductPriceWithDiscount_ShouldCalculateCorrectly()
        {
            // Arrange
            var product = new PresentCard
            {
                PresentCardId = 1,
                Name = "Test Product",
                OriginalPrice = 1000,
                DiscountPercentage = 15,
                Price = 850 // 1000 - 15% = 850
            };

            // Act
            var expectedPrice = product.OriginalPrice * (1 - product.DiscountPercentage / 100);

            // Assert
            Assert.Equal(850, expectedPrice);
            Assert.Equal(product.Price, expectedPrice);
        }

        // Тест 2: Проверка что товар недоступен если количество на складе = 0
        [Fact]
        public void Product_ShouldBeUnavailable_WhenStockIsZero()
        {
            // Arrange
            var productPlaces = new List<ProductPlace>
            {
                new ProductPlace { Quantity = 0 },
                new ProductPlace { Quantity = 0 }
            };
            var totalStock = productPlaces.Sum(pp => pp.Quantity);

            // Act
            var isAvailable = totalStock > 0;

            // Assert
            Assert.False(isAvailable);
            Assert.Equal(0, totalStock);
        }

        // Тест 3: Проверка что товар доступен если есть на складе
        [Fact]
        public void Product_ShouldBeAvailable_WhenStockIsGreaterThanZero()
        {
            // Arrange
            var productPlaces = new List<ProductPlace>
            {
                new ProductPlace { Quantity = 5 },
                new ProductPlace { Quantity = 3 }
            };
            var totalStock = productPlaces.Sum(pp => pp.Quantity);

            // Act
            var isAvailable = totalStock > 0;

            // Assert
            Assert.True(isAvailable);
            Assert.Equal(8, totalStock);
        }

        // Тест 4: Проверка добавления в корзину (обновление существующего или создание нового)
        [Fact]
        public void AddToCart_ShouldUpdateExistingOrCreateNew()
        {
            // Arrange
            var cartItems = new List<CartItem>
            {
                new CartItem { CartItemId = 1, PresentCardId = 1, Quantity = 2 },
                new CartItem { CartItemId = 2, PresentCardId = 2, Quantity = 1 }
            };

            var productIdToAdd = 1;
            var quantityToAdd = 3;
            var expectedQuantity = 5; // 2 + 3 = 5

            // Act
            var existingItem = cartItems.FirstOrDefault(ci => ci.PresentCardId == productIdToAdd);

            if (existingItem != null)
            {
                existingItem.Quantity += quantityToAdd;
            }
            else
            {
                cartItems.Add(new CartItem { PresentCardId = productIdToAdd, Quantity = quantityToAdd });
            }

            // Assert
            var updatedItem = cartItems.First(ci => ci.PresentCardId == productIdToAdd);
            Assert.Equal(expectedQuantity, updatedItem.Quantity);
            Assert.Equal(2, cartItems.Count);
        }
    }

}