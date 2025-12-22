namespace AutoEscola.Application.Dtos.Paginator
{
    public class ResponseOffSetPaginatorDto<T>
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalItems { get; init; }
        public int TotalPages { get; init; }
        public List<T> Data { get; init; }

    }
}
