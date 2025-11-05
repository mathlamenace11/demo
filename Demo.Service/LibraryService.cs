using Demo.Entity;
using Demo.Repository;
using Shared;

namespace Demo.Service;

public class LibraryService : ILibraryService
{
    private readonly ILibraryRepository _libraryRepository;

    public LibraryService(ILibraryRepository libraryRepository)
    {
        _libraryRepository = libraryRepository;
    }

    public PageResponse<Library> GetAll(PageRequest pageRequest)
    {
        return _libraryRepository.GetAll(pageRequest); 
    }

    public Library GetOne(int id)
    {
        return _libraryRepository.GetOne(id);
    }

    public void Delete(int id)
    {
         _libraryRepository.Delete(id);
    }

    public Library Add(Library library)
    {
        return _libraryRepository.Add(library);
    }

    public Library Update(Library library)
    {
        return _libraryRepository.Update(library); 
    }
}
