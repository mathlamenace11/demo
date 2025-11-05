using Demo.Entity;
using Shared;

namespace Demo.Repository;
public interface ILibraryRepository
{
    PageResponse<Library> GetAll(PageRequest pageRequest);

    Library GetOne(int id);

    void Delete(int id);

    Library Add(Library library);

    Library Update(Library library);
}
