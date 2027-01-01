
namespace LapShop.Models
{

    public interface IOs
    {
        public List<TbO> GetALL();
        public TbO GetById(int? id);
        public bool Save(TbO Category);
        public bool Delete(int? id);

    }

    public class ClsOs: IOs 
    {
        LapShopContext Context;
        public ClsOs(LapShopContext context)
        {
            Context = context;
        }

        public List<TbO> GetALL()
        {
            try
            {
                var lsOs = Context.TbOs.Where(a => a.CurrentState == 1).ToList();
                return lsOs;
            }
            catch
            {
                return new List<TbO>();
            }
        }

        public TbO GetById(int? id)
        {
            try
            {
                var os = Context.TbOs.FirstOrDefault(a => a.OsId == id && a.CurrentState == 1);
                return os;
            }
            catch
            {
                return new TbO();
            }
        }

        public bool Save(TbO os)
        {
            try
            {
                if (os.OsId == 0)
                {
                    os.CreatedBy = "1";
                    os.CreatedDate = DateTime.Now;
                    Context.TbOs.Add(os);
                }
                else
                {
                    os.UpdatedBy = "1";
                    os.UpdatedDate = DateTime.Now;
                    Context.Entry(os).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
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
            try
            {
                var os = GetById(id);
                os.CurrentState = 0;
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
