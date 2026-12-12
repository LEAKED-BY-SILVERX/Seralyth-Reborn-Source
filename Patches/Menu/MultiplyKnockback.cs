using System;
using GorillaLocomotion;
using HarmonyLib;
using SeralythReborn.Mods;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200006F RID: 111
	[HarmonyPatch(typeof(GTPlayer), "ApplyKnockback")]
	public class MultiplyKnockback
	{
		// Token: 0x06000246 RID: 582 RVA: 0x000118E8 File Offset: 0x0000FAE8
		public static void Prefix(ref float speed)
		{
			if (MultiplyKnockback.enabled)
			{
				speed = speed * (float)Movement.multiplicationAmount / 10f;
			}
		}

		// Token: 0x04000134 RID: 308
		public static bool enabled;
	}
}
