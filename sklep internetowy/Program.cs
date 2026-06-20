using System;
using System.Collections.Generic;

class Product
{
    public string Name;
    public double Price;

    public Product(string name, double price)
    {
        Name = name;
        Price = price;
    }
}

class ShoppingCart
{
    public List<Product> Products = new List<Product>();

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public double TotalPrice()
    {
        double total = 0;

        foreach (Product product in Products)
        {
            total += product.Price;
        }

        return total;
    }
}

class Order
{
    public ShoppingCart Cart;

    public Order(ShoppingCart cart)
    {
        Cart = cart;
    }

    public void ShowOrder()
    {
        Console.WriteLine("Zamówienie:");

        foreach (Product product in Cart.Products)
        {
            Console.WriteLine("- " + product.Name);
        }

        Console.WriteLine("Suma: " + Cart.TotalPrice() + " zł");
    }
}

class Inventory
{
    public List<Product> Products = new List<Product>();

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }
}

class Program
{
    static void Main()
    {
        Inventory inventory = new Inventory();

        Product shirt = new Product("Koszulka", 50);
        Product pants = new Product("Spodnie", 100);

        inventory.AddProduct(shirt);
        inventory.AddProduct(pants);

        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(shirt);
        cart.AddProduct(pants);

        Order order = new Order(cart);
        order.ShowOrder();
    }
}