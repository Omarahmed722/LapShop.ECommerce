
namespace LapShop.ModelVM
{
    public class VmHomePage
    {
        public VmHomePage()
        {
            LsAllItem = new List<VwItem>();
            LsRecommendedProduct = new List<VwItem>();
            LsNewItems = new List<VwItem>();
            LsFreeDelivry = new List<VwItem>();
            LsCategories = new List<TbCategory>();
        }

        public List<VwItem>? LsAllItem { get; set; }
        public List<VwItem>? LsRecommendedProduct { get; set; }
        public List<VwItem>? LsNewItems { get; set; }
        public List<VwItem>? LsFreeDelivry { get; set; }
        public List<TbCategory>? LsCategories { get; set; }
        public TbSettings TbSettings { get; set; }

    }
}
