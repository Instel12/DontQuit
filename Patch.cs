using HarmonyLib;

namespace DontQuit
{
    [HarmonyPatch(typeof(GorillaQuitBox), "OnBoxTriggered")]
    class Patch
    {
        static bool Prefix()
        {
            Plugin.TP();
            return false;
        }
    }
}
