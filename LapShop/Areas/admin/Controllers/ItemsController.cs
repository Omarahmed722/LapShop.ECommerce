
namespace LapShop.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize(Roles = "Admin, Data Entery")]
    public class ItemsController : Controller
    {
        Iitems oClsItems;
        ICategories oClsCategories;

        IitemTypes oClsIitemTypes;
        IOs oClsos;
        public ItemsController(Iitems iitems, ICategories categories, IitemTypes iitemTypes, IOs os)
        {
            oClsItems = iitems;
            oClsCategories = categories;
            oClsIitemTypes = iitemTypes;
            oClsos = os;
        }
        public IActionResult List()
        {
            ViewBag.lstCategories = oClsCategories.GetALL();

            var items = oClsItems.GetAllItemsData(null);

            return View(items);
        }
        public IActionResult Search(int? id)
        {
            ViewBag.lstCategories = oClsCategories.GetALL();
            var item = oClsItems.GetAllItemsData(id);
            return View("List",item);
        }
        [Authorize(Roles ="Admin")]
        public IActionResult Edit(int? Itemid)
        {
            var items = new Models.TbItem();

            ViewBag.lstCategories = oClsCategories.GetALL();   
            ViewBag.lstItemTypes = oClsIitemTypes.GetALL();
            ViewBag.lstOS = oClsos.GetALL();

            if (Itemid != null)
            {
                items = oClsItems.GetById(Convert.ToInt32(Itemid));
            }
            return View(items);
        }
        public async Task<IActionResult> Save(TbItem Item, List<IFormFile> Files)
        {
            if (!ModelState.IsValid)
                return View("Edit", Item);

            Item.ImageName = await Helper.UpLoadImage(Files, "Items");

            oClsItems.Save(Item);


            return RedirectToAction("List");
        }
        public IActionResult Delete(int? Itemid)
        {
            if (Itemid == null || Itemid <= 0)
            {
                return BadRequest();
            }

            bool isDeleted = oClsItems.Delete(Itemid);

            if (!isDeleted)
            {
                TempData["Error"] = "Item could not be found or deleted.";
            }
            else
            {
                TempData["Success"] = "Item deleted successfully.";
            }

            return RedirectToAction("List");
        }
       
    }
}
