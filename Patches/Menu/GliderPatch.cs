using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200005B RID: 91
	[HarmonyPatch(typeof(GliderHoldable), "Respawn")]
	public class GliderPatch
	{
		// Token: 0x0600021E RID: 542 RVA: 0x0001165C File Offset: 0x0000F85C
		public static bool Prefix()
		{
			return !GliderPatch.enabled;
		}

		// Token: 0x04000124 RID: 292
		public static bool enabled;
	}
}
