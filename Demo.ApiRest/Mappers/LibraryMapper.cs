using Demo.DTO;
using Demo.Entity;
using Shared;

namespace Demo.ApiRest.Mappers;

public static class LibraryMapper
{
    public static PageResponse<LibraryDto> ToDto(this PageResponse<Library> pageLibraries)
    {
        return new PageResponse<LibraryDto>()
        {
            Count = pageLibraries.Count,
            Index = pageLibraries.Index,
            TotalElements = pageLibraries.TotalElements,
            Results = pageLibraries.Results.ToDto()
        }; 
    }


    public static IEnumerable<LibraryDto> ToDto(this IEnumerable<Library> libraries)
    {
        return libraries.Select(ToDto);
    }

    public static LibraryDto ToDto(this Library library)
    {
        return new LibraryDto()
        {
            Id = library.Id,
            Name = library.Name
        };
    }

    public static IEnumerable<Library> ToEntity(this IEnumerable<LibraryDto> libraries)
    {
        return libraries.Select(ToEntity);
    }

    public static Library ToEntity(this LibraryDto library)
    {
        return new Library()
        {
            Id = library.Id,
            Name = library.Name
        };
    }


}
