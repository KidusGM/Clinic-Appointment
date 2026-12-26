namespace ClinicAppointment.Api.Common;

public record Error(string Code, int Status, string Message);

public class Result<T>
{
    public T? Value { get; private init; }
    public Error? Error { get; private init; }
    public bool IsSuccess => Error is null;
    public static Result<T> Ok(T value) => new() { Value = value };
    public static Result<T> Fail(Error error) => new() { Error = error };
}

public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int Limit);
