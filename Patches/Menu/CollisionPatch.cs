using System;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000046 RID: 70
	[HarmonyPatch(typeof(SlingshotProjectile), "OnCollisionEnter")]
	public class CollisionPatch
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060001EE RID: 494 RVA: 0x000109E0 File Offset: 0x0000EBE0
		// (remove) Token: 0x060001EF RID: 495 RVA: 0x00010A14 File Offset: 0x0000EC14
		public static event Action<SlingshotProjectile, Collision> OnCollisionEnterEvent;

		// Token: 0x060001F0 RID: 496 RVA: 0x00010A47 File Offset: 0x0000EC47
		private static void Prefix(SlingshotProjectile __instance, Collision collision)
		{
			if (__instance != null && !__instance.dontDestroyOnHit && __instance.particleLaunched)
			{
				Action<SlingshotProjectile, Collision> onCollisionEnterEvent = CollisionPatch.OnCollisionEnterEvent;
				if (onCollisionEnterEvent == null)
				{
					return;
				}
				onCollisionEnterEvent(__instance, collision);
			}
		}
	}
}
