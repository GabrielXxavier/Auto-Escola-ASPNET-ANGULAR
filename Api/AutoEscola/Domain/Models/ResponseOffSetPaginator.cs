namespace AutoEscola.Domain.Models
{
    public class ResponseOffSetPaginator<T>
    {
        public int TotalItemsCount { get; init; }
        public List<T> Data { get; init; }

    }
}
