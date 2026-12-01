using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // First order
        Address address1 = new Address(
            "123 Main Street",
            "New York",
            "NY",
            "USA"
        );

        Customer customer1 = new Customer("John Smith", address1);

        List<Product> products1 = new List<Product>();

        products1.Add(new Product("Laptop", "P001", 850, 1));
        products1.Add(new Product("Mouse", "P002", 25, 2));

        Order order1 = new Order(products1, customer1);

        // Second order
        Address address2 = new Address(
            "Av. Arequipa 123",
            "Lima",
            "Lima",
            "Peru"
        );

        Customer customer2 = new Customer("Carlos Garcia", address2);

        List<Product> products2 = new List<Product>();

        products2.Add(new Product("Keyboard", "P003", 45, 1));
        products2.Add(new Product("Monitor", "P004", 200, 2));

        Order order2 = new Order(products2, customer2);

        // Display first order
        Console.WriteLine("ORDER 1");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order1.GetTotalCost():F2}");

        Console.WriteLine("\n------------------------\n");

        // Display second order
        Console.WriteLine("ORDER 2");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order2.GetTotalCost():F2}");
    }
}
