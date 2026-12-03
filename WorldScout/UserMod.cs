using HarmonyLib;
using KMod;


namespace WorldScout
{
    public class UserMod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            Localization.RegisterForTranslation(typeof(STRINGS.WORLDSCOUT));
        }
    }
}
