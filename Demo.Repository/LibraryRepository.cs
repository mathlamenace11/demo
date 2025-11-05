using Demo.Bdd;
using Demo.Entity;
using Shared;

namespace Demo.Repository;

public class LibraryRepository : ILibraryRepository
{
    private readonly ApplicationDbContext _dbContext;

    public LibraryRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public PageResponse<Library> GetAll(PageRequest pageRequest)
    {
        var results = _dbContext.Libraries
            .Skip(pageRequest.Index * pageRequest.Count)
            .Take(pageRequest.Count).ToList();
        return new PageResponse<Library>()
        {
            Index = pageRequest.Index,
            Count = pageRequest.Count,
            Results = results,
            TotalElements = _dbContext.Libraries.Count()
        };
    }

    public Library GetOne(int id)
    {
        return _dbContext.Libraries.Single(lib => lib.Id == id); 
    }

    public void Delete(int id)
    {
        var entityToDelete = new Library() {Id = id};
        _dbContext.Remove(entityToDelete);
        _dbContext.SaveChanges();
    }

    public Library Add(Library library)
    {
        _dbContext.Libraries.Add(library);
        _dbContext.SaveChanges(); 
        return library;
    }

    public Library Update(Library library)
    {
        _dbContext.Update(library);
        _dbContext.SaveChanges();
        return library;
    }
}
