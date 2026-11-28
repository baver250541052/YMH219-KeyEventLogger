namespace YMH219.KeyEventLogger;

internal sealed record KeyEventRecord(DateTimeOffset Time, string KeyName)
{
    public override string ToString() => $"{Time:HH:mm:ss.fff}    {KeyName}";
}

internal sealed class KeyLoggerSession
{
    private readonly List<KeyEventRecord> _events = [];

    public bool IsRecording { get; private set; }
    public IReadOnlyList<KeyEventRecord> Events => _events;

    public void Start() => IsRecording = true;
    public void Stop() => IsRecording = false;

    public KeyEventRecord? Record(Keys key)
    {
        if (!IsRecording)
            return null;

        var entry = new KeyEventRecord(DateTimeOffset.Now, key.ToString());
        _events.Add(entry);
        return entry;
    }

    public void Clear() => _events.Clear();
}
