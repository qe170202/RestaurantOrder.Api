using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrder.Api.Infrastructure.Persistence;
using RestaurantOrder.Api.Domain.Entities;
using RestaurantOrder.Api.Application.Security;

namespace RestaurantOrder.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = "ADMIN,MANAGER")]
[Route("admin/menu")]
public class AdminMenuController(AppDbContext db) : ControllerBase
{
    // Lấy toàn bộ danh mục và món ăn theo danh mục
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategoriesWithItems()
    {
        var categories = await db.MenuCategories
            .Include(c => c.MenuItems)
            .OrderBy(c => c.SortOrder)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.SortOrder,
                c.IsActive,
                Items = c.MenuItems.Select(i => new
                {
                    i.Id,
                    i.Name,
                    i.Price,
                    i.IsAvailable,
                    i.ImageUrl
                }).ToList()
            })
            .ToListAsync();

        return Ok(categories);
    }

    // Thêm danh mục mới
    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest req)
    {
        var category = new MenuCategory
        {
            StoreId = req.StoreId,
            Name = req.Name.Trim(),
            SortOrder = req.SortOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        db.MenuCategories.Add(category);
        await db.SaveChangesAsync();
        return Created($"/admin/menu/categories/{category.Id}", category);
    }

    // Sửa danh mục
    [HttpPut("categories/{id:long}")]
    public async Task<IActionResult> UpdateCategory(long id, [FromBody] UpdateCategoryRequest req)
    {
        var category = await db.MenuCategories.FindAsync(id);
        if (category == null) return NotFound("CATEGORY_NOT_FOUND");

        category.Name = req.Name.Trim();
        category.SortOrder = req.SortOrder;
        category.IsActive = req.IsActive;
        await db.SaveChangesAsync();
        return Ok(category);
    }

    // Thêm món ăn mới
    [HttpPost("items")]
    public async Task<IActionResult> CreateItem([FromBody] CreateMenuItemRequest req)
    {
        var item = new MenuItem
        {
            StoreId = req.StoreId,
            CategoryId = req.CategoryId,
            Name = req.Name.Trim(),
            Price = req.Price,
            IsAvailable = req.IsAvailable,
            ImageUrl = req.ImageUrl,
            CreatedByUserId = User.GetUserId(),
            CreatedAt = DateTime.UtcNow
        };
        db.MenuItems.Add(item);
        await db.SaveChangesAsync();
        return Created($"/admin/menu/items/{item.Id}", item);
    }

    // Sửa món ăn
    [HttpPut("items/{id:long}")]
    public async Task<IActionResult> UpdateItem(long id, [FromBody] UpdateMenuItemRequest req)
    {
        var item = await db.MenuItems.FindAsync(id);
        if (item == null) return NotFound("ITEM_NOT_FOUND");

        item.Name = req.Name.Trim();
        item.Price = req.Price;
        item.IsAvailable = req.IsAvailable;
        item.ImageUrl = req.ImageUrl;
        item.CategoryId = req.CategoryId;
        item.UpdatedByUserId = User.GetUserId();
        item.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(item);
    }

   

    // Lấy thông tin chi tiết của một món ăn theo category// Request model để tạo món ăn mới
    public record CreateMenuItemRequest(long StoreId, long CategoryId, string Name, decimal Price, bool IsAvailable, string? ImageUrl);

    // Request model để cập nhật danh mục
    public record UpdateCategoryRequest(string Name, int SortOrder, bool IsActive);

    // Request model để cập nhật món ăn
    public record UpdateMenuItemRequest(long CategoryId, string Name, decimal Price, bool IsAvailable, string? ImageUrl);
    public record CreateCategoryRequest(long StoreId, string Name, int SortOrder);
    [HttpGet("items")]
    public async Task<IActionResult> GetItemsByCategory([FromQuery] long categoryId)
    {
        var items = await db.MenuItems
            .Where(i => i.CategoryId == categoryId)
            .Include(i => i.Category)
            .Select(i => new
            {
                i.Id,
                i.Name,
                i.Price,
                i.IsAvailable,
                i.ImageUrl,
                Category = new { i.Category.Id, i.Category.Name },
                i.CreatedAt,
                i.UpdatedAt
            })
            .ToListAsync();

        return Ok(items);
    }
}
