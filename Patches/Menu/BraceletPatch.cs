using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000042 RID: 66
	[HarmonyPatch(typeof(VRRig), "UpdateFriendshipBracelet")]
	public class BraceletPatch
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x0001082A File Offset: 0x0000EA2A
		public static bool Prefix(VRRig __instance)
		{
			return !BraceletPatch.enabled;
		}

		// Token: 0x04000106 RID: 262
		public static bool enabled;
	}
}
