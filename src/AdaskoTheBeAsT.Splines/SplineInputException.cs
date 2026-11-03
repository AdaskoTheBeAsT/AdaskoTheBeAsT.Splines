using System;

namespace AdaskoTheBeAsT.Splines;

public sealed class SplineInputException : Exception
{
    public SplineInputException()
        : this(SplineErrorCode.InvalidFormat)
    {
    }

    public SplineInputException(string message)
        : base(message)
    {
        Code = SplineErrorCode.InvalidFormat;
    }

    public SplineInputException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
        Code = SplineErrorCode.InvalidFormat;
    }

    public SplineInputException(SplineErrorCode code)
        : base(GetDefaultMessage(code))
    {
        Code = code;
    }

    public SplineInputException(
        SplineErrorCode code,
        string message)
        : base(message ?? GetDefaultMessage(code))
    {
        Code = code;
    }

    public SplineInputException(
        SplineErrorCode code,
        string message,
        Exception innerException)
        : base(message ?? GetDefaultMessage(code), innerException)
    {
        Code = code;
    }

    public SplineErrorCode Code { get; }

    public static string GetDefaultMessage(SplineErrorCode code) =>
        code switch
        {
            SplineErrorCode.EmptyInput => "Spline requires at least 1 point",
            SplineErrorCode.InvalidFormat => "Invalid spline input format",
            SplineErrorCode.NonFinite => "Spline points must be finite numbers",
            SplineErrorCode.NonIncreasingX =>
                "Spline x values must be strictly increasing (duplicate x values are not supported)",
            _ => "Invalid spline input format",
        };
}
