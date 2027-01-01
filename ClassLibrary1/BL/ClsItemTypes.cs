
namespace LapShop.Models
{

    public interface IitemTypes
    {
        public List<TbItemType> GetALL();
        public TbItemType GetById(int? id);
        public bool Save(TbItemType Category);
        public bool Delete(int? id);

    }

    public class ClsItemTypes: IitemTypes
    {
        LapShopContext Context;
        public ClsItemTypes(LapShopContext context)
        {
            Context = context;
        }
        public List<TbItemType> GetALL()
        {
            try
            {
                var lsItemTypes = Context.TbItemTypes.Where(s => s.CurrentState == 1).ToList();
                return lsItemTypes;
            }
            catch
            {
                return new List<TbItemType>();
            }
        }
        public TbItemType GetById(int? id)
        {
            try
            {
                var lsItemTypes = Context.TbItemTypes.FirstOrDefault(s => s.ItemTypeId == id && s.CurrentState == 1);
                return lsItemTypes;
            }
            catch 
            {
                return new TbItemType();
            }
          
        }
        public bool Save(TbItemType itemType)
        {
            try
            {

                if (itemType.ItemTypeId == 0)
                {
                    itemType.CreatedBy = "1";
                    itemType.CreatedDate = DateTime.Now;
                    Context.TbItemTypes.Add(itemType);
                }
                else
                {
                    // لو الكاتيجوري ب صفر اذا انت بتعمل ايديت لسا
                    itemType.UpdatedBy = "1";
                    itemType.UpdatedDate = DateTime.Now;
                    Context.Entry(itemType).State = EntityState.Modified;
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

                var itemType = GetById(id);
                if (itemType == null)
                    return false;

                itemType.CurrentState = 1;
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
