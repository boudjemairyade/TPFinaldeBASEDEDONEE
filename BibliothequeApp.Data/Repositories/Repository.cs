using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Data.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly BibliothequeContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(BibliothequeContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual T? GetById(int id)
    {
        return _dbSet.Find(id);
    }

    public virtual IEnumerable<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
    {
        return _dbSet.Where(predicate).ToList();
    }

    public virtual T Add(T entity)
    {
        _dbSet.Add(entity);
        return entity;
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual void SaveChanges()
    {
        _context.SaveChanges();
    }
}

