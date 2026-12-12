using System;
using GorillaLocomotion;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000066 RID: 102
	[HarmonyPatch(typeof(GTPlayer), "ApplyKnockback")]
	public class KnockbackPatch
	{
		// Token: 0x06000234 RID: 564 RVA: 0x000117AC File Offset: 0x0000F9AC
		public static bool Prefix(Vector3 direction, float speed)
		{
			return !KnockbackPatch.enabled;
		}

		// Token: 0x0400012E RID: 302
		public static bool enabled;
	}
}
