using Marketplace.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Marketplace.Components.Pages.ProductDetail;

namespace Marketplace.Services
{
    public interface IProductService
    {
        Task<List<PresentCard>> GetProductsAsync();
        Task<PresentCard> GetProductByIdAsync(int id);
        System.Threading.Tasks.Task AddToCartAsync(string byerEmail, int presentCardId, int quantity);
        Task<List<CartItem>> GetUserCartItemsAsync(string byerEmail);
        System.Threading.Tasks.Task RemoveFromCartAsync(int cartItemId);
        System.Threading.Tasks.Task UpdateCartItemQuantityAsync(int cartItemId, int quantity);
        System.Threading.Tasks.Task ClearUserCartAsync(string byerEmail);
        Task<int> GetCartItemsCountAsync(string byerEmail);
        Task<List<ProductAttributeDisplay>> GetProductAttributesAsync(int productId);
        Task<List<PresentCard>> GetProductsWithDiscountsAsync(string? userEmail = null);
        Task<(decimal OriginalPrice, decimal DiscountedPrice, decimal DiscountPercentage)> GetProductPriceWithDiscountAsync(int productId, string? userEmail = null);
    }

    public class ProductService : IProductService
    {
        private readonly AutoSystemForMarketplaceContext _context;

        public ProductService(AutoSystemForMarketplaceContext context)
        {
            _context = context;
        }
        public async Task<List<ProductAttributeDisplay>> GetProductAttributesAsync(int productId)
        {
            try
            {
                // Получаем атрибуты товара через ProductAttributeValue
                var attributes = await _context.ProductAttributeValues
                    .Include(pav => pav.AttributeCategory)
                        .ThenInclude(pac => pac.Attribute)
                    .Where(pav => pav.PresentCardId == productId)
                    .Select(pav => new ProductAttributeDisplay
                    {
                        Name = pav.AttributeCategory.Attribute.NameAttribute,
                        Value = pav.Value,
                        Unit = pav.AttributeCategory.Attribute.Unit
                    })
                    .ToListAsync();

                return attributes;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки характеристик: {ex.Message}");
                return new List<ProductAttributeDisplay>();
            }
        }

        public async Task<List<PresentCard>> GetProductsWithDiscountsAsync(string? userEmail = null)
        {
            try
            {
                var presentCards = await _context.PresentCards
                    .Include(p => p.ProductPrices)
                    .Include(p => p.PresentCardDiscounts)
                        .ThenInclude(pcd => pcd.Discount)
                        .Include(p => p.ProductPlaces)
                    .Where(p => p.IsAvailable == true)
                    .ToListAsync();

                var today = DateOnly.FromDateTime(DateTime.Now);

                // Получаем персональную скидку пользователя
                decimal? userDiscount = null;
                if (!string.IsNullOrEmpty(userEmail))
                {
                   
                    var user = await _context.Byers
                        .FirstOrDefaultAsync(b => b.Email == userEmail);
                    userDiscount = user?.PersonalDiscount;
                }

                foreach (var card in presentCards)
                {
                    var countr = card.ProductPlaces?.Sum(pca => pca.Quantity) ?? 0;
                    if(countr == 0)
                    {
                        card.IsAvailable = false;
                    }
                    if (countr > 0)
                    {
                        card.IsAvailable = true;
                    }

                    var originalPrice = card.ProductPrices?.FirstOrDefault()?.Price ?? 0;
                    var maxDiscount = 0m;

                    // Проверяем акции на товар
                    var activeDiscounts = card.PresentCardDiscounts
                        .Where(pcd => pcd.Discount.StartDate <= today && pcd.Discount.EndDate >= today)
                        .Select(pcd => pcd.Discount.DiscountAmount);

                    if (activeDiscounts.Any())
                    {
                        maxDiscount = activeDiscounts.Max();
                    }

                    // Применяем персональную скидку, если она больше
                    if (userDiscount.HasValue && userDiscount.Value > maxDiscount)
                    {
                        maxDiscount = userDiscount.Value;
                    }

                    card.OriginalPrice = originalPrice;
                    card.DiscountPercentage = maxDiscount;
                    card.Price = maxDiscount > 0 ? originalPrice * (1 - maxDiscount / 100) : originalPrice;
                }
                _context.SaveChangesAsync();
                return presentCards;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки товаров: {ex.Message}");
                return new List<PresentCard>();
            }
        }

