using System;
using GorillaLocomotion;
using HarmonyLib;
using SeralythReborn.Extensions;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000082 RID: 130
	[HarmonyPatch(typeof(TakeMyHand_HandLink), "OnRelease")]
	public class ReleasePatch
	{
		// Token: 0x06000272 RID: 626 RVA: 0x00011E3C File Offset: 0x0001003C
		public static bool Prefix(TakeMyHand_HandLink __instance, bool __result, DropZone zoneReleased, GameObject releasingHand)
		{
			if (ReleasePatch.enabled)
			{
				if (!__instance.myRig.isOfflineVRRig)
				{
					bool flag = false;
					TakeMyHand_HandLink takeMyHand_HandLink = (releasingHand == EquipmentInteractor.instance.leftHand) ? VRRig.LocalRig.leftHandLink : VRRig.LocalRig.rightHandLink;
					HandLinkAuthorityStatus handLinkAuthorityStatus = GTPlayer.Instance.TakeMyHand_GetSelfHandLinkAuthority();
					int num;
					HandLinkAuthorityStatus chainAuthority = takeMyHand_HandLink.GetChainAuthority(out num);
					if (handLinkAuthorityStatus.type >= HandLinkAuthorityType.ButtGrounded && chainAuthority.type < handLinkAuthorityStatus.type)
					{
						flag = true;
					}
					else if (takeMyHand_HandLink.myOtherHandLink.grabbedLink != null)
					{
						HandLinkAuthorityStatus chainAuthority2 = takeMyHand_HandLink.myOtherHandLink.GetChainAuthority(out num);
						if (chainAuthority2.type >= HandLinkAuthorityType.ButtGrounded && chainAuthority.type < chainAuthority2.type)
						{
							flag = true;
						}
					}
					if (flag)
					{
						Vector3 vector = (takeMyHand_HandLink.isLeftHand ? GTPlayer.Instance.LeftHand.velocityTracker : GTPlayer.Instance.RightHand.velocityTracker).GetAverageVelocity(true, 0.15f, false).normalized * 20f;
						__instance.myRig.GetNetView().SendRPC("DroppedByPlayer", __instance.myRig.GetPlayer(), new object[]
						{
							vector
						});
						__instance.myRig.ApplyLocalTrajectoryOverride(vector);
					}
					takeMyHand_HandLink.BreakLink();
				}
				return false;
			}
			return true;
		}

		// Token: 0x04000152 RID: 338
		public static bool enabled;
	}
}
