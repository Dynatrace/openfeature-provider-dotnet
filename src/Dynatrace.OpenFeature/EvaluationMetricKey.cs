using System;

namespace Dynatrace.OpenFeature;

/// <summary>The (variant, reason, errorCode, timestampSec, version) bucket of one flag; typed so delimiters can't collide.</summary>
internal readonly struct EvaluationMetricKey : IEquatable<EvaluationMetricKey>
{
    public EvaluationMetricKey(string variant, string reason, string? errorCode, long timestampSec, string? version = null)
    {
        Variant = variant;
        Reason = reason;
        ErrorCode = errorCode;
        TimestampSec = timestampSec;
        Version = version;
    }

    public string Variant { get; }

    public string Reason { get; }

    public string? ErrorCode { get; }

    public long TimestampSec { get; }

    /// <summary>The flag's own version from evaluation metadata, or <c>null</c> if absent.</summary>
    public string? Version { get; }

    public bool Equals(EvaluationMetricKey other)
        => TimestampSec == other.TimestampSec
           && string.Equals(Variant, other.Variant, StringComparison.Ordinal)
           && string.Equals(Reason, other.Reason, StringComparison.Ordinal)
           && string.Equals(ErrorCode, other.ErrorCode, StringComparison.Ordinal)
           && string.Equals(Version, other.Version, StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is EvaluationMetricKey other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + (Variant?.GetHashCode() ?? 0);
            hash = (hash * 31) + (Reason?.GetHashCode() ?? 0);
            hash = (hash * 31) + (ErrorCode?.GetHashCode() ?? 0);
            hash = (hash * 31) + TimestampSec.GetHashCode();
            hash = (hash * 31) + (Version?.GetHashCode() ?? 0);
            return hash;
        }
    }

    public override string ToString()
        => $"EvaluationMetricKey{{Variant='{Variant}', Reason='{Reason}', ErrorCode='{ErrorCode}', TimestampSec={TimestampSec}, Version='{Version}'}}";
}
