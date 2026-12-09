using ASPNETCore_DB.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPNETCore_DB.Controllers
{
    [Authorize(Roles = "User")]
    public class ProductController : Controller
    {
        private readonly IProduct _productRepo;

        public ProductController(IProduct productRepo)
        {
            _productRepo = productRepo;
        }

        public IActionResult Index()
        {
            var products = _productRepo.GetAll();
            return View(products);
        }
    }
}

