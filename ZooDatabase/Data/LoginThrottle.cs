using System.Collections.Concurrent;

namespace ZooDatabase.Data;

// Stops password guessing: after 5 wrong passwords in a row, that username can't sign in for 15 minutes.
// Kept in memory, so it resets when the site restarts. One shared copy (registered in Program.cs).
public class LoginThrottle
{
    public const int MaxFails = 5;
    public static readonly TimeSpan LockTime = TimeSpan.FromMinutes(15);

    private readonly Func<DateTime> _now;
    private readonly ConcurrentDictionary<string, (int Fails, DateTime LockedUntil)> _users = new();

    public LoginThrottle() : this(() => DateTime.UtcNow) { }
    public LoginThrottle(Func<DateTime> now) { _now = now; }

    private static string Key(string username) => username.Trim().ToLowerInvariant();

    public bool IsLocked(string username) =>
        _users.TryGetValue(Key(username), out var u) && u.LockedUntil > _now();

    public void Failed(string username) =>
        _users.AddOrUpdate(Key(username),
            _ => (1, DateTime.MinValue),
            (_, u) =>
            {
                // A lock that has run out starts a fresh count
                var fails = u.LockedUntil != DateTime.MinValue && u.LockedUntil <= _now() ? 1 : u.Fails + 1;
                return (fails, fails >= MaxFails ? _now() + LockTime : DateTime.MinValue);
            });

    public void Succeeded(string username) => _users.TryRemove(Key(username), out _);
}
