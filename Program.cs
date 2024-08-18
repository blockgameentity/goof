using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using DiscordRPC;
using DiscordRPC.Logging;
using RestSharp;

var client = new RestClient();
var query = await client.GetJsonAsync<JsonArray>("https://discord.com/api/v8/applications/detectable");

if (query != null)
    foreach (var a in query)
    {
        var cancer = new DiscordRpcClient(a["id"].ToString());
        cancer.Logger = new ConsoleLogger { Level = LogLevel.Warning };
        cancer.OnPresenceUpdate += (sender, e) =>
        {
            Console.WriteLine("Received Update! {0}", e.Presence);
        };
        cancer.OnReady += (sender, e) =>
        {
            Console.WriteLine(e.User.DisplayName);
            cancer.SetPresence(new RichPresence
            {
                Timestamps = new Timestamps
                {
                    StartUnixMilliseconds = 9999999999
                }
            });
        };
        cancer.Initialize();
        Thread.Sleep(500);
    }

Console.WriteLine("a");
Console.ReadLine();