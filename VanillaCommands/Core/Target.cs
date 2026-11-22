using System.Numerics;
using DaemonMC;
using DaemonMC.Entities;
using DaemonMC.Level;
using DaemonMC.Network.Bedrock;

namespace VanillaCommands.Core
{
    public sealed class Target
    {
        public const float PlayerEyeHeight = 1.62f;

        public Player? Player { get; }
        public Entity? Entity { get; }

        public Target(Player player) { Player = player; }
        public Target(Entity entity) { Entity = entity; }

        public bool IsPlayer => Player != null;
        public long RuntimeId => Player?.EntityID ?? Entity!.EntityId;
        public string TypeId => IsPlayer ? "minecraft:player" : Entity!.ActorType;
        public string Name => Player?.Username ?? (string.IsNullOrEmpty(Entity!.NameTag) ? PrettyName(Entity.ActorType) : Entity.NameTag);
        public World World => Player?.CurrentWorld ?? Entity!.CurrentWorld;
        public Vector3 Position => IsPlayer ? FeetOf(Player!) : Entity!.Position;
        public Vector3 EyePosition => IsPlayer ? Player!.Position : Entity!.Position;
        public Vector2 Rotation => Player?.Rotation ?? Entity!.Rotation;
        public string Key => IsPlayer ? "player:" + Player!.Username.ToLowerInvariant() : "entity:" + Entity!.EntityId;
        public static Vector3 FeetOf(Player player) => player.Position - new Vector3(0, PlayerEyeHeight, 0);
        public static string PrettyName(string id) => id.StartsWith("minecraft:") ? id["minecraft:".Length..] : id;

        public void Teleport(Vector3 feet, World world, Vector2? rotation = null)
        {
            if (Player != null)
            {
                var eye = feet + new Vector3(0, PlayerEyeHeight, 0);

                if (world != Player.CurrentWorld)
                {
                    Player.ChangeWorld(world, eye);
                    return;
                }

                if (rotation is { } rot)
                {
                    Player.Position = eye;
                    Player.Rotation = rot;
                    Player.HeadRotation = rot.Y;
                    Player.Send(new MovePlayer
                    {
                        ActorRuntimeId = Player.EntityID,
                        Position = eye,
                        Rotation = rot,
                        YheadRotation = rot.Y,
                        Teleport = true,
                        Tick = Player.Tick
                    });
                }
                else
                {
                    Player.Teleport(eye);
                }
                return;
            }

            var entity = Entity!;
            if (rotation is { } r)
            {
                entity.Rotation = r;
                entity.YheadRotation = r.Y;
                entity.YbodyRotation = r.Y;
            }

            if (world != entity.CurrentWorld)
            {
                entity.Despawn();
                entity.Position = feet;
                entity.Spawn(world);
            }
            else
            {
                entity.MoveTo(feet);
            }
        }

        public override bool Equals(object? obj) => obj is Target t && t.Key == Key;
        public override int GetHashCode() => Key.GetHashCode();
    }
}
