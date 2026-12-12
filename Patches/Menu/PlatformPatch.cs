using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000078 RID: 120
	[HarmonyPatch(typeof(SIGadgetPlatformDeployer), "OnUpdateAuthority")]
	public class PlatformPatch
	{
		// Token: 0x06000258 RID: 600 RVA: 0x00011A6E File Offset: 0x0000FC6E
		public static void Prefix(SIGadgetPlatformDeployer __instance, float dt)
		{
			if (PlatformPatch.enabled)
			{
				__instance.remainingRechargeTime = 0f;
			}
		}

		// Token: 0x04000143 RID: 323
		public static bool enabled;
	}
}
