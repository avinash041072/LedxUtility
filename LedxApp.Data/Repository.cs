using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Data
{
    public class Repository : AbstractFactory
    {
        public Repository()
        {
            context.Configuration.ProxyCreationEnabled = true;
            context.Configuration.LazyLoadingEnabled = true;
        }

        #region IRepository Members

        public override IQueryable<T> GetAll<T>()
        {
            //RefreshAll();
            return context.Set<T>();
        }

        public override IQueryable<T> FindBy<T>(Expression<Func<T, bool>> filter)
        {
            RefreshAll();
            return context.Set<T>().Where(filter);
        }

        public override IQueryable<T> FindBy<T>(Expression<Func<T, bool>> filter, string include)
        {
            RefreshAll();
            return context.Set<T>().Where(filter).Include(include);
        }

        public override void Add<T>(T entity)
        {
            try
            {
                DbSet<T> _set = context.Set<T>();
                _set.Add(entity);
                context.SaveChanges();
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
        }

        public override void Add<T>(IList<T> entity)
        {
            try
            {
                DbSet<T> _set = context.Set<T>();
                _set.AddRange(entity);
                context.SaveChanges();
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
            catch(Exception ex)
            {
                string msg = ex.Message;
                throw;
            }
        }

        public override void Edit<T>(T entity)
        {
            try
            {
                DbSet<T> _set = context.Set<T>();
                _set.Attach(entity);
                context.Entry(entity).State = EntityState.Modified;
                context.SaveChanges();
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
            catch
            {
                throw;
            }
        }

        public override void Delete<T>(T entity)
        {
            try
            {
                DbSet<T> _set = context.Set<T>();
                var entry = context.Entry(entity);
                if (entry != null)
                {
                    entry.State = EntityState.Deleted;
                }
                else
                {
                    _set.Attach(entity);
                }
                context.Entry(entity).State = EntityState.Deleted;
                context.SaveChanges();
            }
            catch
            {
                throw;
            }
        }
        public override void Delete<T>(IList<T> entity)
        {
            try
            {
                //RefreshAll();

                DbSet<T> _set = context.Set<T>();
                _set.RemoveRange(entity);
                context.SaveChanges();
            }
            catch
            {
                throw;
            }
        }

        public override ReportDataEntities GetContext()
        {
            return context;
        }

        public void RefreshAll()
        {
            foreach (var entity in context.ChangeTracker.Entries())
            {
                if (entity.State == EntityState.Added)
                {
                    entity.State = EntityState.Deleted;
                }
                entity.Reload();
            }
        }
        #endregion
    }
}
