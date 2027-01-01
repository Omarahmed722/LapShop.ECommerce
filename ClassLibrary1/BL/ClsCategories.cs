
namespace LapShop.BL
{
    public interface ICategories 
    {
        public List<TbCategory> GetALL();
        public TbCategory GetById(int? id);
        public bool Save(TbCategory Category);
        public bool Delete(int? id);

    }



    public class ClsCategories: ICategories
    {

        LapShopContext Context;
        public ClsCategories(LapShopContext context)
        {
            Context = context;
        }
        public List<TbCategory> GetALL()
        {
            try
            {
                var lstCategorys = Context.TbCategories.Where(s => s.CurrentState == 1).ToList();
                return lstCategorys;
            }
            catch
            {
                return new List<TbCategory>();
            }
        }
        public TbCategory GetById(int? id)
        {
            try
            {
                var lstCategorys = Context.TbCategories.FirstOrDefault(s => s.CategoryId == id && s.CurrentState == 1);
                return lstCategorys;
            }
            catch 
            {
                return new TbCategory();
            }
          
        }
        public bool Save(TbCategory Category)
        {
            try
            {

                if (Category.CategoryId == 0)
                {
                    Category.CreatedBy = "1";
                    Category.CreatedDate = DateTime.Now;
                    Context.TbCategories.Add(Category);
                }
                else
                {
                    // لو الكاتيجوري ب صفر اذا انت بتعمل ايديت لسا
                    Category.UpdatedBy = "1";
                    Category.UpdatedDate = DateTime.Now;
                    Context.Entry(Category).State = EntityState.Modified;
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
   
                var category = GetById(id);
                if (category == null)
                    return false;

                category.CurrentState = 0;
                Context.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
