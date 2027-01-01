
namespace LapShop.BL
{

    public interface IItemImages
    {
        public List<TbItemImage> GetById(int? id);

    }

    public class ClsItemImages : IItemImages
    {
        LapShopContext Context;
        public ClsItemImages(LapShopContext context)
        {
            Context = context;
        }
        public List<TbItemImage> GetById(int? id)
        {
            try
            {
                var lsItems = Context.TbItemImages.Where(s=>s.ItemId == id).ToList();
                return lsItems;
            }
            catch 
            {
                return new List<TbItemImage>();
            }
        }

    }
}   
