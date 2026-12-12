using System;
using GorillaNetworking;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000072 RID: 114
	[HarmonyPatch(typeof(GorillaNetworkJoinTrigger), "OnBoxTriggered")]
	public class NetworkTriggerPatch
	{
		// Token: 0x0600024B RID: 587 RVA: 0x00011981 File Offset: 0x0000FB81
		public static bool Prefix()
		{
			return !NetworkTriggerPatch.enabled;
		}

		// Token: 0x04000136 RID: 310
		public static bool enabled;
	}
}
