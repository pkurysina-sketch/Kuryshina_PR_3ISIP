using System.Collections.Generic;
using System.Linq;

namespace WpfApp1
{
    public static class CartManager
    {
        public static List<Products> Cart { get; private set; } = new List<Products>();

        public static void Add(Products product)
        {
            Cart.Add(product);
        }

        public static void Clear()
        {
            Cart.Clear();
        }

        public static decimal TotalSum
        {
            get { return Cart.Sum(p => (decimal)p.Price); }
        }
    }
}

