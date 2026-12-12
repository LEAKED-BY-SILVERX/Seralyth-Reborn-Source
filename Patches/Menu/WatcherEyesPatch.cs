using System;
using GorillaLocomotion;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200009C RID: 156
	[HarmonyPatch(typeof(HalloweenWatcherEyes), "Update")]
	public class WatcherEyesPatch
	{
		// Token: 0x060002AE RID: 686 RVA: 0x00012C2C File Offset: 0x00010E2C
		public static bool Prefix(HalloweenWatcherEyes __instance)
		{
			if (WatcherEyesPatch.enabled)
			{
				Quaternion rotation = Quaternion.LookRotation((GTPlayer.Instance.headCollider.transform.position - __instance.transform.position).normalized);
				__instance.leftEye.transform.rotation = rotation;
				__instance.rightEye.transform.rotation = rotation;
				return false;
			}
			return true;
		}

		// Token: 0x0400017A RID: 378
		public static bool enabled;
	}
}
