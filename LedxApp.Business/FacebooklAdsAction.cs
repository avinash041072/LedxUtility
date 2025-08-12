using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public class FacebooklAdsAction : AbstractAction
    {


        public FB_Master_Data GetFB_Master_DatabyId(int Id)
        {
            FB_Master_Data objRegisteredUser = null;
            try
            {
                objRegisteredUser = context.GetAll<FB_Master_Data>().Where(x => x.ID.Equals(Id)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objRegisteredUser;
        }


        public bool UpdateFB_Master_Data(FB_Master_Data obj)
        {
            bool flag = false;
            try
            {
                context.Edit<FB_Master_Data>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }


        public List<FB_Master_Data> GetAllFB_Master_DataForAddinLead(int recordtaken)
        {
            #region Business Logic
            List<FB_Master_Data> lstFB_Master_DataData = null;
            try
            {
                int Recordcount = context.GetAll<FB_Master_Data>().Where(x => x.StatusCurrent == "BitrixLeadid is update").Count();

                if (Recordcount > recordtaken)
                {
                    lstFB_Master_DataData = context.GetAll<FB_Master_Data>().Where(x => x.StatusCurrent == "BitrixLeadid is update").Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstFB_Master_DataData = context.GetAll<FB_Master_Data>().Where(x => x.StatusCurrent == "BitrixLeadid is update").ToList();
                }
            }
            catch
            {
            }
            return lstFB_Master_DataData;
            #endregion

        }

    }
}
