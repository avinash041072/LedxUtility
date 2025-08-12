using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public abstract class AbstractAction
    {
        protected readonly IRepository context = new Repository();
    }
}
