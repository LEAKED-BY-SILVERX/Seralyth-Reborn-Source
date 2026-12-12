using System;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000060 RID: 96
	[HarmonyPatch(typeof(GuardianRPCs), "GuardianLaunchPlayer")]
	public class LaunchPatch
	{
		// Token: 0x06000228 RID: 552 RVA: 0x000116BC File Offset: 0x0000F8BC
		public static bool Prefix(Vector3 velocity)
		{
			return !GrabPatch.enabled;
		}
	}
}
