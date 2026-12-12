using System;
using GorillaLocomotion;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000061 RID: 97
	[HarmonyPatch(typeof(GTPlayer), "TakeMyHand_ProcessMovement")]
	public class HandLinkPatch
	{
		// Token: 0x0600022A RID: 554 RVA: 0x000116CE File Offset: 0x0000F8CE
		public static bool Prefix(GTPlayer __instance)
		{
			return !HandLinkPatch.enabled;
		}

		// Token: 0x04000128 RID: 296
		public static bool enabled;
	}
}
