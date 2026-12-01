using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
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
                return AccessTools.Method("Adversary.AdversaryWorldComponent:InspectLine");
            }

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var legacyGetter = AccessTools.Method(typeof(WorldObject), "get_Tile", Type.EmptyTypes);
                var replacement = AccessTools.Method(typeof(AdversaryTileFix), nameof(GetTileId));

                foreach (var instruction in instructions)
                {
                    if (legacyGetter != null &&
                        instruction.opcode == OpCodes.Callvirt &&
                        instruction.operand is MethodInfo called &&
                        called.Name == legacyGetter.Name &&
                        called.DeclaringType == typeof(WorldObject) &&
                        called.ReturnType == typeof(int))
                    {
                        instruction.opcode = OpCodes.Call;
                        instruction.operand = replacement;
                    }

                    yield return instruction;
                }
            }
        }

        // RimWorld 1.7 exposes WorldObject.Tile as PlanetTile rather than int.
        // Convert to the legacy numeric tile ID where the old caller expects an int.
        private static int GetTileId(WorldObject worldObject)
        {
            return worldObject.Tile.tileId;
        }
    }
}
