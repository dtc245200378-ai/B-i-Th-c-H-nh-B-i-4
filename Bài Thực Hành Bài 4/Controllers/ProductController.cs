using Microsoft.AspNetCore.Mvc;
using BaiThucHanhBai4.Models;
using System.Collections.Generic;
using System.Linq;

namespace BaiThucHanhBai4.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Price = 20000 },
            new Product { Id = 2, Name = "iPhone", Price = 15000 },
            new Product { Id = 3, Name = "Keyboard", Price = 500 }
        };

        public IActionResult Index()
        {
            return View(products);
        }

        public IActionResult Detail(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            product.Id = products.Max(p => p.Id) + 1;
            products.Add(product);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            var oldProduct = products.FirstOrDefault(p => p.Id == product.Id);

            if (oldProduct != null)
            {
                oldProduct.Name = product.Name;
                oldProduct.Price = product.Price;
            }

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);

            if (p != null)
            {
                products.Remove(p);
            }

            return RedirectToAction("Index");
        }
    }
}