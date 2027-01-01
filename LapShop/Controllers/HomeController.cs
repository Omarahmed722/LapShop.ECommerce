
namespace LapShop.Controllers
{
    public class HomeController : Controller
    {
        Iitems oClsItems;
        private readonly LapShopContext _context;
        public HomeController(Iitems iitems, LapShopContext Context)
        {
            oClsItems = iitems;
            _context = Context;
        }


        public IActionResult Index()
        {
            VmHomePage vm = new VmHomePage();

            vm.LsAllItem = oClsItems.GetAllItemsData(null).Skip(20).Take(20).ToList();
            vm.LsRecommendedProduct = oClsItems.GetAllItemsData(null).Skip(60).Take(10).ToList();
            vm.LsNewItems = oClsItems.GetAllItemsData(null).Skip(90).Take(10).ToList();
            vm.LsFreeDelivry = oClsItems.GetAllItemsData(null).Skip(0).Take(6).ToList();
            vm.LsCategories = _context.TbCategories.ToList();

            return View(vm);
        }
    }
}

