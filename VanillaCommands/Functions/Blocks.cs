using System.Numerics;
using DaemonMC.Blocks;
using DaemonMC.Level;
using DaemonMC.Network.Enumerations;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Setblock
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var (x, y, z) = args.BlockPos(ctx);
            var spec = args.Block("tileName");
            var mode = args.HasNext ? args.Choice("oldBlockHandling", "destroy", "keep", "replace") : "replace";
            args.End();

            var existing = WorldBlocks.Get(ctx.World, x, y, z);
            if ((mode == "keep" && !WorldBlocks.IsAir(existing)) || existing.GetHash() == spec.Block.GetHash())
            {
                throw new CommandException("Could not set the block");
            }

            if (mode == "destroy" && !WorldBlocks.IsAir(existing))
            {
                // DaemonMC has no item drops yet. todo when added
                ctx.World.SendLevelEvent(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f), LevelEvents.ParticlesDestroyBlock, existing.GetHash());
            }

            WorldBlocks.Set(ctx.World, spec.Block, x, y, z);
            ctx.Reply("Block placed");
        }
    }

    public class Fill
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var from = args.BlockPos(ctx);
            var to = args.BlockPos(ctx);
            var spec = args.Block("tileName");
            var mode = args.HasNext ? args.Choice("fillMode", "destroy", "hollow", "keep", "outline", "replace") : "replace";
            BlockSpec? filter = mode == "replace" && args.HasNext ? args.Block("replaceTileName") : null;
            args.End();

            var (min, size, _) = WorldBlocks.Region(from, to);
            var air = WorldBlocks.Air();
            var world = ctx.World;
            int changed = 0;

            for (int x = min.X; x < min.X + size.X; x++)
            for (int y = min.Y; y < min.Y + size.Y; y++)
            for (int z = min.Z; z < min.Z + size.Z; z++)
            {
                bool border = x == min.X || y == min.Y || z == min.Z || x == min.X + size.X - 1 || y == min.Y + size.Y - 1 || z == min.Z + size.Z - 1;
                var existing = WorldBlocks.Get(world, x, y, z);

                Block? place = mode switch
                {
                    "hollow" => border ? spec.Block : air,
                    "outline" => border ? spec.Block : null,
                    "keep" => WorldBlocks.IsAir(existing) ? spec.Block : null,
                    "replace" => filter == null || filter.Matches(existing) ? spec.Block : null,
                    _ => spec.Block, // destroy
                };

                if (place == null || existing.GetHash() == place.GetHash()) continue;

                world.SetBlock(place, x, y, z);
                changed++;
            }

            if (changed == 0) throw new CommandException("No blocks were filled");
            ctx.Reply($"{changed} blocks filled");
        }
    }

    public class Clone
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var begin = args.BlockPos(ctx);
            var end = args.BlockPos(ctx);
            var destination = args.BlockPos(ctx);
            var maskMode = args.HasNext ? args.Choice("maskMode", "replace", "masked", "filtered") : "replace";
            var cloneMode = args.HasNext ? args.Choice("cloneMode", "normal", "force", "move") : "normal";
            BlockSpec? filter = maskMode == "filtered" ? args.Block("tileName") : null;
            args.End();

            var (min, size, volume) = WorldBlocks.Region(begin, end);
            WorldBlocks.Region(destination, (destination.X + size.X - 1, destination.Y + size.Y - 1, destination.Z + size.Z - 1));

            bool overlaps = destination.X < min.X + size.X && min.X < destination.X + size.X
                         && destination.Y < min.Y + size.Y && min.Y < destination.Y + size.Y
                         && destination.Z < min.Z + size.Z && min.Z < destination.Z + size.Z;
            if (overlaps && cloneMode != "force")
            {
                throw new CommandException("Source and destination can not overlap");
            }

            var world = ctx.World;
            var source = new Block[size.X, size.Y, size.Z];
            for (int x = 0; x < size.X; x++)
            for (int y = 0; y < size.Y; y++)
            for (int z = 0; z < size.Z; z++)
            {
                source[x, y, z] = WorldBlocks.Get(world, min.X + x, min.Y + y, min.Z + z);
            }

            bool Include(Block block) => maskMode switch
            {
                "masked" => !WorldBlocks.IsAir(block),
                "filtered" => filter!.Matches(block),
                _ => true,
            };

            if (cloneMode == "move")
            {
                var air = WorldBlocks.Air();
                for (int x = 0; x < size.X; x++)
                for (int y = 0; y < size.Y; y++)
                for (int z = 0; z < size.Z; z++)
                {
                    if (Include(source[x, y, z]) && !WorldBlocks.IsAir(source[x, y, z]))
                    {
                        world.SetBlock(air, min.X + x, min.Y + y, min.Z + z);
                    }
                }
            }

            int cloned = 0;
            for (int x = 0; x < size.X; x++)
            for (int y = 0; y < size.Y; y++)
            for (int z = 0; z < size.Z; z++)
            {
                var block = source[x, y, z];
                if (!Include(block)) continue;

                int dx = destination.X + x, dy = destination.Y + y, dz = destination.Z + z;
                if (WorldBlocks.Get(world, dx, dy, dz).GetHash() != block.GetHash())
                {
                    world.SetBlock(block, dx, dy, dz);
                }
                cloned++;
            }

            if (cloned == 0) throw new CommandException("No blocks cloned");
            ctx.Reply($"{cloned} blocks cloned");
        }
    }

    public class Testforblock
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var (x, y, z) = args.BlockPos(ctx);
            var spec = args.Block("tileName");
            args.End();

            var block = WorldBlocks.Get(ctx.World, x, y, z);
            if (!spec.Matches(block))
            {
                throw new CommandException($"The block at {x},{y},{z} is {block.Name} (expected: {spec.Block.Name})");
            }
            ctx.Reply($"Successfully found the block at {x},{y},{z}.");
        }
    }

    public class Testforblocks
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var begin = args.BlockPos(ctx);
            var end = args.BlockPos(ctx);
            var destination = args.BlockPos(ctx);
            bool masked = args.HasNext && args.Choice("mode", "all", "masked") == "masked";
            args.End();

            int count = Compare(ctx.World, begin, end, destination, masked);
            if (count < 0) throw new CommandException("Source and destination are not identical");
            ctx.Reply($"{count} blocks compared");
        }

        public static int Compare(World world, (int X, int Y, int Z) begin, (int X, int Y, int Z) end, (int X, int Y, int Z) destination, bool masked)
        {
            var (min, size, _) = WorldBlocks.Region(begin, end);
            int count = 0;

            for (int x = 0; x < size.X; x++)
            for (int y = 0; y < size.Y; y++)
            for (int z = 0; z < size.Z; z++)
            {
                var a = WorldBlocks.Get(world, min.X + x, min.Y + y, min.Z + z);
                if (masked && WorldBlocks.IsAir(a)) continue;

                var b = WorldBlocks.Get(world, destination.X + x, destination.Y + y, destination.Z + z);
                if (a.GetHash() != b.GetHash()) return -1;
                count++;
            }
            return count;
        }
    }

    public class Setworldspawn
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var (x, y, z) = args.HasNext ? args.BlockPos(ctx) : ArgReader.ToBlock(ctx.Position);
            args.End();

            ctx.World.SpawnX = x;
            ctx.World.SpawnY = y;
            ctx.World.SpawnZ = z;
            ctx.Reply($"Set the world spawn point to ({x}, {y}, {z})");
        }
    }
}
