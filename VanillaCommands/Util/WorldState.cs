using System.Numerics;
using DaemonMC;
using DaemonMC.Level;
using DaemonMC.Network.Enumerations;

namespace VanillaCommands.Util
{
    public enum Weather { Clear, Rain, Thunder }

    public sealed class WorldState
    {
        private static readonly Dictionary<World, WorldState> States = new();

        private readonly World _world;
        private long _baseTime;
        private long _baseAtMs = Environment.TickCount64;
        private int _weatherVersion;

        public Weather Weather { get; private set; } = Weather.Clear;

        private WorldState(World world) { _world = world; }

        public static WorldState Of(World world)
        {
            lock (States)
            {
                if (!States.TryGetValue(world, out var state))
                {
                    States[world] = state = new WorldState(world);
                }
                return state;
            }
        }

        public long Time
        {
            get
            {
                if (!GameRules.GetBool(_world, "dodaylightcycle")) return _baseTime;
                return _baseTime + (Environment.TickCount64 - _baseAtMs) / 50;
            }
        }

        public void SetTime(long time)
        {
            _baseTime = Math.Max(0, time);
            _baseAtMs = Environment.TickCount64;
            BroadcastTime();
        }

        public void BeforeDaylightCycleChange()
        {
            _baseTime = Time;
            _baseAtMs = Environment.TickCount64;
        }

        public void BroadcastTime()
        {
            var time = ClientTime;
            foreach (var player in _world.OnlinePlayers.Values.ToList())
            {
                player.SendTime(time);
            }
        }

        private int ClientTime => (int)(Time % int.MaxValue);

        public void SetWeather(Weather weather, int durationSeconds)
        {
            Weather = weather;
            int version = Interlocked.Increment(ref _weatherVersion);

            foreach (var player in _world.OnlinePlayers.Values.ToList())
            {
                SendWeather(player);
            }

            if (durationSeconds > 0 && weather != Weather.Clear)
            {
                _ = Task.Run(async () =>
                {
                    await Task.Delay(TimeSpan.FromSeconds(durationSeconds));
                    if (_weatherVersion == version)
                    {
                        SetWeather(Weather.Clear, 0);
                    }
                });
            }
        }

        private void SendWeather(Player player)
        {
            switch (Weather)
            {
                case Weather.Clear:
                    player.SendLevelEvent(Vector3.Zero, LevelEvents.StopRaining, 0);
                    player.SendLevelEvent(Vector3.Zero, LevelEvents.StopThunderstorm, 0);
                    break;
                case Weather.Rain:
                    player.SendLevelEvent(Vector3.Zero, LevelEvents.StartRaining, 65535);
                    player.SendLevelEvent(Vector3.Zero, LevelEvents.StopThunderstorm, 0);
                    break;
                case Weather.Thunder:
                    player.SendLevelEvent(Vector3.Zero, LevelEvents.StartRaining, 65535);
                    player.SendLevelEvent(Vector3.Zero, LevelEvents.StartThunderstorm, 65535);
                    break;
            }
        }

        public void Sync(Player player)
        {
            player.SendTime(ClientTime);
            if (Weather != Weather.Clear)
            {
                SendWeather(player);
            }
        }
    }
}
