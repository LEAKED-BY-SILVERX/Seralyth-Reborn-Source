using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000058 RID: 88
	[HarmonyPatch(typeof(SIGadgetWristJet), "OnUpdateAuthority")]
	public class FuelPatch
	{
		// Token: 0x06000216 RID: 534 RVA: 0x0001132A File Offset: 0x0000F52A
		public static void Postfix(SIGadgetWristJet __instance, float dt)
		{
			if (FuelPatch.enabled)
			{
				__instance.currentFuel = __instance.fuelSize;
			}
		}

		// Token: 0x04000122 RID: 290
		public static bool enabled;
	}
}
