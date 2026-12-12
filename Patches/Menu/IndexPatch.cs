using System;
using HarmonyLib;
using SeralythReborn.Mods;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000063 RID: 99
	[HarmonyPatch(typeof(SnowballThrowable), "GetRandomModelIndex")]
	public class IndexPatch
	{
		// Token: 0x0600022E RID: 558 RVA: 0x00011738 File Offset: 0x0000F938
		public static bool Prefix(SnowballThrowable __instance, ref int __result)
		{
			if (!IndexPatch.enabled)
			{
				return true;
			}
			if (__instance.localModels.Count == 0)
			{
				__result = -1;
				return false;
			}
			__instance.randModelIndex = Projectiles.targetProjectileIndex % __instance.localModels.Count;
			__result = Projectiles.targetProjectileIndex;
			return false;
		}

		// Token: 0x0400012B RID: 299
		public static bool enabled;
	}
}
