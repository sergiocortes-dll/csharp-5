namespace csharp_5.Tools;

public class ShopManager
{
    public class Product
    {
        public int code;
        public string name;
        public double price;
    }

    public class Clients
    {
        public int id;
        public string name;
        public int age;
        public List<Product> products;
    }
    public static void Run()
    {
        Product p1 = new Product { name = "Laptop", code = 1, price = 2500}, 
            p2 = new Product { name = "Celular", code = 2, price = 10000}, 
            p3 = new Product { name = "Libro", code = 3, price = 15000}, 
            p4 = new Product { name = "Audifonos", code = 4, price = 5000};
        
        Clients c1 = new Clients { name = "Ana", age = 22, id = 1, products = new List<Product> { p1, p3 } },
            c2 = new Clients { name = "Oscar", age = 52, id = 2, products = new List<Product> { p1, p2, p4 } };
        
        List<Clients> clients = new List<Clients> { c1, c2 };

        foreach (var client in clients)
        {
            Console.Clear();
            Console.WriteLine($"Información de {client.name}");
            Console.WriteLine($"{"Nombre:", -10}{client.name, 10}");
            Console.WriteLine($"{"Edad:", -10}{client.age, 10}");
            Console.WriteLine(new string('-', 20));
            Console.WriteLine("Productos");
            Console.WriteLine(new string('-', 20));
            Console.WriteLine(client.products);
            foreach (var product in client.products)
            {
                Console.WriteLine($"{"Código", -10}{product.code, 10}");
                Console.WriteLine($"{"Nombre", -10}{product.name, 10}");
                Console.WriteLine($"{"Precio", -10}{$"${product.price}", 10}");
                Console.WriteLine(new string('-', 20));
            }
            Console.ReadLine();
        }
    }
}