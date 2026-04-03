using HarmonyLib;

namespace PeakKick
{
    [HarmonyPatch(typeof(CharacterGrabbing), nameof(CharacterGrabbing.isKickMode), MethodType.Getter)]
    public static class CharacterGrabbing_isKickMode
    {
        public static bool Prefix(Character ___character, ref bool __result)
        {
            __result = ___character.data.isKicking || ___character.input.dropIsPressed;
            return false;
        }
    }
}
