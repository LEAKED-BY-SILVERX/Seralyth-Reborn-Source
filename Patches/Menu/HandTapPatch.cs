using System;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000062 RID: 98
	[HarmonyPatch(typeof(VRRigSerializer), "OnHandTapRPCShared")]
	public class HandTapPatch
	{
		// Token: 0x0600022C RID: 556 RVA: 0x000116E0 File Offset: 0x0000F8E0
		public static bool Prefix(VRRigSerializer __instance, int audioClipIndex, bool isDownTap, bool isLeftHand, float handTapSpeed, long packedDirFromHitToHand, PhotonMessageInfoWrapped info)
		{
			Action<VRRig, Vector3> onHandTap = HandTapPatch.OnHandTap;
			if (onHandTap != null)
			{
				onHandTap(__instance.vrrig, isLeftHand ? __instance.vrrig.leftHandTransform.position : __instance.vrrig.rightHandTransform.position);
			}
			return !HandTapPatch.enabled;
		}

		// Token: 0x04000129 RID: 297
		public static Action<VRRig, Vector3> OnHandTap;

		// Token: 0x0400012A RID: 298
		public static bool enabled;
	}
}
