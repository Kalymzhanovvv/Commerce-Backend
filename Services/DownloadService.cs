using System.Diagnostics;

namespace CommerceBackend.Services;

public class DownloadService
{
    public async Task<string> DownloadVideo(string url)
    {
        var ytdlp = "/opt/homebrew/bin/yt-dlp";
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "storage",
            "audio.mp3"
            //"%(title)s.%(ext)s"
        );
        
        var psi = new ProcessStartInfo()
        {
            FileName =  ytdlp,
            Arguments = $"-x --audio-format mp3 -o \"{path}\" \"{url}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        var process = Process.Start(psi);
        await process.WaitForExitAsync();
        
        
        return path;
    }
}