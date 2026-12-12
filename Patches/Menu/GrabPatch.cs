using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200005E RID: 94
	[HarmonyPatch(typeof(VRRig), "GrabbedByPlayer")]
	public class GrabPatch
	{
		// Token: 0x06000224 RID: 548 RVA: 0x00011698 File Offset: 0x0000F898
		public static bool Prefix(VRRig __instance, VRRig grabbedByRig, bool grabbedBody, bool grabbedLeftHand, bool grabbedWithLeftHand)
		{
			return !GrabPatch.enabled;
		}

		// Token: 0x04000127 RID: 295
		public static bool enabled;
	}
}
