using DocFlow.Application.RRHH.Services;
using FluentAssertions;
using Xunit;

namespace DocFlow.Application.Tests.RRHH.Services;

/// <summary>
/// Verifies that the centralized timezone helper converts UTC → Chile local time correctly.
/// Chile Standard Time is UTC-4; Chile Summer Time (DST) is UTC-3.
/// 2026-07-01 is Chilean winter → UTC-4 (no DST).
/// </summary>
public class JornadaTimeZoneTests
{
    [Fact]
    public void ConvertToLocal_WinterUTC_Subtracts_4Hours()
    {
        // 2026-07-01 12:00 UTC → 2026-07-01 08:00 Chile (UTC-4, winter)
        var utc = new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc);

        var local = JornadaTimeZone.ConvertToLocal(utc);

        local.Hour.Should().Be(8);
        local.Minute.Should().Be(0);
    }

    [Fact]
    public void ConvertToLocal_SummerUTC_Subtracts_3Hours()
    {
        // 2026-01-01 12:00 UTC → 2026-01-01 09:00 Chile (UTC-3, summer / DST)
        var utc = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        var local = JornadaTimeZone.ConvertToLocal(utc);

        local.Hour.Should().Be(9);
        local.Minute.Should().Be(0);
    }

    [Fact]
    public void ConvertToLocalTimeOnly_Returns_Correct_TimeOnly()
    {
        // 2026-07-01 16:00 UTC → 12:00 Chile local (winter UTC-4)
        var utc = new DateTime(2026, 7, 1, 16, 0, 0, DateTimeKind.Utc);

        var timeOnly = JornadaTimeZone.ToLocalTimeOnly(utc);

        timeOnly.Hour.Should().Be(12);
        timeOnly.Minute.Should().Be(0);
    }

    // ── Fix C: Today() returns Chile-local DateOnly ───────────────────────────

    [Fact]
    public void Today_Returns_Chile_Local_DateOnly()
    {
        // Today() must match DateOnly.FromDateTime(ConvertToLocal(UtcNow)) — always deterministic
        // because both calls execute within the same test invocation (no midnight crossover possible).
        var expected = DateOnly.FromDateTime(JornadaTimeZone.ConvertToLocal(DateTime.UtcNow));

        var actual = JornadaTimeZone.Today();

        actual.Should().Be(expected);
    }
}
