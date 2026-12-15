using GorillaSteps.Scripts;
using HarmonyLib;
using UnityEngine;
using TMPro;

namespace GorillaSteps.Patches
{
    [HarmonyPatch(typeof(GorillaTagger), "ProcessHandTapping"), HarmonyWrapSafe]
    class HandTapPatch : MonoBehaviour
    {
        public static int steps_count;
        static float lastTap = -1f;

        static void Prefix(ref bool wasHandTouching, out bool __state)
        {
            __state = wasHandTouching;
        }

        static void Postfix(GorillaTagger __instance, ref bool wasHandTouching, ref float lastTapTime, bool __state)
        {
            int audioClipIndex = __instance.audioClipIndex;
            bool tapped = !__state && wasHandTouching && lastTapTime == Time.time;

            float current = Time.time;
            if (tapped && (current - lastTap > 0.2f) && (__instance.handTapSpeed > 1.2f) && !(audioClipIndex == 67 || audioClipIndex == 66 || audioClipIndex == 271))
            {
                lastTap = current;
                steps_count++;
                Plugin.steps_text.GetComponent<TextMeshPro>().text = $"{steps_count}";
                if (steps_count % 100 == 0) { DataSystem.SaveData(); }
            }
        }
    }
}
