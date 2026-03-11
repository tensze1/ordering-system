using System.Collections.Generic;

public class Store
{
    private List<Product> products;
    private List<Customer> customers;
    private List<Order> orders;

    public Store()
    {
        products = new List<Product>();
        customers = new List<Customer>();
        orders = new List<Order>();
    }

    public void AddProduct(Product product)
    {
        products.Add(product);
    }

    public void AddCustomer(Customer customer)
    {
        customers.Add(customer);
    }

    public Order CreateOrder(int orderId, Customer customer)
    {
        Order order = new Order(orderId, customer);
        orders.Add(order);
        return order;
    }
}
