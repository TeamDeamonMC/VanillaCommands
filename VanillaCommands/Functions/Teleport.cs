using System.Globalization;
using System.Numerics;
using DaemonMC.Level;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Teleport
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            List<Target> victims;

            if (args.NextIsCoordinate)
            {
                victims = new List<Target> { ctx.Executor ?? throw new CommandException("No entity to teleport") };
                ToPosition(ctx, args, victims);
                return;
            }

            var first = args.Next("victim");
            if (!args.HasNext || args.NextIs("true", "false"))
            {
                victims = new List<Target> { ctx.Executor ?? throw new CommandException("No entity to teleport") };
                ToTarget(ctx, args, victims, first);
                return;
            }

            victims = Selector.Resolve(first, ctx);
            if (victims.Count == 0) throw new CommandException("No targets matched selector");

            if (args.NextIsCoordinate)
            {
                ToPosition(ctx, args, victims);
            }
            else
            {
                ToTarget(ctx, args, victims, args.Next("destination"));
            }
        }

        private static void ToTarget(CommandContext ctx, ArgReader args, List<Target> victims, string destinationToken)
        {
            var destinations = Selector.Resolve(destinationToken, ctx);
            if (destinations.Count == 0) throw new CommandException("No targets matched selector");
            if (destinations.Count > 1) throw new CommandException("The destination selector matched more than one entity");
            bool checkForBlocks = args.HasNext && args.Bool("checkForBlocks");
            args.End();

            var destination = destinations[0];
            foreach (var victim in victims)
            {
                if (checkForBlocks && !IsFree(destination.World, destination.Position))
                {
                    ctx.Reply($"§cCannot teleport {victim.Name}: destination is obstructed");
                    continue;
                }
                victim.Teleport(destination.Position, destination.World);
                ctx.Reply($"Teleported {victim.Name} to {destination.Name}");
            }
        }

        private static void ToPosition(CommandContext ctx, ArgReader args, List<Target> victims)
        {
            var position = args.Position(ctx, centerBlocks: true);
            Vector2? rotation = null;
            Vector3? faceAt = null;
            Target? faceTarget = null;

            if (args.NextIs("facing"))
            {
                args.Next("facing");
                if (args.NextIsCoordinate)
                {
                    faceAt = args.Position(ctx);
                }
                else
                {
                    var targets = args.Targets(ctx, "lookAtEntity");
                    faceTarget = targets[0];
                }
            }
            else if (args.HasNext && !args.NextIs("true", "false"))
            {
                float yaw = ArgReader.Relative(args.Next("yRot"), ctx.Rotation.Y);
                float pitch = args.HasNext && !args.NextIs("true", "false") ? ArgReader.Relative(args.Next("xRot"), ctx.Rotation.X) : ctx.Rotation.X;
                rotation = new Vector2(pitch, yaw);
            }

            bool checkForBlocks = args.HasNext && args.Bool("checkForBlocks");
            args.End();

            if (checkForBlocks && !IsFree(ctx.World, position))
            {
                throw new CommandException("Cannot teleport: destination is obstructed");
            }

            foreach (var victim in victims)
            {
                var victimRotation = rotation;
                if (faceTarget != null) faceAt = faceTarget.EyePosition;
                if (faceAt is { } look)
                {
                    var eye = position + (victim.IsPlayer ? new Vector3(0, Target.PlayerEyeHeight, 0) : Vector3.Zero);
                    victimRotation = Facing(eye, look);
                }

                victim.Teleport(position, ctx.World, victimRotation);
                ctx.Reply($"Teleported {victim.Name} to {Format(position.X)}, {Format(position.Y)}, {Format(position.Z)}");
            }
        }

        public static Vector2 Facing(Vector3 from, Vector3 to)
        {
            var d = to - from;
            float yaw = MathF.Atan2(-d.X, d.Z) * 180f / MathF.PI;
            float pitch = -MathF.Atan2(d.Y, MathF.Sqrt(d.X * d.X + d.Z * d.Z)) * 180f / MathF.PI;
            return new Vector2(pitch, yaw);
        }

        private static bool IsFree(World world, Vector3 feet)
        {
            var (x, y, z) = ArgReader.ToBlock(feet);
            return WorldBlocks.IsAir(WorldBlocks.Get(world, x, y, z)) && WorldBlocks.IsAir(WorldBlocks.Get(world, x, y + 1, z));
        }

        private static string Format(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
