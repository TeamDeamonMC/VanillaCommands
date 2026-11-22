using System.Numerics;
using DaemonMC.Entities;
using DaemonMC.Network.Bedrock;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Summon
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var type = args.Next("entityType");
            if (!type.Contains(':')) type = "minecraft:" + type;

            if (type.Equals("minecraft:player", StringComparison.OrdinalIgnoreCase) || !EntityPalette.IsRegistered(type))
            {
                throw new CommandException($"Unable to summon: unknown entity type {type}");
            }

            var position = ctx.Position;
            var rotation = new Vector2(0, ctx.Rotation.Y);
            string nameTag = "";

            if (args.HasNext && !args.NextIsCoordinate)
            {
                nameTag = args.Next("nameTag");
                if (args.HasNext) position = args.Position(ctx, centerBlocks: true);
            }
            else if (args.HasNext)
            {
                position = args.Position(ctx, centerBlocks: true);
                if (args.NextIsCoordinate)
                {
                    float yaw = ArgReader.Relative(args.Next("yRot"), ctx.Rotation.Y);
                    float pitch = ArgReader.Relative(args.Next("xRot"), ctx.Rotation.X);
                    rotation = new Vector2(pitch, yaw);
                }
                if (args.HasNext) args.Next("spawnEvent");
                if (args.HasNext) nameTag = args.Next("nameTag");
            }
            args.End();

            var entity = EntityPalette.Create(type);
            entity.Position = position;
            entity.Rotation = rotation;
            entity.YheadRotation = rotation.Y;
            entity.YbodyRotation = rotation.Y;
            entity.NameTag = nameTag;
            entity.Spawn(ctx.World);

            ctx.Reply("Object successfully summoned");
        }
    }

    public class Kill
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.HasNext ? args.Targets(ctx, "target") : new List<Target> { ctx.Executor ?? throw new CommandException("No targets matched selector") };
            args.End();

            var killed = new List<string>();
            foreach (var target in targets)
            {
                if (target.Entity != null)
                {
                    target.Entity.Despawn();
                    killed.Add(target.Name);
                }
            }

            if (targets.Any(t => t.IsPlayer))
            {
                ctx.Reply("§eKilling players is not supported yet"); //todo
            }
            if (killed.Count > 0)
            {
                ctx.Reply($"Killed {string.Join(", ", killed)}");
            }
        }
    }

    public class Tag
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Targets(ctx, "entity");
            var mode = args.Choice("mode", "add", "remove", "list");

            if (mode == "list")
            {
                args.End();
                foreach (var target in targets)
                {
                    var tags = TagStore.Get(target);
                    ctx.Reply(tags.Count == 0 ? $"{target.Name} has no tags" : $"{target.Name} has {tags.Count} tags: {string.Join(", ", tags)}");
                }
                return;
            }

            var name = args.Next("name");
            args.End();

            int changed = 0;
            foreach (var target in targets)
            {
                if (mode == "add" ? TagStore.Add(target, name) : TagStore.Remove(target, name)) changed++;
            }

            if (changed == 0)
            {
                throw new CommandException(mode == "add" ? "Unable to add tag: targets already have it" : "Unable to remove tag: targets don't have it");
            }
            ctx.Reply(mode == "add"
                ? $"Added tag '{name}' to {changed} entities"
                : $"Removed tag '{name}' from {changed} entities");
        }
    }

    public class Testfor
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Targets(ctx, "victim");
            args.End();
            ctx.Reply($"Found {TextUtil.JoinNames(targets)}");
        }
    }

    public class Playanimation
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Targets(ctx, "entity");
            var animation = args.Next("animation");
            var nextState = args.HasNext ? args.Next("next_state") : "";
            float blendOut = args.HasNext ? args.Float("blend_out_time") : 0;
            var stopExpression = args.HasNext ? args.Next("stop_expression") : "";
            var controller = args.HasNext ? args.Next("controller") : "";
            args.End();

            foreach (var target in targets)
            {
                target.World.Send(new AnimateEntity
                {
                    Animation = animation,
                    NextState = nextState,
                    BlendOutTime = blendOut,
                    StopExpression = stopExpression,
                    Controller = controller,
                    RuntimeId = target.RuntimeId
                });
            }
            ctx.Reply($"Played animation {animation} on {TextUtil.JoinNames(targets)}");
        }
    }

    public class Spreadplayers
    {
        private static readonly Random Rng = new();

        public static void Action(CommandContext ctx, ArgReader args)
        {
            float centerX = ArgReader.Relative(args.Next("x"), ctx.Position.X);
            float centerZ = ArgReader.Relative(args.Next("z"), ctx.Position.Z);
            float spread = args.Float("spreadDistance");
            float range = args.Float("maxRange");
            var targets = args.Targets(ctx, "victim");
            if (args.HasNext) args.Float("maxHeight");
            args.End();

            if (spread < 0) throw new CommandException("spreadDistance must not be negative");
            if (range < spread + 1) throw new CommandException("maxRange must be greater than spreadDistance");

            var placed = new List<Vector2>();
            foreach (var target in targets)
            {
                Vector3? destination = null;
                for (int attempt = 0; attempt < 100 && destination == null; attempt++)
                {
                    var x = (int)MathF.Floor(centerX + (float)(Rng.NextDouble() * 2 - 1) * range);
                    var z = (int)MathF.Floor(centerZ + (float)(Rng.NextDouble() * 2 - 1) * range);
                    if (placed.Any(p => Vector2.Distance(p, new Vector2(x, z)) < spread)) continue;

                    var top = WorldBlocks.TopY(ctx.World, x, z);
                    if (top == null) continue;

                    placed.Add(new Vector2(x, z));
                    destination = new Vector3(x + 0.5f, top.Value + 1, z + 0.5f);
                }

                if (destination == null)
                {
                    throw new CommandException($"Could not spread {targets.Count} entities around {centerX}, {centerZ} (too many entities for space - try using spread of at most {spread / 2})");
                }
                target.Teleport(destination.Value, ctx.World);
            }

            ctx.Reply($"Successfully spread {targets.Count} entities around {centerX}, {centerZ}");
        }
    }
}
