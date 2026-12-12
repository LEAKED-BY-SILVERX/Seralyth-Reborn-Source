using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000086 RID: 134
	[HarmonyPatch(typeof(HalloweenGhostChaser), "RiseGrabbedLocalPlayer")]
	public class RisePatch
	{
		// Token: 0x0600027B RID: 635 RVA: 0x00012119 File Offset: 0x00010319
		public static bool Prefix()
		{
			return !RisePatch.enabled;
		}

		// Token: 0x04000159 RID: 345
		public static bool enabled;
	}
}
