using Verse;

namespace WeaponDeterioration;

public class WeaponDeteriorationSettings : ModSettings
{
    public const int chanceForDamageDefault = 5;
    public int chanceForDamage = chanceForDamageDefault;

    public bool ExcludeUniqueWeapons = true;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref chanceForDamage, "chanceForDamage", chanceForDamageDefault);
        Scribe_Values.Look(ref ExcludeUniqueWeapons, "excludeUniqueWeapons", true);
    }
}
