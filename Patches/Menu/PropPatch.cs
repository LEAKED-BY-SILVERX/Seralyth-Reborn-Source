using System;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200007D RID: 125
	[HarmonyPatch(typeof(PropHuntHandFollower), "GeoCollisionPoint")]
	public class PropPatch
	{
		// Token: 0x06000264 RID: 612 RVA: 0x00011C2E File Offset: 0x0000FE2E
		public static void Postfix(ref Vector3 __result, Vector3 sourcePos, Vector3 targetPos)
		{
			if (PropPatch.enabled)
			{
				__result = targetPos;
			}
		}

		// Token: 0x0400014A RID: 330
		public static bool enabled;
	}
}
