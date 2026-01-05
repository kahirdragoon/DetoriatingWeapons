using HarmonyLib;
using System.Drawing;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Verse;

namespace WeaponDeterioration;

public class WeaponDeteriorationMod : Mod
{
    public static WeaponDeteriorationSettings Settings = null!;

    public WeaponDeteriorationMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<WeaponDeteriorationSettings>();
        var harmony = new Harmony("kahirdragoon.weapondeterioration");
        harmony.PatchAll();
    }

    public override string SettingsCategory() => "Weapon Deterioration";

    public override void DoSettingsWindowContents(Rect inRect)
    {
        Listing_Standard list = new Listing_Standard();
        list.Begin(inRect);

        list.Label($"Chance of weapons losing 1 hit point per usage: {Settings.chanceForDamage}%");

        Settings.chanceForDamage = Mathf.RoundToInt(list.Slider(Settings.chanceForDamage, 0f, 100f));

        list.Gap(12f);
        
        list.CheckboxLabeled("Exclude Unique Weapons", ref Settings.ExcludeUniqueWeapons);

        list.End();
    }
}
