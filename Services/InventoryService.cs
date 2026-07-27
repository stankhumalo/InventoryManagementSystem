using System;
using System.Collections.Generic;

namespace CsharpProjects
{
    public class InventoryService
    {
        public void ViewProducts(List<Product> products)
        {
            foreach (Product product in products)
            {
                Console.WriteLine($"Products: {product.Name}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine($"Stock: {product.Stock}");
                Console.WriteLine();
            }

        }

        public void SearchProduct(List<Product> products)
        {
            Console.WriteLine("Enter a product: ");
            string userProduct = Console.ReadLine();
            bool match = false;



            foreach (Product product in products)
            {

                if (userProduct.Trim().ToLower() == product.Name.Trim().ToLower())
                {
                    match = true;
                    Console.WriteLine($"{userProduct} found");
                }

            }
            if (match == false)
            {
                Console.WriteLine($"{userProduct} Not Found");
            }
        }

        public void CreateProduct(List<Product> products)
        {
            Console.WriteLine("Enter Product name");
            string newProductName = Console.ReadLine();

            Console.WriteLine("Enter Product Price");
            string newPrice = Console.ReadLine();
            decimal.TryParse(newPrice, out decimal newProductPrice);

            Console.WriteLine("Enter Product Stock");
            string newStock = Console.ReadLine();
            int.TryParse(newStock, out int newProductStock);

            products.Add(new Product() { Name = newProductName, Price = newProductPrice, Stock = newProductStock });
        }

        public int LowStock(List<Product> products)
        {
            int lowProductStock = 0;
            foreach (Product product in products)
            {
                if (product.Stock == 0)
                {
                    lowProductStock++;
                }
            }
            return lowProductStock;
        }

        public decimal CalculateInventoryValue(List<Product> products)
        {
            decimal totalValue = 0;
            foreach (Product product in products)
            {
                totalValue += product.Stock * product.Price;
            }
            return totalValue;
        }

        public void RemoveProducts(List<Product> products)
        {
            Console.WriteLine("Enter Product name");
            string removedProduct = Console.ReadLine();
            bool match = false;
            foreach (Product product in products)
            {

                if (removedProduct.Trim().ToLower() == product.Name.Trim().ToLower())
                {
                    match = true;
                    Console.WriteLine($"{removedProduct} has been removed!");
                    products.Remove(product);
                    break;
                }

            }
            if (match == false)
            {
                Console.WriteLine($"{removedProduct} Not Found for removale");
            }
        }


        public void UpdateProducts(List<Product> products)
        {
            Console.WriteLine("Enter a product: ");
            string userProduct = Console.ReadLine();
            bool match = false;

            foreach (Product product in products)
            {
                if (userProduct.Trim().ToLower() == product.Name.Trim().ToLower())
                {
                    match = true;
                    Console.WriteLine("Enter quantity");
                    string quantityInput = Console.ReadLine();
                    int.TryParse(quantityInput, out int quantity);
                    if (product.Stock - quantity >= 0)
                    {
                        product.Stock -= quantity;

                        Console.WriteLine($"Products: {product.Name}");
                        Console.WriteLine($"Price: {product.Price}");
                        Console.WriteLine($"Stock: {product.Stock}");
                        Console.WriteLine();

                    }
                    else
                    {
                        Console.WriteLine($"Invalid Entry: {quantity} is higher than our current stock of{product.Stock}");
                    }
                }

            }

            if (match == false)
            {
                Console.WriteLine($"{userProduct} not product found");
            }
        }
    }
}