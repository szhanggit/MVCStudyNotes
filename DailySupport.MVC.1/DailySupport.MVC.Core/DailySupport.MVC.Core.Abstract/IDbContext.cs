using System;
using System.Data.Entity;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract
{
    public interface IDbContext : IDisposable
    {
        IDbSet<TEntity> Set<TEntity>() where TEntity : class;
        int SaveChanges();
    }
}
