namespace Product_Inventory_management;
interface IProduct
{
    string Name { get; set; }
    decimal Price { get; set; }
    int Quantity { get; set; }

    decimal GetValue();
}
interface IInventoryManager
{
    void AddProduct(IProduct product);
    void RemoveProduct(string name);
    void UpdateProduct(string name, decimal price, int quantity);
    decimal GetTotalValue();
    void ShowInventory();
}

class Product : IProduct
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Product(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public decimal GetValue()
    {
        return Price * Quantity;
    }

    public override string ToString()//it serves different requirements from the already defined ToString method
    {
        return $"Name: {Name}, Price: {Price:C}, Quantity: {Quantity}, Value: {GetValue():C}";
    }
}
class Inventory : IInventoryManager
{
    private List<IProduct> products = new List<IProduct>();

    public void AddProduct(IProduct product)
    {
        products.Add(product);
        Console.WriteLine($"Added: {product.Name}");
    }

    public void RemoveProduct(string name)
    {
        var product = products.FirstOrDefault(p => p.Name == name);
        if (product != null)
        {
            products.Remove(product);
            Console.WriteLine($"Removed: {name}");
        }
        else
        {
            Console.WriteLine($"Product '{name}' not found.");
        }
    }

    public void UpdateProduct(string name, decimal price, int quantity)
    {
        var product = products.FirstOrDefault(p => p.Name == name);
        if (product != null)
        {
            product.Price = price;
            product.Quantity = quantity;
            Console.WriteLine($"Updated: {product.Name}");
        }
        else
        {
            Console.WriteLine($"Product '{name}' not found.");
        }
    }

    public decimal GetTotalValue()
    {
        return products.Sum(p => p.GetValue());
    }

    public void ShowInventory()
    {
        Console.WriteLine("\nInventory List:");
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }
        Console.WriteLine($"Total Inventory Value: {GetTotalValue():C}\n");
    }
}
