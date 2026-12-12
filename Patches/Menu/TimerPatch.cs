using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.XR;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000095 RID: 149
	[HarmonyPatch(typeof(GorillaTagger), "LateUpdate")]
	public class TimerPatch
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x000128BF File Offset: 0x00010ABF
		public static void Prefix(GorillaTagger __instance)
		{
			if (TimerPatch.enabled)
			{
				TimerPatch.oldDeltaTime = Time.fixedDeltaTime;
				__instance._framerateUpdated = true;
				Time.fixedDeltaTime = 1f / XRDevice.refreshRate;
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000128E9 File Offset: 0x00010AE9
		public static void Postfix(GorillaTagger __instance)
		{
			if (TimerPatch.enabled)
			{
				Time.fixedDeltaTime = TimerPatch.oldDeltaTime;
			}
		}

		// Token: 0x04000170 RID: 368
		public static bool enabled;

		// Token: 0x04000171 RID: 369
		private static float oldDeltaTime;
	}
}
