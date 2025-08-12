using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Data
{
    public class ContextFactory
    {
        private static ReportDataEntities _context = null;
        public static ReportDataEntities GetContext()
        {
            return _context ?? (_context = new ReportDataEntities());
        }
    }
}
