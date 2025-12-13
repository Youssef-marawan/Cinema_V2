using Microsoft.AspNetCore.Mvc;

namespace Cinema_V2.Areas.Customer.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
