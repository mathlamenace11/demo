using Demo.Entity;
using Shared;

namespace Demo.Service;

public class FakeLibraryService : ILibraryService
{
    private List<Library> _libraries = new List<Library>()
    {
        new Library() { Id = 1,Name = "Lib1", /*Address = "122"*/},
        new Library() { Id = 2, Name = "Lib2"},
    };

    public PageResponse<Library> GetAll(PageRequest pageRequest)
    {
        var result = _libraries
            .Skip(pageRequest.Index * pageRequest.Count)
            .Take(pageRequest.Count);

        return new PageResponse<Library>()
        {
            Count = pageRequest.Count,
            Index = pageRequest.Index,
            TotalElements = _libraries.Count,
            Results = result
        }; 
    }

    public Library GetOne(int id)
    {
        return _libraries.Single(lib => lib.Id == id);
    }

    public void Delete(int id)
    {
        _libraries.Remove(GetOne(id)); 
    }

    public Library Add(Library library)
    {
        _libraries.Add(library);
        return library;
    }

    public Library Update(Library library)
    {
        var indexToUpdate = _libraries.FindIndex(lib => lib.Id == library.Id);
        _libraries[indexToUpdate] = library;
        return library;
    }
}
