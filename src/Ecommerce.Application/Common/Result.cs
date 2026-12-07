namespace Ecommerce.Application.Common;

public record Result<T>
{
    public bool IsSuccess { get; init; }
    public T? Data { get; init; }
    public string? Error { get; init; }
    public List<string> Errors { get; init; } = [];
    public int? StatusCode { get; init; }

    public static Result<T> Success(T data, string message = "Operation completed successfully.")
    {
        return new Result<T>
        {
            IsSuccess = true,
            Data = data,
            StatusCode = 200
        };
    }

    public static Result<T> Failure(string error, int statusCode = 400)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Error = error,
            StatusCode = statusCode
        };
    }

    public static Result<T> Failure(List<string> errors, int statusCode = 400)
    {
        return new Result<T>
        {
            IsSuccess = false,
            Error = errors.FirstOrDefault(),
            Errors = errors,
            StatusCode = statusCode
        };
    }

    public static Result<T> NotFound(string message = "Resource not found.")
    {
        return new Result<T>
        {
            IsSuccess = false,
            Error = message,
            StatusCode = 404
        };
    }

    public static Result<T> Unauthorized(string message = "Unauthorized.")
    {
        return new Result<T>
        {
            IsSuccess = false,
            Error = message,
            StatusCode = 401
        };
    }

    public static Result<T> Forbidden(string message = "Forbidden.")
    {
        return new Result<T>
        {
            IsSuccess = false,
            Error = message,
            StatusCode = 403
        };
    }

    public Result<TOut> Map<TOut>(Func<T, TOut> map)
    {
        if (IsSuccess && Data is not null)
            return Result<TOut>.Success(map(Data), Error ?? "Success");
        return Result<TOut>.Failure(Error ?? "Unknown error", StatusCode ?? 500);
    }
}
public record Result
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }
    public List<string> Errors { get; init; } = [];
    public int? StatusCode { get; init; }

    public static Result Success(string message = "Operation completed successfully.")
    {
        return new Result { IsSuccess = true, StatusCode = 200 };
    }

    public static Result Failure(string error, int statusCode = 400)
    {
        return new Result { IsSuccess = false, Error = error, StatusCode = statusCode };
    }

    public static Result Failure(List<string> errors, int statusCode = 400)
    {
        return new Result { IsSuccess = false, Error = errors.FirstOrDefault(), Errors = errors, StatusCode = statusCode };
    }

    public static Result NotFound(string message = "Resource not found.")
    {
        return new Result { IsSuccess = false, Error = message, StatusCode = 404 };
    }
}

public class PaginatedList<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;

    public static PaginatedList<T> Create(IReadOnlyList<T> items, int totalCount, int page, int pageSize)
    {
        return new PaginatedList<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }
}
