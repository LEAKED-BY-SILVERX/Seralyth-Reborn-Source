using System;
using GorillaNetworking;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200004A RID: 74
	[HarmonyPatch(typeof(CosmeticsController), "SetHideCosmeticsFromRemotePlayers")]
	internal class HideCosmeticsPatch
	{
		// Token: 0x060001F8 RID: 504 RVA: 0x00010B57 File Offset: 0x0000ED57
		private static bool Prefix(ref bool hideCosmetics)
		{
			if (HideCosmeticsPatch.enabled)
			{
				hideCosmetics = true;
			}
			return true;
		}

		// Token: 0x0400010F RID: 271
		public static bool enabled;
	}
}
