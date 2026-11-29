namespace VDM.Core.Tests;

/// <summary>
/// Talks to YouTube through the bundled yt-dlp. Runs only when VDM_TOOLS points at deps\tools,
/// because it needs the network and the real programs.
/// </summary>
public sealed class MediaIntegrationTests : IDisposable
{
    static readonly string? Tools = Environment.GetEnvironmentVariable("VDM_TOOLS");
    const string Zoo = "https://www.youtube.com/watch?v=jNQXAC9IVRw"; // "Me at the zoo", 19 s
    readonly string _dir = Directory.CreateTempSubdirectory("vdm-media-").FullName;

    public void Dispose()
    {
        try { Directory.Delete(_dir, true); } catch { }
    }

    [Fact]
    public async Task A_failed_probe_leaves_yt_dlps_words_and_version_in_probe_log()
    {
        if (Tools is null) return;
        var logs = Path.Combine(_dir, "logs");
        var media = new MediaDownloader(new ToolPaths(Tools)) { LogFolder = logs };

        var ex = await Assert.ThrowsAsync<DownloadFailedException>(() =>
            media.ProbeAsync(new MediaRequest { Url = "https://example.invalid/not-a-video" }, CancellationToken.None));

        var log = File.ReadAllText(Path.Combine(logs, "probe.log"));
        Assert.Contains("https://example.invalid/not-a-video", log);
        Assert.Contains("yt-dlp 20", log); // version line, e.g. "yt-dlp 2026.10.28 exit 1"
        Assert.Contains("ERROR", log);
        Assert.False(string.IsNullOrWhiteSpace(ex.Message));
    }

    [Fact]
    public async Task Probes_and_downloads_a_youtube_video_and_its_audio_as_mp3()
    {
        if (Tools is null) return;
        var media = new MediaDownloader(new ToolPaths(Tools));

        var info = await media.ProbeAsync(new MediaRequest { Url = Zoo }, CancellationToken.None);
        Assert.Contains("zoo", info.Title, StringComparison.OrdinalIgnoreCase);
        Assert.NotEmpty(info.Qualities);
        var lowest = info.Qualities[^1].Height;

        var video = new DownloadItem
        {
            Kind = DownloadKind.Media, Url = Zoo, Folder = _dir, FileName = "zoo.mp4",
            Media = new MediaOptions { Height = lowest },
        };
        await media.RunAsync(video, CancellationToken.None);
        Assert.EndsWith(".mp4", video.FileName);
        Assert.True(new FileInfo(video.FullPath).Length > 100_000);
        Assert.False(Directory.Exists(YtDlp.TempFolder(video)));

        var audio = new DownloadItem
        {
            Kind = DownloadKind.Media, Url = Zoo, Folder = _dir, FileName = "zoo.mp3",
            Media = new MediaOptions { AudioOnly = true, AudioFormat = "mp3" },
        };
        await media.RunAsync(audio, CancellationToken.None);
        Assert.EndsWith(".mp3", audio.FileName);
        Assert.True(audio.TotalBytes > 50_000);
    }
}
