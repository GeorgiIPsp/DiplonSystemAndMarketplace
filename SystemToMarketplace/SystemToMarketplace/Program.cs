using AutomathetionService.Services;
using SystemToMarketplace.Models;
using Microsoft.EntityFrameworkCore;
using SystemToMarketplace.Components;
using SystemToMarketplace.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Регистрация HttpClient
builder.Services.AddHttpClient();

// Регистрация DbContext для работы с базой данных
builder.Services.AddDbContext<AutoSystemForMarketplaceContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрация сервисов
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TaskService>();
//builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<EmployeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();