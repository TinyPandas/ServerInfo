using System.Text;
using VintageCordAPI;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace ServerInfo
{
    public class ServerInfoModSystem : ModSystem
    {
        public override void Start(ICoreAPI api)
        {
            Mod.Logger.Notification("Hello from template mod: " + api.Side);
        }

        public override void StartServerSide(ICoreServerAPI api)
        {
            VintageCordAPI.VintageCordAPI.RegisterCommand("serverinfo", new VintageCordAPI.DiscordCommand
            {
                Name = "players",
                Description = "Get the number of players on the server",
                IsEphemeral = true,
                ResponseAsync = async (DiscordCommandContext context) =>
                {
                    await context.RespondAsync(SendPlayersListAsync(api));
                }
            });
        }

        public override void StartClientSide(ICoreClientAPI api)
        {
            Mod.Logger.Notification("Hello from template mod client side: " + Lang.Get("serverinfo:hello"));
        }

        private string SendPlayersListAsync(ICoreServerAPI api)
        {
            var onlinePlayers = api.World.AllOnlinePlayers;

            if (onlinePlayers.Length == 0)
            {
                //await channel.SendMessageAsync("👻 No players are currently online.");
                return "👻 No players are currently online.";
            }

            var sb = new StringBuilder();
            sb.AppendLine($"👥 **{onlinePlayers.Length} player(s) online:**");

            foreach (var player in onlinePlayers)
            {
                string name = string.IsNullOrWhiteSpace(player.PlayerName) ? "Unnamed" : player.PlayerName;
                sb.AppendLine($"• {name}");
            }

            return sb.ToString();
        }
    }
}
