using HU04_ASPNETCoreMVC.Models;

namespace HU04_ASPNETCoreMVC.Data;

public class ProductRepository
{
    private readonly List<Product> _products =
    [
        new Product { Id = 1, Name = "Hamburguesa clásica", Description = "Carne, queso, lechuga y tomate", Price = 35.00m, IsActive = true },
        new Product { Id = 2, Name = "Pizza personal", Description = "Pizza de queso de tamaño personal", Price = 42.50m, IsActive = true },
        new Product { Id = 3, Name = "Ensalada César", Description = "Lechuga, pollo, queso y aderezo", Price = 30.00m, IsActive = false },
        new Product { Id = 4, Name = "Limonada", Description = "Bebida natural de limón", Price = 12.00m, IsActive = true },
        new Product { Id = 5, Name = "Pastel de chocolate", Description = "Porción de pastel de chocolate", Price = 18.00m, IsActive = false }
    ];

    public IReadOnlyList<Product> GetAll()
    {
        return _products;
    }

    public IReadOnlyList<Product> GetActive()
    {
        return _products.Where(product => product.IsActive).ToList();
    }

    public Product? GetById(int id)
    {
        return _products.FirstOrDefault(product => product.Id == id);
    }

    public bool ToggleStatus(int id)
    {
        var product = GetById(id);

        if (product is null)
        {
            return false;
        }

        product.IsActive = !product.IsActive;
        return true;
    }
}
