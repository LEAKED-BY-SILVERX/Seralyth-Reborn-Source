using System;
using GorillaLocomotion.Climbing;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000045 RID: 69
	[HarmonyPatch(typeof(GorillaHandClimber), "GetClosestClimbable")]
	public class ClimbablePatch
	{
		// Token: 0x060001EC RID: 492 RVA: 0x000108CC File Offset: 0x0000EACC
		private static void Postfix(GorillaHandClimber __instance, ref GorillaClimbable __result)
		{
			if (ClimbablePatch.enabled && __result == null)
			{
				int count = __instance.potentialClimbables.Count;
				if (count <= 1)
				{
					return;
				}
				Vector3 position = __instance.transform.position;
				Bounds bounds = __instance.col.bounds;
				float num = (__instance.col as SphereCollider).radius + 0.05f;
				GorillaClimbable gorillaClimbable = null;
				foreach (GorillaClimbable gorillaClimbable2 in __instance.potentialClimbables)
				{
					float num2;
					if (gorillaClimbable2.colliderCache)
					{
						if (!bounds.Intersects(gorillaClimbable2.colliderCache.bounds))
						{
							continue;
						}
						Vector3 b = gorillaClimbable2.colliderCache.ClosestPoint(position);
						num2 = Vector3.Distance(position, b);
					}
					else
					{
						num2 = Vector3.Distance(position, gorillaClimbable2.transform.position);
					}
					if (num2 < num)
					{
						gorillaClimbable = gorillaClimbable2;
						num = num2;
					}
				}
				__result = gorillaClimbable;
			}
		}

		// Token: 0x0400010A RID: 266
		public static bool enabled;
	}
}
