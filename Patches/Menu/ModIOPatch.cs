using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200006E RID: 110
	[HarmonyPatch(typeof(ModIOManager), "OnJoinedRoom")]
	public class ModIOPatch
	{
		// Token: 0x06000244 RID: 580 RVA: 0x000118DD File Offset: 0x0000FADD
		public static bool Prefix(VRRig __instance)
		{
			return false;
		}
	}
}
