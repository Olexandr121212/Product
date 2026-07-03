using System;
using System.Collections.Generic;
using System.Text;

namespace Product
{
    internal class Product
    {
        private int _number;
        private int _price;

        public string Name { get; set; }
        public int Number
        {
            get => _number;
            set
            {
                if(value < 0)
                    _number = 0;
                else
                    _number = value;
            }
        }

        public int Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    _price = 0;
                else
                    _price = value;
            }
        }

        public Product(string name, int number, int price)
        {
            Name = name;
            Number = number;
            Price = price;
        }

        public override string ToString()
        {
            return $"Product Name: {Name}, Number: {Number}, Price: {Price}";
        }

        public static Product operator +(Product p, int n)
        {
            return new Product(
                p.Name,
                p.Number + n,
                p.Price
            );
        }

        public static Product operator -(Product p, int n)
        {
            return new Product(
                p.Name,
                p.Number - n,
                p.Price
            );
        }

        public static bool operator ==(Product p1, Product p2)
        {
            return p1.Price == p2.Price;
        }

        public static bool operator !=(Product p1, Product p2)
        {
            return !(p1 == p2);
        }

        public override bool Equals(object? obj)
        {
            if(obj is Product other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return _price.GetHashCode();
        }

        public static bool operator >(Product p1, Product p2)
        {
            return p1.Number > p2.Number;
        }

        public static bool operator <(Product p1, Product p2)
        {
            return p1.Number < p2.Number;
        }
    }
}