using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000068 RID: 104
	[HarmonyPatch(typeof(LightningManager), "DoLightningStrike")]
	public class LightningPatch
	{
		// Token: 0x06000238 RID: 568 RVA: 0x00011826 File Offset: 0x0000FA26
		public static bool Prefix()
		{
			return !LightningPatch.enabled;
		}

		// Token: 0x04000130 RID: 304
		public static bool enabled;
	}
}
