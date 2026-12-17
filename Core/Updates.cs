using System.Security.Cryptography;
using System.Text.Json;

namespace Energy;

public sealed class Release
{
    const string Repo="https://raw.githubusercontent.com/Petzi2712/Energiemanager-Desktop/";
    static readonly HttpClient Client=new(new HttpClientHandler { AllowAutoRedirect=false, UseCookies=false })
    {
        Timeout=TimeSpan.FromMinutes(5)
    };
    public Version Version {get;}
    public long Size {get;}
    public string Name => $"SysDatIQ-Setup-{Version}.msi";
    public string Url => Repo+commit+"/"+Name;
    readonly string commit, hash;
    Release(Version version,long size,string revision,string sha)
        => (Version,Size,commit,hash)=(version,size,revision,sha);

    internal static Release? Parse(string json, Version installed)
    {
        using var doc=JsonDocument.Parse(json);
        var item=doc.RootElement.GetProperty("release");
        if(item.ValueKind==JsonValueKind.Null)return null;
        var version=item.GetProperty("version").GetString();
        var revision=item.GetProperty("commit").GetString();
        var sha=item.GetProperty("sha256").GetString();
        long size=item.GetProperty("size").GetInt64();
        if(!System.Version.TryParse(version,out var v) || v.Build<0 || v.Revision>=0 || version!=v.ToString()
            || revision is not {Length:40} || !revision.All(Uri.IsHexDigit)
            || sha is not {Length:64} || !sha.All(Uri.IsHexDigit) || size is <=0 or >100*1024*1024)
            throw new InvalidDataException("Ungültige Updateinformationen.");
        return v>installed ? new Release(v,size,revision,sha) : null;
    }

    public static async Task<Release?> CheckAsync(Version installed)
    {
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
        using var response=await Client.GetAsync(Repo+"refs/heads/main/updates/stable.json",HttpCompletionOption.ResponseHeadersRead,timeout.Token);
        response.EnsureSuccessStatusCode();
        await response.Content.LoadIntoBufferAsync(8192,timeout.Token);
        return Parse(await response.Content.ReadAsStringAsync(timeout.Token),installed);
    }

    public async Task VerifyAsync(Stream file,CancellationToken cancel)
    {
        var digest=await SHA256.HashDataAsync(file,cancel);
        if(!Convert.ToHexString(digest).Equals(hash,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Update wurde nach dem Download verändert.");
    }

    public async Task DownloadAsync(string target,CancellationToken cancel)
    {
        using var response=await Client.GetAsync(Url,HttpCompletionOption.ResponseHeadersRead,cancel);
        response.EnsureSuccessStatusCode();
        await using var stream=await response.Content.ReadAsStreamAsync(cancel);
        await CopyVerifiedAsync(stream,target,cancel);
    }

    internal async Task CopyVerifiedAsync(Stream stream,string target,CancellationToken cancel)
    {
        await using var file=new FileStream(target,FileMode.CreateNew,FileAccess.Write,FileShare.None,81920,true);
        using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] buffer=new byte[81920];
        long count=0;
        int n;
        while((n=await stream.ReadAsync(buffer,cancel))>0)
        {
            if((count+=n)>Size)throw new InvalidDataException("Update zu groß.");
            digest.AppendData(buffer,0,n);
            await file.WriteAsync(buffer.AsMemory(0,n),cancel);
        }
        if(count!=Size || !Convert.ToHexString(digest.GetHashAndReset()).Equals(hash,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Update unvollständig oder Prüfsumme falsch.");
    }
}
