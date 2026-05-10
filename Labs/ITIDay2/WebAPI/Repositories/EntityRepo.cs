
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

using WebAPI.Models;

namespace WebAPI.Repositories
{
    public interface IEntityRepo<T>
    {
        ICollection<T> GetAll(Func<IQueryable<T>, IQueryable<T>>? include = null);
        IQueryable<T> Query(Expression<Func<T, bool>>? Cond = null, Func<IQueryable<T>, IQueryable<T>>? include = null);
        T GetById(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IQueryable<T>>? include = null);
        T GetByName(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IQueryable<T>>? include = null);


        void Add(T Entity);
        void Update(T Entity);
        void Delete(int id);
    }



    public class EntityRepo<T> : IEntityRepo<T> where T : class
    {
        private readonly ITIDBContext dbContext;
        private readonly DbSet<T> DbSet;

        public EntityRepo(ITIDBContext _dbContext)
        {
            dbContext = _dbContext;
            DbSet = dbContext.Set<T>();
        }

        //===============================================

        public ICollection<T> GetAll(Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = DbSet;
             
            if (include != null)
                query = include(query);

            return query.ToList();
        }

        public IQueryable<T> Query(Expression<Func<T, bool>>? Cond = null, Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = DbSet;

            if (Cond != null)
                query = query.Where(Cond);

            if (include != null)
                query = include(query);

            return query;
        }

        public T GetById(Expression<Func<T, bool>> predicate,Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = DbSet;

            if (include != null)
                query = include(query);

            return query.FirstOrDefault(predicate)!;
        }

        public T GetByName(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            //Set.Find(id);
            IQueryable<T> query = DbSet;
            if (include != null)
                query = include(query);
            return query.FirstOrDefault(predicate)!;
        }


        public void Add(T Entity)
        {
            DbSet.Add(Entity);
        }

        public void Update(T Entity)
        {
            DbSet.Update(Entity);
        }

        public void Delete(int id)
        {
            DbSet.Remove(DbSet.Find(id)!);
        }

    }
}