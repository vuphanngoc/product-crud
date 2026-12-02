using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Dùng SQLite, dữ liệu lưu trong file app.db
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite("Data Source=app.db"));

var app = builder.Build();

// Tự tạo database và thêm vài dữ liệu mẫu lần đầu chạy
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Bàn phím", Price = 450000, Quantity = 10 },
            new Product { Name = "Chuột không dây", Price = 250000, Quantity = 25 });
        db.SaveChanges();
    }
}

var api = app.MapGroup("/api/products");

// READ: lấy tất cả sản phẩm
api.MapGet("/", async (AppDbContext db) =>
    await db.Products.OrderBy(p => p.Id).ToListAsync());

// READ: lấy 1 sản phẩm theo id
api.MapGet("/{id:int}", async (int id, AppDbContext db) =>
    await db.Products.FindAsync(id) is Product p ? Results.Ok(p) : Results.NotFound());

// CREATE: thêm sản phẩm
api.MapPost("/", async (Product input, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.Name))
        return Results.BadRequest(new { message = "Tên sản phẩm không được để trống" });

    input.Id = 0; // để database tự sinh id
    db.Products.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/products/{input.Id}", input);
});

// UPDATE: sửa sản phẩm
api.MapPut("/{id:int}", async (int id, Product input, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product is null) return Results.NotFound();
    if (string.IsNullOrWhiteSpace(input.Name))
        return Results.BadRequest(new { message = "Tên sản phẩm không được để trống" });

    product.Name = input.Name;
    product.Price = input.Price;
    product.Quantity = input.Quantity;
    await db.SaveChangesAsync();
    return Results.Ok(product);
});

// DELETE: xoá sản phẩm
api.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product is null) return Results.NotFound();

    db.Products.Remove(product);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run("http://localhost:5000");
