using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace TechKnowledgeTester.Tests.Integration.TestApp;

/// <summary>Keeps what the app logs. The levels in appsettings.json apply here as they do to the console.</summary>
public sealed class CapturedLogs : ILoggerProvider, ISupportExternalScope
{
    private static readonly TimeSpan _waitLimit = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan _pollInterval = TimeSpan.FromMilliseconds(20);

    private readonly ConcurrentQueue<CapturedLogEntry> _entries = new();
    private IExternalScopeProvider _scopes = new LoggerExternalScopeProvider();

    public IReadOnlyList<CapturedLogEntry> Entries => [.. _entries];

    public IReadOnlyList<CapturedLogEntry> ForTrace(string traceId) => [.. _entries.Where(entry => entry.TraceId == traceId)];

    /// <summary>A request is logged after its response is sent, so the entry can arrive slightly later.</summary>
    public async Task<CapturedLogEntry> WaitForAsync(Func<CapturedLogEntry, bool> isMatch, CancellationToken cancellationToken)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(_waitLimit);
        while (true)
        {
            if (_entries.FirstOrDefault(isMatch) is { } entry)
            {
                return entry;
            }

            await Task.Delay(_pollInterval, limit.Token);
        }
    }

    public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);

    public void SetScopeProvider(IExternalScopeProvider scopeProvider) => _scopes = scopeProvider;

    public void Dispose()
    {
        // The entries stay readable after the app has stopped.
    }

    private static void AddValues(object? state, Dictionary<string, object?> values)
    {
        foreach (var (key, value) in state as IEnumerable<KeyValuePair<string, object?>> ?? [])
        {
            values[key] = value;
        }
    }

    private sealed class Logger(CapturedLogs owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => owner._scopes.Push(state);

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var values = new Dictionary<string, object?>();
            AddValues(state, values);
            var scopes = new Dictionary<string, object?>();
            owner._scopes.ForEachScope(AddValues, scopes);
            owner._entries.Enqueue(new CapturedLogEntry(category, logLevel, formatter(state, exception), values, scopes, exception));
        }
    }
}
