namespace csharp_5.Tools;

public class ProductsList
{
    public class Product
    {
        public string Name;
    }
    
    public static void Run()
    {
        Product p1 = new Product { Name = "Nevera" };
        Product p2 = new Product { Name = "Licuadora" };
        Product p3 = new Product { Name = "Microondas" };
        Product p4 = new Product { Name = "Airfrier" };

        List<Product> products = new List<Product> { p1, p2, p3, p4 };
        
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== PRODUCTOS === ");
            foreach (var product in products )
            {
                Console.WriteLine(product.Name);
            }
            Console.Write("\nAgregar nuevo producto\n> ");
            string newProduct = Console.ReadLine();

            Product pnew = new Product { Name = newProduct };
            
            products.Add(pnew);
        }
    }
}