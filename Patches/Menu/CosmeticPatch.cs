using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000048 RID: 72
	[HarmonyPatch(typeof(VRRig), "IsItemAllowed")]
	public class CosmeticPatch
	{
		// Token: 0x060001F4 RID: 500 RVA: 0x00010A97 File Offset: 0x0000EC97
		public static void Postfix(VRRig __instance, ref bool __result)
		{
			if (CosmeticPatch.enabled)
			{
				__result = true;
			}
		}

		// Token: 0x0400010D RID: 269
		public static bool enabled;
	}
}
