using ZooDatabase.Data;
using Xunit;

namespace ZooDatabase.Tests;

// Repeated wrong passwords lock that username for a while (audit ZOO-04).
public class LoginThrottleTests
{
    private DateTime _now = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
    private LoginThrottle Make() => new(() => _now);

    [Fact]
    public void Locks_after_five_wrong_passwords()
    {
        var t = Make();
        for (var i = 0; i < 4; i++) t.Failed("keeper1");
        Assert.False(t.IsLocked("keeper1"));
        t.Failed("keeper1");
        Assert.True(t.IsLocked("keeper1"));
    }

    [Fact]
    public void Unlocks_after_fifteen_minutes()
    {
        var t = Make();
        for (var i = 0; i < 5; i++) t.Failed("keeper1");
        _now = _now.AddMinutes(14);
        Assert.True(t.IsLocked("keeper1"));
        _now = _now.AddMinutes(1);
        Assert.False(t.IsLocked("keeper1"));
    }

    [Fact]
    public void Usernames_are_matched_without_case_or_spaces()
    {
        var t = Make();
        for (var i = 0; i < 5; i++) t.Failed(i % 2 == 0 ? "Keeper1" : " keeper1 ");
        Assert.True(t.IsLocked("KEEPER1"));
    }

    [Fact]
    public void A_good_login_clears_the_count()
    {
        var t = Make();
        for (var i = 0; i < 4; i++) t.Failed("keeper1");
        t.Succeeded("keeper1");
        t.Failed("keeper1");
        Assert.False(t.IsLocked("keeper1"));
    }

    [Fact]
    public void Other_users_are_not_affected()
    {
        var t = Make();
        for (var i = 0; i < 5; i++) t.Failed("keeper1");
        Assert.False(t.IsLocked("vet2"));
    }
}
