using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Data
{
    public abstract class AbstractFactory : IRepository
    {
        protected ReportDataEntities context = ContextFactory.GetContext();

        #region IRepository Members

        public abstract IQueryable<T> GetAll<T>() where T : class;

        public abstract IQueryable<T> FindBy<T>(Expression<Func<T, bool>> filter) where T : class;

        public abstract IQueryable<T> FindBy<T>(Expression<Func<T, bool>> filter, string include) where T : class;

        public abstract void Add<T>(T entity) where T : class;
        public abstract void Add<T>(IList<T> entity) where T : class;
        public abstract void Edit<T>(T entity) where T : class;

        public abstract void Delete<T>(T entity) where T : class;
        public abstract void Delete<T>(IList<T> entity) where T : class;

        public abstract ReportDataEntities GetContext();

        public void Dispose()
        {
            if (context != null)
            {
                context.Dispose();
                context = null;
            }
        }

        #endregion
    }
}
