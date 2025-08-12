using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public class WinServiceAction : AbstractAction
    {
        /// <summary>
        /// this method use for Get all Win Service config
        /// </summary>
        /// <returns></returns>
        public IList<WinServiceConfig> GetAllWinServiceConfig()
        {
            IList<WinServiceConfig> winServiceConfigList = null;
            try
            {
                winServiceConfigList = context.GetAll<WinServiceConfig>().Where(x => x.ExecutionTime.Value <= DateTime.Now).ToList();
            }
            catch
            {
                throw;
            }
            return winServiceConfigList;
        }

        //<summary>
        //This method is used to update windows service configuration
        //</summary>
        //<param name="objwinServiceConfig"></param>
        //<returns></returns>
        public bool UpdateAllWinServiceConfig(WinServiceConfig objwinServiceConfig)
        {
            bool isActionComplete = false;
            try
            {
                context.Edit<WinServiceConfig>(objwinServiceConfig);
                isActionComplete = true;
            }
            catch
            {
                throw;
            }
            return isActionComplete;
        }

    }
}
