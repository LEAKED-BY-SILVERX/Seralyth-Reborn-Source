using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000047 RID: 71
	[HarmonyPatch(typeof(SIGadgetChargeBlaster), "OnUpdateAuthority")]
	public class CooldownPatch
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00010A7B File Offset: 0x0000EC7B
		public static void Prefix(SIGadgetChargeBlaster __instance, float dt)
		{
			if (CooldownPatch.enabled)
			{
				__instance.fireCooldown = 0f;
			}
		}

		// Token: 0x0400010C RID: 268
		public static bool enabled;
	}
}
