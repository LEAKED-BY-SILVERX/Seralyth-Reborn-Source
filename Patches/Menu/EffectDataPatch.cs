using System;
using GorillaLocomotion;
using HarmonyLib;
using Photon.Pun;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200004E RID: 78
	[HarmonyPatch(typeof(VRRig), "SetHandEffectData")]
	public class EffectDataPatch
	{
		// Token: 0x06000201 RID: 513 RVA: 0x00010C4C File Offset: 0x0000EE4C
		private static bool Prefix(VRRig __instance, HandEffectContext effectContext, int audioClipIndex, bool isDownTap, bool isLeftHand, float handTapVolume, float handTapSpeed, Vector3 dirFromHitToHand)
		{
			if (EffectDataPatch.enabled && __instance.isLocal)
			{
				if (EffectDataPatch.doOverride)
				{
					effectContext.soundFX = VRRig.LocalRig.GetHandSurfaceData(audioClipIndex).audio;
					effectContext.speed = EffectDataPatch.overrideVolume;
					effectContext.soundVolume = EffectDataPatch.overrideVolume;
					if (NetworkSystem.Instance.InRoom && EffectDataPatch.tapMultiplier > 1)
					{
						for (int i = 0; i < EffectDataPatch.tapMultiplier; i++)
						{
							GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
							{
								audioClipIndex,
								isLeftHand,
								handTapSpeed
							});
						}
						Main.RPCProtection();
					}
					return false;
				}
				if (!EffectDataPatch.tapsEnabled)
				{
					effectContext.speed = 0f;
					effectContext.soundVolume = 0f;
					GorillaTagger.Instance.handTapVolume = 0f;
					GorillaTagger.Instance.handTapSpeed = 0f;
					GorillaTagger.Instance.audioClipIndex = -1;
					return false;
				}
				if (EffectDataPatch.material > 0)
				{
					GorillaTagger.Instance.audioClipIndex = EffectDataPatch.material;
					audioClipIndex = EffectDataPatch.material;
					if (isLeftHand)
					{
						GTPlayer.Instance.leftHand.materialTouchIndex = EffectDataPatch.material;
					}
					else
					{
						GTPlayer.Instance.rightHand.materialTouchIndex = EffectDataPatch.material;
					}
					effectContext.soundFX = VRRig.LocalRig.GetHandSurfaceData(EffectDataPatch.material).audio;
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000115 RID: 277
		public static bool enabled;

		// Token: 0x04000116 RID: 278
		public static bool tapsEnabled = true;

		// Token: 0x04000117 RID: 279
		public static bool doOverride;

		// Token: 0x04000118 RID: 280
		public static float overrideVolume = 99999f;

		// Token: 0x04000119 RID: 281
		public static int tapMultiplier = 1;

		// Token: 0x0400011A RID: 282
		public static int material = -1;
	}
}
