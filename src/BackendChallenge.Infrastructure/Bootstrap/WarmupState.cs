namespace BackendChallenge.Infrastructure.Bootstrap;

public sealed class WarmupState
{
    private readonly object _sync = new();

    public bool IsReady { get; private set; }
    public string? FailureReason { get; private set; }
    public int LoadedUsersCount { get; private set; }
    public DateTimeOffset? CompletedAtUtc { get; private set; }

    public void MarkReady(int loadedUsersCount)
    {
        lock (_sync)
        {
            IsReady = true;
            FailureReason = null;
            LoadedUsersCount = loadedUsersCount;
            CompletedAtUtc = DateTimeOffset.UtcNow;
        }
    }

    public void MarkFailed(string reason)
    {
        lock (_sync)
        {
            IsReady = false;
            FailureReason = reason;
            CompletedAtUtc = DateTimeOffset.UtcNow;
        }
    }
}
