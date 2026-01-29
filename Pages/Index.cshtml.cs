using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using be_project.Pages;

namespace be_project.Pages
{
    public class IndexModel : PageModel
    {
        public List<Product> Products { get; set; }

        public void OnGet()
        {
            // Example product list
            Products = new List<Product>
            {
                new Product { Name = "Apple", Price = 100, ExpiryDate = DateTime.Now.AddDays(10) },
                new Product { Name = "Banana", Price = 50, ExpiryDate = DateTime.Now.AddDays(5) },
                new Product { Name = "Carrot", Price = 40, ExpiryDate = DateTime.Now.AddDays(7) }
            };
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
