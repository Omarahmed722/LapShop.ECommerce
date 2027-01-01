
namespace LapShop.Controllers
{
    public class ItemsController : Controller
    {
        Iitems items;
        IItemImages ItemImage;
        public ItemsController(Iitems iitems, IItemImages itemimage)
        {
            items = iitems;
            ItemImage = itemimage;
        }
        public IActionResult ItemDetalis(int id)
        {
            var item = items.GetItemById(id);
            VmItemDetalis vmItemDetalis = new VmItemDetalis();

            vmItemDetalis.Item = item;
            vmItemDetalis.LsItemImages = ItemImage.GetById(id);
            vmItemDetalis.LsRecommendedItem = items.GetRecommendedItems(id).Take(21).ToList();
            return View(vmItemDetalis);
        }
        public IActionResult ItemList()
        {
            return View();
        }
    }
}
