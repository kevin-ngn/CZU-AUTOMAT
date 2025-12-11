using System;
using System.Diagnostics;
using DiscordRPC;
using DiscordRPC.Logging;

namespace CZU_AUTOMAT
{
    public class Discord
    {
        private DiscordRpcClient client;
        private DateTime startTime;

        public void Initialize()
        {
            client = new DiscordRpcClient("1345767076501000202");
            client.Logger = new ConsoleLogger() { Level = LogLevel.Warning };

            client.OnReady += (sender, e) =>
            {
                Debug.WriteLine("Discord Rich Presence is ready!");
            };

            client.OnError += (sender, e) =>
            {
                Debug.WriteLine($"Discord RPC Error: {e.Message}");
            };

            client.OnPresenceUpdate += (sender, e) =>
            {
                Debug.WriteLine("Presence updated!");
            };

            startTime = DateTime.UtcNow;
            client.Initialize();

            if (client.IsInitialized)
            {
                Debug.WriteLine("Discord RPC is initialized.");
            }
            else
            {
                Debug.WriteLine("Discord RPC failed to initialize.");
            }
        }

        public void UpdatePresence(GameState gameState, string musicName)
        {
            if (client == null || !client.IsInitialized) return;

            string facultyName = GetFacultyName(gameState.CurrentMotiv);

            client.SetPresence(new RichPresence()
            {
                Details = $"{facultyName} {gameState.Level} lvl    ||    {Math.Round(gameState.Kredity)} Kreditů",
                State = "Currently enjoying: " + musicName,
                Timestamps = new Timestamps()
                {
                    Start = startTime
                }
            });
        }

        private string GetFacultyName(int motiv)
        {
            switch (motiv)
            {
                case 0: return "";
                case 1: return "PEF";
                case 2: return "FAPPZ";
                case 3: return "TF";
                case 4: return "FŽP";
                case 5: return "FLD";
                case 6: return "FTZ";
                default: return "";
            }
        }

        public void Shutdown()
        {
            client?.Dispose();
            Debug.WriteLine("Discord RPC client disposed.");
        }
    }
}