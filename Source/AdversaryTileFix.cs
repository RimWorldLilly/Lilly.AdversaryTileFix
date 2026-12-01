using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace Lilly.AdversaryTileFix
{
    [StaticConstructorOnStartup]
    public static class AdversaryTileFix
    {
        static AdversaryTileFix()
        {
            new Harmony("Lilly.AdversaryTileFix").PatchAll(Assembly.GetExecutingAssembly());
        }

        [HarmonyPatch]
        private static class InspectLine_Patch
        {
            private static MethodBase TargetMethod()
            {
                var type = AccessTools.TypeByName("Adversary.AdversaryWorldComponent");
                if (type == null)
                {
                    Log.Warning("[Lilly.AdversaryTileFix] Adversary.AdversaryWorldComponent was not found. Check that Rob.Adversary is loaded.");
                    return null;
                }

                var method = AccessTools.Method(type, "InspectLine", new[] { typeof(Settlement) });
                if (method == null)
                {
                    Log.Warning("[Lilly.AdversaryTileFix] AdversaryWorldComponent.InspectLine(Settlement) was not found. The installed Adversary version may have changed.");
                }

                return method;
            }

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var replacement = AccessTools.Method(typeof(AdversaryTileFix), nameof(GetTileId));
                var rewritten = new List<CodeInstruction>();
                var replaced = 0;

                foreach (var instruction in instructions)
                {
                    if ((instruction.opcode == OpCodes.Callvirt || instruction.opcode == OpCodes.Call) &&
                        instruction.operand is MethodInfo called &&
                        called.Name == "get_Tile" &&
                        called.DeclaringType?.FullName == "RimWorld.Planet.WorldObject" &&
                        called.ReturnType == typeof(int))
                    {
                        // Old Adversary IL expects int WorldObject.get_Tile().
                        // RimWorld 1.7 returns PlanetTile, so replace the old getter
                        // with a helper that returns PlanetTile.tileId.
                        instruction.opcode = OpCodes.Call;
                        instruction.operand = replacement;
                        replaced++;
                    }

                    rewritten.Add(instruction);
                }

                if (replaced == 0)
                {
                    Log.Warning("[Lilly.AdversaryTileFix] No legacy Int32 WorldObject.get_Tile() call was found in InspectLine(Settlement). The installed Adversary binary may differ from the expected version.");
                }
                else
                {
                    Log.Message("[Lilly.AdversaryTileFix] Replaced " + replaced + " legacy WorldObject.get_Tile() call(s) in AdversaryWorldComponent.InspectLine.");
                }

                return rewritten;
            }
        }

        // RimWorld 1.7 exposes WorldObject.Tile as PlanetTile.
        // Convert the legacy int-returning call expected by Adversary to the tile ID.
        private static int GetTileId(WorldObject worldObject)
        {
            return worldObject == null ? -1 : worldObject.Tile.tileId;
        }
    }
}
