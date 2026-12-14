using System.Collections.Concurrent;
using System.Net;

namespace TrelloDotNet.Tests;

internal sealed class TestSnapshotHandler(HttpMessageHandler inner) : DelegatingHandler(inner)
{
    // Membership and Member Card queries fetch related data in multiple requests.
    // Let fixture deletes overlap each other, but never that multi-request read.
    private static readonly SemaphoreSlim AccountRead = new(1, 1);
    private const int DeleteSlots = 20;
    private static readonly SemaphoreSlim BoardDeletes = new(DeleteSlots, DeleteSlots);

    internal static async Task<T> WithStableBoardsAsync<T>(Func<Task<T>> read, CancellationToken cancellationToken)
    {
        // Only one reader may acquire the full set of permits at a time.
        await AccountRead.WaitAsync(cancellationToken);
        int acquired = 0;
        try
        {
            for (; acquired < DeleteSlots; acquired++)
            {
                await BoardDeletes.WaitAsync(cancellationToken);
            }

            return await read();
        }
        finally
        {
            if (acquired > 0)
            {
                BoardDeletes.Release(acquired);
            }

            AccountRead.Release();
        }
    }

    // Only filter and condition tests opt in. Each async test gets its own snapshot.
    // Different field selections and includes still make separate live requests.
    private static readonly AsyncLocal<ConcurrentDictionary<string, byte[]>?> Snapshot = new();

    internal static void BeginSnapshot() => Snapshot.Value = new();

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method == HttpMethod.Delete && request.RequestUri!.Segments is ["/", "1/", "boards/" or "organizations/", _])
        {
            await BoardDeletes.WaitAsync(cancellationToken);
            try
            {
                return await base.SendAsync(request, cancellationToken);
            }
            finally
            {
                BoardDeletes.Release();
            }
        }

        var snapshot = Snapshot.Value;
        if (snapshot == null)
        {
            return await base.SendAsync(request, cancellationToken);
        }

        if (request.Method != HttpMethod.Get)
        {
            // Condition tests change the Card between groups of assertions.
            snapshot.Clear();
            return await base.SendAsync(request, cancellationToken);
        }

        string url = request.RequestUri!.AbsoluteUri;
        if (snapshot.TryGetValue(url, out byte[]? body))
        {
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(body) };
        }

        HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            snapshot[url] = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }

        return response;
    }
}
