
namespace LapShop.Controllers
{
    public class OrderController : Controller
    {
        private const string CartCookieKey = "Cart";
        private readonly Iitems iItemService;
        private readonly UserManager<AppUser> userManager;

        public OrderController(Iitems iitems ,UserManager<AppUser> userManager)
        {
            iItemService = iitems;
            this.userManager = userManager;
        }

        public IActionResult Cart()
        {
            string sesstionCart = string.Empty;

            if (HttpContext.Request.Cookies[CartCookieKey] != null)
                sesstionCart = HttpContext.Request.Cookies[CartCookieKey];

            var cart = JsonConvert.DeserializeObject<VmShoppingCart>(sesstionCart);

            if (cart == null)
                cart = new VmShoppingCart();

            return View(cart);
        }
        public IActionResult AddToCart(int itemId)
        {
            VmShoppingCart cart;

            if (HttpContext.Request.Cookies[CartCookieKey] != null)
                cart = JsonConvert.DeserializeObject<VmShoppingCart>(HttpContext.Request.Cookies[CartCookieKey])
                       ?? new VmShoppingCart();
            else
                cart = new VmShoppingCart();

            var item = iItemService.GetById(itemId);
            if (item == null)
                return NotFound();

            var itemInList = cart.lstItems.Where(a => a.ItemId == itemId).FirstOrDefault();

            if (itemInList != null)
            {
                itemInList.Qty++;
                itemInList.Total = itemInList.Qty * itemInList.Price;
            }
            else
            {
                cart.lstItems.Add(new VmShoppingCartItem
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName,
                    ImageName = item.ImageName,
                    Price = item.SalesPrice,
                    Qty = 1,
                    Total = item.SalesPrice
                });
            }

            cart.Total = cart.lstItems.Sum(a => a.Total);

            HttpContext.Response.Cookies.Append(CartCookieKey, JsonConvert.SerializeObject(cart), new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                IsEssential = true
            });

            return RedirectToAction("Cart");
        }
        [Authorize]
        public IActionResult OrderSucceed()
        {
             
            return View();
        }
        public IActionResult MyOrder()
        {
            return View();
        }
        async Task SaveOredr(VmShoppingCart vmShoppingCart)
        {
            List<TbSalesInvoiceItem> lsInvoiceItem = new List<TbSalesInvoiceItem>();
            foreach(var item in vmShoppingCart.lstItems)
            {
                lsInvoiceItem.Add(new TbSalesInvoiceItem
                {
                    ItemId = item.ItemId,
                    Qty = item.Qty,
                    InvoicePrice = item.Price
                });
            }

            var user = await userManager.GetUserAsync(User);

            TbSalesInvoice SalesInvoice = new TbSalesInvoice()
            {
                InvoiceDate = DateTime.Now,
                CustomerId = Guid.Parse(user.Id),
                DelivryDate = DateTime.Now.AddDays(5),
                CreatedBy = user.Id,
                CreatedDate = DateTime.Now,
                TbSalesInvoiceItems = lsInvoiceItem
            };
            
        }
    }
}
