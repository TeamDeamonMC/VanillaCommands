using DaemonMC.Blocks;
using DaemonMC.Level;
using VanillaCommands.Core;

namespace VanillaCommands.Util
{
    public static class WorldBlocks
    {
        public const int MinY = -64;
        public const int MaxY = 319;
        public const int MaxVolume = 32768;

        private static readonly Block AirBlock = new Air();

        public static bool IsAir(Block block) => block.Name == "minecraft:air";

        public static bool InHeight(int y) => y >= MinY && y <= MaxY;

        public static Block Get(World world, int x, int y, int z)
        {
            if (!InHeight(y)) return AirBlock;
            try
            {
                EnsureLoaded(world, x, z);
                return world.GetBlock(x, y, z);
            }
            catch
            {
                return AirBlock;
            }
        }

        public static void Set(World world, Block block, int x, int y, int z)
        {
            if (!InHeight(y))
            {
                throw new CommandException($"Cannot place blocks outside of the world (y must be between {MinY} and {MaxY})");
            }
            EnsureLoaded(world, x, z);
            world.SetBlock(block, x, y, z);
        }

        public static Block Air() => new Air();

        private static void EnsureLoaded(World world, int x, int z)
        {
            world.GetColumn((int)Math.Floor(x / 16f), (int)Math.Floor(z / 16f));
        }

        public static ((int X, int Y, int Z) Min, (int X, int Y, int Z) Size, long Volume) Region((int X, int Y, int Z) a, (int X, int Y, int Z) b)
        {
            var min = (Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Min(a.Z, b.Z));
            var size = (Math.Abs(a.X - b.X) + 1, Math.Abs(a.Y - b.Y) + 1, Math.Abs(a.Z - b.Z) + 1);
            long volume = (long)size.Item1 * size.Item2 * size.Item3;

            if (volume > MaxVolume)
            {
                throw new CommandException($"Too many blocks in the specified area ({volume} > {MaxVolume})");
            }
            if (!InHeight(min.Item2) || !InHeight(min.Item2 + size.Item2 - 1))
            {
                throw new CommandException("Cannot access blocks outside of the world");
            }
            return (min, size, volume);
        }

        public static int? TopY(World world, int x, int z)
        {
            for (int y = MaxY; y >= MinY; y--)
            {
                if (!IsAir(Get(world, x, y, z))) return y;
            }
            return null;
        }
    }
}
