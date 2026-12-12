using System;
using HarmonyLib;
using SeralythReborn.Mods;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200004F RID: 79
	[HarmonyPatch(typeof(GrowingSnowballThrowable), "OnEnable")]
	public class EnablePatch
	{
		// Token: 0x06000204 RID: 516 RVA: 0x00010DDE File Offset: 0x0000EFDE
		public static void Postfix(GrowingSnowballThrowable __instance)
		{
			if (EnablePatch.enabled)
			{
				__instance.IncreaseSize(Projectiles.SnowballSize);
			}
		}

		// Token: 0x0400011B RID: 283
		public static bool enabled;
	}
}
