using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Noteix.Core;
namespace Noteix.Core.Tests;
public sealed class SessionStoreTests
{
    private static SessionState State(string text = "original") => new(1, DateTimeOffset.UtcNow, false, 0,
        [new(Guid.NewGuid().ToString("N"), null, text, "", TextEncoding.Utf8, TextEncoding.Utf8, null, false)], [], 900, 700);
    [Fact] public async Task AtomicStoreRoundTripsUnicodeAndFallsBackToBackup()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-session-" + Guid.NewGuid());
        try
        {
            string path;
            using (var store = new SessionStore(root))
            {
                path = store.CurrentPath; await store.SaveAsync(State("Zażółć 😀")); await store.SaveAsync(State("newer"));
                Assert.Equal("newer", Assert.Single(SessionStore.Read(path)!.Documents).Text);
                File.WriteAllText(path, "broken");
            }
            using var other = new SessionStore(root); var candidate = Assert.Single(other.Candidates()); Assert.True(candidate.FromBackup); Assert.Equal("Zażółć 😀", Assert.Single(candidate.State.Documents).Text);
        }
        finally { Directory.Delete(root, true); }
    }
    [Fact] public async Task ActiveInstancesNeverOfferEachOthersCheckpoints()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-session-" + Guid.NewGuid());
        try
        {
            using var first = new SessionStore(root); using var second = new SessionStore(root); await first.SaveAsync(State()); await second.SaveAsync(State());
            Assert.Empty(first.Candidates()); Assert.Empty(second.Candidates());
        }
        finally { Directory.Delete(root, true); }
    }
    [Fact] public async Task ChecksumAndUnsupportedVersionAreRejected()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-session-" + Guid.NewGuid());
        try
        {
            using var store = new SessionStore(root); await store.SaveAsync(State());
            File.WriteAllText(store.CurrentPath, File.ReadAllText(store.CurrentPath).Replace("original", "tampered")); Assert.Null(SessionStore.Read(store.CurrentPath));
            await store.SaveAsync(State() with { Version = 99 }); Assert.Null(SessionStore.Read(store.CurrentPath));
        }
        finally { Directory.Delete(root, true); }
    }
    [Fact] public async Task ConsumedCheckpointIsArchivedWithoutAffectingAnotherInstance()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-session-" + Guid.NewGuid());
        try
        {
            using (var first = new SessionStore(root)) await first.SaveAsync(State());
            using var second = new SessionStore(root); var candidate = Assert.Single(second.Candidates()); second.Archive(candidate); Assert.Empty(second.Candidates()); Assert.Single(Directory.GetFiles(Path.Combine(root, "archive"), "*.json"));
        }
        finally { Directory.Delete(root, true); }
    }
    [Fact] public async Task ConcurrentWritesRemainValidAndLeaveNoTemporaryFile()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-session-" + Guid.NewGuid());
        try
        {
            using var store = new SessionStore(root); await Task.WhenAll(Enumerable.Range(0, 12).Select(i => store.SaveAsync(State(i.ToString()))));
            Assert.NotNull(SessionStore.Read(store.CurrentPath)); Assert.Empty(Directory.GetFiles(root, "*.tmp")); Assert.NotNull(SessionStore.Read(store.CurrentPath + ".bak"));
        }
        finally { Directory.Delete(root, true); }
    }
    [Fact] public void UnreadableSnapshotsAreQuarantinedAndReportedOnlyOnce()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-session-" + Guid.NewGuid()); Directory.CreateDirectory(root);
        try
        {
            var path = Path.Combine(root, Guid.NewGuid().ToString("N") + ".json"); File.WriteAllText(path, "corrupt");
            using var store = new SessionStore(root);
            Assert.Empty(store.Candidates()); Assert.Equal(1, store.UnreadableSnapshots);
            Assert.False(File.Exists(path));
            Assert.True(File.Exists(Path.Combine(root, "archive", "unreadable", Path.GetFileName(path))));
            Assert.Empty(store.Candidates()); Assert.Equal(0, store.UnreadableSnapshots);
        }
        finally { Directory.Delete(root, true); }
    }
    [Fact] public void LegacySnapshotWithoutOrientationRemainsReadable()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-session-" + Guid.NewGuid()); Directory.CreateDirectory(root);
        try
        {
            var options = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
            var state = new SessionState(1, DateTimeOffset.UtcNow, true, 0, [],
                [new SessionWorkspace(null, [], new(null, [], [], -1), new(null, [], [], -1), false, false, false, false, true, 220, 1, 1)], 900, 700);
            var node = JsonNode.Parse(JsonSerializer.Serialize(state, options))!.AsObject();
            node["Workspaces"]![0]!.AsObject().Remove("Orientation");
            var payload = node.ToJsonString(options);
            var checksum = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
            var path = Path.Combine(root, Guid.NewGuid().ToString("N") + ".json");
            File.WriteAllText(path, $"{{\"Checksum\":\"{checksum}\",\"Data\":{payload}}}");
            var read = SessionStore.Read(path);
            Assert.NotNull(read);
            Assert.Equal(SplitOrientation.Vertical, Assert.Single(read!.Workspaces).Orientation);
        }
        finally { Directory.Delete(root, true); }
    }
    [Fact] public async Task OversizedSessionDoesNotReplaceLastValidCheckpoint()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-session-" + Guid.NewGuid());
        try
        {
            using var store = new SessionStore(root); await store.SaveAsync(State("keep"));
            var tooMany = State() with { Documents = Enumerable.Range(0, 2001).Select(_ => State().Documents[0]).ToArray() };
            await Assert.ThrowsAsync<IOException>(() => store.SaveAsync(tooMany)); Assert.Equal("keep", Assert.Single(SessionStore.Read(store.CurrentPath)!.Documents).Text);
        }
        finally { Directory.Delete(root, true); }
    }
    [Fact] public async Task FileWatcherReportsExternalReplacement()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-watch-" + Guid.NewGuid()); Directory.CreateDirectory(root);
        try
        {
            var path = Path.Combine(root, "file.txt"); File.WriteAllText(path, "a"); var changed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var monitor = new OpenFileMonitor(); monitor.Watch([path]); monitor.Changed += () => changed.TrySetResult(); File.WriteAllText(path, "b");
            await changed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        }
        finally { Directory.Delete(root, true); }
    }
}
