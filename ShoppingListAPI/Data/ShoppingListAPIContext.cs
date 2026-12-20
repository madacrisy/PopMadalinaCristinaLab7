using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Data;

public class ShoppingListAPIContext(DbContextOptions<ShoppingListAPIContext> options) : DbContext(options)
{
    public DbSet<ShoppingListAPI.Models.ShopList> ShopList { get; set; } = default!;
}
