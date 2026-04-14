using SystemToMarketplace.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AutomathetionService.Services
{
    public class AuthService
    {
        private readonly AutoSystemForMarketplaceContext _context;

        public CurrentUser CurrentUser { get; set; } = new();

        public AuthService(AutoSystemForMarketplaceContext context)
        {
            _context = context;
        }

        public async Task<AuthResult> Login(string email, string password)
        {
            try
            {
                // Проверяем среди администраторов (RoleId = 1 - Администратор)
                var admin = await _context.EmployeeMarketplaces
                    .Include(e => e.Role)
                    .FirstOrDefaultAsync(e => e.Email == email && e.Password == password && e.Role.RoleName == "Администратор");

                if (admin != null)
                {
                    CurrentUser = new CurrentUser
                    {
                        Id = admin.EmployeeMarketplaceId,
                        Email = admin.Email,
                        Name = $"{admin.FirstName} {admin.LastName}",
                        Role = "administrator",
                        IsAuthenticated = true
                    };
                    return new AuthResult { Success = true, Role = "administrator" };
                }

                // Проверяем среди сотрудников
                var employee = await _context.EmployeeMarketplaces
                    .Include(e => e.Role)
                    .FirstOrDefaultAsync(e => e.Email == email && e.Password == password && e.Role.RoleName != "Администратор");

                if (employee != null)
                {
                    CurrentUser = new CurrentUser
                    {
                        Id = employee.EmployeeMarketplaceId,
                        Email = employee.Email,
                        Name = $"{employee.FirstName} {employee.LastName}",
                        Role = "employee",
                        IsAuthenticated = true
                    };
                    return new AuthResult { Success = true, Role = "employee" };
                }

                // Проверяем среди продавцов
                var seller = await _context.Sellers
                    .FirstOrDefaultAsync(s => s.Email == email && s.Password == password);

                if (seller != null)
                {
                    if (seller.IsActive == false)
                    {
                        return new AuthResult { Success = false, ErrorMessage = "Аккаунт продавца заблокирован" };
                    }

                    CurrentUser = new CurrentUser
                    {
                        Id = seller.SellerId,
                        Email = seller.Email,
                        Name = $"{seller.FirstName} {seller.LastName}",
                        Role = "seller",
                        IsAuthenticated = true
                    };
                    return new AuthResult { Success = true, Role = "seller" };
                }

                return new AuthResult { Success = false, ErrorMessage = "Неверный email или пароль" };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка входа: {ex.Message}");
                return new AuthResult { Success = false, ErrorMessage = "Ошибка сервера" };
            }
        }

        public async Task<AuthResult> Register(string email, string password, string firstName, string lastName, string phone)
        {
            try
            {
                // Проверяем, существует ли пользователь
                var existingSeller = await _context.Sellers
                    .FirstOrDefaultAsync(s => s.Email == email);

                if (existingSeller != null)
                {
                    return new AuthResult { Success = false, ErrorMessage = "Пользователь с таким email уже существует" };
                }

                // Создаем нового продавца
                var newSeller = new Seller
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName ?? "",
                    Phone = phone,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                await _context.Sellers.AddAsync(newSeller);
                await _context.SaveChangesAsync();

                CurrentUser = new CurrentUser
                {
                    Id = newSeller.SellerId,
                    Email = newSeller.Email,
                    Name = $"{newSeller.FirstName} {newSeller.LastName}",
                    Role = "seller",
                    IsAuthenticated = true
                };

                return new AuthResult { Success = true, Role = "seller" };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка регистрации: {ex.Message}");
                return new AuthResult { Success = false, ErrorMessage = "Ошибка сервера" };
            }
        }

        public void Logout()
        {
            CurrentUser = new CurrentUser();
        }
    }

    public class CurrentUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsAuthenticated { get; set; }
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Role { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}