        public async Task<(decimal OriginalPrice, decimal DiscountedPrice, decimal DiscountPercentage)> GetProductPriceWithDiscountAsync(int productId, string? userEmail = null)
        {
            try
            {
                var product = await _context.PresentCards
                    .Include(p => p.ProductPrices)
                    .Include(p => p.PresentCardDiscounts)
                        .ThenInclude(pcd => pcd.Discount)
                    .FirstOrDefaultAsync(p => p.PresentCardId == productId);

                if (product == null) return (0, 0, 0);

                var originalPrice = product.ProductPrices?.FirstOrDefault()?.Price ?? 0;
                var today = DateOnly.FromDateTime(DateTime.Now);
                var maxDiscount = 0m;

                // Проверяем акции на товар
                var activeDiscounts = product.PresentCardDiscounts
                    .Where(pcd => pcd.Discount.StartDate <= today && pcd.Discount.EndDate >= today)
                    .Select(pcd => pcd.Discount.DiscountAmount);

                if (activeDiscounts.Any())
                {
                    maxDiscount = activeDiscounts.Max();
                }

                // Проверяем персональную скидку пользователя
                if (!string.IsNullOrEmpty(userEmail))
                {
                    var user = await _context.Byers
                        .FirstOrDefaultAsync(b => b.Email == userEmail);

                    if (user?.PersonalDiscount > maxDiscount)
                    {
                        maxDiscount = user?.PersonalDiscount ?? 0;
                    }
                }

                var discountedPrice = maxDiscount > 0 ? originalPrice * (1 - maxDiscount / 100) : originalPrice;

                return (originalPrice, discountedPrice, maxDiscount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка расчета цены со скидкой: {ex.Message}");
                return (0, 0, 0);
            }
        }
        public async Task<List<PresentCard>> GetProductsAsync()
        {
            try
            {
                var presentCards = await _context.PresentCards
                    .Include(p => p.ProductPrices)
                    .Include(p => p.PresentCardDiscounts)
                        .ThenInclude(pcd => pcd.Discount)
                    .Where(p => p.IsAvailable == true)
                    .ToListAsync();

                var today = DateOnly.FromDateTime(DateTime.Now);

                foreach (var card in presentCards)
                {
                    var originalPrice = card.ProductPrices?.FirstOrDefault()?.Price ?? 0;
                    var maxDiscount = 0m;

                    // Проверяем акции на товар
                    var activeDiscounts = card.PresentCardDiscounts
                        .Where(pcd => pcd.Discount.StartDate <= today && pcd.Discount.EndDate >= today)
                        .Select(pcd => pcd.Discount.DiscountAmount);

                    if (activeDiscounts.Any())
                    {
                        maxDiscount = activeDiscounts.Max();
                    }

                    // Устанавливаем цену со скидкой
                    card.Price = maxDiscount > 0 ? originalPrice * (1 - maxDiscount / 100) : originalPrice;
                    card.OriginalPrice = originalPrice;
                    card.DiscountPercentage = maxDiscount;
                }

                return presentCards;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки товаров: {ex.Message}");
                return new List<PresentCard>();
            }
        }

        public async Task<PresentCard> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await _context.PresentCards
                    .Include(p => p.ProductPrices)
                    .FirstOrDefaultAsync(p => p.PresentCardId == id);

                if (product != null)
                {
                    product.Price = product.ProductPrices?.FirstOrDefault()?.Price ?? 0;
                }

                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки товара: {ex.Message}");
                return null;
            }
        }

        public async System.Threading.Tasks.Task AddToCartAsync(string byerEmail, int presentCardId, int quantity)
        {
            try
            {
                var existingCartItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.ByerId == byerEmail && ci.PresentCardId == presentCardId);

                if (existingCartItem != null)
                {
                    existingCartItem.Quantity += quantity;
                    _context.CartItems.Update(existingCartItem);
                }
                else
                {
                    var newCartItem = new CartItem
                    {
                        ByerId = byerEmail,
                        PresentCardId = presentCardId,
                        Quantity = quantity
                    };
                    await _context.CartItems.AddAsync(newCartItem);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка добавления в корзину: {ex.Message}");
                throw;
            }
        }

        public async Task<List<CartItem>> GetUserCartItemsAsync(string byerEmail)
        {
            var cartItems = await _context.CartItems
                .Include(ci => ci.PresentCard)
                .Where(ci => ci.ByerId == byerEmail)
                .ToListAsync();

            Console.WriteLine($"=== Корзина пользователя {byerEmail} ===");
            foreach (var ci in cartItems)
            {
                Console.WriteLine($"CartItemId={ci.CartItemId}, PresentCardId={ci.PresentCardId}, Quantity={ci.Quantity}, Name={ci.PresentCard?.Name}");
            }

            return cartItems;
        }

        public async System.Threading.Tasks.Task RemoveFromCartAsync(int cartItemId)
        {
            try
            {
                var cartItem = await _context.CartItems.FindAsync(cartItemId);
                if (cartItem != null)
                {
                    _context.CartItems.Remove(cartItem);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления из корзины: {ex.Message}");
                throw;
            }
        }

        public async System.Threading.Tasks.Task UpdateCartItemQuantityAsync(int cartItemId, int quantity)
        {
            try
            {
                var cartItem = await _context.CartItems.FindAsync(cartItemId);
                if (cartItem != null)
                {
                    if (quantity <= 0)
                    {
                        await RemoveFromCartAsync(cartItemId);
                    }
                    else
                    {
                        cartItem.Quantity = quantity;
                        _context.CartItems.Update(cartItem);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления количества: {ex.Message}");
                throw;
            }
        }

        public async System.Threading.Tasks.Task ClearUserCartAsync(string byerEmail)
        {
            try
            {
                var cartItems = await _context.CartItems
                    .Where(ci => ci.ByerId == byerEmail)
                    .ToListAsync();

                if (cartItems.Any())
                {
                    _context.CartItems.RemoveRange(cartItems);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Удалено {cartItems.Count} товаров из корзины");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка очистки корзины: {ex.Message}");
                throw;
            }
        }

        public async Task<int> GetCartItemsCountAsync(string byerEmail)
        {
            try
            {
                var count = await _context.CartItems
                    .Where(ci => ci.ByerId == byerEmail)
                    .SumAsync(ci => ci.Quantity);
                return count;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подсчета товаров: {ex.Message}");
                return 0;
            }
        }
    }
}