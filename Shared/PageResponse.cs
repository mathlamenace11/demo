namespace Shared;
public class PageResponse<T>
{
    public int Index { get; set; }  
    public int Count { get; set; }
    public int TotalElements { get; set; }
    public IEnumerable<T> Results { get; set; }
}
