using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace RemoveBadHygieneWiki
{
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup()
        {
            new Harmony("RemoveBadHygieneWikiMod").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
        }
    }

    [HarmonyPatch]
    public static class WikiGizmo_Remove_Patch
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            var getGizmosTypes = new[]
            {
                "DubsBadHygiene.Building_AssignableFixture",
            };

            var compGetGizmosExtraTypes = new[]
            {
                "DubsBadHygiene.CompAirconBaseUnit",
                "DubsBadHygiene.CompAssignableToPawn_FixtureUnused",
                "DubsBadHygiene.CompBoiler",
                "DubsBadHygiene.CompHeatStore",
                "DubsBadHygiene.CompOxygenGenerationSystem",
                "DubsBadHygiene.CompWaterInlet",
                "DubsBadHygiene.CompWaterInletCryo",
                "DubsBadHygiene.CompWaterPumpingStation",
                "DubsBadHygiene.DBHCompTempControl",
            };

            foreach (var typeName in getGizmosTypes)
            {
                var type = AccessTools.TypeByName(typeName);
                if (type == null)
                {
                    Log.Error($"[RemoveBadHygieneWiki] Type not found: {typeName}");
                    continue;
                }
                var method = AccessTools.Method(type, "GetGizmos");
                if (method == null)
                {
                    Log.Error($"[RemoveBadHygieneWiki] GetGizmos method not found in: {typeName}");
                    continue;
                }
                yield return method;
            }

            foreach (var typeName in compGetGizmosExtraTypes)
            {
                var type = AccessTools.TypeByName(typeName);
                if (type == null)
                {
                    Log.Error($"[RemoveBadHygieneWiki] Type not found: {typeName}");
                    continue;
                }
                var method = AccessTools.Method(type, "CompGetGizmosExtra");
                if (method == null)
                {
                    Log.Error($"[RemoveBadHygieneWiki] CompGetGizmosExtra method not found in: {typeName}");
                    continue;
                }
                yield return method;
            }
        }

        public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result)
        {
            foreach (var gizmo in __result)
            {
                if (gizmo is Command_Action action && action.defaultLabel == "HygieneWiki".Translate())
                    continue;
                yield return gizmo;
            }
        }
    }
}
