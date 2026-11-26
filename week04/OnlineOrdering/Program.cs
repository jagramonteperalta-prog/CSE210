using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("123 Main Street", "American Fork", "Utah", "USA");
        Customer customer1 = new Customer("Matteo Antonelli", address1);
        Order order1 = new Order(customer1);

        Product product1 = new Product("Wireless Mouse", "WM101", 25.99, 1);
        order1.AddProduct(product1);

        Product product2 = new Product("Mechanical Keyboard", "KB202", 79.99, 1);
        order1.AddProduct(product2);

        Product product3 = new Product("USB-C Cable", "UC303", 12.99, 2);
        order1.AddProduct(product3);


        Address address2 = new Address("Av. Abraham Lincoln 1009", "Piantini", "Santo Domingo", "Dominican Republic");
        Customer customer2 = new Customer("John Agramonte", address2);
        Order order2 = new Order(customer2);

        Product product4 = new Product("Hoodie", "HD404", 45.00, 1);
        order2.AddProduct(product4);

        Product product5 = new Product("Red Socks Cap", "RC505", 20.00, 3);
        order2.AddProduct(product5);

        Product product6 = new Product("Sneakers", "SN606", 85.00, 1);
        order2.AddProduct(product6);

        Console.WriteLine("Order 1");
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order1.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order1.GetShippingLabel());

        Console.WriteLine($"Total Price: ${order1.GetTotalOrderPrice():0.00}");

        Console.WriteLine();
        Console.WriteLine("Order 2");
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order2.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order2.GetShippingLabel());

        Console.WriteLine($"Total Price: ${order2.GetTotalOrderPrice():0.00}");
    }
}