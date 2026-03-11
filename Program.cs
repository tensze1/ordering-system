using System;

class Program
{
    static void Main()
    {
        Store store = new Store();

        Product p1 = new Product(1, "Laptop", 3500m);
        Product p2 = new Product(2, "Mysz", 120m);

        store.AddProduct(p1);
        store.AddProduct(p2);

        Customer customer = new Customer(1, "Jan Kowalski", "jan@mail.com");
        store.AddCustomer(customer);

        Order order = store.CreateOrder(1, customer);
        order.AddItem(p1, 1);
        order.AddItem(p2, 2);

        Console.WriteLine("Łączna wartość zamówienia: " + order.GetTotalValue() + " zł");
    }
}
