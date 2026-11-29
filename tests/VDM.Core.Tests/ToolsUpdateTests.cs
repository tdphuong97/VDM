using VDM.Core.Host;

namespace VDM.Core.Tests;

public sealed class ToolsUpdateTests
{
    static readonly DateTimeOffset Now = new(2026, 11, 29, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Never_checked_means_check_now() =>
        Assert.True(AppHost.ToolsCheckDue(true, null, Now));

    [Theory]
    [InlineData(1)]      // yesterday: the old 7-day rule would have skipped this
    [InlineData(3)]
    [InlineData(30)]
    public void Checks_on_every_start_after_a_day_or_more(int daysAgo) =>
        Assert.True(AppHost.ToolsCheckDue(true, Now.AddDays(-daysAgo), Now));

    [Fact]
    public void Checks_when_the_last_check_was_an_hour_ago() =>
        Assert.True(AppHost.ToolsCheckDue(true, Now.AddHours(-1), Now));

    [Fact]
    public void Skips_a_restart_right_after_a_check() =>
        Assert.False(AppHost.ToolsCheckDue(true, Now.AddMinutes(-5), Now));

    [Fact]
    public void Never_checks_when_the_setting_is_off() =>
        Assert.False(AppHost.ToolsCheckDue(false, null, Now));
}
