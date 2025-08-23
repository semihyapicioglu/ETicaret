using ETicaret.Models.Entities;
using Microsoft.EntityFrameworkCore;

public class Repository<T> : IRepository<T> where T : class, IEntity
{
    private readonly EticaretContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(EticaretContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
        _context.SaveChanges();
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
        _context.SaveChanges();
    }

    public T GetById(int id)
    {
        return _dbSet.Where(x => x.Id == id).First();
    }

    public IEnumerable<T> GetAll()
    {
        return _dbSet.ToList();
    }
}