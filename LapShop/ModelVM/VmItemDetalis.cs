
namespace LapShop.ModelVM
{
    public class VmItemDetalis
    {
        public VmItemDetalis()
        {
            Item = new VwItem();
            LsItemImages = new List<TbItemImage>();
            LsRecommendedItem = new List<VwItem>();
        }
        public VwItem Item { get; set; }
        public List<TbItemImage> LsItemImages { get; set; }
        public List<VwItem> LsRecommendedItem { get; set; }
    }
}
