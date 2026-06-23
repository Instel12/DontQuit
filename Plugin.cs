using BepInEx;
using GorillaLocomotion;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;
using Utilla.Attributes;

namespace DontQuit
{
    [BepInPlugin("instel.dontquit", "Don't Quit", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        void Awake()
        {
            Harmony harmony = new Harmony("instel.dontquit");
            harmony.PatchAll();
        }

        private static bool modded = false;

        [ModdedGamemodeJoin]
        public void joinmodded() => modded = true;

        [ModdedGamemodeLeave]
        public void leavemodded() => modded = false;

        public static void TP()
        {
            if (modded) PhotonNetwork.Disconnect();
            GTPlayer.Instance.TeleportTo(GameObject.Find("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Regional Transition/TreeRoomSpawnForestZone").transform, true, false);
        }
    }
}
