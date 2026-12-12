using System;
using GorillaTagScripts;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200006D RID: 109
	[HarmonyPatch(typeof(LurkerGhost), "ChangeState")]
	public class LurkerPatch
	{
		// Token: 0x06000242 RID: 578 RVA: 0x000118B1 File Offset: 0x0000FAB1
		public static bool Prefix(LurkerGhost __instance, LurkerGhost.ghostState newState)
		{
			return !LurkerPatch.enabled || newState != LurkerGhost.ghostState.possess || __instance.targetPlayer != NetworkSystem.Instance.LocalPlayer;
		}

		// Token: 0x04000133 RID: 307
		public static bool enabled;
	}
}
