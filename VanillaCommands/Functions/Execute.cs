using System.Numerics;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Execute
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var contexts = new List<CommandContext> { ctx };
            bool lastWasCondition = false;

            while (args.HasNext)
            {
                var sub = args.Choice("subcommand", "as", "at", "positioned", "rotated", "facing", "align", "anchored", "in", "if", "unless", "run");
                lastWasCondition = false;

                switch (sub)
                {
                    case "as":
                    {
                        var token = args.Next("origin");
                        contexts = contexts.SelectMany(c => Selector.Resolve(token, c).Select(t => c with { Executor = t })).ToList();
                        break;
                    }
                    case "at":
                    {
                        var token = args.Next("origin");
                        contexts = contexts.SelectMany(c => Selector.Resolve(token, c).Select(t => c with { Position = t.Position, Rotation = t.Rotation, World = t.World })).ToList();
                        break;
                    }
                    case "positioned":
                        if (args.NextIs("as"))
                        {
                            args.Next("as");
                            var token = args.Next("origin");
                            contexts = contexts.SelectMany(c => Selector.Resolve(token, c).Select(t => c with { Position = t.Position, World = t.World })).ToList();
                        }
                        else
                        {
                            var raw = args.RawPosition();
                            contexts = contexts.Select(c => c with { Position = ArgReader.ResolvePosition(raw, c) }).ToList();
                        }
                        break;

                    case "rotated":
                        if (args.NextIs("as"))
                        {
                            args.Next("as");
                            var token = args.Next("origin");
                            contexts = contexts.SelectMany(c => Selector.Resolve(token, c).Select(t => c with { Rotation = t.Rotation })).ToList();
                        }
                        else
                        {
                            var yaw = args.Next("yaw");
                            var pitch = args.Next("pitch");
                            contexts = contexts.Select(c => c with { Rotation = new Vector2(ArgReader.Relative(pitch, c.Rotation.X), ArgReader.Relative(yaw, c.Rotation.Y)) }).ToList();
                        }
                        break;

                    case "facing":
                        if (args.NextIs("entity"))
                        {
                            args.Next("entity");
                            var token = args.Next("origin");
                            bool eyes = args.Choice("anchor", "eyes", "feet") == "eyes";
                            contexts = contexts.SelectMany(c => Selector.Resolve(token, c).Select(t =>
                                c with { Rotation = Teleport.Facing(Eye(c), eyes ? t.EyePosition : t.Position) })).ToList();
                        }
                        else
                        {
                            var raw = args.RawPosition();
                            contexts = contexts.Select(c => c with { Rotation = Teleport.Facing(Eye(c), ArgReader.ResolvePosition(raw, c)) }).ToList();
                        }
                        break;

                    case "align":
                    {
                        var axes = args.Next("axes").ToLowerInvariant();
                        if (axes.Length == 0 || axes.Any(a => a is not ('x' or 'y' or 'z')) || axes.Distinct().Count() != axes.Length)
                        {
                            throw new CommandException($"Invalid axes \"{axes}\". Expected a combination of x, y and z");
                        }
                        contexts = contexts.Select(c => c with
                        {
                            Position = new Vector3(
                                axes.Contains('x') ? MathF.Floor(c.Position.X) : c.Position.X,
                                axes.Contains('y') ? MathF.Floor(c.Position.Y) : c.Position.Y,
                                axes.Contains('z') ? MathF.Floor(c.Position.Z) : c.Position.Z)
                        }).ToList();
                        break;
                    }
                    case "anchored":
                    {
                        bool eyes = args.Choice("anchor", "eyes", "feet") == "eyes";
                        contexts = contexts.Select(c => c with { AnchorEyes = eyes }).ToList();
                        break;
                    }
                    case "in":
                        //todo
                        break;

                    case "if":
                    case "unless":
                    {
                        bool expected = sub == "if";
                        var kind = args.Choice("condition", "entity", "block", "blocks", "score");
                        switch (kind)
                        {
                            case "entity":
                            {
                                var token = args.Next("target");
                                contexts = contexts.Where(c => Selector.Resolve(token, c).Count > 0 == expected).ToList();
                                break;
                            }
                            case "block":
                            {
                                var raw = args.RawPosition();
                                var spec = args.Block("block");
                                contexts = contexts.Where(c =>
                                {
                                    var (x, y, z) = ArgReader.ToBlock(ArgReader.ResolvePosition(raw, c));
                                    return spec.Matches(WorldBlocks.Get(c.World, x, y, z)) == expected;
                                }).ToList();
                                break;
                            }
                            case "blocks":
                            {
                                var rawBegin = args.RawPosition();
                                var rawEnd = args.RawPosition();
                                var rawDest = args.RawPosition();
                                bool masked = args.Choice("scan mode", "all", "masked") == "masked";
                                contexts = contexts.Where(c =>
                                {
                                    int result = Testforblocks.Compare(c.World,
                                        ArgReader.ToBlock(ArgReader.ResolvePosition(rawBegin, c)),
                                        ArgReader.ToBlock(ArgReader.ResolvePosition(rawEnd, c)),
                                        ArgReader.ToBlock(ArgReader.ResolvePosition(rawDest, c)), masked);
                                    return result >= 0 == expected;
                                }).ToList();
                                break;
                            }
                            default:
                                throw new CommandException("execute if score is not supported");//todo when added scoreboards
                        }
                        lastWasCondition = true;
                        break;
                    }
                    case "run":
                    {
                        var command = args.Rest("command");
                        foreach (var c in contexts)
                        {
                            try
                            {
                                Dispatcher.Execute(c, command);
                            }
                            catch (CommandException e)
                            {
                                ctx.Reply("§c" + e.Message);
                            }
                        }
                        return;
                    }
                }
            }

            if (!lastWasCondition)
            {
                throw new CommandException("execute: expected a \"run\" subcommand or a condition at the end");
            }
            if (contexts.Count == 0)
            {
                throw new CommandException("Test failed");
            }
            ctx.Reply(contexts.Count == 1 ? "Test passed" : $"Test passed, count: {contexts.Count}");
        }

        private static Vector3 Eye(CommandContext c)
        {
            return c.Position + (c.Executor?.IsPlayer == true ? new Vector3(0, Target.PlayerEyeHeight, 0) : Vector3.Zero);
        }
    }
}
