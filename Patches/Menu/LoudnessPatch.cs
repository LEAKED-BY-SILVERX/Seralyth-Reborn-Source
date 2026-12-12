using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200006B RID: 107
	[HarmonyPatch(typeof(GorillaSpeakerLoudness), "UpdateLoudness")]
	public class LoudnessPatch
	{
		// Token: 0x0600023E RID: 574 RVA: 0x00011877 File Offset: 0x0000FA77
		private static bool Prefix(GorillaSpeakerLoudness __instance, ref bool ___isMicEnabled, ref bool ___isSpeaking, ref float ___loudness)
		{
			return !LoudnessPatch.enabled || __instance.gameObject.name != "Local Gorilla Player";
		}

		// Token: 0x04000131 RID: 305
		public static bool enabled;
	}
}
