using System;
using HarmonyLib;
using SeralythReborn.Mods;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000096 RID: 150
	[HarmonyPatch(typeof(VRRig), "PostTick")]
	public class TorsoPatch
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060002A3 RID: 675 RVA: 0x00012904 File Offset: 0x00010B04
		// (remove) Token: 0x060002A4 RID: 676 RVA: 0x00012938 File Offset: 0x00010B38
		public static event Action VRRigLateUpdate;

		// Token: 0x060002A5 RID: 677 RVA: 0x0001296C File Offset: 0x00010B6C
		public static void Postfix(VRRig __instance)
		{
			if (__instance.isLocal)
			{
				if (TorsoPatch.enabled)
				{
					Quaternion rotation = Quaternion.identity;
					switch (TorsoPatch.mode)
					{
					case 0:
						rotation = Quaternion.Euler(0f, Time.time * 180f % 360f, 0f);
						break;
					case 1:
						rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
						break;
					case 2:
						rotation = Quaternion.Euler(0f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y + 180f, 0f);
						break;
					case 3:
						rotation = Quaternion.Euler(0f, Movement.recBodyRotary.transform.rotation.eulerAngles.y, 0f);
						break;
					}
					__instance.transform.rotation = rotation;
					__instance.head.MapMine(__instance.scaleFactor, __instance.playerOffsetTransform);
					__instance.leftHand.MapMine(__instance.scaleFactor, __instance.playerOffsetTransform);
					__instance.rightHand.MapMine(__instance.scaleFactor, __instance.playerOffsetTransform);
				}
				Action vrrigLateUpdate = TorsoPatch.VRRigLateUpdate;
				if (vrrigLateUpdate == null)
				{
					return;
				}
				vrrigLateUpdate();
			}
		}

		// Token: 0x04000173 RID: 371
		public static bool enabled;

		// Token: 0x04000174 RID: 372
		public static int mode;
	}
}
