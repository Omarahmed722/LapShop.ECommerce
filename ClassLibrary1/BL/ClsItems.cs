
namespace LapShop.BL
{
    public interface Iitems
    {
        public List<VwItem> GetALL();
        public List<VwItem> GetAllItemsData(int? itemid);
        public List<VwItem> GetRecommendedItems(int? itemId);
        public TbItem GetById(int? id);
        public VwItem GetItemById(int? id);
        public bool Save(TbItem Category);
        public bool Delete(int? id);

    }

    public class ClsItems: Iitems
    {
        LapShopContext Context;
        public ClsItems(LapShopContext context)
        {
            Context = context;
        }
        public List<VwItem> GetALL()
        {
            try
            {
                var lsItems = Context.VwItems.Where(s => s.CurrentState == 1).ToList();
                return lsItems;
            }
            catch 
            {
                return new List<VwItem>();
            }
        }
        public List<VwItem> GetAllItemsData(int? categoryId)
        {
            try
            {

                var lstItems = Context.VwItems.Where(a => (a.CategoryId == categoryId || categoryId == null || categoryId == 0)
            && a.CurrentState == 1 && !string.IsNullOrEmpty(a.ItemName)).OrderByDescending(a => a.CreatedDate).ToList();
                return lstItems;
            }
            catch
            {
                return new List<VwItem>();
            }
        }
        public List<VwItem> GetRecommendedItems(int? itemId)
        {
            try
            {
                var item = GetById(itemId);

                var lstItems = Context.VwItems
                    .Where(a => a.SalesPrice > item.SalesPrice - 70 && a.SalesPrice < item.SalesPrice + 120
                    && a.CurrentState == 1 && !string.IsNullOrEmpty(a.ItemName))
                    .OrderByDescending(a => a.CreatedDate).ToList();
                return lstItems;
            }
            catch
            {
                return new List<VwItem>();
            }
        }
        public TbItem GetById(int? id)
        {
            try
            {
                var lsItems = Context.TbItems.FirstOrDefault(s => s.ItemId == id && s.CurrentState == 1);
                return lsItems;
            }
            catch 
            {
                return new TbItem();
            }
        }
        public bool Save(TbItem item)
        {
            try
            {

                if (item.ItemId == 0)
                {
                    item.CreatedBy = "1";
                    item.CreatedDate = DateTime.Now;
                    Context.TbItems.Add(item);
                }
                else
                {
                    // لو الكاتيجوري ب صفر اذا انت بتعمل ايديت لسا
                    item.UpdatedBy = "1";
                    item.UpdatedDate = DateTime.Now;
                    Context.Entry(item).State = EntityState.Modified;
                }
                Context.SaveChanges();
                return true;
            }
            catch
            {

                return false;
            }
        }
        public bool Delete(int? id)
        {
            if (id == null || id <= 0)
                return false;

            try
            {

                var item = Context.TbItems
                    .FirstOrDefault(x => x.ItemId == id && x.CurrentState == 1);

                if (item == null)
                    return false;

                item.CurrentState = 0;

                Context.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }
        public VwItem GetItemById(int? id)
        {
            try
            {
                var lsItems = Context.VwItems.FirstOrDefault(s => s.ItemId == id && s.CurrentState == 1);
                return lsItems;
            }
            catch
            {
                return new VwItem();
            }
        }
    }
}   
