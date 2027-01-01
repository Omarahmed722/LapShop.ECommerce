
namespace LapShop.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        ICategories oClsCategories;
        public CategoriesController(ICategories categories)
        {
            oClsCategories = categories;
        }
        public IActionResult List()
        {
            return View(oClsCategories.GetALL());
        }

        public IActionResult Edit(int? CategoryId)
        {
            var category = new TbCategory();

            if (CategoryId != null)
            {
                category = oClsCategories.GetById(Convert.ToInt32(CategoryId)); 
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TbCategory Category,List<IFormFile>Files)
        {
            if(!ModelState.IsValid)      
               return View("Edit",Category);

            Category.ImageName = await Helper.UpLoadImage(Files, "Categories");

            oClsCategories.Save(Category);

            
            return RedirectToAction("List");
        }

        public IActionResult Delete(int? CategoryId)
        {
            if (CategoryId == null || CategoryId <= 0)
            {
                return BadRequest();
            }

            bool isDeleted = oClsCategories.Delete(CategoryId);

            if (!isDeleted)
            {
                TempData["Error"] = "Category could not be found or deleted.";
            }
            else
            {
                TempData["Success"] = "Category deleted successfully.";
            }

            return RedirectToAction("List");
        }

       
    }
}
