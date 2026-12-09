using System.IO.Pipes;
using System.Text.Json;
using System.Diagnostics;

namespace PromoCapture;

internal static class BridgeClient
{
    public static string Call(string root,string operation,string? arg=null)
    {
        using var info=WaitReady(root);
        using var pipe=new NamedPipeClientStream(".",info.RootElement.GetProperty("pipeName").GetString()!,PipeDirection.InOut,PipeOptions.CurrentUserOnly);
        pipe.Connect(10000);
        using var writer=new StreamWriter(pipe,leaveOpen:true){AutoFlush=true};using var reader=new StreamReader(pipe,leaveOpen:true);
        writer.WriteLine(JsonSerializer.Serialize(new{token=info.RootElement.GetProperty("token").GetString(),op=operation,arg}));
        var response=reader.ReadLine()??throw new IOException("Bridge closed without response");
        using var parsed=JsonDocument.Parse(response);
        if(!parsed.RootElement.GetProperty("ok").GetBoolean())throw new InvalidOperationException(parsed.RootElement.GetProperty("error").GetString());
        return response;
    }
    private static JsonDocument WaitReady(string root)
    {
        var clock=Stopwatch.StartNew();
        while(clock.ElapsedMilliseconds<20000)
        {
            try
            {
                var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"bridge.json")));
                var pid=doc.RootElement.GetProperty("pid").GetInt32();
                try { if(!Process.GetProcessById(pid).HasExited)return doc; }
                catch(ArgumentException) { }
                doc.Dispose();
            }
            catch(IOException) { }
            Thread.Sleep(100);
        }
        throw new TimeoutException("Capture bridge not ready in "+root);
    }
}
