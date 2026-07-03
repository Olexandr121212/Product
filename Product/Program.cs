namespace Product
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Product product1 = new Product("Laptop", 10, 15000);
            Product product2 = new Product("Desktop", 5, 20000);

            Console.WriteLine(product1);
            Console.WriteLine(product2);

            Console.WriteLine($"Product 1 == Product 2: {product1 == product2}");
            Console.WriteLine($"Product 1 != Product 2: {product1 != product2}");
            Console.WriteLine($"Product 1 > Product 2: {product1 > product2}");
            Console.WriteLine($"Product 1 < Product 2: {product1 < product2}");
            Console.WriteLine($"Product 1 += 5");
            product1 += 5;
            Console.WriteLine(product1);
            Console.WriteLine($"Product 2 -= 10");
            product2 -= 10;
            Console.WriteLine(product2);
        }
    }
}
