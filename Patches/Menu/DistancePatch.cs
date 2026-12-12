using System;
using HarmonyLib;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200004C RID: 76
	[HarmonyPatch(typeof(VRRig), "IsPositionInRange")]
	public class DistancePatch
	{
		// Token: 0x060001FC RID: 508 RVA: 0x00010B94 File Offset: 0x0000ED94
		public static void Postfix(VRRig __instance, ref bool __result, Vector3 position, float range)
		{
			NetPlayer netPlayer = RigUtilities.GetPlayerFromVRRig(__instance) ?? null;
			if ((DistancePatch.enabled && __instance.isLocal) || (netPlayer != null && Main.ShouldBypassChecks(netPlayer)))
			{
				__result = true;
			}
		}

		// Token: 0x04000112 RID: 274
		public static bool enabled;
	}
}
