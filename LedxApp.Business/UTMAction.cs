using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public class UTMAction : AbstractAction
    {
        public List<sp_GetUTMList_Result> GetUTMList(int page, int pageSize, string search)
        {
            #region business logic
            try
            {
                return context.GetContext().sp_GetUTMList(page, pageSize, search,"","").ToList();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        throw new System.Data.Entity.Validation.DbEntityValidationException(string.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage));
                    }
                }
                throw;
            }
            catch (Exception exception)
            {

                while (exception.InnerException != null)
                {
                    exception = exception.InnerException;

                }
                throw;
            }
            #endregion
        }


        public UTMMaster GetUTMMasterById(int Id)
        {
            UTMMaster objUTMMaster = null;
            try
            {
                objUTMMaster = context.GetAll<UTMMaster>().Where(x => x.Id.Equals(Id)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objUTMMaster;
        }
        public bool AddUTMMaster(UTMMaster obj)
        {
            bool flag = false;
            #region business logic
            try
            {
                context.Add<UTMMaster>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                // string abc = ex.Message;
                throw;
            }
            return flag;
            #endregion
        }

        public bool UpdateUTMMaster(UTMMaster obj)
        {
            bool flag = false;
            try
            {
                context.Edit<UTMMaster>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public int  CurrentDayAddUTMMaster()
        {
           
            int  totalRecord = 0;
            #region business logic
            // DateTime cdate = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy"));
            DateTime cdate = DateTime.Now.AddDays(-1);
            DateTime edate = DateTime.Now.AddDays(1);
            try
            {
                //totalRecord = context.GetContext().UTMMasters.Where(x => x.Id.Equals(10)).Count();
               
                totalRecord = context.GetContext().UTMMasters.Where(x => x.CreatedDate > cdate
                                                                && x.CreatedDate < edate).Count();
                //if (totalRecord==0)
                //{
                    totalRecord = totalRecord+1;
                //}

            }
            catch (Exception ex)
            {
                // string abc = ex.Message;
                throw;
            }
            return totalRecord;
            #endregion
        }


        public IList<string> GetContaincategories(string prefix)
        {
            #region business logic

            IList<string> listcategory = null;

            try
            {

                listcategory = context.GetContext().UTMMasters.Where(x => x.UTMCategory.Contains(prefix)).Select(y=>y.UTMCategory).Distinct().ToList();


                //var category = (from categoryName in context.GetContext().UTMMasters
                //                where categoryName.UTMCategory.StartsWith(prefix)
                //                select new
                //                {
                //                    label = categoryName.UTMCategory,
                //                    val = categoryName.Id
                //                });



            }
            catch
            {
                throw;
            }

            return listcategory;
            #endregion
        }


        public UTMMaster GetUTMMasterByUtmid(string BitlyRNo)
        {
            UTMMaster objUTMMaster = null;
            try
            {
                objUTMMaster = context.GetAll<UTMMaster>().Where(x => x.BitlyRandomNo.Equals(BitlyRNo)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objUTMMaster;
        }


        

        public int CheckBitlyRandomnoExitsOrNot(string BitlyRandomno)
        {
            //UTMMaster objUTMMaster = null;
            int recordcount = 0;
            try
            {
                recordcount = context.GetAll<UTMMaster>().Where(x => x.BitlyRandomNo.Equals(BitlyRandomno.Trim())).Count();
               

            }
            catch
            {
                throw;
            }
            return recordcount;
        }

    }
}
