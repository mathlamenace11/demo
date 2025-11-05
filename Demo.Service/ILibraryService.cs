using Demo.Entity;
using Shared;

namespace Demo.Service;
public interface ILibraryService
{
    PageResponse<Library> GetAll(PageRequest pageRequest);

    Library GetOne(int id);

    void Delete(int id);

    Library Add(Library library);

    Library Update(Library library);
}
