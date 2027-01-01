
namespace LapShop.Areas.admin.Controllers
{
    public class HomeController : Controller
    {
        [Area("admin")]
        [Authorization]
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
