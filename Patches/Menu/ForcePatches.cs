using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000056 RID: 86
	public class ForcePatches
	{
		// Token: 0x0400011F RID: 287
		public static bool enabled;

		// Token: 0x020001A8 RID: 424
		[HarmonyPatch(typeof(ForceVolume), "OnTriggerEnter")]
		public class OnTriggerEnter
		{
			// Token: 0x0600100F RID: 4111 RVA: 0x000B9882 File Offset: 0x000B7A82
			public static bool Prefix()
			{
				return !ForcePatches.enabled;
			}
		}

		// Token: 0x020001A9 RID: 425
		[HarmonyPatch(typeof(ForceVolume), "OnTriggerExit")]
		public class OnTriggerExit
		{
			// Token: 0x06001011 RID: 4113 RVA: 0x000B9894 File Offset: 0x000B7A94
			public static bool Prefix()
			{
				return !ForcePatches.enabled;
			}
		}

		// Token: 0x020001AA RID: 426
		[HarmonyPatch(typeof(ForceVolume), "OnTriggerStay")]
		public class OnTriggerStay
		{
			// Token: 0x06001013 RID: 4115 RVA: 0x000B98A6 File Offset: 0x000B7AA6
			public static bool Prefix()
			{
				return !ForcePatches.enabled;
			}
		}
	}
}
