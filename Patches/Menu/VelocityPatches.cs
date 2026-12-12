using System;
using GorillaLocomotion.Climbing;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200009B RID: 155
	public class VelocityPatches
	{
		// Token: 0x04000178 RID: 376
		public static bool enabled;

		// Token: 0x04000179 RID: 377
		public static float multipleFactor;

		// Token: 0x020001D5 RID: 469
		[HarmonyPatch(typeof(GorillaVelocityTracker), "GetAverageVelocity")]
		public class VelocityPatch
		{
			// Token: 0x06001078 RID: 4216 RVA: 0x000BA2B2 File Offset: 0x000B84B2
			public static void Postfix(GorillaVelocityTracker __instance, ref Vector3 __result, bool worldSpace = false, float maxTimeFromPast = 0.15f, bool doMagnitudeCheck = false)
			{
				if (VelocityPatches.enabled)
				{
					__result *= VelocityPatches.multipleFactor;
				}
			}
		}

		// Token: 0x020001D6 RID: 470
		[HarmonyPatch(typeof(GorillaVelocityTracker), "GetLatestVelocity")]
		public class VelocityPatch2
		{
			// Token: 0x0600107A RID: 4218 RVA: 0x000BA2D9 File Offset: 0x000B84D9
			public static void Postfix(GorillaVelocityTracker __instance, ref Vector3 __result, bool worldSpace = false)
			{
				if (VelocityPatches.enabled)
				{
					__result *= VelocityPatches.multipleFactor;
				}
			}
		}

		// Token: 0x020001D7 RID: 471
		[HarmonyPatch(typeof(GorillaVelocityEstimator), "TriggeredLateUpdate")]
		public class VelocityPatch3
		{
			// Token: 0x0600107C RID: 4220 RVA: 0x000BA300 File Offset: 0x000B8500
			public static void Postfix(GorillaVelocityEstimator __instance)
			{
				if (VelocityPatches.enabled)
				{
					__instance.linearVelocity *= VelocityPatches.multipleFactor;
					__instance.angularVelocity *= VelocityPatches.multipleFactor;
					__instance.handPos *= VelocityPatches.multipleFactor;
				}
			}
		}
	}
}
