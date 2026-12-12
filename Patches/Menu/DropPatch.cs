using System;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200005F RID: 95
	[HarmonyPatch(typeof(VRRig), "DroppedByPlayer")]
	public class DropPatch
	{
		// Token: 0x06000226 RID: 550 RVA: 0x000116AA File Offset: 0x0000F8AA
		public static bool Prefix(VRRig __instance, VRRig grabbedByRig, Vector3 throwVelocity)
		{
			return !GrabPatch.enabled;
		}
	}
}
