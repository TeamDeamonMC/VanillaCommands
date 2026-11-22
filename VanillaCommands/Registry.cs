using DaemonMC.Utils.Game;
using VanillaCommands.Core;
using VanillaCommands.Functions;
using VanillaCommands.Util;

namespace VanillaCommands
{
    public class Registry
    {
        private static List<Parameter> P(params Parameter[] parameters) => parameters.ToList();
        private static EnumP Lit(string name, params string[] values) => new(name, values, name);
        private static EnumP OptLit(string name, params string[] values) => new(name, values, name, true);
        private static EnumP BlockP(string name, bool optional = false) => new(name, Array.Empty<string>(), "Block", optional); // client side enum

        public static void RegisterCommands()
        {
            //aimassist
            //todo: needs CameraAimAssist / CameraAimAssistPresets packets

            //alwaysday
            Dispatcher.Register("alwaysday", "Locks and unlocks the day-night cycle.", Alwaysday.Action, P(new BoolP("lock", true)));

            //camera
            //todo: needs CameraPresets / CameraInstruction packets

            //camerashake
            //todo: needs CameraShake packet

            //clear
            Dispatcher.Register("clear", "Clears items from player inventory.", Clear.Action, P(new PlayerP("player", true), new ItemP("itemName", true), new IntP("data", true), new IntP("maxCount", true)));

            //clearspawnpoint
            //todo: needs per player spawn points; SetSpawnPosition packet

            //clone
            Dispatcher.Register("clone", "Clones blocks from one region to another.", Clone.Action, P(new Vector3P("begin"), new Vector3P("end"), new Vector3P("destination"), OptLit("maskMode", "replace", "masked"), OptLit("cloneMode", "normal", "force", "move")), P(new Vector3P("begin"), new Vector3P("end"), new Vector3P("destination"), Lit("maskFiltered", "filtered"), Lit("cloneMode", "normal", "force", "move"), BlockP("tileName")));

            //connect / wsserver
            //todo: needs a WebSocket client + server-side events

            //controlscheme
            //todo: needs ClientboundControlSchemeSet packet

            //damage
            //todo: needs health, damage causes and death for players and entities

            //daylock
            Dispatcher.Register("daylock", "Locks and unlocks the day-night cycle.", Alwaysday.Action, P(new BoolP("lock", true)));

            //deop / op
            //todo: needs permission/operator system

            //dialogue
            //todo: needs NPC entities, NpcDialogue packet

            //difficulty
            //todo: needs SetDifficulty packet, World.Difficulty

            //effect
            var effectNames = Effect.Names.Where(n => n.Length > 0).ToArray();
            Dispatcher.Register("effect", "Add or remove status effects.", Effect.Action,
                P(new PlayerP("player"), Lit("effectClear", "clear"), new EnumP("effect", effectNames, "effect", true)),
                P(new PlayerP("player"), new EnumP("effect", effectNames, "effect"), new IntP("seconds", true), new IntP("amplifier", true), new BoolP("hideParticles", true)),
                P(new PlayerP("player"), new EnumP("effect", effectNames, "effect"), Lit("effectInfinite", "infinite"), new IntP("amplifier", true), new BoolP("hideParticles", true)));

            //enchant
            Dispatcher.Register("enchant", "Adds an enchantment to a player's selected item.", Enchant.Action,
                P(new PlayerP("player"), Lit("enchantmentName", Enchant.Enchantments.Select(e => e.Name).ToArray()), new IntP("level", true)),
                P(new PlayerP("player"), new IntP("enchantmentId"), new IntP("level", true)));

            //event entity
            //todo: needs behaviour pack entity events

            //execute
            Dispatcher.Register("execute", "Executes a command on behalf of one or more entities.", Execute.Action,
                P(Lit("executeSubcommand", "as", "at", "positioned", "rotated", "facing", "align", "anchored", "if", "unless", "run"), new StringP("args", true)));

            //fill
            Dispatcher.Register("fill", "Fills all or parts of a region with a specific block.", Fill.Action,
                P(new Vector3P("from"), new Vector3P("to"), BlockP("tileName"), OptLit("fillMode", "destroy", "hollow", "keep", "outline", "replace")),
                P(new Vector3P("from"), new Vector3P("to"), BlockP("tileName"), Lit("fillReplace", "replace"), BlockP("replaceTileName", true)));

            //fog
            //todo: needs PlayerFog packet

            //function
            //todo: needs behaviour pack loading (.mcfunction)

            //gamemode
            Dispatcher.Register("gamemode", "Sets a player's game mode.", Gamemode.Action,
                P(Lit("gameMode", GameModes.Names), new PlayerP("player", true)),
                P(new IntP("gameModeId"), new PlayerP("player", true)));

            //gamerule
            Dispatcher.Register("gamerule", "Sets or queries a game rule value.", Gamerule.Action,
                P(),
                P(Lit("boolGameRule", GameRules.All.Where(r => r.IsBool).Select(r => r.Name).ToArray()), new BoolP("value", true)),
                P(Lit("intGameRule", GameRules.All.Where(r => !r.IsBool).Select(r => r.Name).ToArray()), new IntP("value", true)));

            //gametest
            //todo: needs scripting API

            //give
            Dispatcher.Register("give", "Gives an item to a player.", Give.Action,
                P(new PlayerP("player"), new ItemP("itemName"), new IntP("amount", true), new IntP("data", true), new JsonP("components", true)));

            //hud
            Dispatcher.Register("hud", "Changes the visibility of HUD elements.", Hud.Action,
                P(new PlayerP("target"), Lit("hudVisible", "hide", "reset"), OptLit("hudElement", new[] { "all" }.Concat(Hud.Elements.Keys).ToArray())));

            //inputpermission
            //todo: needs UpdateClientInputLocks packet, input permission state

            //kick
            Dispatcher.Register("kick", "Kicks a player from the server.", Kick.Action, P(new PlayerP("name"), new StringP("reason", true)));

            //kill
            Dispatcher.Register("kill", "Kills entities (players are not supported yet).", Kill.Action, P(new PlayerP("target", true)));

            //list
            Dispatcher.Register("list", "Lists players on the server.", ListCommand.Action);

            //locate biome | structure
            //todo: needs biome data per chunk and structure generation

            //loot give | insert | replace | spawn
            //todo: needs loot table loading, item entities (for spawn)

            //me
            Dispatcher.Register("me", "Displays a message about yourself.", Me.Action, P(new StringP("message")));

            //mobevent
            //todo: needs mob spawning, events

            //msg
            Dispatcher.Register("msg", "Sends a private message to one or more players.", Msg.Action, P(new PlayerP("target"), new StringP("message")));

            //music play | queue | stop | volume
            //todo: needs PlaySound, StopSound, music packets

            //packstack
            //todo: idk

            //particle
            //todo: needs SpawnParticleEffect packet

            //place feature | featurerule | jigsaw | structure
            //todo: needs world generation features, structures

            //playanimation
            Dispatcher.Register("playanimation", "Makes one or more entities play a one-off animation.", Playanimation.Action,
                P(new PlayerP("entity"), new StringP("animation"), new StringP("next_state", true), new FloatP("blend_out_time", true), new StringP("stop_expression", true), new StringP("controller", true)));

            //playsound / stopsound
            //todo: needs PlaySound, StopSound packets, sound by name some mapping

            //recipe give | take
            //todo: needs recipes

            //reload
            //todo: needs a PluginManager.ReloadAll() / pack reload API

            //replaceitem block | entity
            Dispatcher.Register("replaceitem", "Replaces items in inventories.", Replaceitem.Action,
                P(Lit("replaceEntity", "entity"), new PlayerP("target"), Lit("slotType", Replaceitem.SlotTypes), new IntP("slotId"), new ItemP("itemName"), new IntP("amount", true), new IntP("data", true), new JsonP("components", true)),
                P(Lit("replaceEntity", "entity"), new PlayerP("target"), Lit("slotType", Replaceitem.SlotTypes), new IntP("slotId"), Lit("oldItemHandling", "destroy", "keep"), new ItemP("itemName"), new IntP("amount", true), new IntP("data", true), new JsonP("components", true)));

            //ride
            //todo: needs SetActorLink packet, riding state

            //say
            Dispatcher.Register("say", "Sends a message in the chat to other players.", Say.Action, P(new StringP("message")));

            //schedule clear | delay add ..
            //todo: needs a server tick loop, /function

            //scoreboard ...
            //todo: needs scoreboard storage, SetDisplayObjective / SetScore / RemoveObjective packets

            //script debugger / scriptevent
            //todo: needs scripting API

            //setblock
            Dispatcher.Register("setblock", "Changes a block to another block.", Setblock.Action,
                P(new Vector3P("position"), BlockP("tileName"), OptLit("oldBlockHandling", "destroy", "keep", "replace")));

            //setmaxplayers
            Dispatcher.Register("setmaxplayers", "Sets the maximum number of players for this game session.", Setmaxplayers.Action, P(new IntP("maxPlayers")));

            //setworldspawn
            Dispatcher.Register("setworldspawn", "Sets the world spawn.", Setworldspawn.Action, P(new Vector3P("spawnPoint", true)));

            //spawnpoint
            //todo: needs player spawn points

            //spreadplayers
            Dispatcher.Register("spreadplayers", "Teleports entities to random locations.", Spreadplayers.Action,
                P(new FloatP("x"), new FloatP("z"), new FloatP("spreadDistance"), new FloatP("maxRange"), new PlayerP("victim")));

            //structure
            //todo: needs .mcstructure load/save

            //summon
            Dispatcher.Register("summon", "Summons an entity.", Summon.Action,
                P(new StringP("entityType"), new Vector3P("spawnPos", true)),
                P(new StringP("entityType"), new StringP("nameTag"), new Vector3P("spawnPos", true)));

            //tag
            Dispatcher.Register("tag", "Manages tags stored in entities.", Tag.Action,
                P(new PlayerP("entity"), Lit("tagChange", "add", "remove"), new StringP("name")),
                P(new PlayerP("entity"), Lit("tagList", "list")));

            //teleport / tp
            foreach (var name in new[] { "teleport", "tp" })
            {
                Dispatcher.Register(name, "Teleports entities (players, mobs, etc.).", Teleport.Action,
                    P(new Vector3P("destination"), new BoolP("checkForBlocks", true)),
                    P(new PlayerP("destinationEntity"), new BoolP("checkForBlocks", true)),
                    P(new PlayerP("victim"), new Vector3P("destination"), new FloatP("yRot", true), new FloatP("xRot", true)),
                    P(new PlayerP("victim"), new Vector3P("destination"), Lit("tpFacing", "facing"), new Vector3P("lookAtPosition")),
                    P(new PlayerP("victim"), new PlayerP("destinationEntity"), new BoolP("checkForBlocks", true)));
            }

            //tell / w
            Dispatcher.Register("tell", "Sends a private message to one or more players.", Msg.Action, P(new PlayerP("target"), new StringP("message")));
            Dispatcher.Register("w", "Sends a private message to one or more players.", Msg.Action, P(new PlayerP("target"), new StringP("message")));

            //tellraw
            Dispatcher.Register("tellraw", "Sends a JSON message to players.", Tellraw.Action, P(new PlayerP("target"), new JsonP("raw json message")));

            //testfor
            Dispatcher.Register("testfor", "Counts entities (players, mobs, items, etc.) matching specified conditions.", Testfor.Action, P(new PlayerP("victim")));

            //testforblock
            Dispatcher.Register("testforblock", "Tests whether a certain block is in a specific location.", Testforblock.Action, P(new Vector3P("position"), BlockP("tileName")));

            //testforblocks
            Dispatcher.Register("testforblocks", "Tests whether the blocks in two regions match.", Testforblocks.Action,
                P(new Vector3P("begin"), new Vector3P("end"), new Vector3P("destination"), OptLit("testMode", "all", "masked")));

            //tickingarea
            //todo: needs server tick loop

            //time add | query | set
            Dispatcher.Register("time", "Changes or queries the world's game time.", Time.Action,
                P(Lit("timeAdd", "add"), new IntP("amount")),
                P(Lit("timeSet", "set"), new IntP("amount")),
                P(Lit("timeSet", "set"), Lit("timeSpec", "day", "noon", "sunset", "night", "midnight", "sunrise")),
                P(Lit("timeQuery", "query"), Lit("timeQueryType", "daytime", "gametime", "day")));

            //title / titleraw
            Dispatcher.Register("title", "Controls screen titles.", Title.Action,
                P(new PlayerP("player"), Lit("titleClear", "clear", "reset")),
                P(new PlayerP("player"), Lit("titleSet", "title", "subtitle", "actionbar"), new StringP("titleText")),
                P(new PlayerP("player"), Lit("titleTimes", "times"), new IntP("fadeIn"), new IntP("stay"), new IntP("fadeOut")));
            Dispatcher.Register("titleraw", "Controls screen titles with JSON messages.", Title.RawAction,
                P(new PlayerP("player"), Lit("titleClear", "clear", "reset")),
                P(new PlayerP("player"), Lit("titleSet", "title", "subtitle", "actionbar"), new JsonP("raw json titleText")),
                P(new PlayerP("player"), Lit("titleTimes", "times"), new IntP("fadeIn"), new IntP("stay"), new IntP("fadeOut")));

            //weather
            Dispatcher.Register("weather", "Sets the weather.", WeatherCommand.Action,
                P(Lit("weatherType", "clear", "rain", "thunder"), new IntP("duration", true)),
                P(Lit("weatherQuery", "query")));

            //xp
            //todo: needs experience attributes in AttributesValues and UpdateAttributes
        }
    }
}
