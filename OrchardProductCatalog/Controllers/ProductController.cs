using Microsoft.AspNetCore.Mvc;

namespace OrchardProductCatalog.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
