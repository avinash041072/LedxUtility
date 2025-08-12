using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace LedxApp.Data
{
    public interface IRepository
    {
        //Collection Methods
        IQueryable<T> GetAll<T>() where T : class;
        IQueryable<T> FindBy<T>(Expression<Func<T, bool>> filter) where T : class;
        IQueryable<T> FindBy<T>(Expression<Func<T, bool>> filter, string include) where T : class;

        //CRUD Methods
        void Add<T>(T entity) where T : class;
        void Add<T>(IList<T> entity) where T : class;
        void Edit<T>(T entity) where T : class;
        void Delete<T>(T entity) where T : class;
        void Delete<T>(IList<T> entity) where T : class;

        ReportDataEntities GetContext();

        void Dispose();

    }
}
