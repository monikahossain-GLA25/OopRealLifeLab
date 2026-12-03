using System;
using System.Collections.Generic;

public class Products
{ 
    public string name { get; set; }
    public decimal price { get; set; }

    public Products(string name, decimal price)
    {
        this.name = name;
        this.price = price;
    }

    public interface IproductRepository<T>
    {
        void Add(T item);
        void Remove(T item);

        void Update(T item);

        List<T> ShowProducts();
    }

}