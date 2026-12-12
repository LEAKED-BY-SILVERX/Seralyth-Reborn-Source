using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200006C RID: 108
	[HarmonyPatch(typeof(HalloweenGhostChaser), "LateUpdate")]
	public class LucyPatch
	{
		// Token: 0x06000240 RID: 576 RVA: 0x0001189F File Offset: 0x0000FA9F
		public static bool Prefix()
		{
			return !LucyPatch.enabled;
		}

		// Token: 0x04000132 RID: 306
		public static bool enabled;
	}
}
