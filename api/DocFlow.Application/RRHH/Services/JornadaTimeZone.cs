namespace DocFlow.Application.RRHH.Services;

/// <summary>
/// Centralizes the UTC → Chile local time conversion for jornada compliance calculations.
/// Resolves the Chile timezone cross-platform: tries the IANA id first (Linux/macOS with ICU/tzdata),
/// and falls back to the Windows id when running on images without ICU data.
/// </summary>
public static class JornadaTimeZone
{
    /// <summary>IANA id for Chile. Covers both CLT (UTC-4) and CLST (UTC-3, DST).</summary>
    public const string IanaId = "America/Santiago";

    /// <summary>Windows timezone id for Chile (fallback on images without ICU/tzdata).</summary>
    private const string WindowsId = "Pacific SA Standard Time";

    private static readonly TimeZoneInfo _tz = ResolveTimeZone();

    private static TimeZoneInfo ResolveTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(IanaId);
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(WindowsId);
        }
    }

    /// <summary>
    /// Converts a UTC <see cref="DateTime"/> to Chile local time.
    /// </summary>
    public static DateTime ConvertToLocal(DateTime utc)
    {
        if (utc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("DateTime must be UTC.", nameof(utc));

        return TimeZoneInfo.ConvertTimeFromUtc(utc, _tz);
    }

    /// <summary>
    /// Converts a UTC <see cref="DateTime"/> directly to a Chile local <see cref="TimeOnly"/>.
    /// </summary>
    public static TimeOnly ToLocalTimeOnly(DateTime utc)
        => TimeOnly.FromDateTime(ConvertToLocal(utc));

    /// <summary>
    /// Returns today's date in Chile local time (not UTC).
    /// </summary>
    public static DateOnly Today()
        => DateOnly.FromDateTime(ConvertToLocal(DateTime.UtcNow));
}
