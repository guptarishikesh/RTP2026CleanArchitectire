using Ecommerce.Apllication.DTOs;
using Ecommerce.Domain.Entities;
using Ecommerce.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Controllers
{
    public class ProductController : Controller
    {
        List<Productvm> productsvm = new List<Productvm>()
        {
            new Productvm(){Id=1,Name ="test1",Price=3000},
            new Productvm(){Id=2,Name ="test2",Price=4000},
            new Productvm(){Id=3,Name ="test3",Price=4000},
            new Productvm(){Id=4,Name ="test4",Price=6000}
        };
        public IActionResult Index()
        {
            return View(productsvm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();

        }

        [HttpPost]
        public IActionResult Create(Productvm _obj)
        {
            productsvm.Add(_obj);
            return View("Index", productsvm);

        }
    }
}
