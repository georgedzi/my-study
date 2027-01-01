using System.Diagnostics.CodeAnalysis;

namespace TechKnowledgeTester.Business.Results;

/// <summary>
/// The value of an operation, or why it failed. An operation with no value returns a nullable <see cref="Results.Failure"/> instead.
/// </summary>
public sealed class Result<T>
{
    private readonly T? _value;

    private Result(T? value, Failure? failure)
    {
        _value = value;
        Failure = failure;
    }

    [MemberNotNullWhen(false, nameof(Failure))]
    public bool IsSuccess => Failure is null;

    public Failure? Failure { get; }

    public T Value => IsSuccess ? _value! : throw new InvalidOperationException($"There is no value: {Failure.Message}");

    public static implicit operator Result<T>(T value) => Success(value);

    public static implicit operator Result<T>(Failure failure) => new(default, failure);

    /// <summary>For interface types, which C# does not convert implicitly.</summary>
    public static Result<T> Success(T value) => new(value, null);
}
