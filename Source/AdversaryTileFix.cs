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
                return type == null
                    ? null
                    : AccessTools.Method(type, "InspectLine", new[] { typeof(Settlement) });
            }

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var replacement = AccessTools.Method(typeof(AdversaryTileFix), nameof(GetTileId));

                foreach (var instruction in instructions)
                {
                    if (instruction.opcode == OpCodes.Callvirt &&
                        instruction.operand is MethodInfo called &&
                        called.Name == "get_Tile" &&
                        called.DeclaringType?.FullName == "RimWorld.Planet.WorldObject")
                    {
                        instruction.opcode = OpCodes.Call;
                        instruction.operand = replacement;
                    }

                    yield return instruction;
                }
            }
        }

        // RimWorld 1.7 exposes WorldObject.Tile as PlanetTile.
        // Convert the legacy int-returning call expected by Adversary to the tile ID.
        private static int GetTileId(WorldObject worldObject)
        {
            return worldObject.Tile.tileId;
        }
    }
}
