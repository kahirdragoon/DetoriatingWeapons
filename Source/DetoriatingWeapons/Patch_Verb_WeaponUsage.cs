using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Reflection;
using Verse;

namespace WeaponDeterioration;

[HarmonyPatch]
public static class Patch_Verb_WeaponUsage
{
    static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(Verb_MeleeAttack), "TryCastShot");
        yield return AccessTools.Method(typeof(Verb), "TryCastNextBurstShot"); ;
    }

    static void Postfix(Verb __instance)
    {
        var weapon = __instance.EquipmentSource;
        if (weapon == null)
            return;

        if(!weapon.def.IsMeleeWeapon && !weapon.def.IsRangedWeapon)
            return;

        var settings = WeaponDeteriorationMod.Settings;

        if(settings.ExcludeUniqueWeapons && weapon.TryGetComp<CompUniqueWeapon>() != null)
            return;

        if (Rand.Range(0, 100) < settings.chanceForDamage)
            weapon.HitPoints--;
    }
}
