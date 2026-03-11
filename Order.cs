using System;
using System.Collections.Generic;

public class Order
{
    public int Id { get; }
    public Customer Customer { get; }
    public DateTime OrderDate { get; }
    private List<OrderItem> items;

    public Order(int id, Customer customer)
    {
        Id = id;
        Customer = customer;
        OrderDate = DateTime.Now;
        items = new List<OrderItem>();
    }

    public void AddItem(Product product, int quantity)
    {
        items.Add(new OrderItem(product, quantity));
    }

    public decimal GetTotalValue()
    {
        decimal total = 0;

        foreach (var item in items)
        {
            total += item.GetItemValue();
        }

        return total;
    }

    public List<OrderItem> GetItems()
    {
        return items;
    }
}
