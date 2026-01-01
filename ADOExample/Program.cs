using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADOExample
{
    class Program
    {
        void AddEntries()
        {
            int i = 1;
            CollegeEntities db = new CollegeEntities();
            List<Product> productlist = new List<Product>();
            Console.WriteLine("Enter Category Name");
            String sname = Console.ReadLine();
            Category existingCategory = db.Categories
                                      .FirstOrDefault(c => c.CategoryName == sname);


            while (i != 0)
            {
                Console.WriteLine("Enter Product: ");
                string cname = Console.ReadLine();
                productlist.Add(new Product() { ProductName = cname });
                Console.WriteLine("Do you want to add more Products? Yes(1) or No(0)");
                i = Convert.ToInt32(Console.ReadLine());

            }
            if (existingCategory != null)
            {
                // Category exists → add products to existing category
                foreach (var product in productlist)
                {
                    product.CategoryId = existingCategory.CategoryId;
                    db.Products.Add(product);
                }
            }
            else
            {
                Category st = new Category() { CategoryName = sname, Products = productlist };
                db.Categories.Add(st);
            }
            db.SaveChanges();
            Console.WriteLine("Success");

        }
        static void Main(string[] args) 
        {
            Program p1 = new Program();
            p1.AddEntries();
        }
    }
}
