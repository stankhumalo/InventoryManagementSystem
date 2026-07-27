using CsharpProjects;

List<Product> products = new List<Product>
{
    new Product { Name = "Laptop", Price = 799.99m, Stock = 5 },
    new Product { Name = "Mouse", Price = 25.99m, Stock = 20 },
    new Product { Name = "Keyboard", Price = 49.99m, Stock = 0 },
    new Product { Name = "Monitor", Price = 199.99m, Stock = 3 }
};

InventoryService inventoryService = new InventoryService();

int userOption = 0;
bool exit = false;
while (exit == false)
{
    Console.WriteLine("Inventory Management");
    Console.WriteLine("1. View Products");
    Console.WriteLine("2. Add Product");
    Console.WriteLine("3. Update Stock");
    Console.WriteLine("4. Remove Product");
    Console.WriteLine("5. Search Product");
    Console.WriteLine("6. Inventory Report");
    Console.WriteLine("7. Exit");




    string readInput = Console.ReadLine();
    int.TryParse(readInput, out userOption);
    Console.Clear();
    switch (userOption)
    {
        case 1:
            inventoryService.ViewProducts(products);
            break;
        case 2:
            inventoryService.CreateProduct(products);
            break;
        case 3:
            inventoryService.UpdateProducts(products);
            break;
        case 4:
            Console.WriteLine("Remove");
            inventoryService.RemoveProducts(products);
            break;
        case 5:
            inventoryService.SearchProduct(products);
            break;
        case 6:
            inventoryService.CalculateInventoryValue(products);
            break;
        case 7:
            Console.WriteLine("You have now exited");
            exit = true;
            break;

    }
}



