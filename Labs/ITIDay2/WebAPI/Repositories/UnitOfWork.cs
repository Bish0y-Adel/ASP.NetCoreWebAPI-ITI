using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using System.Net;

using WebAPI.Models;

namespace WebAPI.Repositories
{
    public interface IUnitOfWork
    {
        //refrences to repos
        EntityRepo<Student> StudentRepo { get; }
        EntityRepo<Department> CategoryRepo { get; }
        

        int SaveChanges();
        IDbContextTransaction BeginTransaction();
    }

    public class UnitOfWork : IUnitOfWork
    {
        ITIDBContext dbContext;

        public EntityRepo<Student> StudentRepo { get; }
        public EntityRepo<Department> CategoryRepo { get; }
       



        public UnitOfWork(ITIDBContext _dbContext)
        {
            dbContext = _dbContext;
            StudentRepo = new EntityRepo<Student>(dbContext);
            CategoryRepo = new EntityRepo<Department>(dbContext);
        }
        public int SaveChanges()
        {
            return dbContext.SaveChanges();
        }

        public IDbContextTransaction BeginTransaction()
        {
            return dbContext.Database.BeginTransaction();
        }
    }
}
