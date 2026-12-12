using System;
using GorillaLocomotion;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000091 RID: 145
	[HarmonyPatch(typeof(GTPlayer), "GetSlidePercentage")]
	public class SlidePatch
	{
		// Token: 0x06000296 RID: 662 RVA: 0x0001263A File Offset: 0x0001083A
		public static void Postfix(GTPlayer __instance, ref float __result)
		{
			if (SlidePatch.everythingSlippery)
			{
				__result = 1f;
			}
			if (SlidePatch.everythingGrippy)
			{
				__result = 0f;
			}
			if (SlidePatch.minimalSlip)
			{
				__result *= 0.75f;
			}
		}

		// Token: 0x04000164 RID: 356
		public static bool everythingSlippery;

		// Token: 0x04000165 RID: 357
		public static bool everythingGrippy;

		// Token: 0x04000166 RID: 358
		public static bool minimalSlip;
	}
}
