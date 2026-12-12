using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaGameModes;
using GorillaLocomotion;
using GorillaLocomotion.Climbing;
using GorillaLocomotion.Swimming;
using GorillaNetworking;
using GorillaTag;
using GorillaTag.Cosmetics;
using GorillaTag.Rendering;
using GorillaTagScripts;
using GorillaTagScripts.Builder;
using Ionic.Zlib;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice;
using Photon.Voice.Unity;
using Photon.Voice.Unity.UtilityScripts;
using PlayFab;
using PlayFab.ClientModels;
using POpusCodec.Enums;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Classes.Mods;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using UnityEngine;
using UnityEngine.Windows.Speech;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A2 RID: 162
	public static class Fun
	{
		// Token: 0x060003F1 RID: 1009 RVA: 0x0001E7DC File Offset: 0x0001C9DC
		public static void FixHead()
		{
			VRRig.LocalRig.head.trackingRotationOffset.x = 0f;
			VRRig.LocalRig.head.trackingRotationOffset.y = 0f;
			VRRig.LocalRig.head.trackingRotationOffset.z = 0f;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001E834 File Offset: 0x0001CA34
		public static void UpsideDownHead()
		{
			VRRig.LocalRig.head.trackingRotationOffset.z = 180f;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0001E84F File Offset: 0x0001CA4F
		public static void BrokenNeck()
		{
			VRRig.LocalRig.head.trackingRotationOffset.z = 90f;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0001E86A File Offset: 0x0001CA6A
		public static void BackwardsHead()
		{
			VRRig.LocalRig.head.trackingRotationOffset.y = 180f;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0001E885 File Offset: 0x0001CA85
		public static void SidewaysHead()
		{
			VRRig.LocalRig.head.trackingRotationOffset.y = 90f;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001E8A0 File Offset: 0x0001CAA0
		public static void HeadBang()
		{
			if (Time.time > Fun.lastBangTime)
			{
				VRRig.LocalRig.head.trackingRotationOffset.x = 50f;
				Fun.lastBangTime = Time.time + 60f / Fun.BPM;
				return;
			}
			VRRig.LocalRig.head.trackingRotationOffset.x = Mathf.Lerp(VRRig.LocalRig.head.trackingRotationOffset.x, 0f, 0.1f);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0001E920 File Offset: 0x0001CB20
		public static void ApplySoundboardVolume(int index)
		{
			Fun.soundboardVolumeIndex = (float)index * 0.05f;
			VoiceManager.Get(1, null).ClipVolume = Fun.soundboardVolumeIndex;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001E940 File Offset: 0x0001CB40
		public static void ApplySoundboardSpeed(int index)
		{
			Fun.soundboardSpeedIndex = (float)index * 0.05f;
			VoiceManager.Get(1, null).ClipSpeed = Fun.soundboardSpeedIndex;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001E960 File Offset: 0x0001CB60
		public static void ApplyHeadSpinSpeed(int index)
		{
			Fun.headSpinIndex = index;
			Fun.headSpinSpeed = Fun.HeadSpinSpeedAmounts[index];
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001E974 File Offset: 0x0001CB74
		public static void SpinHead(string axis)
		{
			if (VRRig.LocalRig.enabled)
			{
				string a = axis.ToLower();
				if (a == "x")
				{
					VRMap head = VRRig.LocalRig.head;
					head.trackingRotationOffset.x = head.trackingRotationOffset.x + Fun.headSpinSpeed;
					return;
				}
				if (a == "y")
				{
					VRMap head2 = VRRig.LocalRig.head;
					head2.trackingRotationOffset.y = head2.trackingRotationOffset.y + Fun.headSpinSpeed;
					return;
				}
				if (!(a == "z"))
				{
					return;
				}
				VRMap head3 = VRRig.LocalRig.head;
				head3.trackingRotationOffset.z = head3.trackingRotationOffset.z + Fun.headSpinSpeed;
				return;
			}
			else
			{
				string a = axis.ToLower();
				if (a == "x")
				{
					VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.head.rigTarget.transform.rotation.eulerAngles + new Vector3(Fun.headSpinSpeed, 0f, 0f));
					return;
				}
				if (a == "y")
				{
					VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.head.rigTarget.transform.rotation.eulerAngles + new Vector3(0f, Fun.headSpinSpeed, 0f));
					return;
				}
				if (!(a == "z"))
				{
					return;
				}
				VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.head.rigTarget.transform.rotation.eulerAngles + new Vector3(0f, 0f, Fun.headSpinSpeed));
				return;
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001EB58 File Offset: 0x0001CD58
		public static void SpazHead(string axis)
		{
			int num = Random.Range(0, 360);
			string a = axis.ToLower();
			if (a == "x")
			{
				VRRig.LocalRig.head.trackingRotationOffset.x = (float)num;
				return;
			}
			if (a == "y")
			{
				VRRig.LocalRig.head.trackingRotationOffset.y = (float)num;
				return;
			}
			if (!(a == "z"))
			{
				return;
			}
			VRRig.LocalRig.head.trackingRotationOffset.z = (float)num;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001EBE4 File Offset: 0x0001CDE4
		public static void FlipHands()
		{
			Vector3 vector = GorillaTagger.Instance.leftHandTransform.position;
			Vector3 vector2 = GorillaTagger.Instance.rightHandTransform.position;
			Quaternion rotation = GorillaTagger.Instance.leftHandTransform.rotation;
			Quaternion rotation2 = GorillaTagger.Instance.rightHandTransform.rotation;
			GTPlayer.Instance.GetControllerTransform(false).transform.position = vector;
			GTPlayer.Instance.GetControllerTransform(true).transform.position = vector2;
			GTPlayer.Instance.GetControllerTransform(false).transform.rotation = rotation;
			GTPlayer.Instance.GetControllerTransform(true).transform.rotation = rotation2;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001EC89 File Offset: 0x0001CE89
		public static void FixHandTaps()
		{
			EffectDataPatch.enabled = false;
			EffectDataPatch.tapsEnabled = true;
			EffectDataPatch.doOverride = false;
			EffectDataPatch.overrideVolume = 0.1f;
			EffectDataPatch.tapMultiplier = 1;
			GorillaTagger.Instance.handTapVolume = 0.1f;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001ECBC File Offset: 0x0001CEBC
		public static void LoudHandTaps()
		{
			EffectDataPatch.enabled = true;
			EffectDataPatch.tapsEnabled = true;
			EffectDataPatch.doOverride = true;
			EffectDataPatch.overrideVolume = 99999f;
			EffectDataPatch.tapMultiplier = 10;
			GorillaTagger.Instance.handTapVolume = 99999f;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001ECF0 File Offset: 0x0001CEF0
		public static void SilentHandTaps()
		{
			EffectDataPatch.enabled = true;
			EffectDataPatch.tapsEnabled = false;
			EffectDataPatch.doOverride = false;
			EffectDataPatch.overrideVolume = 0f;
			EffectDataPatch.tapMultiplier = 0;
			GorillaTagger.Instance.handTapVolume = 0f;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0001ED23 File Offset: 0x0001CF23
		public static void SilentHandTapsOnTag()
		{
			if (VRRig.LocalRig.IsTagged())
			{
				Fun.SilentHandTaps();
				return;
			}
			Fun.FixHandTaps();
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001ED3C File Offset: 0x0001CF3C
		public static void InstantParty()
		{
			if (Time.time > Fun.instantPartyDelay)
			{
				Fun.instantPartyDelay = Time.time + 0.1f;
				FriendshipGroupDetection.Instance.suppressPartyCreationUntilTimestamp = 0f;
				FriendshipGroupDetection.Instance.groupCreateAfterTimestamp = 0f;
				List<int> provisionalMembers = FriendshipGroupDetection.Instance.playersInProvisionalGroup;
				if (provisionalMembers.Count > 0)
				{
					Color color = GTColor.RandomHSV(FriendshipGroupDetection.Instance.braceletRandomColorHSVRanges);
					FriendshipGroupDetection.Instance.myBraceletColor = color;
					List<int> list = new List<int>
					{
						PhotonNetwork.LocalPlayer.ActorNumber
					};
					list.AddRange(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerListOthers, (Player player) => FriendshipGroupDetection.Instance.IsInMyGroup(player.UserId) || provisionalMembers.Contains(player.ActorNumber)), (Player player) => player.ActorNumber));
					FriendshipGroupDetection.Instance.SendPartyFormedRPC(FriendshipGroupDetection.PackColor(color), list.ToArray(), false);
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001EE3A File Offset: 0x0001D03A
		public static IEnumerator EnableRig()
		{
			return new Fun.<EnableRig>d__27(0);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001EE44 File Offset: 0x0001D044
		public static void BetaWaterSplash(Vector3 splashPosition, Quaternion splashRotation, float splashScale = 4f, float boundingRadius = 100f, bool bigSplash = true, bool enteringWater = false, object general = null, bool bypassDelay = false)
		{
			if (Fun.CanCallWaterSplashNow() || bypassDelay)
			{
				try
				{
					if (general == null)
					{
						general = RpcTarget.All;
					}
					splashScale = Mathf.Clamp(splashScale, 1E-05f, 1f);
					boundingRadius = Mathf.Clamp(boundingRadius, 0.0001f, 0.5f);
					if ((GorillaTagger.Instance.bodyCollider.transform.position - splashPosition).sqrMagnitude >= 8.5f)
					{
						VRRig.LocalRig.transform.position = splashPosition;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
					}
					object[] parameters = new object[]
					{
						splashPosition,
						splashRotation,
						splashScale,
						boundingRadius,
						bigSplash,
						enteringWater
					};
					NetPlayer netPlayer = general as NetPlayer;
					if (netPlayer == null)
					{
						if (general is RpcTarget)
						{
							RpcTarget rpcTarget = (RpcTarget)general;
							if (rpcTarget == RpcTarget.All)
							{
								ObjectPools.instance.Instantiate(GTPlayer.Instance.waterParams.rippleEffect, splashPosition, splashRotation, GTPlayer.Instance.waterParams.rippleEffectScale * boundingRadius * 2f, true);
								ObjectPools.instance.Instantiate(GTPlayer.Instance.waterParams.splashEffect, splashPosition, splashRotation, splashScale, true).GetComponent<WaterSplashEffect>().PlayEffect(bigSplash, enteringWater, splashScale, null);
								rpcTarget = RpcTarget.Others;
							}
							GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", rpcTarget, parameters);
						}
						else
						{
							int[] array = general as int[];
							if (array != null)
							{
								if (array.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber))
								{
									ObjectPools.instance.Instantiate(GTPlayer.Instance.waterParams.rippleEffect, splashPosition, splashRotation, GTPlayer.Instance.waterParams.rippleEffectScale * boundingRadius * 2f, true);
								}
								VRRig.LocalRig.GetPhotonView().RPC("RPC_PlaySplashEffect", new RaiseEventOptions
								{
									TargetActors = array
								}, parameters);
							}
						}
					}
					else
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", RigUtilities.NetPlayerToPlayer(netPlayer), parameters);
					}
					Main.RPCProtection();
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001F088 File Offset: 0x0001D288
		public static void WaterSplashHands()
		{
			if (Time.time > Fun.splashDel && (Main.rightGrab || Main.leftGrab))
			{
				Fun.BetaWaterSplash(Main.rightGrab ? GorillaTagger.Instance.rightHandTransform.position : GorillaTagger.Instance.leftHandTransform.position, Main.rightGrab ? GorillaTagger.Instance.rightHandTransform.rotation : GorillaTagger.Instance.leftHandTransform.rotation, 4f, 100f, true, false, null, false);
				Fun.splashDel = Time.time + 0.1f;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001F120 File Offset: 0x0001D320
		public static void GiveWaterSplashHandsGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && (Main.lockTarget.rightMiddle.calcT > 0.5f || Main.lockTarget.leftMiddle.calcT > 0.5f) && Time.time > Fun.splashDel)
				{
					Vector3 splashPosition = (Main.lockTarget.rightMiddle.calcT > 0.5f) ? Main.lockTarget.rightHandTransform.position : Main.lockTarget.leftHandTransform.position;
					Quaternion splashRotation = (Main.lockTarget.rightMiddle.calcT > 0.5f) ? Main.lockTarget.rightHandTransform.rotation : Main.lockTarget.leftHandTransform.rotation;
					Fun.BetaWaterSplash(splashPosition, splashRotation, 4f, 100f, true, false, null, false);
					Fun.splashDel = Time.time + 0.1f;
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001F278 File Offset: 0x0001D478
		public static bool CanCallWaterSplashNow()
		{
			float time = Time.time;
			int num = -1;
			float num2 = time + 10f;
			for (int i = 0; i < WaterVolume.splashRPCSendTimes.Length; i++)
			{
				if (WaterVolume.splashRPCSendTimes[i] < num2)
				{
					num2 = WaterVolume.splashRPCSendTimes[i];
					num = i;
				}
			}
			if (num != -1 && time - 0.5f > num2)
			{
				WaterVolume.splashRPCSendTimes[num] = time;
				return true;
			}
			return false;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001F2D4 File Offset: 0x0001D4D4
		public static void WaterSplashAura()
		{
			Fun.BetaWaterSplash(VRRig.LocalRig.transform.position + RandomUtilities.RandomVector3(2f), RandomUtilities.RandomQuaternion(360f), 4f, 100f, true, false, null, false);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0001F314 File Offset: 0x0001D514
		public static void OrbitWaterSplash()
		{
			Fun.BetaWaterSplash(GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos((float)Time.frameCount / 30f), 1f, MathF.Sin((float)Time.frameCount / 30f)), RandomUtilities.RandomQuaternion(360f), 4f, 100f, true, false, null, false);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0001F384 File Offset: 0x0001D584
		public static void WaterSplashGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					Fun.BetaWaterSplash(item.transform.position, RandomUtilities.RandomQuaternion(360f), 4f, 100f, true, false, null, false);
				}
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001F3E0 File Offset: 0x0001D5E0
		public static void WaterSplashAll()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Fun.CanCallWaterSplashNow())
				{
					VRRig.LocalRig.transform.position = vrrig.transform.position;
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							vrrig.Creator.ActorNumber
						}
					}, 0, 0f);
					Fun.BetaWaterSplash(vrrig.head.rigTarget.position, RandomUtilities.RandomQuaternion(360f), 4f, 100f, true, false, null, true);
				}
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0001F4B8 File Offset: 0x0001D6B8
		public static void WaterSplashOnTouch()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.IsLocal(true) && vrrig.IsBeingTouched(null, 0.35f))
				{
					Fun.BetaWaterSplash(vrrig.head.rigTarget.position, RandomUtilities.RandomQuaternion(360f), 4f, 100f, true, false, null, false);
				}
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0001F548 File Offset: 0x0001D748
		public static void WaterSplashWalk()
		{
			if (GTPlayer.Instance.IsHandTouching(true))
			{
				RaycastHit lastHitInfoHand = GTPlayer.Instance.lastHitInfoHand;
				Fun.BetaWaterSplash(GorillaTagger.Instance.leftHandTransform.position, Quaternion.Euler(lastHitInfoHand.normal), 4f, 100f, true, false, null, false);
				return;
			}
			if (GTPlayer.Instance.IsHandTouching(false))
			{
				RaycastHit lastHitInfoHand2 = GTPlayer.Instance.lastHitInfoHand;
				Fun.BetaWaterSplash(GorillaTagger.Instance.rightHandTransform.position, Quaternion.Euler(lastHitInfoHand2.normal), 4f, 100f, true, false, null, false);
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0001F5E4 File Offset: 0x0001D7E4
		public static void Boop(int sound = 84)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					float num = Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, vrrig.headMesh.transform.position);
					float num2 = Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, vrrig.headMesh.transform.position);
					float num3 = 0.275f;
					if (!flag)
					{
						flag = (num < num3);
					}
					if (!flag2)
					{
						flag2 = (num2 < num3);
					}
				}
			}
			if (flag && !Fun.lastlhboop)
			{
				if (NetworkSystem.Instance.InRoom)
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
					{
						sound,
						true,
						999999f
					});
					Main.RPCProtection();
				}
				else
				{
					VRRig.LocalRig.PlayHandTapLocal(sound, true, 999999f);
				}
			}
			if (flag2 && !Fun.lastrhboop)
			{
				if (NetworkSystem.Instance.InRoom)
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
					{
						sound,
						false,
						999999f
					});
					Main.RPCProtection();
				}
				else
				{
					VRRig.LocalRig.PlayHandTapLocal(sound, false, 999999f);
				}
			}
			Fun.lastlhboop = flag;
			Fun.lastrhboop = flag2;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0001F780 File Offset: 0x0001D980
		public static void AutoClicker()
		{
			Fun.autoclickstate = !Fun.autoclickstate;
			if (Main.leftTrigger > 0.5f)
			{
				ControllerInputPoller.instance.leftControllerIndexFloat = (Fun.autoclickstate ? 1f : 0f);
				VRRig.LocalRig.leftHand.calcT = (Fun.autoclickstate ? 1f : 0f);
				VRRig.LocalRig.leftHand.MapMyFinger(1f);
			}
			if (Main.rightTrigger > 0.5f)
			{
				ControllerInputPoller.instance.rightControllerIndexFloat = (Fun.autoclickstate ? 1f : 0f);
				VRRig.LocalRig.rightHand.calcT = (Fun.autoclickstate ? 1f : 0f);
				VRRig.LocalRig.rightHand.MapMyFinger(1f);
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0001F85C File Offset: 0x0001DA5C
		public static void EventReceived_KeyboardTracker(EventData data)
		{
			try
			{
				if (data.Code == 200)
				{
					string a = PhotonNetwork.PhotonServerSettings.RpcList[int.Parse(((Hashtable)data.CustomData)[5].ToString())];
					object[] array = (object[])((Hashtable)data.CustomData)[4];
					if (a == "RPC_PlayHandTap" && (int)array[0] == 66)
					{
						VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender, false));
						Transform transform = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/GorillaComputerObject/ComputerUI/keyboard (1)").transform;
						if (Vector3.Distance(vrrigFromPlayer.transform.position, transform.position) < 3f)
						{
							string n = ((bool)array[1]) ? "rig/hand.L/palm.01.L/f_index.01.L/f_index.02.L/f_index.03.L/f_index.03.L_end" : "rig/hand.R/palm.01.R/f_index.01.R/f_index.02.R/f_index.03.R/f_index.03.R_end";
							Vector3 b = vrrigFromPlayer.gameObject.transform.Find(n).position;
							GameObject gameObject = transform.Find("Buttons/Keys").gameObject;
							float num = float.MaxValue;
							string text = "[Null]";
							foreach (object obj in gameObject.transform)
							{
								Transform transform2 = (Transform)obj;
								float num2 = Vector3.Distance(transform2.position, b);
								if (num2 < num)
								{
									num = num2;
									text = Main.ToTitleCase(transform2.name);
								}
							}
							if (text.Length > 1)
							{
								text = "[" + text + "]";
							}
							bool flag = false;
							for (int i = 0; i < Fun.keyLogs.Count; i++)
							{
								object[] array2 = Fun.keyLogs[i];
								if ((VRRig)array2[0] == vrrigFromPlayer)
								{
									flag = true;
									string text2 = (string)array2[1];
									object[] array3 = Fun.keyLogs[i];
									int num3 = 1;
									string text3;
									if (!text.Contains("Delete"))
									{
										text3 = text2 + text;
									}
									else if (text2.Length != 0)
									{
										string text4 = text2;
										text3 = text4.Substring(0, text4.Length - 1);
									}
									else
									{
										text3 = text2;
									}
									array3[num3] = text3;
									Fun.keyLogs[i][2] = Time.time + 5f;
									break;
								}
							}
							if (!flag && !text.Contains("Delete"))
							{
								Fun.keyLogs.Add(new object[]
								{
									vrrigFromPlayer,
									text,
									Time.time + 5f
								});
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0001FB28 File Offset: 0x0001DD28
		public static void EnableKeyboardTracker()
		{
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			Action<EventData> value;
			if ((value = Fun.<>O.<0>__EventReceived_KeyboardTracker) == null)
			{
				value = (Fun.<>O.<0>__EventReceived_KeyboardTracker = new Action<EventData>(Fun.EventReceived_KeyboardTracker));
			}
			networkingClient.EventReceived += value;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001FB50 File Offset: 0x0001DD50
		public static void KeyboardTracker()
		{
			if (Fun.keyLogs.Count > 0)
			{
				foreach (object[] array in Enumerable.ToList<object[]>(Enumerable.Where<object[]>(Fun.keyLogs, (object[] keylog) => Time.time > (float)keylog[2])))
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>KEYLOGS</color><color=grey>]</color> " + (string)array[1], 5000, true);
					Fun.keyLogs.Remove(array);
				}
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0001FC00 File Offset: 0x0001DE00
		public static void DisableKeyboardTracker()
		{
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			Action<EventData> value;
			if ((value = Fun.<>O.<0>__EventReceived_KeyboardTracker) == null)
			{
				value = (Fun.<>O.<0>__EventReceived_KeyboardTracker = new Action<EventData>(Fun.EventReceived_KeyboardTracker));
			}
			networkingClient.EventReceived -= value;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001FC28 File Offset: 0x0001DE28
		public static void PreloadTagSounds()
		{
			foreach (string str in new string[]
			{
				"firstblood",
				"doublekill",
				"triplekill",
				"killingspree",
				"wickedsick",
				"monsterkill",
				"rampage"
			})
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/TagSounds/" + str + ".ogg", "Audio/Mods/Fun/TagSounds/" + str + ".ogg", null);
			}
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001FCAC File Offset: 0x0001DEAC
		public static void Freecam()
		{
			if (Fun.FreeCamObject == null)
			{
				Fun.FreeCamObject = new GameObject("SeralythReborn_CameraObj");
				Fun.FreeCamObject.transform.position = GorillaTagger.Instance.headCollider.transform.position;
			}
			Camera orAddComponent = Fun.FreeCamObject.GetOrAddComponent<Camera>();
			orAddComponent.nearClipPlane = 0.01f;
			orAddComponent.cameraType = CameraType.Game;
			Vector3 vector = new Vector3(Main.leftJoystick.x, Main.rightJoystick.y, Main.leftJoystick.y);
			Vector3 a = GTPlayer.Instance.bodyCollider.transform.forward.X_Z();
			Vector3 a2 = GTPlayer.Instance.bodyCollider.transform.right.X_Z();
			Vector3 vector2 = vector.x * a2 + vector.y * Vector3.up + vector.z * a;
			vector2 *= Movement.FlySpeed;
			Fun.CameraVelocity = Vector3.Lerp(Fun.CameraVelocity, vector2, 0.12875f);
			Fun.FreeCamObject.transform.position += Fun.CameraVelocity * Time.unscaledDeltaTime;
			Fun.FreeCamObject.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0001FE0C File Offset: 0x0001E00C
		public static void ThirdPersonCamera()
		{
			if (Fun.FreeCamObject == null)
			{
				Fun.FreeCamObject = new GameObject("SeralythReborn_CameraObj");
				Fun.FreeCamObject.transform.position = GorillaTagger.Instance.headCollider.transform.position;
			}
			Camera orAddComponent = Fun.FreeCamObject.GetOrAddComponent<Camera>();
			orAddComponent.nearClipPlane = 0.01f;
			orAddComponent.cameraType = CameraType.Game;
			Fun.FreeCamObject.transform.position = GorillaTagger.Instance.bodyCollider.transform.TransformPoint(new Vector3(0f, 0.5f, -1.5f));
			Fun.FreeCamObject.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001FED0 File Offset: 0x0001E0D0
		public static void FlipCamera()
		{
			if (Fun.FreeCamObject == null)
			{
				Fun.FreeCamObject = new GameObject("SeralythReborn_CameraObj");
				Fun.FreeCamObject.transform.position = GorillaTagger.Instance.headCollider.transform.position;
			}
			Camera orAddComponent = Fun.FreeCamObject.GetOrAddComponent<Camera>();
			orAddComponent.nearClipPlane = 0.01f;
			orAddComponent.cameraType = CameraType.Game;
			Fun.FreeCamObject.transform.position = GorillaTagger.Instance.headCollider.transform.position;
			Fun.FreeCamObject.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001FF98 File Offset: 0x0001E198
		public static void Nausea()
		{
			if (Fun.FreeCamObject == null)
			{
				Fun.FreeCamObject = new GameObject("SeralythReborn_CameraObj");
				Fun.FreeCamObject.transform.position = GorillaTagger.Instance.headCollider.transform.position;
			}
			float num = 15f;
			Camera orAddComponent = Fun.FreeCamObject.GetOrAddComponent<Camera>();
			orAddComponent.nearClipPlane = 0.01f;
			orAddComponent.cameraType = CameraType.Game;
			Fun.FreeCamObject.transform.position = GorillaTagger.Instance.headCollider.transform.position;
			Fun.FreeCamObject.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation * Quaternion.Euler(Mathf.Sin(Time.time) * num, Mathf.Cos(Time.time * 0.7f) * num, Mathf.Sin(Time.time * 1.3f) * num);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00020085 File Offset: 0x0001E285
		public static void HueShift(Color color)
		{
			ZoneShaderSettings.activeInstance.SetGroundFogValue(color, 0f, float.MaxValue, 0f);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000200A1 File Offset: 0x0001E2A1
		public static void PreloadJumpscareData()
		{
			AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Fun/jumpscare.png", "Images/Mods/Fun/jumpscare.png");
			AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/jumpscare.ogg", "Audio/Mods/Fun/jumpscare.ogg", null);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000200C3 File Offset: 0x0001E2C3
		public static void JumpscareOnTag()
		{
			bool flag = VRRig.LocalRig.IsTagged();
			if (flag && !Fun.wasTagged && Random.Range(0, 2000) == 1)
			{
				Fun.Jumpscare();
			}
			Fun.wasTagged = flag;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000200F1 File Offset: 0x0001E2F1
		public static void Jumpscare()
		{
			CoroutineManager.instance.StartCoroutine(Fun.JumpscareCoroutine());
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00020103 File Offset: 0x0001E303
		public static IEnumerator JumpscareCoroutine()
		{
			return new Fun.<JumpscareCoroutine>d__62(0);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0002010C File Offset: 0x0001E30C
		public static void SpectateGun()
		{
			if (Main.GetGunInput(false))
			{
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (Fun.FreeCamObject == null)
					{
						Fun.FreeCamObject = new GameObject("SeralythReborn_CameraObj");
						Fun.FreeCamObject.transform.position = GorillaTagger.Instance.headCollider.transform.position;
					}
					Camera orAddComponent = Fun.FreeCamObject.GetOrAddComponent<Camera>();
					orAddComponent.nearClipPlane = 0.01f;
					orAddComponent.cameraType = CameraType.Game;
					Fun.FreeCamObject.transform.position = Main.lockTarget.headMesh.transform.transform.TransformPoint(new Vector3(0f, 0.25f, 0.25f));
					Fun.FreeCamObject.transform.rotation = Main.lockTarget.headMesh.transform.rotation;
					return;
				}
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				Fun.DisableFreecam();
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00020251 File Offset: 0x0001E451
		public static void DisableFreecam()
		{
			if (Fun.FreeCamObject != null)
			{
				Object.Destroy(Fun.FreeCamObject.GetComponent<Camera>());
				Object.Destroy(Fun.FreeCamObject);
				Fun.FreeCamObject = null;
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0002027F File Offset: 0x0001E47F
		public static void ApplyTargetFOV(int index)
		{
			Fun.targetFOV = index * 5;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00020289 File Offset: 0x0001E489
		public static void CameraFOV()
		{
			if (Main.TPC != null)
			{
				Main.TPC.GetComponent<Camera>().fieldOfView = (float)Fun.targetFOV;
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x000202AD File Offset: 0x0001E4AD
		public static void FixCameraFOV()
		{
			if (Main.TPC != null)
			{
				Main.TPC.GetComponent<Camera>().fieldOfView = 60f;
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000202D0 File Offset: 0x0001E4D0
		public static void PrioritizeVoiceGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
				{
					vrrig.voiceAudio.volume = ((vrrig != Main.lockTarget) ? 0.1f : 2f);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0002039C File Offset: 0x0001E59C
		public static void DeprioritizeVoiceGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
				{
					vrrig.voiceAudio.volume = ((vrrig != Main.lockTarget) ? 1f : 0.1f);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00020468 File Offset: 0x0001E668
		public static void ResetVoiceAll()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				vrrig.voiceAudio.volume = 1f;
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x000204C4 File Offset: 0x0001E6C4
		public static void MuteGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Fun.muteDelay)
				{
					VRRig gunTarget = item.collider.GetComponentInParent<VRRig>();
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						IEnumerable<GorillaPlayerScoreboardLine> allScoreboardLines = GorillaScoreboardTotalUpdater.allScoreboardLines;
						Func<GorillaPlayerScoreboardLine, bool> func;
						Func<GorillaPlayerScoreboardLine, bool> <>9__0;
						if ((func = <>9__0) == null)
						{
							func = (<>9__0 = ((GorillaPlayerScoreboardLine line) => line.linePlayer == RigUtilities.GetPlayerFromVRRig(gunTarget)));
						}
						foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in Enumerable.Where<GorillaPlayerScoreboardLine>(allScoreboardLines, func))
						{
							Fun.muteDelay = Time.time + 0.5f;
							gorillaPlayerScoreboardLine.muteButton.isOn = !gorillaPlayerScoreboardLine.muteButton.isOn;
							gorillaPlayerScoreboardLine.PressButton(gorillaPlayerScoreboardLine.muteButton.isOn, GorillaPlayerLineButton.ButtonType.Mute);
						}
					}
				}
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x000205E4 File Offset: 0x0001E7E4
		public static void MuteAll()
		{
			foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in Enumerable.Where<GorillaPlayerScoreboardLine>(GorillaScoreboardTotalUpdater.allScoreboardLines, (GorillaPlayerScoreboardLine line) => !line.muteButton.isAutoOn))
			{
				gorillaPlayerScoreboardLine.muteButton.isOn = true;
				gorillaPlayerScoreboardLine.PressButton(true, GorillaPlayerLineButton.ButtonType.Mute);
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00020660 File Offset: 0x0001E860
		public static void UnmuteAll()
		{
			foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in Enumerable.Where<GorillaPlayerScoreboardLine>(GorillaScoreboardTotalUpdater.allScoreboardLines, (GorillaPlayerScoreboardLine line) => line.muteButton.isAutoOn))
			{
				gorillaPlayerScoreboardLine.muteButton.isOn = false;
				gorillaPlayerScoreboardLine.PressButton(false, GorillaPlayerLineButton.ButtonType.Mute);
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x000206DC File Offset: 0x0001E8DC
		public static void ReportGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Fun.muteDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(componentInParent);
						GorillaPlayerScoreboardLine.ReportPlayer(playerFromVRRig.UserId, GorillaPlayerLineButton.ButtonType.Cheating, playerFromVRRig.NickName);
						Fun.muteDelay = Time.time + 0.2f;
					}
				}
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00020760 File Offset: 0x0001E960
		public static void ReportAll()
		{
			foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
			{
				GorillaPlayerScoreboardLine.ReportPlayer(netPlayer.UserId, GorillaPlayerLineButton.ButtonType.Cheating, netPlayer.NickName);
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0002079C File Offset: 0x0001E99C
		public static void TriggerAntiReportGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					VRRig.LocalRig.enabled = false;
					try
					{
						foreach (Transform transform in Enumerable.Select<GorillaPlayerScoreboardLine, Transform>(Enumerable.Where<GorillaPlayerScoreboardLine>(GorillaScoreboardTotalUpdater.allScoreboardLines, (GorillaPlayerScoreboardLine line) => line.linePlayer == Main.lockTarget.GetPlayer() && Vector3.Distance(line.reportButton.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 50f), (GorillaPlayerScoreboardLine line) => line.reportButton.gameObject.transform))
						{
							VRRig.LocalRig.transform.position = transform.transform.position;
							VRRig.LocalRig.leftHand.rigTarget.transform.position = transform.transform.position;
							VRRig.LocalRig.rightHand.rigTarget.transform.position = transform.transform.position;
						}
					}
					catch
					{
					}
					if (Time.time > Fun.pressButtonDelay)
					{
						Fun.pressButtonDelay = Time.time + 0.1f;
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
						{
							67,
							false,
							999999f
						});
						Main.RPCProtection();
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				VRRig.LocalRig.enabled = true;
				Main.gunLocked = false;
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0002098C File Offset: 0x0001EB8C
		public static void TriggerAntiReportAll()
		{
			VRRig.LocalRig.enabled = false;
			try
			{
				Player triggerAntiReportTarget = RigUtilities.GetRandomPlayer(false);
				IEnumerable<GorillaPlayerScoreboardLine> allScoreboardLines = GorillaScoreboardTotalUpdater.allScoreboardLines;
				Func<GorillaPlayerScoreboardLine, bool> func;
				Func<GorillaPlayerScoreboardLine, bool> <>9__0;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = ((GorillaPlayerScoreboardLine line) => RigUtilities.NetPlayerToPlayer(line.linePlayer) == triggerAntiReportTarget && Vector3.Distance(line.reportButton.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 50f));
				}
				foreach (Transform transform in Enumerable.Select<GorillaPlayerScoreboardLine, Transform>(Enumerable.Where<GorillaPlayerScoreboardLine>(allScoreboardLines, func), (GorillaPlayerScoreboardLine line) => line.reportButton.gameObject.transform))
				{
					VRRig.LocalRig.transform.position = transform.transform.position;
					VRRig.LocalRig.leftHand.rigTarget.transform.position = transform.transform.position;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = transform.transform.position;
				}
			}
			catch
			{
			}
			if (Time.time > Fun.pressButtonDelay)
			{
				Fun.pressButtonDelay = Time.time + 0.1f;
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
				{
					67,
					false,
					999999f
				});
				Main.RPCProtection();
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00020B08 File Offset: 0x0001ED08
		public static void BypassAntiReport()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				bool flag = false;
				List<int> people = new List<int>();
				try
				{
					foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in GorillaScoreboardTotalUpdater.allScoreboardLines)
					{
						Transform transform = gorillaPlayerScoreboardLine.reportButton.gameObject.transform;
						float num = Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, transform.position);
						float num2 = Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, transform.position);
						if (num < 0.5f || num2 < 0.5f)
						{
							people.Add(gorillaPlayerScoreboardLine.linePlayer.ActorNumber);
							flag = true;
						}
					}
				}
				catch
				{
				}
				if (GorillaTagger.Instance.myVRRig != null && flag)
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 vector = VRRig.LocalRig.leftHand.rigTarget.transform.position;
					Vector3 vector2 = VRRig.LocalRig.rightHand.rigTarget.transform.position;
					PhotonView photonView = VRRig.LocalRig.GetPhotonView();
					RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
					raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerListOthers, (Player player) => !people.ToArray().Contains(player.ActorNumber)), (Player player) => player.ActorNumber));
					Main.SendSerialize(photonView, raiseEventOptions, 0, 0f);
					VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.headCollider.transform.forward * 100f;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.headCollider.transform.forward * 100f;
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = people.ToArray()
					}, 0, 0f);
					VRRig.LocalRig.leftHand.rigTarget.transform.position = vector;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = vector2;
					Main.RPCProtection();
					return false;
				}
				return true;
			};
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00020B30 File Offset: 0x0001ED30
		public static void BreakModCheckers()
		{
			Hashtable hashtable = new Hashtable();
			foreach (string key in Visuals.modDictionary.Keys)
			{
				hashtable[key] = true;
			}
			PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00020BA4 File Offset: 0x0001EDA4
		public static void ReloadModsToSpoof(string key, string value, bool add = true)
		{
			if (add)
			{
				Fun.modsToSpoof.Add(key, value);
			}
			else
			{
				Fun.modsToSpoof.Remove(key);
			}
			Hashtable hashtable = new Hashtable();
			foreach (string key2 in Fun.modsToSpoof.Keys)
			{
				hashtable[key2] = true;
			}
			PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00020C34 File Offset: 0x0001EE34
		public static void CustomModSpoofer()
		{
			Main.Prompt("Would you like to choose from a mod list or type the mod property?", delegate
			{
				List<ButtonInfo> list = new List<ButtonInfo>();
				ButtonInfo buttonInfo = new ButtonInfo();
				buttonInfo.buttonText = "Exit Mod List";
				buttonInfo.method = delegate()
				{
					Buttons.CurrentCategoryName = "Main";
				};
				buttonInfo.isTogglable = false;
				buttonInfo.toolTip = "Returns you back to the main page.";
				list.Add(buttonInfo);
				List<ButtonInfo> list2 = list;
				list2.AddRange(Enumerable.Select<KeyValuePair<string, string>, ButtonInfo>(Enumerable.Select<KeyValuePair<string, string>, KeyValuePair<string, string>>(Visuals.modDictionary, (KeyValuePair<string, string> t, int i) => Enumerable.ElementAt<KeyValuePair<string, string>>(Visuals.modDictionary, i)), (KeyValuePair<string, string> mod, int i) => new ButtonInfo
				{
					buttonText = string.Format("Mod{0}", i),
					overlapText = mod.Value,
					enableMethod = delegate()
					{
						Fun.ReloadModsToSpoof(mod.Key, mod.Value, true);
					},
					disableMethod = delegate()
					{
						Fun.ReloadModsToSpoof(mod.Key, mod.Value, false);
					},
					toolTip = "Show that you are using the mod " + mod.Value + " to other players."
				}));
				Buttons.buttons[Buttons.GetCategory("Mod List")] = list2.ToArray();
				Buttons.CurrentCategoryName = "Mod List";
			}, delegate
			{
				Main.PromptSingleText("Please enter what you would like to spoof your mods to (seperated by commas).", delegate
				{
					string[] array = Enumerable.ToArray<string>(Enumerable.Select<string, string>(Main.keyboardInput.Split(',', StringSplitOptions.None), (string s) => s.Trim()));
					Hashtable hashtable = new Hashtable();
					foreach (string text in array)
					{
						string text2 = null;
						foreach (KeyValuePair<string, string> keyValuePair in Visuals.modDictionary)
						{
							if (string.Equals(keyValuePair.Value, text, StringComparison.OrdinalIgnoreCase))
							{
								text2 = keyValuePair.Key;
								break;
							}
						}
						hashtable[text2 ?? text] = true;
					}
					PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
				}, "Done");
			}, "Mod List", "Type");
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00020C94 File Offset: 0x0001EE94
		public static void MuteDJSets()
		{
			foreach (RadioButtonGroupWearable radioButtonGroupWearable in Main.GetAllType<RadioButtonGroupWearable>(5f))
			{
				if (radioButtonGroupWearable.enabled)
				{
					radioButtonGroupWearable.enabled = false;
				}
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00020CD0 File Offset: 0x0001EED0
		public static void UnmuteDJSets()
		{
			foreach (RadioButtonGroupWearable radioButtonGroupWearable in Main.GetAllType<RadioButtonGroupWearable>(5f))
			{
				if (!radioButtonGroupWearable.enabled)
				{
					radioButtonGroupWearable.enabled = true;
				}
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00020D0C File Offset: 0x0001EF0C
		public static void TapAllClass<T>() where T : Tappable
		{
			if (Main.rightGrab && Time.time > Fun.tapDelay)
			{
				T[] allType = Main.GetAllType<T>(5f);
				for (int i = 0; i < allType.Length; i++)
				{
					allType[i].OnTap(1f);
				}
				Main.RPCProtection();
				Fun.tapDelay = Time.time + 0.1f;
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00020D70 File Offset: 0x0001EF70
		public static void TriggerLeafPileGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = item.transform.position + Vector3.up * ((Time.frameCount % 2 == 1) ? 10f : -10f);
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
					VRRig.LocalRig.transform.position = item.transform.position + Vector3.up * ((Time.frameCount % 2 == 1) ? 10f : 0f);
					return;
				}
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00020E54 File Offset: 0x0001F054
		public static void ActivateAllDoors()
		{
			if (Main.rightGrab && Time.time > Fun.buttonDelay)
			{
				GhostLabButton[] allType = Main.GetAllType<GhostLabButton>(5f);
				for (int i = 0; i < allType.Length; i++)
				{
					allType[i].ButtonActivation();
					Main.RPCProtection();
				}
				Fun.buttonDelay = Time.time + 0.1f;
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00020EAC File Offset: 0x0001F0AC
		public static void AutoHitMoleType(bool isHazard)
		{
			foreach (Mole mole in Main.GetAllType<Mole>(5f))
			{
				int randomMolePickedIndex = mole.randomMolePickedIndex;
				if (mole.CanTap() && mole.moleTypes[randomMolePickedIndex].isHazard == isHazard && Time.time > Fun.hitDelay)
				{
					Fun.hitDelay = Time.time + 0.1f;
					mole.OnTap(1f);
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00020F24 File Offset: 0x0001F124
		public static void SpazMoleMachines()
		{
			if (Time.time > Fun.moleMachineDelay)
			{
				Fun.moleMachineDelay = Time.time + 0.25f;
				WhackAMole[] allType = Main.GetAllType<WhackAMole>(5f);
				for (int i = 0; i < allType.Length; i++)
				{
					allType[i].GetView.RPC("WhackAMoleButtonPressed", RpcTarget.All, Array.Empty<object>());
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00020F84 File Offset: 0x0001F184
		public static void AutoStartMoles()
		{
			if (Time.time > Fun.moleMachineDelay)
			{
				Fun.moleMachineDelay = Time.time + 0.1f;
				foreach (WhackAMole whackAMole in Main.GetAllType<WhackAMole>(5f))
				{
					if (whackAMole.currentState == WhackAMole.GameState.Off || whackAMole.currentState == WhackAMole.GameState.TimesUp)
					{
						whackAMole.GetView.RPC("WhackAMoleButtonPressed", RpcTarget.All, Array.Empty<object>());
						Main.RPCProtection();
					}
				}
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00020FF6 File Offset: 0x0001F1F6
		public static void SetBraceletState(bool enable, bool isLeftHand)
		{
			GorillaTagger.Instance.myVRRig.SendRPC("EnableNonCosmeticHandItemRPC", RpcTarget.All, new object[]
			{
				enable,
				isLeftHand
			});
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00021025 File Offset: 0x0001F225
		public static void GetBracelet(bool state)
		{
			if (Main.leftGrab)
			{
				Fun.SetBraceletState(false, false);
				Fun.SetBraceletState(state, true);
			}
			if (Main.rightGrab)
			{
				Fun.SetBraceletState(state, false);
				Fun.SetBraceletState(false, true);
			}
			if (Main.leftGrab || Main.rightGrab)
			{
				Main.RPCProtection();
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00021064 File Offset: 0x0001F264
		public static void BraceletSpam()
		{
			if (Time.time > Fun.braceletSpamDelay)
			{
				Fun.GetBracelet(Time.frameCount % 2 == 0);
				Fun.braceletSpamDelay = Time.time + 0.1f;
				Fun.previousBraceletSpamState = !Fun.previousBraceletSpamState;
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0002109E File Offset: 0x0001F29E
		public static void RemoveBracelet()
		{
			Fun.SetBraceletState(false, true);
			Fun.SetBraceletState(false, false);
			Main.RPCProtection();
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000210B4 File Offset: 0x0001F2B4
		public static void RainbowBracelet()
		{
			BraceletPatch.enabled = true;
			if (!VRRig.LocalRig.nonCosmeticRightHandItem.IsEnabled)
			{
				Fun.SetBraceletState(true, false);
				Main.RPCProtection();
				VRRig.LocalRig.nonCosmeticRightHandItem.EnableItem(true);
			}
			List<Color> list = new List<Color>();
			for (int i = 0; i < 10; i++)
			{
				list.Add(Color.HSVToRGB(((float)Time.frameCount / 180f + (float)i / 10f) % 1f, 1f, 1f));
			}
			VRRig.LocalRig.reliableState.isBraceletLeftHanded = false;
			VRRig.LocalRig.reliableState.braceletSelfIndex = 99;
			VRRig.LocalRig.reliableState.braceletBeadColors = list;
			VRRig.LocalRig.friendshipBraceletRightHand.UpdateBeads(list, 99);
			if (Time.time > Fun.isDirtyDelay)
			{
				Fun.isDirtyDelay = Time.time + 0.1f;
				VRRig.LocalRig.reliableState.SetIsDirty();
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000211A8 File Offset: 0x0001F3A8
		public static void RemoveRainbowBracelet()
		{
			BraceletPatch.enabled = false;
			if (!VRRig.LocalRig.nonCosmeticRightHandItem.IsEnabled)
			{
				Fun.SetBraceletState(false, false);
				Main.RPCProtection();
				VRRig.LocalRig.nonCosmeticRightHandItem.EnableItem(false);
			}
			VRRig.LocalRig.reliableState.isBraceletLeftHanded = false;
			VRRig.LocalRig.reliableState.braceletSelfIndex = 0;
			VRRig.LocalRig.reliableState.braceletBeadColors.Clear();
			VRRig.LocalRig.UpdateFriendshipBracelet();
			VRRig.LocalRig.reliableState.SetIsDirty();
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00021235 File Offset: 0x0001F435
		public static void GiveBuilderWatch()
		{
			VRRig.LocalRig.EnableBuilderResizeWatch(true);
			Main.RPCProtection();
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00021247 File Offset: 0x0001F447
		public static void RemoveBuilderWatch()
		{
			VRRig.LocalRig.EnableBuilderResizeWatch(false);
			Main.RPCProtection();
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0002125C File Offset: 0x0001F45C
		public static void QuestNoises()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Main.rightTrigger > 0.5f && Time.time > Fun.lastTimeDingied)
			{
				Fun.lastTimeDingied = Time.time + VRRig.LocalRig.fxSettings.GetDelay(10);
				RoomSystem.SendMonkePointsRedeemed(50);
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000212B1 File Offset: 0x0001F4B1
		public static void MaxQuestScore()
		{
			if (Time.time > Fun.delaybetweenscore)
			{
				Fun.delaybetweenscore = Time.time + 1f;
				VRRig.LocalRig.SetQuestScore(int.MaxValue);
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000212DE File Offset: 0x0001F4DE
		public static void CustomQuestScore()
		{
			if (Time.time > Fun.delaybetweenscore)
			{
				Fun.delaybetweenscore = Time.time + 1f;
				VRRig.LocalRig.SetQuestScore(Fun.targetQuestScore);
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0002130C File Offset: 0x0001F50C
		public static void ArcadeTeleporterEffectSpam()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Time.time > Fun.spamDelay)
			{
				Fun.spamDelay = Time.time + 0.1f;
				Fun.returnOrTeleport = !Fun.returnOrTeleport;
				Main.GetObject("City_Pretty/CosmeticsScoreboardAnchor/Arcade_prefab/MainRoom/VRArea/ModIOArcadeTeleporter/NetObject_VRTeleporter").GetComponent<PhotonView>().RPC("ActivateTeleportVFX", RpcTarget.All, new object[]
				{
					Fun.returnOrTeleport,
					(short)Random.Range(0, 7)
				});
				Main.RPCProtection();
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00021394 File Offset: 0x0001F594
		public static void StumpTeleporterEffectSpam()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Time.time > Fun.spamDelay)
			{
				Fun.spamDelay = Time.time + 0.1f;
				Fun.returnOrTeleport = !Fun.returnOrTeleport;
				Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/StumpVRHeadset/VirtualStump_StumpTeleporter/NetObject_VRTeleporter").GetComponent<PhotonView>().RPC("ActivateTeleportVFX", RpcTarget.All, new object[]
				{
					Fun.returnOrTeleport,
					0
				});
				Main.RPCProtection();
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00021414 File Offset: 0x0001F614
		public static void SetBasementDoorState(bool open)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Time.time > Fun.spamDelay)
			{
				Fun.spamDelay = Time.time + 0.1f;
				Main.GetObject("Environment Objects/LocalObjects_Prefab/CityToBasement/DungeonEntrance/DungeonDoor_Prefab").GetComponent<PhotonView>().RPC("ChangeDoorState", RpcTarget.AllViaServer, new object[]
				{
					open ? GTDoor.DoorState.Opening : GTDoor.DoorState.Closing
				});
				Main.RPCProtection();
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00021480 File Offset: 0x0001F680
		public static void SetElevatorDoorState(bool open)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Time.time > Fun.spamDelay)
			{
				Fun.spamDelay = Time.time + 0.1f;
				GRElevatorManager.ElevatorButtonPressed(open ? GRElevator.ButtonType.Open : GRElevator.ButtonType.Close, GRElevatorManager._instance.currentLocation);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000214D4 File Offset: 0x0001F6D4
		public static void BasementDoorSpam()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Time.time > Fun.spamDelay)
			{
				Fun.spamDelay = Time.time + 0.05f;
				Fun.openOrClose = !Fun.openOrClose;
				PhotonView component = Main.GetObject("Environment Objects/LocalObjects_Prefab/CityToBasement/DungeonEntrance/DungeonDoor_Prefab").GetComponent<PhotonView>();
				component.RPC("ChangeDoorState", RpcTarget.AllViaServer, new object[]
				{
					Fun.openOrClose ? GTDoor.DoorState.Opening : GTDoor.DoorState.Closing
				});
				component.RPC("ChangeDoorState", RpcTarget.AllViaServer, new object[]
				{
					GTDoor.DoorState.HeldOpen
				});
				Main.RPCProtection();
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0002156C File Offset: 0x0001F76C
		public static void ElevatorDoorSpam()
		{
			if (Time.time > Fun.spamDelay)
			{
				Fun.delay = Time.time + 0.1f;
				Fun.openOrClose = !Fun.openOrClose;
				GRElevatorManager.ElevatorButtonPressed(Fun.openOrClose ? GRElevator.ButtonType.Open : GRElevator.ButtonType.Close, GRElevatorManager._instance.currentLocation);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000215C1 File Offset: 0x0001F7C1
		public static void CustomVirtualStumpVideo()
		{
			if (Fun.virtualStumpAd == null)
			{
				Fun.virtualStumpAd = new GameObject("SeralythReborn_VirtualStumpAd").AddComponent<VirtualStumpAd>();
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000215DE File Offset: 0x0001F7DE
		public static void DisableCustomVirtualStumpVideo()
		{
			Fun.virtualStumpAd.enabled = false;
			Object.Destroy(Fun.virtualStumpAd.gameObject);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000215FA File Offset: 0x0001F7FA
		public static void ApplyCustomQuestScore(int index)
		{
			Fun.targetQuestScore = index;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00021602 File Offset: 0x0001F802
		public static void FakeFPS()
		{
			FPSPatch.enabled = true;
			FPSPatch.spoofFPSValue = Random.Range(0, 255);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0002161C File Offset: 0x0001F81C
		public static void GrabIDCard()
		{
			if (Main.rightGrab)
			{
				using (IEnumerator<GameEntity> enumerator = Enumerable.Where<GameEntity>(Enumerable.Select<GRBadge, GameEntity>(GhostReactor.instance.employeeBadges.registeredBadges, (GRBadge grBadge) => grBadge.gameEntity), (GameEntity entity) => entity.onlyGrabActorNumber == PhotonNetwork.LocalPlayer.ActorNumber).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GameEntity gameEntity = enumerator.Current;
						VRRig.LocalRig.enabled = false;
						VRRig.LocalRig.transform.position = gameEntity.transform.position;
						ManagerRegistry.GhostReactor.GameEntityManager.RequestGrabEntity(gameEntity.id, false, Vector3.zero, Quaternion.identity);
					}
					return;
				}
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00021708 File Offset: 0x0001F908
		public static void SetPropDistanceLimit(float distance)
		{
			if (NetworkSystem.Instance.InRoom && GorillaGameManager.instance.GameType() == GameModeType.PropHunt)
			{
				((GorillaPropHuntGameManager)GorillaGameManager.instance).m_ph_hand_follow_distance = distance;
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00021734 File Offset: 0x0001F934
		public static void PurchaseAllToolStations()
		{
			if (Time.time > Fun.purchaseDelay)
			{
				ManagerRegistry.GhostReactor.GhostReactorManager.ToolPurchaseStationRequest(Random.Range(0, ManagerRegistry.GhostReactor.GhostReactorManager.reactor.toolPurchasingStations.Count - 1), GhostReactorManager.ToolPurchaseStationAction.TryPurchase);
				Fun.purchaseDelay = Time.time + 0.1f;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00021784 File Offset: 0x0001F984
		public static void SetCurrencySelf(int currency = 0)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				return;
			}
			GRPlayer.Get(PhotonNetwork.LocalPlayer.ActorNumber).shiftCreditCache = currency;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000217A8 File Offset: 0x0001F9A8
		public static void SetCurrencyGun(int currency = 0)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (PhotonNetwork.IsMasterClient)
						{
							GRPlayer.Get(RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber).shiftCreditCache = currency;
							return;
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
				}
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00021824 File Offset: 0x0001FA24
		public static void SetCurrencyAll(int currency = 0)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				GRPlayer.Get(playerList[i].ActorNumber).shiftCreditCache = currency;
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00021871 File Offset: 0x0001FA71
		public static void AddCurrencySelf(int currency = 0)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				return;
			}
			GRPlayer.Get(PhotonNetwork.LocalPlayer.ActorNumber).shiftCreditCache += currency;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0002189C File Offset: 0x0001FA9C
		public static void AddCurrencyGun(int currency = 0)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (PhotonNetwork.IsMasterClient)
						{
							GRPlayer.Get(RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber).shiftCreditCache += currency;
							return;
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
				}
			}
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0002191C File Offset: 0x0001FB1C
		public static void AddCurrencyAll(int currency = 0)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				GRPlayer.Get(playerList[i].ActorNumber).shiftCreditCache += currency;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00021970 File Offset: 0x0001FB70
		public static void RemoveCurrencySelf()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				return;
			}
			GRPlayer.Get(PhotonNetwork.LocalPlayer.ActorNumber).shiftCreditCache = 0;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00021994 File Offset: 0x0001FB94
		public static void RemoveCurrencyGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (PhotonNetwork.IsMasterClient)
						{
							GRPlayer.Get(RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber).shiftCreditCache = 0;
							return;
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
				}
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00021A10 File Offset: 0x0001FC10
		public static void RemoveCurrencyAll()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				GRPlayer.Get(playerList[i].ActorNumber).shiftCreditCache = 0;
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00021A60 File Offset: 0x0001FC60
		public static void Invincibility()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			GRPlayer grplayer = GRPlayer.Get(PhotonNetwork.LocalPlayer.ActorNumber);
			if (grplayer.State == GRPlayer.GRPlayerState.Ghost)
			{
				ManagerRegistry.GhostReactor.GhostReactorManager.RequestPlayerStateChange(grplayer, GRPlayer.GRPlayerState.Alive);
			}
			grplayer.hp = grplayer.maxHp;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00021AB7 File Offset: 0x0001FCB7
		public static void StartShift()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			ManagerRegistry.GhostReactor.GhostReactorManager.RequestShiftStartAuthority(GhostReactor.instance.shiftManager.ShiftState == GhostReactorShiftManager.State.WaitingForFirstShiftStart);
			Main.RPCProtection();
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00021AF3 File Offset: 0x0001FCF3
		public static void EndShift()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			ManagerRegistry.GhostReactor.GhostReactorManager.RequestShiftEnd();
			Main.RPCProtection();
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00021B20 File Offset: 0x0001FD20
		public static void SetQuota()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			GhostReactor.instance.shiftManager.shiftStats.SetShiftStat(GRShiftStatType.CoresCollected, GhostReactor.instance.shiftManager.coresRequiredToDelveDeeper);
			Main.RPCProtection();
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00021B70 File Offset: 0x0001FD70
		public static void GhostReactorFreezeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.CreateItem(Main.lockTarget.GetPlayer(), Overpowered.ObjectByName["GhostReactorEnergyCostGate"], Main.lockTarget.headMesh.transform.position + RandomUtilities.RandomVector3(1f), RandomUtilities.RandomQuaternion(360f), Vector3.zero, Vector3.zero, 0L, null);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00021C48 File Offset: 0x0001FE48
		public static void GhostReactorFreezeAll()
		{
			VRRig randomVRRig = RigUtilities.GetRandomVRRig(false);
			Overpowered.CreateItem(randomVRRig.GetPlayer(), Overpowered.ObjectByName["GhostReactorEnergyCostGate"], randomVRRig.headMesh.transform.position + RandomUtilities.RandomVector3(1f), RandomUtilities.RandomQuaternion(360f), Vector3.zero, Vector3.zero, 0L, null);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00021CAC File Offset: 0x0001FEAC
		public static void SetPlayerState(Player Target, GRPlayer.GRPlayerState State)
		{
			GRPlayer grplayer = GRPlayer.Get(Target.ActorNumber);
			if (grplayer.State == State)
			{
				return;
			}
			if ((Target == PhotonNetwork.LocalPlayer && State == GRPlayer.GRPlayerState.Ghost) || (NetworkSystem.Instance.IsMasterClient && State == GRPlayer.GRPlayerState.Alive))
			{
				ManagerRegistry.GhostReactor.GhostReactorManager.RequestPlayerStateChange(grplayer, State);
				Main.RPCProtection();
				return;
			}
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			if (State == GRPlayer.GRPlayerState.Ghost)
			{
				CoroutineManager.instance.StartCoroutine(Fun.KillTarget(Target));
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00021D2A File Offset: 0x0001FF2A
		public static void SetPlayerState(NetPlayer Target, GRPlayer.GRPlayerState State)
		{
			Fun.SetPlayerState(RigUtilities.NetPlayerToPlayer(Target), State);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00021D38 File Offset: 0x0001FF38
		public static void SetPlayerState(VRRig Target, GRPlayer.GRPlayerState State)
		{
			Fun.SetPlayerState(RigUtilities.NetPlayerToPlayer(RigUtilities.GetPlayerFromVRRig(Target)), State);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00021D4B File Offset: 0x0001FF4B
		public static IEnumerator KillTarget(Player Target)
		{
			Fun.<KillTarget>d__151 <KillTarget>d__ = new Fun.<KillTarget>d__151(0);
			<KillTarget>d__.Target = Target;
			return <KillTarget>d__;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00021D5A File Offset: 0x0001FF5A
		public static void SetStateSelf(int state)
		{
			Fun.SetPlayerState(PhotonNetwork.LocalPlayer, (GRPlayer.GRPlayerState)state);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00021D68 File Offset: 0x0001FF68
		public static void SetStateAll(int state)
		{
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				Fun.SetPlayerState(playerList[i], (GRPlayer.GRPlayerState)state);
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00021D94 File Offset: 0x0001FF94
		public static void SetStateGun(int state)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Fun.SetPlayerState(componentInParent, (GRPlayer.GRPlayerState)state);
					}
				}
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00021DEC File Offset: 0x0001FFEC
		public static void SpazKillSelf()
		{
			if (Time.time > Fun.killDelay)
			{
				Fun.killDelay = Time.time + 0.1f;
				GRPlayer grplayer = GRPlayer.Get(PhotonNetwork.LocalPlayer.ActorNumber);
				Fun.SetPlayerState(PhotonNetwork.LocalPlayer, (grplayer.State == GRPlayer.GRPlayerState.Alive) ? GRPlayer.GRPlayerState.Ghost : GRPlayer.GRPlayerState.Alive);
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00021E3C File Offset: 0x0002003C
		public static void SpazKillGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Fun.killDelay)
					{
						Fun.killDelay = Time.time + 0.1f;
						GRPlayer grplayer = GRPlayer.Get(RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber);
						Fun.SetPlayerState(componentInParent, (grplayer.State == GRPlayer.GRPlayerState.Alive) ? GRPlayer.GRPlayerState.Ghost : GRPlayer.GRPlayerState.Alive);
					}
				}
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00021ECC File Offset: 0x000200CC
		public static void SpazKillAll()
		{
			if (Time.time > Fun.killDelay)
			{
				foreach (Player player in PhotonNetwork.PlayerList)
				{
					Fun.killDelay = Time.time + 0.1f;
					GRPlayer grplayer = GRPlayer.Get(player.ActorNumber);
					Fun.SetPlayerState(player, (grplayer.State == GRPlayer.GRPlayerState.Alive) ? GRPlayer.GRPlayerState.Ghost : GRPlayer.GRPlayerState.Alive);
				}
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00021F2C File Offset: 0x0002012C
		public static void SpazToolStations()
		{
			if (Time.time > Fun.purchaseDelay)
			{
				ManagerRegistry.GhostReactor.GhostReactorManager.ToolPurchaseStationRequest(Random.Range(0, ManagerRegistry.GhostReactor.GhostReactorManager.reactor.toolPurchasingStations.Count - 1), (GhostReactorManager.ToolPurchaseStationAction)Random.Range(0, 2));
				Fun.purchaseDelay = Time.time + 0.1f;
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00021F84 File Offset: 0x00020184
		public static void SetMicrophoneQuality(int bitrate, int samplingRate)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (!NetworkSystem.Instance.LocalRecorder)
			{
				return;
			}
			Recorder primaryRecorder = NetworkSystem.Instance.VoiceConnection.PrimaryRecorder;
			if (primaryRecorder.SamplingRate == (SamplingRate)samplingRate && primaryRecorder.Bitrate == bitrate)
			{
				return;
			}
			primaryRecorder.SamplingRate = (SamplingRate)samplingRate;
			primaryRecorder.Bitrate = bitrate;
			if (RecorderPatch.enabled)
			{
				VoiceManager.Get(1, null).SamplingRate = samplingRate;
			}
			CoroutineManager.instance.StartCoroutine(Fun.DelayReloadMicrophone());
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00022008 File Offset: 0x00020208
		public static void SetMicrophoneAmplification(float gain)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (RecorderPatch.enabled)
			{
				VoiceManager.Get(1, null).Gain = gain;
				return;
			}
			Recorder primaryRecorder = NetworkSystem.Instance.VoiceConnection.PrimaryRecorder;
			if (gain > 1f)
			{
				if (primaryRecorder.gameObject.GetComponent<MicAmplifier>() != null)
				{
					return;
				}
				MicAmplifier orAddComponent = primaryRecorder.gameObject.GetOrAddComponent<MicAmplifier>();
				orAddComponent.AmplificationFactor = 16f;
				orAddComponent.BoostValue = 16f;
			}
			else if (primaryRecorder.gameObject.GetComponent<MicAmplifier>())
			{
				if (primaryRecorder.gameObject.GetComponent<MicAmplifier>() == null)
				{
					return;
				}
				primaryRecorder.gameObject.GetComponent<MicAmplifier>().enabled = false;
				Object.Destroy(primaryRecorder.gameObject.GetComponent<MicAmplifier>());
			}
			CoroutineManager.instance.StartCoroutine(Fun.DelayReloadMicrophone());
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000220DC File Offset: 0x000202DC
		public static void EchoMicrophone(bool status)
		{
			if (Buttons.GetIndex("Legacy Microphone").enabled)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are using Legacy Microphone. This mod does not support using the old microphone system.", -1, true);
				Buttons.GetIndex("Echo Microphone").SetEnabled(false, true);
				return;
			}
			if (status)
			{
				int samplingRate = VoiceManager.Get(1, null).SamplingRate;
				int samples = Mathf.Max(1, samplingRate / 4);
				float[] delayedBuffer = new float[samples];
				int index = 0;
				if (!VoiceManager.Get(1, null).PostProcessors.ContainsKey("Echo"))
				{
					VoiceManager.Get(1, null).PostProcessors["Echo"] = delegate(float[] buffer)
					{
						for (int i = 0; i < buffer.Length; i++)
						{
							float num = delayedBuffer[index];
							float num2 = buffer[i] + num * 0.5f;
							buffer[i] = Mathf.Clamp(num2, -1f, 1f);
							delayedBuffer[index] = num2;
							index = (index + 1) % samples;
						}
					};
					return;
				}
			}
			else
			{
				VoiceManager.Get(1, null).PostProcessors.Remove("Echo");
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000221A8 File Offset: 0x000203A8
		public static void GlitchyMicrophone(bool status)
		{
			if (Buttons.GetIndex("Legacy Microphone").enabled)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are using Legacy Microphone. This mod does not support using the old microphone system.", -1, true);
				Buttons.GetIndex("Glitchy Microphone").SetEnabled(false, true);
				return;
			}
			if (status)
			{
				int rate = VoiceManager.Get(1, null).SamplingRate;
				int repeatLength = Mathf.Max(1, rate / 2);
				float[] history = new float[repeatLength];
				int historyIndex = 0;
				float[] repeatBuffer = new float[repeatLength];
				int repeatIndex = 0;
				int repeatsLeft = 0;
				int samplesUntilNext = Random.Range(rate, rate * 4);
				VoiceManager.Get(1, null).PostProcessClip = true;
				if (!VoiceManager.Get(1, null).PostProcessors.ContainsKey("Glitch"))
				{
					VoiceManager.Get(1, null).PostProcessors["Glitch"] = delegate(float[] buffer)
					{
						for (int i = 0; i < buffer.Length; i++)
						{
							history[historyIndex] = buffer[i];
							historyIndex = (historyIndex + 1) % repeatLength;
							if (repeatsLeft > 0)
							{
								buffer[i] = repeatBuffer[repeatIndex];
								int num = repeatIndex;
								repeatIndex = num + 1;
								if (repeatIndex >= repeatLength)
								{
									repeatIndex = 0;
									num = repeatsLeft;
									repeatsLeft = num - 1;
								}
							}
							else
							{
								int num = samplesUntilNext;
								samplesUntilNext = num - 1;
								if (samplesUntilNext <= 0)
								{
									for (int j = 0; j < repeatLength; j++)
									{
										int num2 = (historyIndex + j) % repeatLength;
										repeatBuffer[j] = history[num2];
									}
									repeatsLeft = Random.Range(1, 2);
									repeatIndex = 0;
									samplesUntilNext = Random.Range(rate, rate * 4);
								}
							}
						}
					};
					return;
				}
			}
			else
			{
				VoiceManager.Get(1, null).PostProcessors.Remove("Glitch");
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000222C8 File Offset: 0x000204C8
		public static void LaggyMicrophone(bool status)
		{
			ButtonInfo index = Buttons.GetIndex("Legacy Microphone");
			if (index.enabled)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are using Legacy Microphone. This mod does not support using the old microphone system.", -1, true);
				index.enabled = false;
				return;
			}
			if (status)
			{
				if (!VoiceManager.Get(1, null).PostProcessors.ContainsKey("Lag"))
				{
					VoiceManager.Get(1, null).PostProcessors["Lag"] = delegate(float[] buffer)
					{
						if (Random.value < 0.25f)
						{
							Array.Clear(buffer, 0, buffer.Length);
						}
					};
					return;
				}
			}
			else
			{
				VoiceManager.Get(1, null).PostProcessors.Remove("Lag");
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00022364 File Offset: 0x00020564
		public static void MuteMicrophone(bool mute)
		{
			if (RecorderPatch.enabled)
			{
				VoiceManager.Get(1, null).MuteMicrophone = mute;
				return;
			}
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			Recorder primaryRecorder = NetworkSystem.Instance.VoiceConnection.PrimaryRecorder;
			if (primaryRecorder.IsRecording != mute)
			{
				return;
			}
			primaryRecorder.IsRecording = !mute;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000223B8 File Offset: 0x000205B8
		public static void SetMicrophonePitch(float pitch)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (RecorderPatch.enabled)
			{
				VoiceManager.Get(1, null).Pitch = pitch;
				return;
			}
			Recorder primaryRecorder = NetworkSystem.Instance.VoiceConnection.PrimaryRecorder;
			if (!Mathf.Approximately(pitch, 1f))
			{
				Fun.MicPitchShifter component = primaryRecorder.gameObject.GetComponent<Fun.MicPitchShifter>();
				if (component != null && Mathf.Approximately(component.PitchFactor, pitch))
				{
					return;
				}
				primaryRecorder.gameObject.GetOrAddComponent<Fun.MicPitchShifter>().PitchFactor = pitch;
			}
			else
			{
				if (!primaryRecorder.gameObject.GetComponent<Fun.MicPitchShifter>())
				{
					return;
				}
				primaryRecorder.gameObject.GetComponent<Fun.MicPitchShifter>().enabled = false;
				Object.Destroy(primaryRecorder.gameObject.GetComponent<Fun.MicPitchShifter>());
			}
			CoroutineManager.instance.StartCoroutine(Fun.DelayReloadMicrophone());
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00022484 File Offset: 0x00020684
		public static void SetDebugEchoMode(bool value)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (NetworkSystem.Instance.VoiceConnection.PrimaryRecorder != null && NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.IsRecording)
			{
				NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = value;
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000224E0 File Offset: 0x000206E0
		public static void CopyVoiceGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (RecorderPatch.enabled)
						{
							SpeakerPatch.enabled = true;
							SpeakerPatch.targetSpeaker = Main.lockTarget.gameObject.GetComponent<GorillaSpeakerLoudness>().speaker;
							if (!VoiceManager.Get(1, null).PostProcessors.ContainsKey("CopyVoice"))
							{
								float readPos = 0f;
								VoiceManager.Get(1, null).PostProcessors["CopyVoice"] = delegate(float[] buffer)
								{
									VoiceManager voiceManager = VoiceManager.Get(1, null);
									int channels = voiceManager.Channels;
									float num = (float)((SpeakerPatch.targetSpeaker != null && SpeakerPatch.targetSpeaker.RemoteVoiceLink.Info.SamplingRate > 0) ? SpeakerPatch.targetSpeaker.RemoteVoiceLink.Info.SamplingRate : 24000);
									float num2 = num / (float)voiceManager.OutputRate;
									object locked = SpeakerPatch.locked;
									lock (locked)
									{
										if ((float)SpeakerPatch.SampleQueue.Count < num * 0.04f)
										{
											Array.Clear(buffer, 0, buffer.Length);
										}
										else
										{
											for (int i = 0; i < buffer.Length; i += channels)
											{
												int num3 = (int)readPos;
												int num4 = num3 + 1;
												if (num4 < SpeakerPatch.SampleQueue.Count)
												{
													float t = readPos - (float)num3;
													float num5 = Mathf.Lerp(SpeakerPatch.SampleQueue[num3], SpeakerPatch.SampleQueue[num4], t);
													for (int j = 0; j < channels; j++)
													{
														int num6 = i + j;
														if (num6 < buffer.Length)
														{
															buffer[num6] = num5;
														}
													}
													readPos += num2;
												}
												else
												{
													for (int k = 0; k < channels; k++)
													{
														if (i + k < buffer.Length)
														{
															buffer[i + k] = 0f;
														}
													}
												}
											}
											int num7 = (int)readPos;
											if (num7 > 0)
											{
												SpeakerPatch.SampleQueue.RemoveRange(0, Math.Min(num7, SpeakerPatch.SampleQueue.Count));
												readPos -= (float)num7;
											}
										}
									}
								};
							}
						}
						else if (Time.time > Fun.copyVoiceGunDelay)
						{
							Fun.copyVoiceGunDelay = Time.time + 0.5f;
							Main.gunLocked = true;
							Main.lockTarget = componentInParent;
							SpeakerPatch.enabled = true;
							SpeakerPatch.targetSpeaker = Main.lockTarget.gameObject.GetComponent<GorillaSpeakerLoudness>().speaker;
							RecorderPatch.enabled = !Buttons.GetIndex("Legacy Microphone").enabled;
							VoiceManager.Get(1, null).PostProcessors["CopyVoice"] = null;
							Fun.LoopbackFactory loopbackFactory = Fun.factory;
							if (loopbackFactory != null)
							{
								loopbackFactory.Dispose();
							}
							Fun.factory = new Fun.LoopbackFactory();
							NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.SourceType = Recorder.InputSourceType.Factory;
							NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.InputFactory = (() => Fun.factory);
							CoroutineManager.instance.StartCoroutine(Fun.DelayReloadMicrophone());
						}
						NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = true;
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent2 = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent2 && !componentInParent2.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent2;
						return;
					}
				}
			}
			else
			{
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
				if (Fun.factory != null || VoiceManager.Get(1, null).PostProcessors.ContainsKey("CopyVoice"))
				{
					Fun.DisableCopyVoice();
				}
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0002272C File Offset: 0x0002092C
		public static void DisableCopyVoice()
		{
			Fun.LoopbackFactory loopbackFactory = Fun.factory;
			if (loopbackFactory != null)
			{
				loopbackFactory.Dispose();
			}
			VoiceManager.Get(1, null).PostProcessors.Remove("CopyVoice");
			SpeakerPatch.enabled = false;
			Sound.FixMicrophone();
			RecorderPatch.enabled = !Buttons.GetIndex("Legacy Microphone").enabled;
			NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = false;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00022798 File Offset: 0x00020998
		public static void SaveNarration(string text)
		{
			string text2 = "SeralythReborn/Sounds/Narrations";
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			CoroutineManager.instance.StartCoroutine(Main.TranscribeText(text, delegate(AudioClip audio)
			{
				Main.PromptSingleText("The narration has been saved in your Soundboard!", null, "Ok");
			}, text, text2));
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000227EC File Offset: 0x000209EC
		public static void MaskVoice()
		{
			ButtonInfo mod = Buttons.GetIndex("Mask Voice");
			if (Application.platform == RuntimePlatform.WindowsPlayer && Environment.OSVersion.Version.Major < 10)
			{
				Main.PromptSingle("Your version of Windows is too old for this mod to run.", delegate
				{
					mod.SetEnabled(false, true);
				}, "Ok");
			}
			else if (Application.platform != RuntimePlatform.WindowsPlayer)
			{
				Main.PromptSingle("You must be on Windows 10 or greater for this mod to run.", delegate
				{
					mod.SetEnabled(false, true);
				}, "Ok");
			}
			Fun.drec = new DictationRecognizer();
			Fun.drec.DictationResult += delegate(string text, ConfidenceLevel confidence)
			{
				if (Settings.debugDictation)
				{
					LogManager.Log("Dictation result: " + text);
				}
				NotificationManager.SendNotification("<color=grey>[</color><color=green>VOICE</color><color=grey>]</color> " + text, -1, true);
				if (!(NetworkSystem.Instance.VoiceConnection.PrimaryRecorder != null))
				{
					Main.NarrateText(text);
					return;
				}
				if (NetworkSystem.Instance.InRoom)
				{
					Main.SpeakText(text, true);
					return;
				}
				Main.NarrateText(text);
			};
			Fun.drec.DictationComplete += delegate(DictationCompletionCause completionCause)
			{
				Fun.drec.Start();
			};
			Action <>9__8;
			Action <>9__6;
			Action <>9__9;
			Action <>9__7;
			Fun.drec.DictationError += delegate(string error, int hresult)
			{
				if (Settings.debugDictation)
				{
					LogManager.LogError(string.Format("Dictation error: {0}; HResult = {1}.", error, hresult));
				}
				if (error.Contains("Dictation support is not enabled on this device"))
				{
					Fun.DisableMaskVoice();
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Online Speech Recognition is not enabled on this device. Either open the menu to enable it, or check your internet connection.", 3000, true);
					string message = "Online Speech Recognition is not enabled on your device. Would you like to open the Settings page to enable it?";
					Action accept;
					if ((accept = <>9__6) == null)
					{
						accept = (<>9__6 = delegate()
						{
							Process.Start("ms-settings:privacy-speech");
							string message2 = "Once you enable Online Speech Recognition, turn this mod back on!";
							Action accept2;
							if ((accept2 = <>9__8) == null)
							{
								accept2 = (<>9__8 = delegate()
								{
									mod.SetEnabled(false, true);
								});
							}
							Main.PromptSingle(message2, accept2, "Ok");
						});
					}
					Action decline;
					if ((decline = <>9__7) == null)
					{
						decline = (<>9__7 = delegate()
						{
							string message2 = "You will not be able to use this mod until you enable Online Speech Recognition.";
							Action accept2;
							if ((accept2 = <>9__9) == null)
							{
								accept2 = (<>9__9 = delegate()
								{
									mod.SetEnabled(false, true);
								});
							}
							Main.PromptSingle(message2, accept2, "Ok");
						});
					}
					Main.Prompt(message, accept, decline, "Yes", "No");
				}
			};
			Fun.drec.DictationHypothesis += delegate(string text)
			{
				if (Settings.debugDictation)
				{
					LogManager.Log("Hypothesis: " + text);
				}
				NotificationManager.ClearAllNotifications();
				NotificationManager.SendNotification("<color=grey>[</color><color=green>VOICE</color><color=grey>]</color> " + text, -1, true);
			};
			Fun.drec.Start();
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0002290F File Offset: 0x00020B0F
		public static void DisableMaskVoice()
		{
			DictationRecognizer dictationRecognizer = Fun.drec;
			if (dictationRecognizer != null)
			{
				dictationRecognizer.Stop();
			}
			DictationRecognizer dictationRecognizer2 = Fun.drec;
			if (dictationRecognizer2 == null)
			{
				return;
			}
			dictationRecognizer2.Dispose();
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00022930 File Offset: 0x00020B30
		public static void ProcessFrameBuffer(float[] data)
		{
			Fun.factory.Feed(data);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00022940 File Offset: 0x00020B40
		public static void ReloadMicrophone()
		{
			Recorder primaryRecorder = NetworkSystem.Instance.VoiceConnection.PrimaryRecorder;
			if (!RecorderPatch.enabled && primaryRecorder.SourceType != Recorder.InputSourceType.Microphone)
			{
				primaryRecorder.SourceType = Recorder.InputSourceType.Microphone;
			}
			primaryRecorder.RestartRecording(true);
			if (RecorderPatch.enabled)
			{
				VoiceManager.Get(1, null).RestartMicrophone();
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0002298E File Offset: 0x00020B8E
		public static IEnumerator DelayReloadMicrophone()
		{
			return new Fun.<DelayReloadMicrophone>d__180(0);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00022998 File Offset: 0x00020B98
		public static void ObjectToPointGun(string objectName)
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					ThrowableBug bug = Fun.GetBug(objectName);
					if (bug != null)
					{
						bug.transform.position = item.transform.position + Vector3.up;
					}
				}
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000229FC File Offset: 0x00020BFC
		public static void CameraGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
					networkedCococam.visible = true;
					networkedCococam.recording = true;
					networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
					networkedCococam.m_CameraVisuals.SetRecordingState(true);
					networkedCococam.transform.position = item.transform.position + Vector3.up;
				}
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00022A7C File Offset: 0x00020C7C
		public static void TabletGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					LckSocialCamera networkedTablet = LckSocialCameraManager.Instance._networkedTablet;
					networkedTablet.visible = true;
					networkedTablet.recording = true;
					networkedTablet.m_CameraVisuals.SetNetworkedVisualsActive(true);
					networkedTablet.m_CameraVisuals.SetRecordingState(true);
					networkedTablet.transform.position = item.transform.position + Vector3.up;
				}
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00022AFC File Offset: 0x00020CFC
		public static void GliderGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
					{
						if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
						{
							gliderHoldable.gameObject.transform.position = item.transform.position + Vector3.up;
						}
						else
						{
							gliderHoldable.OnHover(null, null);
						}
					}
				}
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00022B90 File Offset: 0x00020D90
		public static void BetaDropBoard(Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 avelocity, Color boardColor)
		{
			if (Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, position) > 5f)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = position + Vector3.down * 4f;
				if (Fun.dropBoard != null)
				{
					CoroutineManager.instance.StopCoroutine(Fun.dropBoard);
				}
				Fun.dropBoard = CoroutineManager.instance.StartCoroutine(Fun.EnableRig());
			}
			FreeHoverboardManager.instance.SendDropBoardRPC(position, rotation, velocity, avelocity, boardColor, Vector3.one, 0);
			Main.RPCProtection();
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00022C34 File Offset: 0x00020E34
		public static void HoverboardGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Fun.hoverboardGunDelay)
				{
					Fun.hoverboardGunDelay = Time.time + 0.25f;
					Fun.BetaDropBoard(item.transform.position + Vector3.up, RandomUtilities.RandomQuaternion(360f), Vector3.zero, Vector3.zero, RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
				}
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00022CC0 File Offset: 0x00020EC0
		public static void BlocksGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					Fun.RequestCreatePiece(Fun.pieceIdSet, item.transform.position + Vector3.up * 0.1f, Quaternion.identity, 0, null, false, false, null, null);
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00022D3C File Offset: 0x00020F3C
		public static void SelectBlockGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					BuilderPiece componentInParent = item.collider.GetComponentInParent<BuilderPiece>();
					if (componentInParent && Time.time > Fun.gbgd)
					{
						Fun.gbgd = Time.time + 0.1f;
						Fun.pieceIdSet = componentInParent.pieceType;
						NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully selected piece " + componentInParent.displayName + ".", -1, true);
					}
				}
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00022DC8 File Offset: 0x00020FC8
		public static void CopyBlockInfoGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					BuilderPiece componentInParent = item.collider.GetComponentInParent<BuilderPiece>();
					if (componentInParent && Time.time > Fun.gbgd)
					{
						Fun.gbgd = Time.time + 0.1f;
						GUIUtility.systemCopyBuffer = string.Format("{0}\nPiece Type: {1}\nPiece Name: {2}", componentInParent.displayName, componentInParent.pieceType, componentInParent.name);
						NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully copied piece data of " + componentInParent.displayName + ".", -1, true);
					}
				}
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00022E6F File Offset: 0x0002106F
		public static void SelectBlock(int type, string name)
		{
			Fun.pieceIdSet = type;
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully selected piece " + name.Replace("(Clone)", "") + ".", -1, true);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00022EA0 File Offset: 0x000210A0
		public static Dictionary<int, string> GetAllBlockData()
		{
			if (Fun.blocks == null)
			{
				if (ManagerRegistry.BuilderTable == null)
				{
					return new Dictionary<int, string>();
				}
				Fun.blocks = new Dictionary<int, string>();
				foreach (BuilderPiece builderPiece in Enumerable.SelectMany<List<BuilderPiece>, BuilderPiece>(ManagerRegistry.BuilderTable.builderPool.piecePools, (List<BuilderPiece> list) => list))
				{
					try
					{
						Fun.blocks.Add(builderPiece.name.Replace("(Clone)", "").GetStaticHash(), builderPiece.displayName ?? builderPiece.displayName);
					}
					catch
					{
					}
				}
			}
			return Fun.blocks;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00022F84 File Offset: 0x00021184
		public static int[] GetAllBlockTypes()
		{
			return Enumerable.ToArray<int>(Fun.GetAllBlockData().Keys);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00022F98 File Offset: 0x00021198
		public static int GetRandomBlockType()
		{
			int[] allBlockTypes = Fun.GetAllBlockTypes();
			return allBlockTypes[Random.Range(0, allBlockTypes.Length)];
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00022FB8 File Offset: 0x000211B8
		public static void BlockBrowser()
		{
			Fun.rememberdirectory = Main.pageNumber;
			Dictionary<int, string> allBlockData = Fun.GetAllBlockData();
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Building Block Browser";
			Action method;
			if ((method = Fun.<>O.<1>__RemoveCosmeticBrowser) == null)
			{
				method = (Fun.<>O.<1>__RemoveCosmeticBrowser = new Action(Fun.RemoveCosmeticBrowser));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the fun mods.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			int num = 0;
			using (Dictionary<int, string>.Enumerator enumerator = allBlockData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, string> block = enumerator.Current;
					list2.Add(new ButtonInfo
					{
						buttonText = string.Format("SelectBlock{0}", num),
						overlapText = block.Value,
						method = delegate()
						{
							Fun.SelectBlock(block.Key, block.Value);
						},
						isTogglable = false,
						toolTip = "Selects the block \"" + block.Value + "\" to be used for the building mods."
					});
					num++;
				}
			}
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00023100 File Offset: 0x00021300
		public static void SetRespawnDistance(string objectName, float respawnDistance = 3.4028235E+38f)
		{
			ThrowableBug bugObject = Fun.GetBugObject(objectName);
			bugObject.maxDistanceFromOriginBeforeRespawn = respawnDistance;
			bugObject.maxDistanceFromTargetPlayerBeforeRespawn = respawnDistance;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00023118 File Offset: 0x00021318
		public static void PermanentOwnership(string objectName)
		{
			OwnershipPatch.enabled = true;
			ThrowableBug bugObject = Fun.GetBugObject(objectName);
			if (!NetworkSystem.Instance.InRoom)
			{
				OwnershipPatch.blacklistedGuards.Clear();
				return;
			}
			if (!bugObject.IsMyItem())
			{
				return;
			}
			if (bugObject.targetRig != VRRig.LocalRig)
			{
				bugObject.SetTargetRig(VRRig.LocalRig);
			}
			if (!OwnershipPatch.blacklistedGuards.Contains(bugObject.worldShareableInstance.guard))
			{
				OwnershipPatch.blacklistedGuards.Add(bugObject.worldShareableInstance.guard);
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0002319C File Offset: 0x0002139C
		public static void FastSnowballs()
		{
			SnowballMaker[] array = new SnowballMaker[]
			{
				SnowballMaker.leftHandInstance,
				SnowballMaker.rightHandInstance
			};
			for (int i = 0; i < array.Length; i++)
			{
				foreach (SnowballThrowable snowballThrowable in array[i].snowballs)
				{
					snowballThrowable.linSpeedMultiplier = 10f;
					snowballThrowable.maxLinSpeed = 99999f;
				}
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00023200 File Offset: 0x00021400
		public static void SlowSnowballs()
		{
			SnowballMaker[] array = new SnowballMaker[]
			{
				SnowballMaker.leftHandInstance,
				SnowballMaker.rightHandInstance
			};
			for (int i = 0; i < array.Length; i++)
			{
				foreach (SnowballThrowable snowballThrowable in array[i].snowballs)
				{
					snowballThrowable.linSpeedMultiplier = 0.2f;
					snowballThrowable.maxLinSpeed = 6f;
				}
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00023264 File Offset: 0x00021464
		public static void FixSnowballs()
		{
			SnowballMaker[] array = new SnowballMaker[]
			{
				SnowballMaker.leftHandInstance,
				SnowballMaker.rightHandInstance
			};
			for (int i = 0; i < array.Length; i++)
			{
				foreach (SnowballThrowable snowballThrowable in array[i].snowballs)
				{
					snowballThrowable.linSpeedMultiplier = 1f;
					snowballThrowable.maxLinSpeed = 12f;
				}
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x000232C8 File Offset: 0x000214C8
		public static void ProjectileRange()
		{
			LoopingArray<ProjectileTracker.ProjectileInfo> localProjectiles = ProjectileTracker.m_localProjectiles;
			if (localProjectiles == null || localProjectiles.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < localProjectiles.Length; i++)
			{
				SlingshotProjectile projectileInstance = localProjectiles[i].projectileInstance;
				if (!(projectileInstance == null) && projectileInstance.gameObject.activeSelf)
				{
					IEnumerable<VRRig> enumerable = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true));
					Func<VRRig, bool> func;
					Func<VRRig, bool> <>9__1;
					if ((func = <>9__1) == null)
					{
						func = (<>9__1 = ((VRRig rig) => rig.Distance(projectileInstance.transform.position) < 0.5f));
					}
					foreach (VRRig vrrig in Enumerable.Where<VRRig>(enumerable, func))
					{
						projectileInstance.transform.position = vrrig.headMesh.transform.position;
					}
				}
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000233E4 File Offset: 0x000215E4
		public static void HookProjectileColors()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				if (!NetworkSystem.Instance.InRoom)
				{
					return true;
				}
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				List<SnowballThrowable> list = new List<SnowballThrowable>();
				foreach (SnowballMaker snowballMaker in new SnowballMaker[]
				{
					SnowballMaker.leftHandInstance,
					SnowballMaker.rightHandInstance
				})
				{
					list.AddRange(Enumerable.Where<SnowballThrowable>(snowballMaker.snowballs, (SnowballThrowable Throwable) => Throwable.gameObject.activeSelf));
				}
				if (list.Count <= 0)
				{
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
					return false;
				}
				foreach (SnowballThrowable snowballThrowable in list)
				{
					snowballThrowable.SetSnowballActiveLocal(false);
				}
				VRRig.LocalRig.reliableState.SetIsDirty();
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
				foreach (SnowballThrowable snowballThrowable2 in list)
				{
					GrowingSnowballThrowable growingSnowballThrowable = snowballThrowable2 as GrowingSnowballThrowable;
					if (growingSnowballThrowable != null)
					{
						growingSnowballThrowable.maintainSizeLevelUntilLocalTime = Time.time;
					}
					snowballThrowable2.randomizeColor = true;
					VRRig.LocalRig.SetThrowableProjectileColor(snowballThrowable2.gameObject.name.ToLower().Contains("left"), Fun.projHookColor);
					snowballThrowable2.SetSnowballActiveLocal(true);
					snowballThrowable2.ApplyColor(Fun.projHookColor);
				}
				VRRig.LocalRig.reliableState.SetIsDirty();
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
				return false;
			};
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0002340A File Offset: 0x0002160A
		public static void FastHoverboard()
		{
			GTPlayer.Instance.hoverboardPaddleBoostMax = float.MaxValue;
			GTPlayer.Instance.hoverboardPaddleBoostMultiplier = 5f;
			GTPlayer.Instance.hoverboardBoostGracePeriod = 0f;
			GTPlayer.Instance.hoverTiltAdjustsForwardFactor = 1f;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00023448 File Offset: 0x00021648
		public static void SlowHoverboard()
		{
			GTPlayer.Instance.hoverboardPaddleBoostMax = 3.5f;
			GTPlayer.Instance.hoverboardPaddleBoostMultiplier = 0.025f;
			GTPlayer.Instance.hoverboardBoostGracePeriod = 3f;
			GTPlayer.Instance.hoverTiltAdjustsForwardFactor = 0.1f;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00023486 File Offset: 0x00021686
		public static void FixHoverboard()
		{
			GTPlayer.Instance.hoverboardPaddleBoostMax = 10f;
			GTPlayer.Instance.hoverboardPaddleBoostMultiplier = 0.1f;
			GTPlayer.Instance.hoverboardBoostGracePeriod = 1f;
			GTPlayer.Instance.hoverTiltAdjustsForwardFactor = 0.2f;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000234C4 File Offset: 0x000216C4
		public static IEnumerator DisableHoverboard()
		{
			return new Fun.<DisableHoverboard>d__213(0);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000234CC File Offset: 0x000216CC
		public static void HoverboardScreenTarget(VRRig rig, Color color)
		{
			if (Fun.DisableHoverboardCoroutine != null)
			{
				CoroutineManager.instance.StopCoroutine(Fun.DisableHoverboardCoroutine);
			}
			Fun.DisableHoverboardCoroutine = CoroutineManager.instance.StartCoroutine(Fun.DisableHoverboard());
			Vector3 angularVelocity = rig.headMesh.GetOrAddComponent<GorillaVelocityEstimator>().angularVelocity;
			Vector3 vector = rig.headMesh.transform.TransformPoint(-0.3f, 0.1f, 0.3725f) + rig.LatestVelocity() * 0.5f;
			Quaternion quaternion = rig.headMesh.transform.rotation * Quaternion.Euler(angularVelocity * 5.729578f) * Quaternion.Euler(0f, 90f, 270f);
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = vector - Vector3.up * 0.5f;
			GTPlayer.Instance.isHoverAllowed = true;
			HoverboardVisual hoverboardVisual = VRRig.LocalRig.hoverboardVisual;
			hoverboardVisual.SetIsHeld(true, hoverboardVisual.NominalParentTransform.InverseTransformPoint(vector), hoverboardVisual.NominalParentTransform.InverseTransformRotation(quaternion), color, 0);
			GTPlayer.Instance.SetHoverActive(false);
			hoverboardVisual.interpolatedLocalPosition = hoverboardVisual.NominalLocalPosition;
			hoverboardVisual.interpolatedLocalRotation = hoverboardVisual.NominalLocalRotation;
			GTPlayer.Instance.SetHoverboardPosRot(vector, quaternion);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00023620 File Offset: 0x00021820
		public static void HoverboardScreenGun(Color color)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Fun.HoverboardScreenTarget(Main.lockTarget, color);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000236B3 File Offset: 0x000218B3
		public static void HoverboardScreenAll(Color color)
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				if (NetworkSystem.Instance.InRoom)
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 vector = VRRig.LocalRig.transform.position;
					foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
					{
						Fun.HoverboardScreenTarget(RigUtilities.GetVRRigFromPlayer(netPlayer), color);
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer.ActorNumber
							}
						}, 0, 0f);
					}
					Main.RPCProtection();
					VRRig.LocalRig.enabled = true;
					VRRig.LocalRig.transform.position = vector;
					return false;
				}
				return true;
			};
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000236D4 File Offset: 0x000218D4
		public static void SpawnHoverboard()
		{
			Fun.BetaDropBoard(VRRig.LocalRig.transform.position, VRRig.LocalRig.transform.rotation, Vector3.zero, Vector3.zero, RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
			GTPlayer.Instance.isHoverAllowed = true;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00023728 File Offset: 0x00021928
		public static void HoverboardSpam()
		{
			if (Main.rightGrab && Time.time > Fun.hoverboardSpamDelay)
			{
				Fun.hoverboardSpamDelay = Time.time + 0.5f;
				Fun.BetaDropBoard(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation, Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength, Vector3.zero, RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000237A8 File Offset: 0x000219A8
		public static void OrbitHoverboards()
		{
			if (Time.time > Fun.hoverboardSpamDelay)
			{
				Fun.hoverboardSpamDelay = Time.time + 0.25f;
				float num = 0f;
				Vector3 b = new Vector3(MathF.Cos(num + (float)Time.frameCount / 30f) * 2f, 1f, MathF.Sin(num + (float)Time.frameCount / 30f) * 2f);
				num = -25f;
				Vector3 a = new Vector3(MathF.Cos(num + (float)Time.frameCount / 30f) * 2f, 1f, MathF.Sin(num + (float)Time.frameCount / 30f) * 2f);
				Fun.BetaDropBoard(GorillaTagger.Instance.headCollider.transform.position + b, Quaternion.Euler((GorillaTagger.Instance.headCollider.transform.position - b).normalized), (a - b).normalized * 6.5f, new Vector3(0f, 360f, 0f), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
				num = 180f;
				b = new Vector3(MathF.Cos(num + (float)Time.frameCount / 30f) * 2f, 1f, MathF.Sin(num + (float)Time.frameCount / 30f) * 2f);
				num = 155f;
				a = new Vector3(MathF.Cos(num + (float)Time.frameCount / 30f) * 2f, 1f, MathF.Sin(num + (float)Time.frameCount / 30f) * 2f);
				Fun.BetaDropBoard(GorillaTagger.Instance.headCollider.transform.position + b, Quaternion.Euler((GorillaTagger.Instance.headCollider.transform.position - b).normalized), (a - b).normalized * 6.5f, new Vector3(0f, 360f, 0f), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000239E8 File Offset: 0x00021BE8
		public static void StartAllRaces()
		{
			foreach (RacingManager.Race race in RacingManager.instance.races)
			{
				if (race.racingState == RacingManager.RacingState.Inactive)
				{
					race.Button_StartRace(5);
				}
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00023A24 File Offset: 0x00021C24
		public static void RainbowHoverboard()
		{
			if (VRRig.LocalRig.hoverboardVisual != null && VRRig.LocalRig.hoverboardVisual.IsHeld)
			{
				Color boardColor = Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f);
				VRRig.LocalRig.hoverboardVisual.SetIsHeld(VRRig.LocalRig.hoverboardVisual.IsLeftHanded, VRRig.LocalRig.hoverboardVisual.NominalLocalPosition, VRRig.LocalRig.hoverboardVisual.NominalLocalRotation, boardColor, 0);
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00023AB4 File Offset: 0x00021CB4
		public static void StrobeHoverboard()
		{
			if (VRRig.LocalRig.hoverboardVisual != null && VRRig.LocalRig.hoverboardVisual.IsHeld)
			{
				if (Time.time > Fun.flashDelay)
				{
					Fun.flashDelay = Time.time + 0.1f;
					Fun.flashColor = !Fun.flashColor;
				}
				Color boardColor = Fun.flashColor ? Color.white : Color.black;
				VRRig.LocalRig.hoverboardVisual.SetIsHeld(VRRig.LocalRig.hoverboardVisual.IsLeftHanded, VRRig.LocalRig.hoverboardVisual.NominalLocalPosition, VRRig.LocalRig.hoverboardVisual.NominalLocalRotation, boardColor, 0);
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00023B64 File Offset: 0x00021D64
		public static void RandomHoverboard()
		{
			if (VRRig.LocalRig.hoverboardVisual != null && VRRig.LocalRig.hoverboardVisual.IsHeld)
			{
				VRRig.LocalRig.hoverboardVisual.SetIsHeld(VRRig.LocalRig.hoverboardVisual.IsLeftHanded, VRRig.LocalRig.hoverboardVisual.NominalLocalPosition, VRRig.LocalRig.hoverboardVisual.NominalLocalRotation, RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), 0);
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00023BE0 File Offset: 0x00021DE0
		public static void ModifyGliderSpeed(float pullUpLiftBonus, float dragVsSpeedDragFactor)
		{
			foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
			{
				gliderHoldable.pullUpLiftBonus = pullUpLiftBonus;
				gliderHoldable.dragVsSpeedDragFactor = dragVsSpeedDragFactor;
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00023C18 File Offset: 0x00021E18
		public static void FixGliderSpeed()
		{
			foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
			{
				gliderHoldable.pullUpLiftBonus = 0.1f;
				gliderHoldable.dragVsSpeedDragFactor = 0.2f;
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00023C58 File Offset: 0x00021E58
		public static void RopeGrabReach()
		{
			GorillaHandClimber[] array = new GorillaHandClimber[]
			{
				EquipmentInteractor.instance.LeftClimber,
				EquipmentInteractor.instance.rightClimber
			};
			for (int i = 0; i < array.Length; i++)
			{
				(array[i].col as SphereCollider).radius = 0.5f;
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00023CB0 File Offset: 0x00021EB0
		public static void DebugSlingshotAimbot()
		{
			if (VRRig.LocalRig.GetSlingshot() == null)
			{
				return;
			}
			if (VRRig.LocalRig.GetSlingshot().InLeftHand() ? (Main.leftTrigger > 0.5f) : (Main.rightTrigger > 0.5f))
			{
				return;
			}
			List<NetPlayer> infected = GameModeUtilities.InfectedList();
			IEnumerable<VRRig> enumerable = Enumerable.ToList<VRRig>(Enumerable.Where<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal), (VRRig rig) => !infected.Contains(rig.GetPlayer())));
			Transform head = GorillaTagger.Instance.headCollider.transform;
			VRRig vrrig = Enumerable.FirstOrDefault<VRRig>(Enumerable.Select(Enumerable.ThenBy(Enumerable.OrderBy(Enumerable.Select(Enumerable.Where<VRRig>(enumerable, (VRRig rig) => rig != null), (VRRig rig) => new
			{
				Rig = rig,
				ToRig = (rig.transform.position - head.position).normalized,
				Distance = Vector3.Distance(head.position, rig.transform.position)
			}), x => Vector3.Angle(head.forward, x.ToRig)), x => x.Distance), x => x.Rig));
			if (vrrig == null)
			{
				return;
			}
			Visuals.Visualize(PrimitiveType.Sphere, vrrig.headMesh.transform.position, Quaternion.identity, new Vector3(0.1f, 0.1f, 0.1f), Color.green, new long?(-91752L), 0.1f, 0f);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00023E4C File Offset: 0x0002204C
		public static void AngryBirdsSounds()
		{
			if (!Main.dynamicSounds)
			{
				return;
			}
			Slingshot slingshot = VRRig.LocalRig.GetSlingshot() as Slingshot;
			if (!slingshot)
			{
				return;
			}
			if (slingshot.InDrawingState() && !Fun.lastDrawing)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/AngryBirds/drawing.ogg", "Audio/Mods/Fun/AngryBirds/drawing.ogg", delegate(AudioClip clip)
				{
					clip.Play((float)Main.buttonClickVolume / 10f);
				});
			}
			Fun.lastDrawing = slingshot.InDrawingState();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00023EC4 File Offset: 0x000220C4
		public static void SlingshotSelf(bool active = true)
		{
			try
			{
				VRRig.LocalRig.SetActiveTransferrableObjectIndex(0, active ? VRRig.LocalRig.GetSlingshot().objectIndex : -1);
				VRRig.LocalRig.myBodyDockPositions.RefreshTransferrableItems();
			}
			catch
			{
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00023F18 File Offset: 0x00022118
		public static void SlingshotHelper()
		{
			Slingshot slingshot = VRRig.LocalRig.GetSlingshot() as Slingshot;
			if (slingshot == null)
			{
				return;
			}
			if (slingshot.ForLeftHandSlingshot() ? Main.rightGrab : Main.leftGrab)
			{
				slingshot.itemState = (slingshot.ForLeftHandSlingshot() ? TransferrableObject.ItemStates.State2 : TransferrableObject.ItemStates.State3);
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00023F68 File Offset: 0x00022168
		public static void SlingshotTriggerBot()
		{
			if (Fun.paintbrawlTriggerLine != null)
			{
				if (!Fun.paintbrawlTriggerLine.gameObject.activeSelf)
				{
					Fun.paintbrawlTriggerLine = null;
					Object.Destroy(Fun.paintbrawlTriggerLine.gameObject);
				}
				else
				{
					Fun.paintbrawlTriggerLine.gameObject.SetActive(false);
				}
			}
			Slingshot slingshot = VRRig.LocalRig.GetSlingshot() as Slingshot;
			if (slingshot == null || !slingshot.InDrawingState())
			{
				return;
			}
			if (Fun.paintbrawlTriggerLine == null)
			{
				Fun.paintbrawlTriggerLine = new GameObject("LineObject").AddComponent<LineRenderer>();
				Fun.paintbrawlTriggerLine.positionCount = 25;
			}
			Fun.paintbrawlTriggerLine.gameObject.SetActive(true);
			Fun.paintbrawlTriggerLine.startColor = Color.black;
			Fun.paintbrawlTriggerLine.endColor = Color.black;
			Vector3 vector = slingshot.drawingHand.transform.position + (slingshot.centerOrigin.position - slingshot.drawingHand.transform.position).normalized * ((EquipmentInteractor.instance.grabRadius - slingshot.dummyProjectileColliderRadius) * (slingshot.dummyProjectileInitialScale * Mathf.Abs(slingshot.transform.lossyScale.x)));
			Vector3 launchVelocity = slingshot.GetLaunchVelocity();
			Visuals.DrawTrajectory(vector, launchVelocity, Fun.paintbrawlTriggerLine, new int?(Main.NoInvisLayerMask()), new Vector3?(Vector3.down * 10.79f));
			Fun.paintbrawlTriggerLine.enabled = false;
			if (Fun.paintbrawlTriggerLine.startColor == Color.green && Time.time > Fun.triggerBotDelay)
			{
				Fun.triggerBotDelay = Time.time + 0.5f;
			}
			if (Time.time < Fun.triggerBotDelay)
			{
				if (slingshot.ForLeftHandSlingshot())
				{
					ControllerInputPoller.instance.rightControllerGripFloat = 0f;
					ControllerInputPoller.instance.rightGrab = false;
					return;
				}
				ControllerInputPoller.instance.leftControllerGripFloat = 0f;
				ControllerInputPoller.instance.leftGrab = false;
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00024167 File Offset: 0x00022367
		public static IEnumerator ReturnRig()
		{
			return new Fun.<ReturnRig>d__239(0);
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00024170 File Offset: 0x00022370
		public static ThrowableBug Firefly
		{
			get
			{
				if (Fun._firefly == null)
				{
					Fun._firefly = Enumerable.ToArray<ThrowableBug>(Enumerable.Where<ThrowableBug>(Main.GetAllType<ThrowableBug>(5f), (ThrowableBug bug) => bug.gameObject.activeInHierarchy && bug.gameObject.name == "Floating Bug Holdable"))[0];
				}
				return Fun._firefly;
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x000241CC File Offset: 0x000223CC
		public static ThrowableBug GetBugObject(string name)
		{
			GameObject gameObject = (name == "Firefly") ? Fun.Firefly.gameObject : Main.GetObject(name);
			if (gameObject == null)
			{
				return null;
			}
			return gameObject.GetComponent<ThrowableBug>() ?? null;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00024210 File Offset: 0x00022410
		public static ThrowableBug GetBug(string name)
		{
			ThrowableBug bugObject = Fun.GetBugObject(name);
			if (bugObject == null)
			{
				return null;
			}
			GameObject gameObject = bugObject.gameObject;
			if (!NetworkSystem.Instance.InRoom)
			{
				return bugObject;
			}
			RequestableOwnershipGuard guard = bugObject.worldShareableInstance.guard;
			if (guard == null)
			{
				return null;
			}
			if (bugObject.IsMyItem())
			{
				if (Fun.BugCoroutine != null)
				{
					CoroutineManager.instance.StopCoroutine(Fun.BugCoroutine);
					VRRig.LocalRig.enabled = true;
				}
				bugObject.worldShareableInstance.transferableObjectState = TransferrableObject.PositionState.Dropped;
				return bugObject;
			}
			if (bugObject.currentState != TransferrableObject.PositionState.Dropped && bugObject.currentState != TransferrableObject.PositionState.None)
			{
				return null;
			}
			VRRig.LocalRig.enabled = true;
			if (Vector3.SqrMagnitude(gameObject.transform.position - GorillaTagger.Instance.bodyCollider.transform.position) > 15f)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = gameObject.transform.position;
				if (Fun.BugCoroutine != null)
				{
					CoroutineManager.instance.StopCoroutine(Fun.BugCoroutine);
				}
				Fun.BugCoroutine = CoroutineManager.instance.StartCoroutine(Fun.ReturnRig());
			}
			if (Vector3.SqrMagnitude(gameObject.transform.position - Main.ServerPos) > 15f)
			{
				return null;
			}
			if (Time.time < Fun.getOwnershipDelay)
			{
				return null;
			}
			Fun.getOwnershipDelay = Time.time + 0.5f;
			NetworkingState guardState = guard.currentState;
			Action b = null;
			if (guardState < NetworkingState.ForcefullyTakingOver)
			{
				b = delegate()
				{
					guard.currentState = guardState;
				};
			}
			switch (guard.currentState)
			{
			case NetworkingState.IsOwner:
				return null;
			case NetworkingState.IsBlindClient:
				guard.ownershipDenied = (Action)Delegate.Combine(guard.ownershipDenied, b);
				guard.currentState = NetworkingState.RequestingOwnershipWaitingForSight;
				return null;
			case NetworkingState.IsClient:
				guard.ownershipDenied = (Action)Delegate.Combine(guard.ownershipDenied, b);
				guard.ownershipRequestNonce = Guid.NewGuid().ToString();
				guard.currentState = NetworkingState.RequestingOwnership;
				guard.netView.SendRPC("OwnershipRequested", guard.actualOwner, new object[]
				{
					guard.ownershipRequestNonce
				});
				return null;
			case NetworkingState.ForcefullyTakingOver:
			case NetworkingState.RequestingOwnership:
			case NetworkingState.RequestingOwnershipWaitingForSight:
			case NetworkingState.ForcefullyTakingOverWaitingForSight:
				guard.ownershipDenied = (Action)Delegate.Combine(guard.ownershipDenied, b);
				return null;
			default:
				return null;
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000244C0 File Offset: 0x000226C0
		public static void BugSpam()
		{
			ThrowableBug bugObject = Fun.GetBugObject("Floating Bug Holdable");
			if ((!bugObject.IsMyItem() || (bugObject.currentState != TransferrableObject.PositionState.Dropped && bugObject.currentState != TransferrableObject.PositionState.None)) && bugObject.GetComponent<ClampPosition>() != null)
			{
				Object.Destroy(bugObject.GetComponent<ClampPosition>());
			}
			ThrowableBug bugObject2 = Fun.GetBugObject("Firefly");
			if ((!bugObject2.IsMyItem() || (bugObject2.currentState != TransferrableObject.PositionState.Dropped && bugObject2.currentState != TransferrableObject.PositionState.None)) && bugObject2.GetComponent<ClampPosition>() != null)
			{
				Object.Destroy(bugObject2.GetComponent<ClampPosition>());
			}
			ThrowableBug bug = Fun.GetBug("Floating Bug Holdable");
			ThrowableBug throwableBug = (bug != null) ? Fun.GetBug("Firefly") : bug;
			if (Main.rightGrab && Time.time > Fun.bugSpamDelay)
			{
				Fun.bugSpamToggle = !Fun.bugSpamToggle;
				Fun.bugSpamDelay = Time.time + 0.5f;
				Component component = Fun.bugSpamToggle ? bug : throwableBug;
				GameObject gameObject = new GameObject("SeralythReborn_BugSpamObject");
				gameObject.transform.localScale = Vector3.one * 0.2f;
				gameObject.layer = 3;
				if (Buttons.GetIndex("Bug Colliders").enabled)
				{
					SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
					if (Buttons.GetIndex("Bouncy Bug").enabled)
					{
						sphereCollider.material.bounciness = 1f;
						sphereCollider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
						sphereCollider.material.dynamicFriction = 0f;
					}
				}
				gameObject.transform.position = GorillaTagger.Instance.rightHandTransform.position + Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * 0.5f;
				gameObject.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
				Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
				rigidbody.linearVelocity = Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
				rigidbody.angularVelocity = RandomUtilities.RandomVector3(100f);
				rigidbody.useGravity = !Buttons.GetIndex("Zero Gravity Bugs").enabled;
				component.gameObject.GetOrAddComponent<ClampPosition>().targetTransform = gameObject.transform;
				gameObject.AddComponent<DestroyOnRest>();
				Object.Destroy(gameObject, 30f);
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00024708 File Offset: 0x00022908
		public static void CameraSpam()
		{
			if (Main.rightGrab && Time.time > Fun.cameraSpamDelay)
			{
				Fun.cameraSpamDelay = Time.time + 0.25f;
				Fun.cameraSpamType = !Fun.cameraSpamType;
				object obj = Fun.cameraSpamType ? LckSocialCameraManager.Instance._networkedCococam : LckSocialCameraManager.Instance._networkedTablet;
				GameObject gameObject = new GameObject("SeralythReborn_CameraSpamObject");
				gameObject.transform.localScale = Vector3.one * 0.2f;
				gameObject.layer = 3;
				if (Buttons.GetIndex("Bug Colliders").enabled)
				{
					SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
					if (Buttons.GetIndex("Bouncy Bug").enabled)
					{
						sphereCollider.material.bounciness = 1f;
						sphereCollider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
						sphereCollider.material.dynamicFriction = 0f;
					}
				}
				gameObject.transform.position = GorillaTagger.Instance.rightHandTransform.position + Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * 0.5f;
				gameObject.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
				Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
				rigidbody.linearVelocity = Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
				rigidbody.angularVelocity = RandomUtilities.RandomVector3(100f);
				rigidbody.useGravity = !Buttons.GetIndex("Zero Gravity Bugs").enabled;
				object obj2 = obj;
				obj2.visible = true;
				obj2.recording = true;
				obj2.m_CameraVisuals.SetNetworkedVisualsActive(true);
				obj2.m_CameraVisuals.SetRecordingState(true);
				obj2.gameObject.GetOrAddComponent<ClampPosition>().targetTransform = gameObject.transform;
				gameObject.AddComponent<DestroyOnRest>();
				Object.Destroy(gameObject, 30f);
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000248D4 File Offset: 0x00022AD4
		public static void EverythingSpam()
		{
			ThrowableBug bugObject = Fun.GetBugObject("Floating Bug Holdable");
			if ((!bugObject.IsMyItem() || (bugObject.currentState != TransferrableObject.PositionState.Dropped && bugObject.currentState != TransferrableObject.PositionState.None)) && bugObject.GetComponent<ClampPosition>() != null)
			{
				Object.Destroy(bugObject.GetComponent<ClampPosition>());
			}
			ThrowableBug bugObject2 = Fun.GetBugObject("Firefly");
			if ((!bugObject2.IsMyItem() || (bugObject2.currentState != TransferrableObject.PositionState.Dropped && bugObject2.currentState != TransferrableObject.PositionState.None)) && bugObject2.GetComponent<ClampPosition>() != null)
			{
				Object.Destroy(bugObject2.GetComponent<ClampPosition>());
			}
			ThrowableBug bug = Fun.GetBug("Floating Bug Holdable");
			ThrowableBug throwableBug = (bug != null) ? Fun.GetBug("Firefly") : bug;
			if (Main.rightGrab && Time.time > Fun.everythingSpamDelay)
			{
				Fun.everythingSpamDelay = Time.time + 0.0625f;
				Fun.objectIndex++;
				Fun.objectIndex %= 8;
				switch (Fun.objectIndex)
				{
				case 0:
				{
					Component component = bug;
					GameObject gameObject = new GameObject("SeralythReborn_BugSpamObject");
					gameObject.transform.localScale = Vector3.one * 0.2f;
					gameObject.layer = 3;
					if (Buttons.GetIndex("Bug Colliders").enabled)
					{
						SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
						if (Buttons.GetIndex("Bouncy Bug").enabled)
						{
							sphereCollider.material.bounciness = 1f;
							sphereCollider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
							sphereCollider.material.dynamicFriction = 0f;
						}
					}
					gameObject.transform.position = GorillaTagger.Instance.rightHandTransform.position + Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * 0.5f;
					gameObject.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
					Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
					rigidbody.linearVelocity = Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
					rigidbody.angularVelocity = RandomUtilities.RandomVector3(100f);
					rigidbody.useGravity = !Buttons.GetIndex("Zero Gravity Bugs").enabled;
					component.gameObject.GetOrAddComponent<ClampPosition>().targetTransform = gameObject.transform;
					gameObject.AddComponent<DestroyOnRest>();
					Object.Destroy(gameObject, 30f);
					return;
				}
				case 1:
				{
					Component component2 = throwableBug;
					GameObject gameObject2 = new GameObject("SeralythReborn_FireflySpamObject");
					gameObject2.transform.localScale = Vector3.one * 0.2f;
					gameObject2.layer = 3;
					if (Buttons.GetIndex("Bug Colliders").enabled)
					{
						SphereCollider sphereCollider2 = gameObject2.AddComponent<SphereCollider>();
						if (Buttons.GetIndex("Bouncy Bug").enabled)
						{
							sphereCollider2.material.bounciness = 1f;
							sphereCollider2.material.bounceCombine = PhysicsMaterialCombine.Maximum;
							sphereCollider2.material.dynamicFriction = 0f;
						}
					}
					gameObject2.transform.position = GorillaTagger.Instance.rightHandTransform.position + Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * 0.5f;
					gameObject2.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
					Rigidbody rigidbody2 = gameObject2.AddComponent<Rigidbody>();
					rigidbody2.linearVelocity = Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
					rigidbody2.angularVelocity = RandomUtilities.RandomVector3(100f);
					rigidbody2.useGravity = !Buttons.GetIndex("Zero Gravity Bugs").enabled;
					component2.gameObject.GetOrAddComponent<ClampPosition>().targetTransform = gameObject2.transform;
					gameObject2.AddComponent<DestroyOnRest>();
					Object.Destroy(gameObject2, 30f);
					return;
				}
				case 2:
					if (NetworkSystem.Instance.InRoom)
					{
						LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
						GameObject gameObject3 = new GameObject("SeralythReborn_CameraSpamObject");
						gameObject3.transform.localScale = Vector3.one * 0.2f;
						gameObject3.layer = 3;
						if (Buttons.GetIndex("Bug Colliders").enabled)
						{
							SphereCollider sphereCollider3 = gameObject3.AddComponent<SphereCollider>();
							if (Buttons.GetIndex("Bouncy Bug").enabled)
							{
								sphereCollider3.material.bounciness = 1f;
								sphereCollider3.material.bounceCombine = PhysicsMaterialCombine.Maximum;
								sphereCollider3.material.dynamicFriction = 0f;
							}
						}
						gameObject3.transform.position = GorillaTagger.Instance.rightHandTransform.position + Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * 0.5f;
						gameObject3.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
						Rigidbody rigidbody3 = gameObject3.AddComponent<Rigidbody>();
						rigidbody3.linearVelocity = Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
						rigidbody3.angularVelocity = RandomUtilities.RandomVector3(100f);
						rigidbody3.useGravity = !Buttons.GetIndex("Zero Gravity Bugs").enabled;
						networkedCococam.visible = true;
						networkedCococam.recording = true;
						networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
						networkedCococam.m_CameraVisuals.SetRecordingState(true);
						networkedCococam.gameObject.GetOrAddComponent<ClampPosition>().targetTransform = gameObject3.transform;
						gameObject3.AddComponent<DestroyOnRest>();
						Object.Destroy(gameObject3, 30f);
						return;
					}
					break;
				case 3:
					if (NetworkSystem.Instance.InRoom)
					{
						LckSocialCamera networkedTablet = LckSocialCameraManager.Instance._networkedTablet;
						GameObject gameObject4 = new GameObject("SeralythReborn_CameraSpamObject");
						gameObject4.transform.localScale = Vector3.one * 0.2f;
						gameObject4.layer = 3;
						if (Buttons.GetIndex("Bug Colliders").enabled)
						{
							SphereCollider sphereCollider4 = gameObject4.AddComponent<SphereCollider>();
							if (Buttons.GetIndex("Bouncy Bug").enabled)
							{
								sphereCollider4.material.bounciness = 1f;
								sphereCollider4.material.bounceCombine = PhysicsMaterialCombine.Maximum;
								sphereCollider4.material.dynamicFriction = 0f;
							}
						}
						gameObject4.transform.position = GorillaTagger.Instance.rightHandTransform.position + Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * 0.5f;
						gameObject4.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
						Rigidbody rigidbody4 = gameObject4.AddComponent<Rigidbody>();
						rigidbody4.linearVelocity = Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
						rigidbody4.angularVelocity = RandomUtilities.RandomVector3(100f);
						rigidbody4.useGravity = !Buttons.GetIndex("Zero Gravity Bugs").enabled;
						networkedTablet.visible = true;
						networkedTablet.recording = true;
						networkedTablet.m_CameraVisuals.SetNetworkedVisualsActive(true);
						networkedTablet.m_CameraVisuals.SetRecordingState(true);
						networkedTablet.gameObject.GetOrAddComponent<ClampPosition>().targetTransform = gameObject4.transform;
						gameObject4.AddComponent<DestroyOnRest>();
						Object.Destroy(gameObject4, 30f);
						return;
					}
					break;
				case 4:
				case 5:
					Fun.BetaDropBoard(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation, Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength, Vector3.zero, RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
					return;
				case 6:
					Projectiles.SendProjectile(Projectiles.GetAll()[Random.Range(0, Projectiles.GetAll().Count)], GorillaTagger.Instance.rightHandTransform.position, Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength, new Color?(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue)), null, Projectiles.ThrowableHand.Dynamic, false);
					return;
				case 7:
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), GorillaTagger.Instance.rightHandTransform.position, Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength, null, null, Projectiles.ThrowableHand.Dynamic, false);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000250B8 File Offset: 0x000232B8
		public static void DisableCameraSpam()
		{
			LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
			if (networkedCococam.GetComponent<ClampPosition>() != null)
			{
				Object.Destroy(networkedCococam.GetComponent<ClampPosition>());
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x000250E9 File Offset: 0x000232E9
		public static void DisableEverythingSpam()
		{
			Fun.DisableBugSpam();
			Fun.DisableCameraSpam();
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000250F8 File Offset: 0x000232F8
		public static void DisableBugSpam()
		{
			ThrowableBug bugObject = Fun.GetBugObject("Floating Bug Holdable");
			if (bugObject.GetComponent<ClampPosition>() != null)
			{
				Object.Destroy(bugObject.GetComponent<ClampPosition>());
			}
			ThrowableBug bugObject2 = Fun.GetBugObject("Firefly");
			if (bugObject2.GetComponent<ClampPosition>() != null)
			{
				Object.Destroy(bugObject2.GetComponent<ClampPosition>());
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00025150 File Offset: 0x00023350
		public static void BugPhallus()
		{
			ThrowableBug bug = Fun.GetBug("Floating Bug Holdable");
			ThrowableBug bug2 = Fun.GetBug("Firefly");
			if (bug != null && bug2 != null)
			{
				bug.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.TransformDirection(new Vector3(0f, -0.22f, 0.123f));
				bug2.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.TransformDirection(new Vector3(0f, -0.22f, 0.24f));
				bug.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 270f, 0f);
				bug2.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 90f, 0f);
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00025294 File Offset: 0x00023494
		public static void BugPhallusGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					ThrowableBug bug = Fun.GetBug("Floating Bug Holdable");
					ThrowableBug bug2 = Fun.GetBug("Firefly");
					if (bug != null && bug2 != null)
					{
						bug.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.TransformDirection(new Vector3(0f, -0.4f, 0.123f));
						bug2.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.TransformDirection(new Vector3(0f, -0.4f, 0.24f));
						bug.transform.rotation = Main.lockTarget.transform.rotation * Quaternion.Euler(0f, 270f, 0f);
						bug2.transform.rotation = Main.lockTarget.transform.rotation * Quaternion.Euler(0f, 90f, 0f);
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00025444 File Offset: 0x00023644
		public static void BugVibrateGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					ThrowableBug bug = Fun.GetBug("Floating Bug Holdable");
					ThrowableBug throwableBug = (bug != null) ? Fun.GetBug("Firefly") : null;
					if (bug != null)
					{
						bug.transform.position = Main.lockTarget.leftHandTransform.position;
						bug.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					}
					if (throwableBug != null)
					{
						throwableBug.transform.position = Main.lockTarget.rightHandTransform.position;
						throwableBug.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00025560 File Offset: 0x00023760
		public static void BugVibrateAll()
		{
			if (Fun.GetBug("Floating Bug Holdable") != null)
			{
				Fun.GetBug("Firefly");
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0002557F File Offset: 0x0002377F
		public static void EnableBugVibrateAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				ThrowableBug bug = Fun.GetBug("Floating Bug Holdable");
				ThrowableBug throwableBug = (bug != null) ? Fun.GetBug("Firefly") : bug;
				Object x;
				if (bug == null)
				{
					x = null;
				}
				else
				{
					ThrowableBugReliableState reliableState = bug.reliableState;
					x = ((reliableState != null) ? reliableState.gameObject : null);
				}
				PhotonView photonView = (x != null) ? bug.reliableState.gameObject.GetComponent<GorillaNetworkTransform>().punView : null;
				Object x2;
				if (throwableBug == null)
				{
					x2 = null;
				}
				else
				{
					ThrowableBugReliableState reliableState2 = throwableBug.reliableState;
					x2 = ((reliableState2 != null) ? reliableState2.gameObject : null);
				}
				PhotonView photonView2 = (x2 != null) ? throwableBug.reliableState.gameObject.GetComponent<GorillaNetworkTransform>().punView : null;
				if (photonView == null || photonView2 == null)
				{
					return true;
				}
				Main.MassSerialize(true, Enumerable.ToArray<PhotonView>(Enumerable.Where<PhotonView>(new PhotonView[]
				{
					photonView,
					photonView2
				}, (PhotonView v) => v != null)), 0, 0f);
				GameObject gameObject = bug.reliableState.gameObject;
				Vector3? vector;
				if (gameObject == null)
				{
					vector = null;
				}
				else
				{
					Transform transform = gameObject.transform;
					vector = ((transform != null) ? new Vector3?(transform.position) : null);
				}
				Vector3 vector2 = vector ?? Vector3.zero;
				GameObject gameObject2 = bug.reliableState.gameObject;
				Quaternion? quaternion;
				if (gameObject2 == null)
				{
					quaternion = null;
				}
				else
				{
					Transform transform2 = gameObject2.transform;
					quaternion = ((transform2 != null) ? new Quaternion?(transform2.rotation) : null);
				}
				Quaternion rotation = quaternion ?? Quaternion.identity;
				GameObject gameObject3 = throwableBug.reliableState.gameObject;
				Vector3? vector3;
				if (gameObject3 == null)
				{
					vector3 = null;
				}
				else
				{
					Transform transform3 = gameObject3.transform;
					vector3 = ((transform3 != null) ? new Vector3?(transform3.position) : null);
				}
				Vector3 vector4 = vector3 ?? Vector3.zero;
				GameObject gameObject4 = throwableBug.reliableState.gameObject;
				Quaternion? quaternion2;
				if (gameObject4 == null)
				{
					quaternion2 = null;
				}
				else
				{
					Transform transform4 = gameObject4.transform;
					quaternion2 = ((transform4 != null) ? new Quaternion?(transform4.rotation) : null);
				}
				Quaternion rotation2 = quaternion2 ?? Quaternion.identity;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					if (!(vrrigFromPlayer == null))
					{
						if (bug != null && bug.transform != null && vrrigFromPlayer.leftHandTransform != null && photonView != null)
						{
							bug.reliableState.gameObject.transform.position = vrrigFromPlayer.leftHandTransform.position;
							bug.reliableState.gameObject.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							Main.SendSerialize(photonView, new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									netPlayer.ActorNumber
								}
							}, 0, 0f);
						}
						if (throwableBug != null && throwableBug.transform != null && vrrigFromPlayer.rightHandTransform != null && photonView2 != null)
						{
							throwableBug.reliableState.gameObject.transform.position = vrrigFromPlayer.rightHandTransform.position;
							throwableBug.reliableState.gameObject.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							Main.SendSerialize(photonView2, new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									netPlayer.ActorNumber
								}
							}, 0, 0f);
						}
					}
				}
				if (((bug != null) ? bug.transform : null) != null)
				{
					bug.reliableState.gameObject.transform.position = vector2;
					bug.reliableState.gameObject.transform.rotation = rotation;
				}
				if (((throwableBug != null) ? throwableBug.transform : null) != null)
				{
					throwableBug.reliableState.gameObject.transform.position = vector4;
					throwableBug.reliableState.gameObject.transform.rotation = rotation2;
				}
				Main.RPCProtection();
				return false;
			};
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000255A8 File Offset: 0x000237A8
		public static void HolsterObject(string objectName, TransferrableObject.PositionState state)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null && (bug.currentState == TransferrableObject.PositionState.Dropped || bug.currentState == TransferrableObject.PositionState.None))
			{
				bug.currentState = state;
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000255E4 File Offset: 0x000237E4
		public static void FreezeObject(string objectName)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null)
			{
				bug.bugRotationalVelocity = Quaternion.identity;
				bug.targetVelocity = Vector3.zero;
				bug.thrownVeloicity = Vector3.zero;
				bug.thrownYVelocity = 0f;
				bug.reliableState.travelingDirection = Vector3.zero;
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00025640 File Offset: 0x00023840
		public static void SetObjectSpeed(string objectName, float speed = 1f)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null)
			{
				bug.maxNaturalSpeed = speed;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00025664 File Offset: 0x00023864
		public static void PhysicalObject(string objectName)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null)
			{
				GorillaVelocityTracker orAddComponent = bug.gameObject.GetOrAddComponent<GorillaVelocityTracker>();
				if ((bug.currentState == TransferrableObject.PositionState.InLeftHand || bug.currentState == TransferrableObject.PositionState.InRightHand) && bug.GetComponent<ClampPosition>() != null)
				{
					Object.Destroy(bug.GetComponent<ClampPosition>());
				}
				bool flag = bug.currentState == TransferrableObject.PositionState.None || bug.currentState == TransferrableObject.PositionState.Dropped;
				bool flag2;
				Fun.lastInAirValues.TryGetValue(objectName, out flag2);
				if (flag && !flag2)
				{
					GameObject gameObject = new GameObject("SeralythReborn_BugSpamObject");
					gameObject.transform.localScale = Vector3.one * 0.2f;
					gameObject.layer = 3;
					if (Buttons.GetIndex("Bug Colliders").enabled)
					{
						SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
						if (Buttons.GetIndex("Bouncy Bug").enabled)
						{
							sphereCollider.material.bounciness = 1f;
							sphereCollider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
							sphereCollider.material.dynamicFriction = 0f;
						}
					}
					gameObject.transform.position = bug.transform.position;
					gameObject.transform.rotation = bug.transform.rotation;
					Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
					rigidbody.linearVelocity = orAddComponent.GetAverageVelocity(true, 0f, false);
					rigidbody.angularVelocity = bug.velocityEstimator.angularVelocity;
					rigidbody.useGravity = !Buttons.GetIndex("Zero Gravity Bugs").enabled;
					bug.gameObject.GetOrAddComponent<ClampPosition>().targetTransform = gameObject.transform;
					gameObject.AddComponent<DestroyOnRest>();
					Object.Destroy(gameObject, 30f);
				}
				Fun.lastInAirValues[objectName] = flag;
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00025820 File Offset: 0x00023A20
		public static void PhysicalCamera()
		{
			LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
			if (!networkedCococam.visible)
			{
				networkedCococam.transform.position = GorillaTagger.Instance.rightHandTransform.position;
				networkedCococam.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
				networkedCococam.visible = true;
				networkedCococam.recording = true;
				networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
				networkedCococam.m_CameraVisuals.SetRecordingState(true);
			}
			if (!Fun.grabbingCamera)
			{
				bool flag = Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, networkedCococam.transform.position) < 0.3f && Main.leftGrab;
				bool flag2 = Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, networkedCococam.transform.position) < 0.3f && Main.rightGrab;
				if (flag || flag2)
				{
					Fun.grabbingCamera = true;
					Fun.grabbingHand = flag;
					return;
				}
			}
			else
			{
				Transform transform = Fun.grabbingHand ? GorillaTagger.Instance.leftHandTransform : GorillaTagger.Instance.rightHandTransform;
				networkedCococam.transform.position = transform.position;
				networkedCococam.transform.rotation = transform.rotation;
				GorillaVelocityTracker orAddComponent = networkedCococam.gameObject.GetOrAddComponent<GorillaVelocityTracker>();
				GorillaVelocityEstimator orAddComponent2 = networkedCococam.gameObject.GetOrAddComponent<GorillaVelocityEstimator>();
				if (Fun.grabbingHand ? (!Main.leftGrab) : (!Main.rightGrab))
				{
					Fun.grabbingCamera = false;
					GameObject gameObject = new GameObject("SeralythReborn_BugSpamObject");
					gameObject.transform.localScale = Vector3.one * 0.2f;
					gameObject.layer = 3;
					if (Buttons.GetIndex("Bug Colliders").enabled)
					{
						SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
						if (Buttons.GetIndex("Bouncy Bug").enabled)
						{
							sphereCollider.material.bounciness = 1f;
							sphereCollider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
							sphereCollider.material.dynamicFriction = 0f;
						}
					}
					gameObject.transform.position = networkedCococam.transform.position;
					gameObject.transform.rotation = networkedCococam.transform.rotation;
					Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
					rigidbody.linearVelocity = orAddComponent.GetAverageVelocity(true, 0f, false);
					rigidbody.angularVelocity = orAddComponent2.angularVelocity;
					rigidbody.useGravity = !Buttons.GetIndex("Zero Gravity Bugs").enabled;
					networkedCococam.gameObject.GetOrAddComponent<ClampPosition>().targetTransform = gameObject.transform;
					gameObject.AddComponent<DestroyOnRest>();
					Object.Destroy(gameObject, 30f);
				}
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00025AB4 File Offset: 0x00023CB4
		public static void ObjectToHand(string objectName)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (Main.rightGrab && bug != null)
			{
				bug.transform.position = GorillaTagger.Instance.rightHandTransform.position;
				bug.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00025B0C File Offset: 0x00023D0C
		public static void GrabCamera()
		{
			if (Main.rightGrab)
			{
				LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
				networkedCococam.visible = true;
				networkedCococam.recording = true;
				networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
				networkedCococam.m_CameraVisuals.SetRecordingState(true);
				networkedCococam.transform.position = GorillaTagger.Instance.rightHandTransform.position;
				networkedCococam.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00025B84 File Offset: 0x00023D84
		public static void GrabTablet()
		{
			if (Main.rightGrab)
			{
				LckSocialCamera networkedTablet = LckSocialCameraManager.Instance._networkedTablet;
				networkedTablet.visible = true;
				networkedTablet.recording = true;
				networkedTablet.m_CameraVisuals.SetNetworkedVisualsActive(true);
				networkedTablet.m_CameraVisuals.SetRecordingState(true);
				networkedTablet.transform.position = GorillaTagger.Instance.rightHandTransform.position;
				networkedTablet.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00025BFC File Offset: 0x00023DFC
		public static void GrabGliders()
		{
			if (Main.rightGrab)
			{
				foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
				{
					if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
					{
						gliderHoldable.gameObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
						gliderHoldable.gameObject.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
					}
					else
					{
						gliderHoldable.OnHover(null, null);
					}
				}
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00025C88 File Offset: 0x00023E88
		public static void SpamGrabBlocks()
		{
			if (Main.rightGrab)
			{
				Fun.RequestCreatePiece(Fun.pieceIdSet, GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation, 0, null, false, false, null, null);
				Main.RPCProtection();
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00025CE0 File Offset: 0x00023EE0
		public static void BuildingBlockMinigun()
		{
			if (Main.rightGrab)
			{
				Fun.RequestCreatePiece(Fun.pieceIdSet, GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation, 0, null, false, false, new Vector3?(Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength), null);
				Main.RPCProtection();
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00025D4C File Offset: 0x00023F4C
		public static void DestroyObject(string objectName)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null)
			{
				bug.transform.position = new Vector3(99999f, 99999f, 99999f);
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00025D88 File Offset: 0x00023F88
		public static void DestroyCamera()
		{
			LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
			networkedCococam.visible = false;
			networkedCococam.recording = false;
			networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(false);
			networkedCococam.m_CameraVisuals.SetRecordingState(false);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00025DB9 File Offset: 0x00023FB9
		public static void DestroyTablet()
		{
			LckSocialCamera networkedTablet = LckSocialCameraManager.Instance._networkedTablet;
			networkedTablet.visible = false;
			networkedTablet.recording = false;
			networkedTablet.m_CameraVisuals.SetNetworkedVisualsActive(false);
			networkedTablet.m_CameraVisuals.SetRecordingState(false);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00025DEC File Offset: 0x00023FEC
		public static void RespawnGliders()
		{
			foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
			{
				if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
				{
					gliderHoldable.Respawn();
				}
				else
				{
					gliderHoldable.OnHover(null, null);
				}
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00025E38 File Offset: 0x00024038
		public static void DestroyBlocks()
		{
			if (Time.time > Fun.delayer)
			{
				Fun.delayer = Time.time + 0.3f;
				BuilderPiece[] array;
				if (!PhotonNetwork.IsMasterClient)
				{
					array = Enumerable.ToArray<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece piece) => piece.gameObject.activeInHierarchy), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, GorillaTagger.Instance.leftHandTransform.position) < 2.5f));
				}
				else
				{
					array = Main.GetAllType<BuilderPiece>(5f);
				}
				BuilderPiece[] array2 = array;
				for (int i = 0; i < 100; i++)
				{
					BuilderPiece builderPiece = array2[Random.Range(0, array2.Length)];
					if (builderPiece.gameObject.activeSelf)
					{
						Fun.RequestRecyclePiece(builderPiece, true, 2);
					}
				}
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00025F00 File Offset: 0x00024100
		public static void SaveBuilderTableData()
		{
			string text = "SeralythReborn/BuilderTableData.json";
			File.WriteAllText(text, ManagerRegistry.BuilderTable.WriteTableToJson());
			Process.Start(FileUtilities.GetGamePath() + "/" + text);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00025F3C File Offset: 0x0002413C
		public static void LoadBuilderTableData()
		{
			string path = "SeralythReborn/BuilderTableData.json";
			if (!File.Exists(path))
			{
				return;
			}
			string text = File.ReadAllText(path);
			BuilderTable builderTable = ManagerRegistry.BuilderTable;
			BuilderTable builderTable2 = builderTable;
			if (builderTable2.tableData == null)
			{
				builderTable2.tableData = new BuilderTableData();
			}
			builderTable.SetIsDirty(false);
			builderTable.tableData.numEdits++;
			text = Convert.ToBase64String(GZipStream.CompressString(text));
			SharedBlocksManager.instance.OnSavePrivateScanSuccess += builderTable.OnSaveScanSuccess;
			SharedBlocksManager.instance.OnSavePrivateScanFailed += builderTable.OnSaveScanFailure;
			SharedBlocksManager.instance.RequestSavePrivateScan(builderTable.currentSaveSlot, text);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00025FDD File Offset: 0x000241DD
		public static IEnumerator DisableThrowable(int index)
		{
			Fun.<DisableThrowable>d__286 <DisableThrowable>d__ = new Fun.<DisableThrowable>d__286(0);
			<DisableThrowable>d__.index = index;
			return <DisableThrowable>d__;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00025FEC File Offset: 0x000241EC
		private static void EquipCosmetic(string cosmeticName)
		{
			CosmeticsController.instance.ApplyCosmeticItemToSet(CosmeticsController.instance.currentWornSet, CosmeticsController.instance.GetItemFromDict(cosmeticName), true, false);
			CosmeticsController.instance.ApplyCosmeticItemToSet(VRRig.LocalRig.tryOnSet, CosmeticsController.instance.GetItemFromDict(cosmeticName), true, false);
			CosmeticsController.instance.UpdateWornCosmetics(NetworkSystem.Instance.InRoom);
			Main.RPCProtection();
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00026060 File Offset: 0x00024260
		public static void CheckOwnedCosmetic(string cosmeticName)
		{
			if (Time.frameCount == Settings.loadingPreferencesFrame)
			{
				return;
			}
			CosmeticsController.CosmeticItem cosmetic = CosmeticsController.instance.GetItemFromDict(cosmeticName);
			if (!Main.CosmeticsOwned.Contains(cosmeticName))
			{
				if (!cosmetic.canTryOn)
				{
					Main.PromptSingle("Looks like you don't own the cosmetic required for this mod (" + Main.ToTitleCase(cosmetic.overrideDisplayName) + "), but this cosmetic is currently offsale. This mod will only work for people with cosmetic giving mods.", null, "Ok");
					return;
				}
				if (CosmeticsController.instance.CurrencyBalance >= cosmetic.cost)
				{
					Main.Prompt(string.Format("Looks like you don't own the cosmetic required for this mod ({0}), meaning it will only work in city. Would you like to purchase the cosmetic? ({1}SR)", Main.ToTitleCase(cosmetic.overrideDisplayName), cosmetic.cost), delegate
					{
						Fun.PurchaseCosmetic(cosmetic.itemName);
					}, null, "Yes", "No");
					return;
				}
				Main.PromptSingle("Looks like you don't own the cosmetic required for this mod (" + Main.ToTitleCase(cosmetic.overrideDisplayName) + "), meaning it will only work in city.", null, "Ok");
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00026165 File Offset: 0x00024365
		public static void CheckOwnedThrowable(int index)
		{
			if (Time.frameCount == Settings.loadingPreferencesFrame)
			{
				return;
			}
			Fun.CheckOwnedCosmetic(VRRig.LocalRig.myBodyDockPositions.allObjects[index].gameObject.name);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00026194 File Offset: 0x00024394
		public static void FireSoundSpam()
		{
			if (Main.rightTrigger > 0.5f)
			{
				Fun.EquipCosmetic("LBALH.");
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000261AC File Offset: 0x000243AC
		public static void BubblerGun(int index, Quaternion handRotation, float handOffset = 0.5f)
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(new int?(GTPlayer.Instance.locomotionEnabledLayers)).Item2;
				if (Main.GetGunInput(true))
				{
					Fun.DisableThrowableCoroutine = CoroutineManager.instance.StartCoroutine(Fun.DisableThrowable(index));
					TransferrableObject transferrableObject = VRRig.LocalRig.myBodyDockPositions.allObjects[index];
					if (!Main.CosmeticsOwned.Contains(transferrableObject.gameObject.name))
					{
						VRRig.LocalRig.enabled = false;
						VRRig.LocalRig.transform.position = Main.TryOnRoom.transform.position;
					}
					if (!transferrableObject.gameObject.activeSelf)
					{
						VRRig.LocalRig.SetActiveTransferrableObjectIndex(1, index);
						transferrableObject.gameObject.SetActive(true);
					}
					transferrableObject.storedZone = BodyDockPositions.DropPositions.RightArm;
					transferrableObject.currentState = TransferrableObject.PositionState.InRightHand;
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = item.transform.position - Vector3.up * 0.5f;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = item.transform.position + Vector3.up * handOffset;
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = handRotation;
					VRRig.LocalRig.rightIndex.calcT = 1f;
					VRRig.LocalRig.rightMiddle.calcT = 1f;
					VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
					VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
					return;
				}
			}
			else
			{
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00026370 File Offset: 0x00024570
		public static void WhiteColorTarget(VRRig rig)
		{
			int num = 629;
			Fun.DisableThrowableCoroutine = CoroutineManager.instance.StartCoroutine(Fun.DisableThrowable(num));
			TransferrableObject transferrableObject = VRRig.LocalRig.myBodyDockPositions.allObjects[num];
			if (!Main.CosmeticsOwned.Contains(transferrableObject.gameObject.name))
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = Main.TryOnRoom.transform.position;
			}
			if (!transferrableObject.gameObject.activeSelf)
			{
				VRRig.LocalRig.SetActiveTransferrableObjectIndex(1, num);
				transferrableObject.gameObject.SetActive(true);
			}
			transferrableObject.storedZone = BodyDockPositions.DropPositions.RightArm;
			transferrableObject.currentState = TransferrableObject.PositionState.InRightHand;
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = rig.transform.position - Vector3.up;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = rig.transform.position;
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
			VRRig.LocalRig.rightIndex.calcT = 1f;
			VRRig.LocalRig.rightMiddle.calcT = 1f;
			VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
			VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x000264E8 File Offset: 0x000246E8
		public static void WhiteColorGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Fun.WhiteColorTarget(Main.lockTarget);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0002657A File Offset: 0x0002477A
		public static void BlackColorTarget(VRRig rig)
		{
			Fun.SendThrowableProjectile(600, rig.transform.position, Vector3.zero, Quaternion.identity);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0002659C File Offset: 0x0002479C
		public static void BlackColorGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Fun.BlackColorTarget(Main.lockTarget);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00026630 File Offset: 0x00024830
		public static void ChickenTarget(VRRig rig)
		{
			int num = 651;
			Fun.DisableThrowableCoroutine = CoroutineManager.instance.StartCoroutine(Fun.DisableThrowable(num));
			TransferrableObject transferrableObject = VRRig.LocalRig.myBodyDockPositions.allObjects[num];
			if (!Main.CosmeticsOwned.Contains(transferrableObject.gameObject.name))
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = Main.TryOnRoom.transform.position;
			}
			if (!transferrableObject.gameObject.activeSelf)
			{
				Fun.EquipCosmetic("LMAQL.");
			}
			transferrableObject.storedZone = BodyDockPositions.DropPositions.RightBack;
			transferrableObject.currentState = TransferrableObject.PositionState.InRightHand;
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = rig.transform.position;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = rig.transform.position + Vector3.up * (Time.time * 5f % 1f - 0.5f);
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.identity;
			VRRig.LocalRig.rightIndex.calcT = 1f;
			VRRig.LocalRig.rightMiddle.calcT = 1f;
			VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
			VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000267B0 File Offset: 0x000249B0
		public static void ChickenGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Fun.ChickenTarget(Main.lockTarget);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00026844 File Offset: 0x00024A44
		public static void SendThrowableProjectile(int index, Vector3 pos, Vector3 vel, Quaternion rot)
		{
			DistancePatch.enabled = true;
			if (Fun.DisableThrowableCoroutine != null)
			{
				CoroutineManager.instance.StopCoroutine(Fun.DisableThrowableCoroutine);
			}
			Fun.DisableThrowableCoroutine = CoroutineManager.instance.StartCoroutine(Fun.DisableThrowable(index));
			TransferrableObject transferrableObject = VRRig.LocalRig.myBodyDockPositions.allObjects[index];
			if (!Main.CosmeticsOwned.Contains(transferrableObject.gameObject.name))
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = Main.TryOnRoom.transform.position;
			}
			if (!transferrableObject.gameObject.activeSelf)
			{
				VRRig.LocalRig.SetActiveTransferrableObjectIndex(1, index);
				transferrableObject.gameObject.SetActive(true);
			}
			transferrableObject.storedZone = BodyDockPositions.DropPositions.RightArm;
			transferrableObject.currentState = TransferrableObject.PositionState.InRightHand;
			if (Time.time > Fun.throwableProjectileTimeout)
			{
				ThrowableHoldableCosmetic component = transferrableObject.gameObject.GetComponent<ThrowableHoldableCosmetic>();
				Fun.throwableProjectileTimeout = Time.time + 0.31f;
				Vector3 vector = VRRig.LocalRig.transform.position;
				VRRig.LocalRig.transform.position = pos;
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, -10, 0f);
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
				component._events.Activate.RaiseAll(new object[]
				{
					pos,
					rot,
					vel,
					1f
				});
				VRRig.LocalRig.transform.position = vector;
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
				Main.RPCProtection();
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000269E6 File Offset: 0x00024BE6
		public static void ThrowableProjectileSpam(int projectileIndex)
		{
			if (Main.rightGrab)
			{
				Fun.SendThrowableProjectile(projectileIndex, GorillaTagger.Instance.rightHandTransform.position, Vector3.zero, RandomUtilities.RandomQuaternion(360f));
			}
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00026A14 File Offset: 0x00024C14
		public static void ThrowableProjectileMinigun(int projectileIndex)
		{
			if (Main.rightGrab)
			{
				Fun.SendThrowableProjectile(projectileIndex, GorillaTagger.Instance.rightHandTransform.position, Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength, RandomUtilities.RandomQuaternion(360f));
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00026A60 File Offset: 0x00024C60
		public static void ThrowableProjectileGun(int projectileIndex)
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					Fun.SendThrowableProjectile(projectileIndex, item.transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0f, 0f, 0f), RandomUtilities.RandomQuaternion(360f));
				}
			}
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00026AD9 File Offset: 0x00024CD9
		public static void EnableAtticAntiReport()
		{
			Fun.startTimeBuilding = Time.time + 5f;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00026AEC File Offset: 0x00024CEC
		public static void AtticAntiReport()
		{
			if (Time.time > Fun.startTimeBuilding)
			{
				return;
			}
			foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in Enumerable.Where<GorillaPlayerScoreboardLine>(GorillaScoreboardTotalUpdater.allScoreboardLines, (GorillaPlayerScoreboardLine line) => line.linePlayer == NetworkSystem.Instance.LocalPlayer))
			{
				Fun.RequestCreatePiece(-566818631, gorillaPlayerScoreboardLine.reportButton.transform.position + RandomUtilities.RandomVector3(0.3f), RandomUtilities.RandomQuaternion(360f), 0, null, true, false, null, null);
				Main.RPCProtection();
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00026BB0 File Offset: 0x00024DB0
		public static void AtticDrawGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					if (!PhotonNetwork.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						return;
					}
					CoroutineManager.instance.StartCoroutine(Fun.DrawSmallDelay(item.transform.position));
				}
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00026C10 File Offset: 0x00024E10
		public static void AtticBuildGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					if (!PhotonNetwork.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						return;
					}
					Fun.RequestCreatePiece(Fun.pieceIdSet, item.transform.position, RandomUtilities.RandomQuaternion(360f), 0, null, true, false, null, null);
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00026C8F File Offset: 0x00024E8F
		public static IEnumerator DrawSmallDelay(Vector3 position)
		{
			Fun.<DrawSmallDelay>d__308 <DrawSmallDelay>d__ = new Fun.<DrawSmallDelay>d__308(0);
			<DrawSmallDelay>d__.position = position;
			return <DrawSmallDelay>d__;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00026CA0 File Offset: 0x00024EA0
		public static void AtticFreezeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (!PhotonNetwork.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
					else
					{
						Player target = RigUtilities.NetPlayerToPlayer(Main.lockTarget.GetPlayer());
						Fun.RequestCreatePiece(-566818631, Main.lockTarget.headMesh.transform.position + RandomUtilities.RandomVector3(0.4f), RandomUtilities.RandomQuaternion(360f), 0, target, true, false, null, null);
						Fun.RequestCreatePiece(-566818631, Main.lockTarget.leftHandTransform.position + RandomUtilities.RandomVector3(0.4f), RandomUtilities.RandomQuaternion(360f), 0, target, true, false, null, null);
						Fun.RequestCreatePiece(-566818631, Main.lockTarget.rightHandTransform.position + RandomUtilities.RandomVector3(0.4f), RandomUtilities.RandomQuaternion(360f), 0, target, true, false, null, null);
						Main.RPCProtection();
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00026E34 File Offset: 0x00025034
		public static void AtticFreezeAll()
		{
			if (Main.rightTrigger > 0.5f)
			{
				Player randomPlayer = RigUtilities.GetRandomPlayer(false);
				if (!PhotonNetwork.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				RigUtilities.GetVRRigFromPlayer(randomPlayer);
				Fun.RequestCreatePiece(-566818631, Main.lockTarget.headMesh.transform.position + RandomUtilities.RandomVector3(0.4f), RandomUtilities.RandomQuaternion(360f), 0, randomPlayer, true, false, null, null);
				Fun.RequestCreatePiece(-566818631, Main.lockTarget.leftHandTransform.position + RandomUtilities.RandomVector3(0.4f), RandomUtilities.RandomQuaternion(360f), 0, randomPlayer, true, false, null, null);
				Fun.RequestCreatePiece(-566818631, Main.lockTarget.rightHandTransform.position + RandomUtilities.RandomVector3(0.4f), RandomUtilities.RandomQuaternion(360f), 0, randomPlayer, true, false, null, null);
				Main.RPCProtection();
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00026F5C File Offset: 0x0002515C
		public static void AtticFloatGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (!PhotonNetwork.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
					else
					{
						Fun.floatPower += (0.3f - Fun.floatPower) * 0.05f;
						Fun.RequestCreatePiece(-566818631, Main.lockTarget.transform.position + Vector3.down * Fun.floatPower, Quaternion.Euler(0f, Random.Range(0f, 350f), 0f), 0, RigUtilities.NetPlayerToPlayer(Main.lockTarget.GetPlayer()), true, false, null, null);
						Main.RPCProtection();
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Fun.floatPower = 0.35f;
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00027094 File Offset: 0x00025294
		public static void AtticFlingGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (!PhotonNetwork.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
					else
					{
						Fun.RequestCreatePiece(-566818631, Main.lockTarget.transform.position + Vector3.down * 0.35f, Quaternion.Euler(0f, Random.Range(0f, 350f), 0f), 0, RigUtilities.NetPlayerToPlayer(Main.lockTarget.GetPlayer()), false, true, new Vector3?(Vector3.up * 50f), null);
						Main.RPCProtection();
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Fun.floatPower = 0.35f;
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x000271B8 File Offset: 0x000253B8
		public static void AtticBringGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (!PhotonNetwork.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
					else
					{
						Fun.RequestCreatePiece(-566818631, Main.lockTarget.transform.position, Quaternion.Euler(0f, Random.Range(0f, 350f), 0f), 0, RigUtilities.NetPlayerToPlayer(Main.lockTarget.GetPlayer()), false, true, new Vector3?((GorillaTagger.Instance.headCollider.transform.position - Main.lockTarget.transform.position).normalized * 50f), null);
						Main.RPCProtection();
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Fun.floatPower = 0.35f;
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000272FC File Offset: 0x000254FC
		public static void AtticPushGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (!PhotonNetwork.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
					else
					{
						Fun.RequestCreatePiece(-566818631, Main.lockTarget.transform.position, Quaternion.Euler(0f, Random.Range(0f, 350f), 0f), 0, RigUtilities.NetPlayerToPlayer(Main.lockTarget.GetPlayer()), false, true, new Vector3?((Main.lockTarget.transform.position - GorillaTagger.Instance.headCollider.transform.position).normalized * 50f), null);
						Main.RPCProtection();
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Fun.floatPower = 0.35f;
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00027440 File Offset: 0x00025640
		public static void AtticTowerGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Fun.position != Vector3.zero)
				{
					Fun.RequestCreatePiece(Fun.pieceIdSet, Fun.position, Quaternion.Euler(0f, (float)(Time.frameCount % 360), 0f), 0, null, true, false, null, null);
					Main.RPCProtection();
					Fun.position += new Vector3(0f, 0.1f, 0f);
				}
				if (Main.GetGunInput(true))
				{
					Fun.position = item.transform.position;
					return;
				}
			}
			else
			{
				Fun.position = Vector3.zero;
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00027508 File Offset: 0x00025708
		public static IEnumerator FireShotgun()
		{
			return new Fun.<FireShotgun>d__319(0);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00027510 File Offset: 0x00025710
		public static void UnlimitedBuilding()
		{
			BuilderPieceInteractor.instance.maxHoldablePieceStackCount = int.MaxValue;
			UnlimitPatches.enabled = true;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00027529 File Offset: 0x00025729
		public static void DisableUnlimitedBuilding()
		{
			BuilderPieceInteractor.instance.maxHoldablePieceStackCount = 50;
			UnlimitPatches.enabled = false;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00027540 File Offset: 0x00025740
		public static void PlaceBlockGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					BuilderPiece componentInParent = item.collider.GetComponentInParent<BuilderPiece>();
					if (componentInParent)
					{
						Fun.RequestPlacePiece(PlacePatch._piece, componentInParent, PlacePatch._bumpOffsetX, PlacePatch._bumpOffsetZ, PlacePatch._twist, PlacePatch._parentPiece, PlacePatch._attachIndex, PlacePatch._parentAttachIndex);
						Main.RPCProtection();
					}
				}
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000275B4 File Offset: 0x000257B4
		public static void DestroyBlockGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					BuilderPiece componentInParent = item.collider.GetComponentInParent<BuilderPiece>();
					if (componentInParent)
					{
						Fun.RequestRecyclePiece(componentInParent, true, 2);
						Main.RPCProtection();
					}
				}
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00027607 File Offset: 0x00025807
		public static void ApplyBlockDelay(int index)
		{
			Fun.blockDebounceIndex = index;
			Fun.blockDebounce = (float)index / 20f;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0002761C File Offset: 0x0002581C
		public static void RequestCreatePiece(int pieceType, Vector3 position, Quaternion rotation, int materialType, object target = null, bool overrideFreeze = false, bool forceGravity = false, Vector3? velocity = null, Vector3? angVelocity = null)
		{
			if (Buttons.GetIndex("Random Block Type").enabled)
			{
				pieceType = Fun.GetRandomBlockType();
			}
			BuilderTable builderTable = ManagerRegistry.BuilderTable;
			BuilderTableNetworking builderNetworking = builderTable.builderNetworking;
			if (NetworkSystem.Instance.IsMasterClient)
			{
				if (Time.time > Fun.blockDelay)
				{
					int num = builderTable.CreatePieceId();
					object[] parameters = new object[]
					{
						pieceType,
						num,
						BitPackUtils.PackWorldPosForNetwork(position),
						BitPackUtils.PackQuaternionForNetwork(rotation),
						materialType,
						4,
						1,
						PhotonNetwork.LocalPlayer
					};
					if (target is RpcTarget)
					{
						RpcTarget target2 = (RpcTarget)target;
						builderNetworking.photonView.RPC("PieceCreatedByShelfRPC", target2, parameters);
					}
					else
					{
						Player player = target as Player;
						if (player == null)
						{
							builderNetworking.photonView.RPC("PieceCreatedByShelfRPC", RpcTarget.All, parameters);
						}
						else
						{
							builderNetworking.photonView.RPC("PieceCreatedByShelfRPC", player, parameters);
						}
					}
					if ((!overrideFreeze && !Buttons.GetIndex("Zero Gravity Blocks").enabled) || forceGravity)
					{
						Fun.blockDelay = Time.time + 0.02f;
						parameters = new object[]
						{
							builderNetworking.CreateLocalCommandId(),
							num,
							true,
							BitPackUtils.PackHandPosRotForNetwork(Vector3.zero, Quaternion.identity),
							PhotonNetwork.LocalPlayer
						};
						if (target is RpcTarget)
						{
							RpcTarget target3 = (RpcTarget)target;
							builderNetworking.photonView.RPC("PieceGrabbedRPC", target3, parameters);
						}
						else
						{
							Player player2 = target as Player;
							if (player2 == null)
							{
								builderNetworking.photonView.RPC("PieceGrabbedRPC", RpcTarget.All, parameters);
							}
							else
							{
								builderNetworking.photonView.RPC("PieceGrabbedRPC", player2, parameters);
							}
						}
						parameters = new object[]
						{
							builderNetworking.CreateLocalCommandId(),
							num,
							position,
							rotation,
							velocity ?? Vector3.zero,
							angVelocity ?? Vector3.zero,
							PhotonNetwork.LocalPlayer
						};
						if (target is RpcTarget)
						{
							RpcTarget target4 = (RpcTarget)target;
							builderNetworking.photonView.RPC("PieceDroppedRPC", target4, parameters);
							return;
						}
						Player player3 = target as Player;
						if (player3 == null)
						{
							builderNetworking.photonView.RPC("PieceDroppedRPC", RpcTarget.All, parameters);
							return;
						}
						builderNetworking.photonView.RPC("PieceDroppedRPC", player3, parameters);
						return;
					}
				}
			}
			else if (Time.time > Fun.blockDelay)
			{
				Fun.blockDelay = Time.time + Fun.blockDebounce;
				BuilderPiece builderPiece;
				if ((builderPiece = (Enumerable.FirstOrDefault<BuilderPiece>(Enumerable.OrderBy<BuilderPiece, float>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece piece) => piece.gameObject.activeInHierarchy), (BuilderPiece piece) => piece.pieceType == pieceType), (BuilderPiece piece) => !piece.isBuiltIntoTable), (BuilderPiece piece) => piece.CanPlayerGrabPiece(PhotonNetwork.LocalPlayer.ActorNumber, piece.transform.position)), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos) < 2.5f), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos))) ?? null)) == null)
				{
					builderPiece = (Enumerable.FirstOrDefault<BuilderPiece>(Enumerable.OrderBy<BuilderPiece, float>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece piece) => piece.gameObject.activeInHierarchy), (BuilderPiece piece) => !piece.isBuiltIntoTable), (BuilderPiece piece) => piece.CanPlayerGrabPiece(PhotonNetwork.LocalPlayer.ActorNumber, piece.transform.position)), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos) < 2.5f), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos))) ?? null);
				}
				BuilderPiece builderPiece2 = builderPiece;
				if (builderPiece2 == null)
				{
					return;
				}
				if (Vector3.Distance(Main.ServerLeftHandPos, position) > 2.5f)
				{
					position = Main.ServerLeftHandPos + (position - Main.ServerLeftHandPos).normalized * 2.5f;
				}
				Fun.pieceId = builderPiece2.pieceId;
				builderNetworking.RequestGrabPiece(builderPiece2, true, Vector3.zero, Quaternion.identity);
				builderNetworking.RequestDropPiece(builderPiece2, position, rotation, velocity ?? Vector3.zero, angVelocity ?? Vector3.zero);
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00027B70 File Offset: 0x00025D70
		public static void RequestGrabPiece(BuilderPiece piece, bool isLefHand, Vector3 localPosition, Quaternion localRotation)
		{
			BuilderTableNetworking builderNetworking = ManagerRegistry.BuilderTable.builderNetworking;
			if (NetworkSystem.Instance.IsMasterClient)
			{
				builderNetworking.photonView.RPC("PieceGrabbedRPC", RpcTarget.All, new object[]
				{
					builderNetworking.CreateLocalCommandId(),
					piece.pieceId,
					isLefHand,
					BitPackUtils.PackHandPosRotForNetwork(localPosition, localRotation),
					PhotonNetwork.LocalPlayer
				});
				return;
			}
			builderNetworking.RequestGrabPiece(piece, isLefHand, localPosition, localRotation);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00027BF4 File Offset: 0x00025DF4
		public static void RequestPlacePiece(BuilderPiece piece, BuilderPiece attachPiece, sbyte bumpOffsetX, sbyte bumpOffsetZ, byte twist, BuilderPiece parentPiece, int attachIndex, int parentAttachIndex)
		{
			if (attachPiece.isBuiltIntoTable)
			{
				return;
			}
			BuilderTableNetworking builderNetworking = ManagerRegistry.BuilderTable.builderNetworking;
			if (NetworkSystem.Instance.IsMasterClient)
			{
				builderNetworking.photonView.RPC("PiecePlacedRPC", RpcTarget.All, new object[]
				{
					builderNetworking.CreateLocalCommandId(),
					piece.pieceId,
					(attachPiece != null) ? attachPiece.pieceId : -1,
					BuilderTable.PackPiecePlacement(twist, bumpOffsetX, bumpOffsetZ),
					(parentPiece != null) ? parentPiece.pieceId : -1,
					attachIndex,
					parentAttachIndex,
					PhotonNetwork.LocalPlayer,
					PhotonNetwork.ServerTimestamp
				});
				return;
			}
			builderNetworking.RequestGrabPiece(piece, true, Vector3.zero, Quaternion.identity);
			builderNetworking.RequestPlacePiece(piece, attachPiece, bumpOffsetX, bumpOffsetZ, twist, parentPiece, attachIndex, parentAttachIndex);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00027CF0 File Offset: 0x00025EF0
		public static void RequestDropPiece(BuilderPiece piece, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angVelocity)
		{
			BuilderTableNetworking builderNetworking = ManagerRegistry.BuilderTable.builderNetworking;
			if (NetworkSystem.Instance.IsMasterClient)
			{
				builderNetworking.photonView.RPC("PieceDroppedRPC", RpcTarget.All, new object[]
				{
					builderNetworking.CreateLocalCommandId(),
					piece.pieceId,
					position,
					rotation,
					velocity,
					angVelocity,
					PhotonNetwork.LocalPlayer
				});
				return;
			}
			builderNetworking.RequestDropPiece(piece, position, rotation, velocity, angVelocity);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00027D84 File Offset: 0x00025F84
		public static void RequestRecyclePiece(BuilderPiece piece, bool playFX, int recyclerID)
		{
			if (piece.isBuiltIntoTable)
			{
				return;
			}
			BuilderTable builderTable = ManagerRegistry.BuilderTable;
			BuilderTableNetworking builderNetworking = builderTable.builderNetworking;
			if (NetworkSystem.Instance.IsMasterClient)
			{
				builderNetworking.photonView.RPC("PieceDestroyedRPC", RpcTarget.All, new object[]
				{
					piece.pieceId,
					BitPackUtils.PackWorldPosForNetwork(piece.transform.position),
					BitPackUtils.PackQuaternionForNetwork(piece.transform.rotation),
					playFX,
					(short)recyclerID
				});
				return;
			}
			if (Time.time > Fun.blockDelay)
			{
				Fun.blockDelay = Time.time + Fun.blockDebounce;
				if (piece.CanPlayerGrabPiece(PhotonNetwork.LocalPlayer.ActorNumber, piece.transform.position) && Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos) < 2.5f)
				{
					BuilderDropZone builderDropZone = Enumerable.FirstOrDefault<BuilderDropZone>(Enumerable.OrderBy<BuilderDropZone, float>(Enumerable.Where<BuilderDropZone>(Enumerable.Where<BuilderDropZone>(builderTable.dropZones, (BuilderDropZone zone) => zone.dropType >= BuilderDropZone.DropType.ReturnToShelf), (BuilderDropZone zone) => Vector3.Distance(zone.transform.position, Main.ServerLeftHandPos) < 2.5f), (BuilderDropZone zone) => Vector3.Distance(zone.transform.position, Main.ServerLeftHandPos))) ?? null;
					Vector3 vector = (builderDropZone != null) ? builderDropZone.transform.position : (Main.ServerLeftHandPos + Vector3.down * 2f);
					Fun.RequestGrabPiece(piece, true, Vector3.zero, Quaternion.identity);
					Fun.RequestDropPiece(piece, vector, RandomUtilities.RandomQuaternion(360f), Vector3.down * 20f, Vector3.zero);
				}
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00027F60 File Offset: 0x00026160
		public static void BuildingBlockAura()
		{
			Fun.RequestCreatePiece(Fun.pieceIdSet, VRRig.LocalRig.transform.position + RandomUtilities.RandomVector3(1f).normalized * 2f, Quaternion.identity, 0, null, false, false, null, null);
			Main.RPCProtection();
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00027FC8 File Offset: 0x000261C8
		public static void BuildingBlockTextGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					if (Overpowered.basePosition == null)
					{
						Overpowered.basePosition = new Vector3?(item.transform.position + Vector3.up);
					}
					if (Time.time > Overpowered.textDelay)
					{
						Overpowered.textDelay = Time.time + 0.1f;
						bool[][] array = Overpowered.Letters[Overpowered.textToRender[Overpowered.characterIndex].ToString()];
						List<Vector3> list = new List<Vector3>();
						for (int i = 0; i < array.Length; i++)
						{
							bool[] array2 = array[i];
							for (int j = 0; j < array2.Length; j++)
							{
								bool flag = array2[j];
								Vector3 b = new Vector3((float)j * 0.2f + (float)Overpowered.characterIndex * 1.2f, (float)i * -0.2f, 0f);
								if (flag)
								{
									list.Add(Overpowered.basePosition.Value + b);
								}
							}
						}
						Overpowered.characterIndex++;
						foreach (Vector3 vector in list)
						{
							Fun.RequestCreatePiece(Fun.pieceIdSet, vector, Quaternion.identity, 0, null, false, false, null, null);
						}
						Main.RPCProtection();
						return;
					}
				}
				else
				{
					Overpowered.basePosition = null;
					Overpowered.characterIndex = 0;
				}
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00028170 File Offset: 0x00026370
		public static void RainBuildingBlocks()
		{
			Fun.RequestCreatePiece(Fun.pieceIdSet, VRRig.LocalRig.transform.position + new Vector3(Random.Range(-3f, 3f), 4f, Random.Range(-3f, 3f)), Quaternion.identity, 0, null, false, false, null, null);
			Main.RPCProtection();
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000281E4 File Offset: 0x000263E4
		public static void BuildingBlockFountain()
		{
			Fun.RequestCreatePiece(Fun.pieceIdSet, VRRig.LocalRig.transform.position + Vector3.up * 3f, Quaternion.identity, 0, null, false, false, new Vector3?(RandomUtilities.RandomVector3(15f)), null);
			Main.RPCProtection();
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00028244 File Offset: 0x00026444
		public static void SpazObject(string objectName)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null)
			{
				bug.transform.rotation = RandomUtilities.RandomQuaternion(360f);
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00028278 File Offset: 0x00026478
		public static void SpazCamera()
		{
			LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
			networkedCococam.visible = true;
			networkedCococam.recording = true;
			networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
			networkedCococam.m_CameraVisuals.SetRecordingState(true);
			networkedCococam.transform.rotation = RandomUtilities.RandomQuaternion(360f);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000282CC File Offset: 0x000264CC
		public static void SpazTablet()
		{
			LckSocialCamera networkedTablet = LckSocialCameraManager.Instance._networkedTablet;
			networkedTablet.visible = true;
			networkedTablet.recording = true;
			networkedTablet.m_CameraVisuals.SetNetworkedVisualsActive(true);
			networkedTablet.m_CameraVisuals.SetRecordingState(true);
			networkedTablet.transform.rotation = RandomUtilities.RandomQuaternion(360f);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00028320 File Offset: 0x00026520
		public static void SpazGliders()
		{
			foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
			{
				if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
				{
					gliderHoldable.gameObject.transform.rotation = RandomUtilities.RandomQuaternion(360f);
				}
				else
				{
					gliderHoldable.OnHover(null, null);
				}
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00028380 File Offset: 0x00026580
		public static void SpazHoverboard()
		{
			if (VRRig.LocalRig.hoverboardVisual != null && VRRig.LocalRig.hoverboardVisual.IsHeld)
			{
				VRRig.LocalRig.hoverboardVisual.SetIsHeld(VRRig.LocalRig.hoverboardVisual.IsLeftHanded, VRRig.LocalRig.hoverboardVisual.NominalLocalPosition, RandomUtilities.RandomQuaternion(360f), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), 0);
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000283F8 File Offset: 0x000265F8
		public static void OrbitObject(string objectName, float offset = 0f)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null)
			{
				bug.transform.position = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(offset + (float)Time.frameCount / 30f), 1f, MathF.Sin(offset + (float)Time.frameCount / 30f));
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0002846C File Offset: 0x0002666C
		public static void OrbitCamera()
		{
			LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
			networkedCococam.visible = true;
			networkedCococam.recording = true;
			networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
			networkedCococam.m_CameraVisuals.SetRecordingState(true);
			networkedCococam.transform.position = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(240f + (float)Time.frameCount / 30f), 1f, MathF.Sin(240f + (float)Time.frameCount / 30f));
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00028504 File Offset: 0x00026704
		public static void OrbitTablet()
		{
			LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
			networkedCococam.visible = true;
			networkedCococam.recording = true;
			networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
			networkedCococam.m_CameraVisuals.SetRecordingState(true);
			networkedCococam.transform.position = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(60f + (float)Time.frameCount / 30f), 1f, MathF.Sin(240f + (float)Time.frameCount / 30f));
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0002859C File Offset: 0x0002679C
		public static void ObjectAura(string objectName)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null)
			{
				bug.transform.position = GorillaTagger.Instance.headCollider.transform.position + RandomUtilities.RandomVector3(1f);
				bug.transform.rotation = RandomUtilities.RandomQuaternion(360f);
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000285FC File Offset: 0x000267FC
		public static void CameraAura()
		{
			LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
			networkedCococam.visible = true;
			networkedCococam.recording = true;
			networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
			networkedCococam.m_CameraVisuals.SetRecordingState(true);
			networkedCococam.transform.position = GorillaTagger.Instance.headCollider.transform.position + RandomUtilities.RandomVector3(1f);
			networkedCococam.transform.rotation = RandomUtilities.RandomQuaternion(360f);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0002867C File Offset: 0x0002687C
		public static void TabletAura()
		{
			LckSocialCamera networkedTablet = LckSocialCameraManager.Instance._networkedTablet;
			networkedTablet.visible = true;
			networkedTablet.recording = true;
			networkedTablet.m_CameraVisuals.SetNetworkedVisualsActive(true);
			networkedTablet.m_CameraVisuals.SetRecordingState(true);
			networkedTablet.transform.position = GorillaTagger.Instance.headCollider.transform.position + RandomUtilities.RandomVector3(1f);
			networkedTablet.transform.rotation = RandomUtilities.RandomQuaternion(360f);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000286FC File Offset: 0x000268FC
		public static void BalloonAura()
		{
			foreach (BalloonHoldable balloonHoldable in Main.GetAllType<BalloonHoldable>(5f))
			{
				if (balloonHoldable.ownerRig.isLocal)
				{
					balloonHoldable.gameObject.transform.position = GorillaTagger.Instance.headCollider.transform.position + RandomUtilities.RandomVector3(1f);
					balloonHoldable.gameObject.transform.rotation = RandomUtilities.RandomQuaternion(360f);
				}
				else
				{
					balloonHoldable.WorldShareableRequestOwnership();
				}
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00028788 File Offset: 0x00026988
		public static void GliderAura()
		{
			foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
			{
				if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
				{
					gliderHoldable.gameObject.transform.position = GorillaTagger.Instance.headCollider.transform.position + RandomUtilities.RandomVector3(1f);
					gliderHoldable.gameObject.transform.rotation = RandomUtilities.RandomQuaternion(360f);
				}
				else
				{
					gliderHoldable.OnHover(null, null);
				}
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0002881C File Offset: 0x00026A1C
		public static void HoverboardAura()
		{
			if (Time.time > Fun.hoverboardAuraDelay)
			{
				Fun.hoverboardAuraDelay = Time.time + 0.25f;
				for (int i = 0; i < 2; i++)
				{
					Fun.BetaDropBoard(GorillaTagger.Instance.headCollider.transform.position + RandomUtilities.RandomVector3(1f), RandomUtilities.RandomQuaternion(360f), RandomUtilities.RandomVector3(1f) * 20f, RandomUtilities.RandomVector3(1f) * 20f, RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
				}
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000288C0 File Offset: 0x00026AC0
		public static void OrbitGliders()
		{
			GliderHoldable[] allType = Main.GetAllType<GliderHoldable>(5f);
			int num = 0;
			foreach (GliderHoldable gliderHoldable in allType)
			{
				if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
				{
					float num2 = 360f / (float)allType.Length * (float)num;
					gliderHoldable.gameObject.transform.position = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(num2 + (float)Time.frameCount / 30f) * 5f, 2f, MathF.Sin(num2 + (float)Time.frameCount / 30f) * 5f);
				}
				else
				{
					gliderHoldable.OnHover(null, null);
				}
				num++;
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00028990 File Offset: 0x00026B90
		public static void OrbitBlocks()
		{
			Fun.RequestCreatePiece(Fun.pieceIdSet, GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos((float)Time.frameCount / 30f), 0f, MathF.Sin((float)Time.frameCount / 30f)), Quaternion.identity, 0, null, false, false, null, null);
			Main.RPCProtection();
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00028A0C File Offset: 0x00026C0C
		public static void RideObject(string objectName)
		{
			Main.TeleportPlayer(Fun.GetBugObject(objectName).gameObject.transform.position, false);
			GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00028A40 File Offset: 0x00026C40
		public static void BecomeObject(string objectName)
		{
			ThrowableBug bug = Fun.GetBug(objectName);
			if (bug != null)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
				bug.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
				bug.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
			}
			else if (Fun.lastWasNull)
			{
				VRRig.LocalRig.enabled = true;
			}
			Fun.lastWasNull = (bug != null);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00028B00 File Offset: 0x00026D00
		public static void BecomeCamera()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
			LckSocialCamera networkedCococam = LckSocialCameraManager.Instance._networkedCococam;
			networkedCococam.visible = true;
			networkedCococam.recording = true;
			networkedCococam.m_CameraVisuals.SetNetworkedVisualsActive(true);
			networkedCococam.m_CameraVisuals.SetRecordingState(true);
			networkedCococam.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
			networkedCococam.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00028BBC File Offset: 0x00026DBC
		public static void BecomeTablet()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
			LckSocialCamera networkedTablet = LckSocialCameraManager.Instance._networkedTablet;
			networkedTablet.visible = true;
			networkedTablet.recording = true;
			networkedTablet.m_CameraVisuals.SetNetworkedVisualsActive(true);
			networkedTablet.m_CameraVisuals.SetRecordingState(true);
			networkedTablet.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
			networkedTablet.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00028C78 File Offset: 0x00026E78
		public static void NoclipBuilding()
		{
			if (Time.time > Fun.noclipBuildingDelay)
			{
				Fun.noclipBuildingDelay = Time.time + 5f;
				foreach (BuilderPiece builderPiece in Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece block) => block.gameObject.activeInHierarchy && !block.isBuiltIntoTable))
				{
					builderPiece.SetColliderLayers<Collider>(builderPiece.colliders, BuilderTable.heldLayerLocal);
				}
				return;
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00028D14 File Offset: 0x00026F14
		public static void DisableNoclipBuilding()
		{
			foreach (BuilderPiece builderPiece in Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece block) => block.gameObject.activeInHierarchy && !block.isBuiltIntoTable))
			{
				builderPiece.SetColliderLayers<Collider>(builderPiece.colliders, (builderPiece.state == BuilderPiece.State.AttachedAndPlaced) ? BuilderTable.placedLayer : BuilderTable.droppedLayer);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00028DA4 File Offset: 0x00026FA4
		public static void MultiGrab()
		{
			BuilderPieceInteractor.instance.handState[1] = BuilderPieceInteractor.HandState.Empty;
			BuilderPieceInteractor.instance.heldPiece[1] = null;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00028DCC File Offset: 0x00026FCC
		public static IEnumerator CreateGetPiece(int pieceType, Action<BuilderPiece> onComplete)
		{
			Fun.<CreateGetPiece>d__363 <CreateGetPiece>d__ = new Fun.<CreateGetPiece>d__363(0);
			<CreateGetPiece>d__.pieceType = pieceType;
			<CreateGetPiece>d__.onComplete = onComplete;
			return <CreateGetPiece>d__;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00028DE2 File Offset: 0x00026FE2
		public static IEnumerator CreateShotgun()
		{
			return new Fun.<CreateShotgun>d__364(0);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00028DEC File Offset: 0x00026FEC
		public static void Shotgun()
		{
			if (Fun.isFiring)
			{
				ControllerInputPoller.instance.leftControllerGripFloat = 1f;
			}
			if (Main.rightGrab && !Fun.previousGripDown)
			{
				CoroutineManager.instance.StartCoroutine(Fun.CreateShotgun());
			}
			if (Main.rightGrab && Main.rightTrigger > 0.5f && !Fun.previousTriggerDown)
			{
				CoroutineManager.instance.StartCoroutine(Fun.FireShotgun());
			}
			Fun.previousGripDown = Main.rightGrab;
			Fun.previousTriggerDown = (Main.rightTrigger > 0.5f);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00028E74 File Offset: 0x00027074
		public static IEnumerator CreateMassiveBlock()
		{
			return new Fun.<CreateMassiveBlock>d__368(0);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00028E7C File Offset: 0x0002707C
		public static void MassiveBlock()
		{
			if (Main.rightGrab && !Fun.previousGripDown)
			{
				CoroutineManager.instance.StartCoroutine(Fun.CreateMassiveBlock());
			}
			Fun.previousGripDown = Main.rightGrab;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00028EA6 File Offset: 0x000270A6
		public static void AtticSizeToggle()
		{
			if (Main.rightTrigger > 0.5f)
			{
				VRRig.LocalRig.sizeManager.currentSizeLayerMaskValue = 13;
			}
			if (Main.rightGrab)
			{
				VRRig.LocalRig.sizeManager.currentSizeLayerMaskValue = 2;
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00028EDC File Offset: 0x000270DC
		public static void SlowMonsters()
		{
			foreach (MonkeyeAI monkeyeAI in Main.GetAllType<MonkeyeAI>(5f))
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				monkeyeAI.speed = 0.02f;
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00028F2C File Offset: 0x0002712C
		public static void FastMonsters()
		{
			foreach (MonkeyeAI monkeyeAI in Main.GetAllType<MonkeyeAI>(5f))
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				monkeyeAI.speed = 0.5f;
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00028F7C File Offset: 0x0002717C
		public static void FixMonsters()
		{
			foreach (MonkeyeAI monkeyeAI in Main.GetAllType<MonkeyeAI>(5f))
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				monkeyeAI.speed = 0.1f;
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00028FCC File Offset: 0x000271CC
		public static void GrabMonsters()
		{
			if (Main.rightGrab)
			{
				foreach (MonkeyeAI monkeyeAI in Main.GetAllType<MonkeyeAI>(5f))
				{
					if (!NetworkSystem.Instance.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						return;
					}
					monkeyeAI.gameObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
				}
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00029038 File Offset: 0x00027238
		public static void MonsterGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					foreach (MonkeyeAI monkeyeAI in Main.GetAllType<MonkeyeAI>(5f))
					{
						if (!NetworkSystem.Instance.IsMasterClient)
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
							return;
						}
						monkeyeAI.gameObject.transform.position = item.transform.position + Vector3.up;
					}
				}
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x000290C8 File Offset: 0x000272C8
		public static void SpazMonsters()
		{
			foreach (MonkeyeAI monkeyeAI in Main.GetAllType<MonkeyeAI>(5f))
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				monkeyeAI.transform.rotation = Quaternion.Euler(new Vector3((float)Random.Range(0, 360), (float)Random.Range(0, 360), (float)Random.Range(0, 360)));
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00029144 File Offset: 0x00027344
		public static void OrbitMonsters()
		{
			MonkeyeAI[] allType = Main.GetAllType<MonkeyeAI>(5f);
			int num = 0;
			foreach (MonkeyeAI monkeyeAI in Main.GetAllType<MonkeyeAI>(5f))
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				float num2 = 360f / (float)allType.Length * (float)num;
				monkeyeAI.transform.position = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(num2 + (float)Time.frameCount / 30f) * 2f, 1f, MathF.Sin(num2 + (float)Time.frameCount / 30f) * 2f);
				num++;
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00029214 File Offset: 0x00027414
		public static void DestroyMonsters()
		{
			foreach (MonkeyeAI monkeyeAI in Main.GetAllType<MonkeyeAI>(5f))
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				monkeyeAI.gameObject.transform.position = new Vector3(99999f, 99999f, 99999f);
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0002927C File Offset: 0x0002747C
		public static void GrabAllBlocksNearby()
		{
			if (Main.rightGrab && Time.time > Fun.blockDelay)
			{
				Fun.blockDelay = Time.time + Fun.blockDebounce;
				BuilderPiece builderPiece = Enumerable.FirstOrDefault<BuilderPiece>(Enumerable.OrderBy<BuilderPiece, float>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece piece) => piece.gameObject.activeInHierarchy), (BuilderPiece piece) => !piece.isBuiltIntoTable), (BuilderPiece piece) => piece.heldByPlayerActorNumber != PhotonNetwork.LocalPlayer.ActorNumber), (BuilderPiece piece) => piece.CanPlayerGrabPiece(PhotonNetwork.LocalPlayer.ActorNumber, piece.transform.position)), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos) < 2.5f), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos)));
				if (builderPiece == null)
				{
					return;
				}
				Fun.RequestGrabPiece(builderPiece, false, Buttons.GetIndex("No Random Position Grab").enabled ? Vector3.zero : RandomUtilities.RandomVector3(0.5f), Buttons.GetIndex("No Random Rotation Grab").enabled ? Quaternion.identity : RandomUtilities.RandomQuaternion(360f));
				Fun.potentialgrabbedpieces.Add(builderPiece);
				Main.RPCProtection();
			}
			if (Main.rightTrigger > 0.5f && Time.time > Fun.blockDelay)
			{
				int num = 0;
				Fun.blockDelay = Time.time + 0.3f;
				foreach (BuilderPiece piece2 in Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece piece) => piece.gameObject.activeInHierarchy), (BuilderPiece piece) => piece.heldByPlayerActorNumber == PhotonNetwork.LocalPlayer.ActorNumber))
				{
					if (num > 100)
					{
						break;
					}
					num++;
					Fun.RequestDropPiece(piece2, GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation, RandomUtilities.RandomVector3(19f), RandomUtilities.RandomVector3(19f));
				}
				Fun.potentialgrabbedpieces.Clear();
				Main.RPCProtection();
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00029508 File Offset: 0x00027708
		public static void GrabAllSelectedNearby()
		{
			if (Main.rightGrab && Time.time > Fun.blockDelay)
			{
				Fun.blockDelay = Time.time + Fun.blockDebounce;
				BuilderPiece builderPiece = Enumerable.FirstOrDefault<BuilderPiece>(Enumerable.OrderBy<BuilderPiece, float>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece piece) => piece.gameObject.activeInHierarchy), (BuilderPiece piece) => piece.pieceType == Fun.pieceIdSet), (BuilderPiece piece) => !piece.isBuiltIntoTable), (BuilderPiece piece) => piece.heldByPlayerActorNumber != PhotonNetwork.LocalPlayer.ActorNumber), (BuilderPiece piece) => piece.CanPlayerGrabPiece(PhotonNetwork.LocalPlayer.ActorNumber, piece.transform.position)), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos) < 2.5f), (BuilderPiece piece) => Vector3.Distance(piece.transform.position, Main.ServerLeftHandPos)));
				if (builderPiece == null)
				{
					return;
				}
				Fun.RequestGrabPiece(builderPiece, false, Buttons.GetIndex("No Random Position Grab").enabled ? Vector3.zero : RandomUtilities.RandomVector3(0.5f), Buttons.GetIndex("No Random Rotation Grab").enabled ? Quaternion.identity : RandomUtilities.RandomQuaternion(360f));
				Fun.potentialgrabbedpieces.Add(builderPiece);
				Main.RPCProtection();
			}
			if (Main.rightTrigger > 0.5f && Time.time > Fun.blockDelay)
			{
				int num = 0;
				Fun.blockDelay = Time.time + 0.3f;
				foreach (BuilderPiece piece2 in Enumerable.Where<BuilderPiece>(Enumerable.Where<BuilderPiece>(Main.GetAllType<BuilderPiece>(5f), (BuilderPiece piece) => piece.gameObject.activeInHierarchy), (BuilderPiece piece) => piece.heldByPlayerActorNumber == PhotonNetwork.LocalPlayer.ActorNumber))
				{
					if (num > 100)
					{
						break;
					}
					num++;
					Fun.RequestDropPiece(piece2, GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation, RandomUtilities.RandomVector3(19f), RandomUtilities.RandomVector3(19f));
				}
				Fun.potentialgrabbedpieces.Clear();
				Main.RPCProtection();
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000297B8 File Offset: 0x000279B8
		public static void PopAllBalloons()
		{
			BalloonHoldable[] allType = Main.GetAllType<BalloonHoldable>(5f);
			for (int i = 0; i < allType.Length; i++)
			{
				allType[i].OwnerPopBalloon();
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000297E8 File Offset: 0x000279E8
		public static void GrabBalloons()
		{
			if (Main.rightGrab)
			{
				foreach (BalloonHoldable balloonHoldable in Main.GetAllType<BalloonHoldable>(5f))
				{
					if (balloonHoldable.ownerRig.isLocal)
					{
						balloonHoldable.gameObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					}
					else
					{
						balloonHoldable.WorldShareableRequestOwnership();
					}
				}
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00029850 File Offset: 0x00027A50
		public static void SpazBalloons()
		{
			foreach (BalloonHoldable balloonHoldable in Main.GetAllType<BalloonHoldable>(5f))
			{
				if (balloonHoldable.ownerRig.isLocal)
				{
					balloonHoldable.gameObject.transform.rotation = Quaternion.Euler(new Vector3((float)Random.Range(0, 360), (float)Random.Range(0, 360), (float)Random.Range(0, 360)));
				}
				else
				{
					balloonHoldable.WorldShareableRequestOwnership();
				}
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x000298D0 File Offset: 0x00027AD0
		public static void OrbitBalloons()
		{
			BalloonHoldable[] allType = Main.GetAllType<BalloonHoldable>(5f);
			int num = 0;
			foreach (BalloonHoldable balloonHoldable in allType)
			{
				if (balloonHoldable.ownerRig.isLocal)
				{
					float num2 = 360f / (float)allType.Length * (float)num;
					balloonHoldable.gameObject.transform.position = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(num2 + (float)Time.frameCount / 30f) * 5f, 2f, MathF.Sin(num2 + (float)Time.frameCount / 30f) * 5f);
				}
				else
				{
					balloonHoldable.WorldShareableRequestOwnership();
				}
				num++;
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00029998 File Offset: 0x00027B98
		public static void BalloonGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					foreach (BalloonHoldable balloonHoldable in Main.GetAllType<BalloonHoldable>(5f))
					{
						if (balloonHoldable.ownerRig.isLocal)
						{
							balloonHoldable.gameObject.transform.position = item.transform.position + Vector3.up;
						}
						else
						{
							balloonHoldable.WorldShareableRequestOwnership();
						}
					}
				}
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00029A24 File Offset: 0x00027C24
		public static void DestroyBalloons()
		{
			foreach (BalloonHoldable balloonHoldable in Main.GetAllType<BalloonHoldable>(5f))
			{
				if (balloonHoldable.ownerRig.isLocal)
				{
					balloonHoldable.gameObject.transform.position = new Vector3(99999f, 99999f, 99999f);
				}
				else
				{
					balloonHoldable.WorldShareableRequestOwnership();
				}
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00029A88 File Offset: 0x00027C88
		public static void BecomeBalloon()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
			foreach (BalloonHoldable balloonHoldable in Main.GetAllType<BalloonHoldable>(5f))
			{
				if (balloonHoldable.ownerRig.isLocal)
				{
					balloonHoldable.gameObject.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
					balloonHoldable.gameObject.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
					return;
				}
				balloonHoldable.WorldShareableRequestOwnership();
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00029B50 File Offset: 0x00027D50
		public static void BecomeHoverboard()
		{
			Vector3 vector = GorillaTagger.Instance.bodyCollider.transform.position;
			Quaternion rotation = GorillaTagger.Instance.headCollider.transform.rotation;
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = vector - Vector3.up * 1f;
			GTPlayer.Instance.isHoverAllowed = true;
			GTPlayer.Instance.SetHoverActive(true);
			HoverboardVisual hoverboardVisual = VRRig.LocalRig.hoverboardVisual;
			hoverboardVisual.SetIsHeld(true, hoverboardVisual.NominalParentTransform.InverseTransformPoint(vector), hoverboardVisual.NominalParentTransform.InverseTransformRotation(rotation), VRRig.LocalRig.playerColor, 0);
			hoverboardVisual.interpolatedLocalPosition = hoverboardVisual.NominalLocalPosition;
			hoverboardVisual.interpolatedLocalRotation = hoverboardVisual.NominalLocalRotation;
			GTPlayer.Instance.SetHoverboardPosRot(vector, rotation);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00029C28 File Offset: 0x00027E28
		public static void DestroyGliders()
		{
			foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
			{
				if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
				{
					gliderHoldable.gameObject.transform.position = new Vector3(99999f, 99999f, 99999f);
				}
				else
				{
					gliderHoldable.OnHover(null, null);
				}
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00029C92 File Offset: 0x00027E92
		public static void ApplyCycleDelay(int index)
		{
			Fun.cycleSpeedIndex = index;
			Fun.nameCycleDebounce = (float)index / 2f;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00029CA7 File Offset: 0x00027EA7
		public static void GoldenNameTag(bool isGolden)
		{
			VRRig.LocalRig.ShowGoldNameTag = isGolden;
			VRRig.LocalRig.playerText1.color = (VRRig.LocalRig.ShowGoldNameTag ? SubscriptionManager.SUBSCRIBER_NAME_COLOR : Color.white);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00029CDB File Offset: 0x00027EDB
		public static void FlashNameTag()
		{
			Fun.GoldenNameTag(Time.time % 0.2f > 0.1f);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00029CF4 File Offset: 0x00027EF4
		public static void NameCycle(string[] names)
		{
			if (Time.time > Fun.nameCycleDelay)
			{
				Fun.nameCycleIndex++;
				if (Fun.nameCycleIndex > names.Length - 1)
				{
					Fun.nameCycleIndex = 0;
				}
				Main.ChangeName(names[Fun.nameCycleIndex], false);
				Fun.nameCycleDelay = Time.time + Fun.nameCycleDebounce;
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00029D48 File Offset: 0x00027F48
		public static void RandomNameCycle()
		{
			Fun.NameCycle(new string[]
			{
				RandomUtilities.RandomString(8)
			});
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00029D60 File Offset: 0x00027F60
		public static void EnableCustomNameCycle()
		{
			string path = "SeralythReborn/SeralythReborn_CustomNameCycle.txt";
			if (File.Exists(path))
			{
				Fun.names = Enumerable.ToArray<string>(Enumerable.Where<string>(Enumerable.Select<string, string>(File.ReadAllText(path).Split('\n', StringSplitOptions.None), (string n) => n.Trim()), (string n) => !string.IsNullOrEmpty(n)));
				return;
			}
			File.WriteAllText(path, "YOUR\nTEXT\nHERE");
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00029DE8 File Offset: 0x00027FE8
		public static void AnimatedName()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				Main.ChangeName(Fun.name, false);
				return;
			}
			if (string.IsNullOrEmpty(Fun.name))
			{
				Fun.name = PhotonNetwork.LocalPlayer.NickName;
			}
			int length = Mathf.Clamp((int)Mathf.PingPong(Time.time / 0.25f, (float)Fun.name.Length) + 1, 1, Fun.name.Length);
			Main.ChangeName(Fun.name.Substring(0, length), false);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00029E6C File Offset: 0x0002806C
		public static void FlashColor()
		{
			if (Time.time > Fun.colorChangerDelay)
			{
				Fun.colorChangerDelay = Time.time + 0.05f;
				Fun.strobeColor = !Fun.strobeColor;
				Main.ChangeColor(Fun.strobeColor ? Color.white : Color.black, null);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00029EBB File Offset: 0x000280BB
		public static void StrobeColor()
		{
			if (Time.time > Fun.colorChangerDelay)
			{
				Fun.colorChangerDelay = Time.time + 0.05f;
				Main.ChangeColor(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), null);
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00029EF0 File Offset: 0x000280F0
		public static void RainbowColor()
		{
			if (Time.time > Fun.colorChangerDelay)
			{
				Fun.colorChangerDelay = Time.time + 0.05f;
				Main.ChangeColor(Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f), null);
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00029F40 File Offset: 0x00028140
		public static void HardRainbowColor()
		{
			if (Time.time > Fun.colorChangerDelay)
			{
				Fun.colorChangerDelay = Time.time + 0.5f;
				Fun.colorChangeType++;
				if (Fun.colorChangeType > 3)
				{
					Fun.colorChangeType = 0;
				}
				Main.ChangeColor((new Color[]
				{
					Color.red,
					Color.green,
					Color.blue,
					Color.magenta
				})[Fun.colorChangeType], null);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00029FC9 File Offset: 0x000281C9
		public static void BecomePlayer(string name, Color color)
		{
			Main.ChangeName(name, false);
			Main.ChangeColor(color, null);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00029FDC File Offset: 0x000281DC
		public static void BecomeMinigamesKid()
		{
			string[] array = new string[]
			{
				"MINIGAMES",
				"MINIGAMESKID",
				"LITTLETIMMY",
				"TIMMY",
				"SILLYBILLY"
			};
			Color[] array2 = new Color[]
			{
				Color.cyan,
				Color.green,
				Color.red,
				Color.magenta
			};
			Fun.BecomePlayer(array[Random.Range(0, array.Length)], array2[Random.Range(0, array2.Length)]);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0002A070 File Offset: 0x00028270
		public static void CopyIdentityGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Fun.stealIdentityDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.ChangeName(RigUtilities.GetPlayerFromVRRig(componentInParent).NickName, false);
						Main.ChangeColor(componentInParent.playerColor, null);
						Fun.stealIdentityDelay = Time.time + 0.5f;
					}
				}
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0002A0F8 File Offset: 0x000282F8
		public static void CopyCosmeticsGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Fun.stealCosmeticsDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.All, new object[]
						{
							componentInParent.cosmeticSet.ToPackedIDArray(),
							componentInParent.tryOnSet.ToPackedIDArray(),
							false
						});
						Fun.stealCosmeticsDelay = Time.time + 0.5f;
					}
				}
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0002A1A8 File Offset: 0x000283A8
		public static void ChangeAccessories()
		{
			if (Main.leftGrab && !Fun.lastHitL)
			{
				Fun.hat--;
				if (Fun.hat < 1)
				{
					Fun.hat = 3;
				}
				switch (Fun.hat)
				{
				case 1:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				case 2:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton (1)").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				case 3:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton (2)").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				}
			}
			Fun.lastHitL = Main.leftGrab;
			if (Main.rightGrab && !Fun.lastHitR)
			{
				Fun.hat++;
				if (Fun.hat > 3)
				{
					Fun.hat = 1;
				}
				switch (Fun.hat)
				{
				case 1:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				case 2:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton (1)").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				case 3:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton (2)").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				}
			}
			Fun.lastHitR = Main.rightGrab;
			if (Main.leftPrimary && !Fun.lastHitLP)
			{
				Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeLeftButton").GetComponent<WardrobeFunctionButton>().ButtonActivation();
				switch (Fun.hat)
				{
				case 1:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				case 2:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton (1)").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				case 3:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton (2)").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				}
			}
			Fun.lastHitLP = Main.leftPrimary;
			if (Main.rightPrimary && !Fun.lastHitRP)
			{
				Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeRightItem").GetComponent<WardrobeFunctionButton>().ButtonActivation();
				switch (Fun.hat)
				{
				case 1:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				case 2:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton (1)").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				case 3:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeItemButton (2)").GetComponent<GorillaPressableButton>().ButtonActivationWithHand(false);
					break;
				}
			}
			Fun.lastHitRP = Main.rightPrimary;
			if (Main.rightSecondary && !Fun.lastHitRS)
			{
				Fun.accessoryType++;
				if (Fun.accessoryType > 4)
				{
					Fun.accessoryType = 1;
				}
				switch (Fun.accessoryType)
				{
				case 1:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardobeHatButton").GetComponent<WardrobeFunctionButton>().ButtonActivation();
					break;
				case 2:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeFaceButton").GetComponent<WardrobeFunctionButton>().ButtonActivation();
					break;
				case 3:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeBadgeButton").GetComponent<WardrobeFunctionButton>().ButtonActivation();
					break;
				case 4:
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/Wardrobe/WardrobeHoldableButton").GetComponent<WardrobeFunctionButton>().ButtonActivation();
					break;
				}
			}
			Fun.lastHitRS = Main.rightSecondary;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0002A4A4 File Offset: 0x000286A4
		public static int[] PackCosmetics(string[] unpackedCosmetics)
		{
			int[] result;
			if (Fun.cachePacked.TryGetValue(unpackedCosmetics, out result))
			{
				return result;
			}
			int[] array = new CosmeticsController.CosmeticSet(unpackedCosmetics, CosmeticsController.instance).ToPackedIDArray();
			Fun.cachePacked.Add(unpackedCosmetics, array);
			return array;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0002A4E4 File Offset: 0x000286E4
		private static string[] GetOwnedCosmetics()
		{
			if (Fun.ownedArchive != null)
			{
				return Fun.ownedArchive.ToArray();
			}
			Fun.ownedArchive = new List<string>();
			foreach (CosmeticsController.CosmeticItem cosmeticItem2 in Enumerable.Where<CosmeticsController.CosmeticItem>(CosmeticsController.instance.allCosmetics, (CosmeticsController.CosmeticItem cosmeticItem) => VRRig.LocalRig._playerOwnedCosmetics.Contains(cosmeticItem.itemName)))
			{
				Fun.ownedArchive.Add(cosmeticItem2.itemName);
			}
			return Fun.ownedArchive.ToArray();
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0002A58C File Offset: 0x0002878C
		private static string[] GetTryOnCosmetics()
		{
			if (Fun.tryOnCosmetics != null)
			{
				return Fun.tryOnCosmetics.ToArray();
			}
			Fun.tryOnCosmetics = new List<string>();
			foreach (CosmeticsController.CosmeticItem cosmeticItem2 in Enumerable.Where<CosmeticsController.CosmeticItem>(CosmeticsController.instance.allCosmetics, (CosmeticsController.CosmeticItem cosmeticItem) => cosmeticItem.canTryOn))
			{
				Fun.tryOnCosmetics.Add(cosmeticItem2.itemName);
			}
			return Fun.tryOnCosmetics.ToArray();
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0002A634 File Offset: 0x00028834
		private static string[] GetTryOnBalloons()
		{
			if (Fun.tryOnCosmetics != null)
			{
				return Fun.tryOnCosmetics.ToArray();
			}
			Fun.tryOnCosmetics = new List<string>();
			foreach (CosmeticsController.CosmeticItem cosmeticItem2 in Enumerable.Where<CosmeticsController.CosmeticItem>(CosmeticsController.instance.allCosmetics, (CosmeticsController.CosmeticItem cosmeticItem) => cosmeticItem.canTryOn && cosmeticItem.overrideDisplayName.ToLower().Contains("balloon")))
			{
				Fun.tryOnCosmetics.Add(cosmeticItem2.itemName);
			}
			return Fun.tryOnCosmetics.ToArray();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0002A6DC File Offset: 0x000288DC
		private static string[] GetOwnedBalloons()
		{
			if (Fun.ownedArchive == null)
			{
				Fun.ownedArchive = new List<string>();
				foreach (CosmeticsController.CosmeticItem cosmeticItem2 in Enumerable.Where<CosmeticsController.CosmeticItem>(CosmeticsController.instance.allCosmetics, (CosmeticsController.CosmeticItem cosmeticItem) => VRRig.LocalRig._playerOwnedCosmetics.Contains(cosmeticItem.itemName) && cosmeticItem.overrideDisplayName.ToLower().Contains("balloon")))
				{
					Fun.ownedArchive.Add(cosmeticItem2.itemName);
				}
			}
			return Fun.ownedArchive.ToArray();
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0002A778 File Offset: 0x00028978
		public static void SpazAccessories()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Fun.delay)
			{
				Fun.delay = Time.time + 0.05f;
				string[] array = VRRig.LocalRig.inTryOnRoom ? Fun.GetTryOnCosmetics() : Fun.GetOwnedCosmetics();
				int num = Math.Clamp(array.Length, 0, 15);
				if (num > 0)
				{
					List<string> list = new List<string>();
					for (int i = 0; i <= num; i++)
					{
						list.Add(array[Random.Range(0, array.Length)]);
					}
					if (VRRig.LocalRig.inTryOnRoom)
					{
						CosmeticsController.instance.tryOnSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
						VRRig.LocalRig.tryOnSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
					}
					else
					{
						CosmeticsController.instance.currentWornSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
						VRRig.LocalRig.cosmeticSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
					}
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.All, new object[]
					{
						Fun.PackCosmetics(list.ToArray()),
						Fun.PackCosmetics(list.ToArray()),
						false
					});
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0002A8CC File Offset: 0x00028ACC
		public static void SpazAccessoriesBalloon()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Fun.delay)
			{
				Fun.delay = Time.time + 0.05f;
				string[] array = VRRig.LocalRig.inTryOnRoom ? Fun.GetTryOnBalloons() : Fun.GetOwnedBalloons();
				int num = Math.Clamp(array.Length, 0, 15);
				if (num > 0)
				{
					List<string> list = new List<string>();
					for (int i = 0; i <= num; i++)
					{
						list.Add(array[Random.Range(0, array.Length)]);
					}
					if (VRRig.LocalRig.inTryOnRoom)
					{
						CosmeticsController.instance.tryOnSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
						VRRig.LocalRig.tryOnSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
					}
					else
					{
						CosmeticsController.instance.currentWornSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
						VRRig.LocalRig.cosmeticSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
					}
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.All, new object[]
					{
						Fun.PackCosmetics(list.ToArray()),
						Fun.PackCosmetics(list.ToArray()),
						false
					});
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0002AA20 File Offset: 0x00028C20
		public static void SpazAccessoriesOthers()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Fun.delay)
			{
				Fun.delay = Time.time + 0.05f;
				string[] array = VRRig.LocalRig.inTryOnRoom ? Fun.GetTryOnCosmetics() : Fun.GetOwnedCosmetics();
				int num = Math.Clamp(array.Length, 0, 15);
				if (num > 0)
				{
					List<string> list = new List<string>();
					for (int i = 0; i <= num; i++)
					{
						list.Add(array[Random.Range(0, array.Length)]);
					}
					if (VRRig.LocalRig.inTryOnRoom)
					{
						CosmeticsController.instance.tryOnSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
						VRRig.LocalRig.tryOnSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
					}
					else
					{
						CosmeticsController.instance.currentWornSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
						VRRig.LocalRig.cosmeticSet = new CosmeticsController.CosmeticSet(list.ToArray(), CosmeticsController.instance);
					}
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.All, new object[]
					{
						Fun.PackCosmetics(list.ToArray()),
						Fun.PackCosmetics(list.ToArray()),
						false
					});
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0002AB74 File Offset: 0x00028D74
		public static void StickyHoldables()
		{
			if (Time.time > Fun.delayonhold)
			{
				Fun.delayonhold = Time.time + 0.1f;
				foreach (TransferrableObject transferrableObject in Main.GetAllType<TransferrableObject>(5f))
				{
					if (transferrableObject.IsMyItem())
					{
						if (transferrableObject.currentState == TransferrableObject.PositionState.OnLeftArm || transferrableObject.currentState == TransferrableObject.PositionState.OnLeftShoulder)
						{
							transferrableObject.currentState = TransferrableObject.PositionState.InLeftHand;
						}
						if (transferrableObject.currentState == TransferrableObject.PositionState.OnRightArm || transferrableObject.currentState == TransferrableObject.PositionState.OnRightShoulder || transferrableObject.currentState == TransferrableObject.PositionState.OnChest)
						{
							transferrableObject.currentState = TransferrableObject.PositionState.InRightHand;
						}
					}
				}
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0002AC00 File Offset: 0x00028E00
		public static void SpazHoldables()
		{
			if (Time.time > Fun.delayonhold)
			{
				Fun.delayonhold = Time.time + 0.1f;
				foreach (TransferrableObject transferrableObject in Main.GetAllType<TransferrableObject>(5f))
				{
					if (transferrableObject.IsMyItem())
					{
						transferrableObject.currentState *= TransferrableObject.PositionState.OnRightArm;
						if (transferrableObject.currentState > TransferrableObject.PositionState.Dropped)
						{
							transferrableObject.currentState = TransferrableObject.PositionState.OnLeftArm;
						}
					}
				}
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0002AC70 File Offset: 0x00028E70
		public static void TryOnAnywhere()
		{
			string[] array = new string[]
			{
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU.",
				"LMAJU."
			};
			Fun.archiveCosmetics = CosmeticsController.instance.currentWornSet.ToPackedIDArray();
			CosmeticsController.instance.currentWornSet = new CosmeticsController.CosmeticSet(array, CosmeticsController.instance);
			VRRig.LocalRig.cosmeticSet = new CosmeticsController.CosmeticSet(array, CosmeticsController.instance);
			GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.All, new object[]
			{
				Fun.PackCosmetics(array),
				CosmeticsController.instance.tryOnSet.ToPackedIDArray(),
				false
			});
			Main.RPCProtection();
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0002AD98 File Offset: 0x00028F98
		public static void TryOffAnywhere()
		{
			CosmeticsController.instance.currentWornSet = new CosmeticsController.CosmeticSet(Fun.archiveCosmetics, CosmeticsController.instance);
			VRRig.LocalRig.cosmeticSet = new CosmeticsController.CosmeticSet(Fun.archiveCosmetics, CosmeticsController.instance);
			GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.All, new object[]
			{
				Fun.archiveCosmetics,
				CosmeticsController.instance.tryOnSet.ToPackedIDArray(),
				false
			});
			Main.RPCProtection();
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0002AE22 File Offset: 0x00029022
		public static void AddCosmeticToCart(string cosmetic)
		{
			CosmeticsController.instance.currentCart.Insert(0, CosmeticsController.instance.GetItemFromDict(cosmetic));
			CosmeticsController.instance.UpdateShoppingCart();
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0002AE50 File Offset: 0x00029050
		public static void PurchaseCosmetic(string cosmetic)
		{
			CosmeticsController.CosmeticItem hat = CosmeticsController.instance.GetItemFromDict(cosmetic);
			PlayFabClientAPI.PurchaseItem(new PurchaseItemRequest
			{
				ItemId = hat.itemName,
				Price = hat.cost,
				VirtualCurrency = CosmeticsController.instance.currencyName,
				CatalogVersion = CosmeticsController.instance.catalog
			}, delegate
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Item \"" + Main.ToTitleCase(hat.overrideDisplayName) + "\" has been purchased.", 5000, true);
				CosmeticsController.instance.ProcessExternalUnlock(hat.itemName, false, false);
				CosmeticsController.instance.currencyBalance -= hat.cost;
				Main.CosmeticsOwned += hat.itemName;
			}, null, null, null);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0002AED8 File Offset: 0x000290D8
		public static void CosmeticBrowser()
		{
			Fun.rememberdirectory = Main.pageNumber;
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Cosmetic Browser";
			Action method;
			if ((method = Fun.<>O.<1>__RemoveCosmeticBrowser) == null)
			{
				method = (Fun.<>O.<1>__RemoveCosmeticBrowser = new Action(Fun.RemoveCosmeticBrowser));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the fun mods.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			using (List<CosmeticsController.CosmeticItem>.Enumerator enumerator = CosmeticsController.instance.allCosmetics.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CosmeticsController.CosmeticItem hat = enumerator.Current;
					if (hat.canTryOn)
					{
						list2.Add(new ButtonInfo
						{
							buttonText = Main.ToTitleCase(hat.overrideDisplayName),
							method = delegate()
							{
								Fun.AddCosmeticToCart(hat.itemName);
							},
							isTogglable = false,
							toolTip = "Adds the " + hat.overrideDisplayName.ToLower() + "to your cart."
						});
					}
				}
			}
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0002B020 File Offset: 0x00029220
		public static void RemoveCosmeticBrowser()
		{
			Main.pageNumber = Fun.rememberdirectory;
			Buttons.CurrentCategoryName = "Fun Mods";
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0002B036 File Offset: 0x00029236
		public static void AutoLoadCosmetics()
		{
			RequestPatch.enabled = true;
			if (RequestPatch.currentCoroutine == null)
			{
				RequestPatch.currentCoroutine = CoroutineManager.instance.StartCoroutine(RequestPatch.LoadCosmetics());
			}
			Main.TryOnRoom.GetComponent<CosmeticBoundaryTrigger>().enabled = false;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0002B069 File Offset: 0x00029269
		public static void NoAutoLoadCosmetics()
		{
			Main.TryOnRoom.GetComponent<CosmeticBoundaryTrigger>().enabled = true;
			RequestPatch.enabled = false;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0002B084 File Offset: 0x00029284
		public static void AutoPurchaseCosmetics()
		{
			if (!GorillaComputer.instance.isConnectedToMaster)
			{
				Fun.lastTimeCosmeticsChecked = Time.time + 120f;
			}
			if (Time.time > Fun.lastTimeCosmeticsChecked)
			{
				Fun.lastTimeCosmeticsChecked = Time.time + 120f;
				foreach (CosmeticsController.CosmeticItem cosmeticItem in Enumerable.Where<CosmeticsController.CosmeticItem>(CosmeticsController.instance.allCosmetics, (CosmeticsController.CosmeticItem hat) => hat.cost == 0 && hat.canTryOn && !Main.CosmeticsOwned.Contains(hat.itemName)))
				{
					Fun.PurchaseCosmetic(cosmeticItem.itemName);
				}
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0002B138 File Offset: 0x00029338
		public static void AutoPurchasePaidCosmetics()
		{
			if (!GorillaComputer.instance.isConnectedToMaster)
			{
				Fun.lastTimePaidCosmeticsChecked = Time.time + 120f;
			}
			if (Time.time > Fun.lastTimePaidCosmeticsChecked)
			{
				Fun.lastTimePaidCosmeticsChecked = Time.time + 120f;
				IEnumerable<CosmeticsController.CosmeticItem> items = CosmeticsController.instance.currentWornSet.items;
				int num = CosmeticsController.instance.CurrencyBalance;
				foreach (CosmeticsController.CosmeticItem cosmeticItem in Enumerable.ThenBy<CosmeticsController.CosmeticItem, string>(Enumerable.OrderByDescending<CosmeticsController.CosmeticItem, bool>(items, (CosmeticsController.CosmeticItem i) => i.itemCategory == CosmeticsController.CosmeticCategory.Hat), delegate(CosmeticsController.CosmeticItem i)
				{
					if (i.itemCategory != CosmeticsController.CosmeticCategory.Hat)
					{
						return null;
					}
					return i.itemName;
				}))
				{
					if (num >= cosmeticItem.cost && cosmeticItem.canTryOn && !Main.CosmeticsOwned.Contains(cosmeticItem.itemName))
					{
						Fun.PurchaseCosmetic(cosmeticItem.itemName);
						num -= cosmeticItem.cost;
					}
				}
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0002B254 File Offset: 0x00029454
		public static void DisableCosmeticsOnTag()
		{
			if (!Fun.lasttagged && VRRig.LocalRig.IsTagged())
			{
				string[] unpackedCosmetics = new string[]
				{
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null",
					"null"
				};
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.Others, new object[]
				{
					Fun.PackCosmetics(unpackedCosmetics),
					Fun.PackCosmetics(unpackedCosmetics),
					false
				});
				Main.RPCProtection();
			}
			if (Fun.lasttagged && !VRRig.LocalRig.IsTagged())
			{
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.Others, new object[]
				{
					CosmeticsController.instance.currentWornSet.ToPackedIDArray(),
					CosmeticsController.instance.tryOnSet.ToPackedIDArray(),
					false
				});
				Main.RPCProtection();
			}
			Fun.lasttagged = VRRig.LocalRig.IsTagged();
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0002B3B8 File Offset: 0x000295B8
		public static void UnlockAllCosmetics()
		{
			CosmeticPatch.enabled = true;
			if (!PostGetData.CosmeticsInitialized || Fun.hasGivenCosmetics)
			{
				return;
			}
			Fun.hasGivenCosmetics = true;
			MethodInfo method = typeof(CosmeticsController).GetMethod("UnlockItem", BindingFlags.Instance | BindingFlags.NonPublic);
			foreach (CosmeticsController.CosmeticItem cosmeticItem in Enumerable.Where<CosmeticsController.CosmeticItem>(CosmeticsController.instance.allCosmetics, (CosmeticsController.CosmeticItem item) => !CosmeticsController.instance.concatStringCosmeticsAllowed.Contains(item.itemName)))
			{
				try
				{
					method.Invoke(CosmeticsController.instance, new object[]
					{
						cosmeticItem.itemName,
						false
					});
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0002B494 File Offset: 0x00029694
		public static void CopyIDGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Fun.idgundelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Fun.idgundelay = Time.time + 0.5f;
						string userId = RigUtilities.GetPlayerFromVRRig(componentInParent).UserId;
						NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> " + userId, 5000, true);
						GUIUtility.systemCopyBuffer = userId;
					}
				}
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0002B528 File Offset: 0x00029728
		public static void CopyIDAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4f && !vrrig.IsLocal(true))
				{
					list.Add(vrrig);
				}
				else if (list.Contains(vrrig))
				{
					list.Remove(vrrig);
				}
			}
			if (list.Count > 0)
			{
				foreach (string text in Enumerable.Select<VRRig, string>(list, (VRRig nearbyPlayer) => RigUtilities.GetPlayerFromVRRig(nearbyPlayer).UserId))
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> " + text, 5000, true);
					GUIUtility.systemCopyBuffer = text;
				}
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0002B64C File Offset: 0x0002984C
		public static void CopyIDOnTouch()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.IsLocal(true) && vrrig.IsBeingTouched(null, 0.35f))
				{
					list.Add(vrrig);
				}
			}
			if (list.Count > 0)
			{
				foreach (string text in Enumerable.Select<VRRig, string>(list, (VRRig rig) => rig.GetPlayer().UserId))
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> " + text, 5000, true);
					GUIUtility.systemCopyBuffer = text;
				}
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0002B744 File Offset: 0x00029944
		public static void CopyIDAll()
		{
			foreach (string text in Enumerable.Select<VRRig, string>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => RigUtilities.GetPlayerFromVRRig(vrrig).UserId))
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> " + text, 5000, true);
				GUIUtility.systemCopyBuffer = text;
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0002B7CC File Offset: 0x000299CC
		public static void CopySelfID()
		{
			string userId = PhotonNetwork.LocalPlayer.UserId;
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> " + userId, 5000, true);
			GUIUtility.systemCopyBuffer = userId;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0002B800 File Offset: 0x00029A00
		public static void NarrateIDGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Fun.idgundelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Fun.idgundelay = Time.time + 0.5f;
						Main.SpeakText("Name: " + RigUtilities.GetPlayerFromVRRig(componentInParent).NickName + ". I D: " + string.Join(" ", new string[]
						{
							RigUtilities.GetPlayerFromVRRig(componentInParent).UserId
						}));
					}
				}
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0002B8AC File Offset: 0x00029AAC
		public static void NarrateIDAll()
		{
			string text = "";
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					text = string.Concat(new string[]
					{
						text,
						"Name: ",
						RigUtilities.GetPlayerFromVRRig(vrrig).NickName,
						". I D: ",
						string.Join(" ", new string[]
						{
							RigUtilities.GetPlayerFromVRRig(vrrig).UserId
						}),
						". "
					});
				}
			}
			Main.SpeakText(text);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0002B964 File Offset: 0x00029B64
		public static void NarrateIDAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4f && !vrrig.IsLocal(true))
				{
					list.Add(vrrig);
				}
				else if (list.Contains(vrrig))
				{
					list.Remove(vrrig);
				}
			}
			if (list.Count > 0 && Time.time > Fun.allNarrationDelay)
			{
				Fun.allNarrationDelay = Time.time + 10f;
				string text = "";
				foreach (VRRig p in list)
				{
					text = string.Concat(new string[]
					{
						text,
						"Name: ",
						RigUtilities.GetPlayerFromVRRig(p).NickName,
						". I D: ",
						string.Join(" ", new string[]
						{
							RigUtilities.GetPlayerFromVRRig(p).UserId
						}),
						". "
					});
				}
				Main.SpeakText(text);
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0002BAD4 File Offset: 0x00029CD4
		public static void NarrateIDOnTouch()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.IsLocal(true) && vrrig.IsBeingTouched(null, 0.35f))
				{
					list.Add(vrrig);
				}
			}
			if (list.Count > 0 && Time.time > Fun.allNarrationDelay)
			{
				Fun.allNarrationDelay = Time.time + 10f;
				string text = "";
				foreach (VRRig p in list)
				{
					text = string.Concat(new string[]
					{
						text,
						"Name: ",
						RigUtilities.GetPlayerFromVRRig(p).NickName,
						". I D: ",
						string.Join(" ", new string[]
						{
							RigUtilities.GetPlayerFromVRRig(p).UserId
						}),
						". "
					});
				}
				Main.SpeakText(text);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0002BC18 File Offset: 0x00029E18
		public static void NarrateSelfID()
		{
			Main.SpeakText("Name: " + PhotonNetwork.LocalPlayer.NickName + ". I D: " + string.Join(" ", new string[]
			{
				PhotonNetwork.LocalPlayer.UserId
			}));
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0002BC58 File Offset: 0x00029E58
		public static void NarrateFakeDoxxGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Fun.idgundelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Fun.idgundelay = Time.time + 0.5f;
						Main.SpeakText("Name: " + RigUtilities.GetPlayerFromVRRig(componentInParent).NickName + ". I P  ADD DRESS: " + string.Join(" ", new string[]
						{
							string.Format("{0}.{1}.{2}", Random.Range(1, 255), Random.Range(1, 255), Random.Range(1, 255))
						}));
					}
				}
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0002BD3C File Offset: 0x00029F3C
		public static void NarrateFakeDoxxAll()
		{
			string text = "";
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					text = string.Concat(new string[]
					{
						text,
						"Name: ",
						RigUtilities.GetPlayerFromVRRig(vrrig).NickName,
						". I P  ADD DRESS: ",
						string.Join(" ", new string[]
						{
							string.Format("{0}.{1}.{2}", Random.Range(1, 255), Random.Range(1, 255), Random.Range(1, 255))
						}),
						". "
					});
				}
			}
			Main.SpeakText(text);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0002BE2C File Offset: 0x0002A02C
		public static void NarrateFakeDoxxAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4f && !vrrig.IsLocal(true))
				{
					list.Add(vrrig);
				}
				else if (list.Contains(vrrig))
				{
					list.Remove(vrrig);
				}
			}
			if (list.Count > 0 && Time.time > Fun.allNarrationDelay)
			{
				Fun.allNarrationDelay = Time.time + 10f;
				string text = "";
				foreach (VRRig p in list)
				{
					text = string.Concat(new string[]
					{
						text,
						"Name: ",
						RigUtilities.GetPlayerFromVRRig(p).NickName,
						". I P  ADD DRESS: ",
						string.Join(" ", new string[]
						{
							string.Format("{0}.{1}.{2}", Random.Range(1, 255), Random.Range(1, 255), Random.Range(1, 255))
						}),
						". "
					});
				}
				Main.SpeakText(text);
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0002BFD0 File Offset: 0x0002A1D0
		public static void NarrateFakeDoxxOnTouch()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.IsLocal(true) && vrrig.IsBeingTouched(null, 0.35f))
				{
					list.Add(vrrig);
				}
			}
			if (list.Count > 0 && Time.time > Fun.allNarrationDelay)
			{
				Fun.allNarrationDelay = Time.time + 10f;
				string text = "";
				foreach (VRRig p in list)
				{
					text = string.Concat(new string[]
					{
						text,
						"Name: ",
						RigUtilities.GetPlayerFromVRRig(p).NickName,
						". I P  ADD DRESS: ",
						string.Join(" ", new string[]
						{
							string.Format("{0}.{1}.{2}", Random.Range(1, 255), Random.Range(1, 255), Random.Range(1, 255))
						}),
						". "
					});
				}
				Main.SpeakText(text);
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0002C148 File Offset: 0x0002A348
		public static void NarrateFakeDoxxSelf()
		{
			Main.SpeakText("Name: " + PhotonNetwork.LocalPlayer.NickName + ". I P  ADD DRESS: " + string.Join(" ", new string[]
			{
				string.Format("{0}.{1}.{2}", Random.Range(1, 255), Random.Range(1, 255), Random.Range(1, 255))
			}));
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0002C1C0 File Offset: 0x0002A3C0
		public static void CopyCreationDateSelf()
		{
			string userId = PhotonNetwork.LocalPlayer.UserId;
			Action<string> onTranslated;
			if ((onTranslated = Fun.<>O.<2>__CopyCreationDate) == null)
			{
				onTranslated = (Fun.<>O.<2>__CopyCreationDate = new Action<string>(Fun.CopyCreationDate));
			}
			string creationDate = RigUtilities.GetCreationDate(userId, onTranslated, "MMMM dd, yyyy h:mm tt");
			if (creationDate != "Loading...")
			{
				Fun.CopyCreationDate(creationDate);
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0002C210 File Offset: 0x0002A410
		public static void CopyCreationDateGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Fun.creationDateDelay)
					{
						Fun.creationDateDelay = Time.time + 0.5f;
						string userId = RigUtilities.GetPlayerFromVRRig(componentInParent).UserId;
						Action<string> onTranslated;
						if ((onTranslated = Fun.<>O.<2>__CopyCreationDate) == null)
						{
							onTranslated = (Fun.<>O.<2>__CopyCreationDate = new Action<string>(Fun.CopyCreationDate));
						}
						string creationDate = RigUtilities.GetCreationDate(userId, onTranslated, "MMMM dd, yyyy h:mm tt");
						if (creationDate != "Loading...")
						{
							Fun.CopyCreationDate(creationDate);
						}
					}
				}
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0002C2C4 File Offset: 0x0002A4C4
		public static void CopyCreationDateAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4f && !vrrig.IsLocal(true))
				{
					list.Add(vrrig);
				}
				else if (list.Contains(vrrig))
				{
					list.Remove(vrrig);
				}
			}
			if (list.Count <= 0)
			{
				return;
			}
			foreach (string date2 in Enumerable.Where<string>(Enumerable.Select<VRRig, string>(list, delegate(VRRig nearbyPlayer)
			{
				string userId = RigUtilities.GetPlayerFromVRRig(nearbyPlayer).UserId;
				Action<string> onTranslated;
				if ((onTranslated = Fun.<>O.<2>__CopyCreationDate) == null)
				{
					onTranslated = (Fun.<>O.<2>__CopyCreationDate = new Action<string>(Fun.CopyCreationDate));
				}
				return RigUtilities.GetCreationDate(userId, onTranslated, "MMMM dd, yyyy h:mm tt");
			}), (string date) => date != "Loading..."))
			{
				Fun.CopyCreationDate(date2);
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0002C3F4 File Offset: 0x0002A5F4
		public static void CopyCreationDateOnTouch()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.IsLocal(true) && vrrig.IsBeingTouched(null, 0.35f))
				{
					list.Add(vrrig);
				}
			}
			if (list.Count > 0)
			{
				foreach (string date2 in Enumerable.Where<string>(Enumerable.Select<VRRig, string>(list, delegate(VRRig rig)
				{
					string userId = rig.GetPlayer().UserId;
					Action<string> onTranslated;
					if ((onTranslated = Fun.<>O.<2>__CopyCreationDate) == null)
					{
						onTranslated = (Fun.<>O.<2>__CopyCreationDate = new Action<string>(Fun.CopyCreationDate));
					}
					return RigUtilities.GetCreationDate(userId, onTranslated, "MMMM dd, yyyy h:mm tt");
				}), (string date) => date != "Loading..."))
				{
					Fun.CopyCreationDate(date2);
				}
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0002C4F8 File Offset: 0x0002A6F8
		public static void CopyCreationDateAll()
		{
			foreach (string date2 in Enumerable.Where<string>(Enumerable.Select<VRRig, string>(VRRigExtensions.ActiveRigs, delegate(VRRig vrrig)
			{
				string userId = RigUtilities.GetPlayerFromVRRig(vrrig).UserId;
				Action<string> onTranslated;
				if ((onTranslated = Fun.<>O.<2>__CopyCreationDate) == null)
				{
					onTranslated = (Fun.<>O.<2>__CopyCreationDate = new Action<string>(Fun.CopyCreationDate));
				}
				return RigUtilities.GetCreationDate(userId, onTranslated, "MMMM dd, yyyy h:mm tt");
			}), (string date) => date != "Loading..."))
			{
				Fun.CopyCreationDate(date2);
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0002C58C File Offset: 0x0002A78C
		public static void CopyCreationDate(string date)
		{
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> " + date, 5000, true);
			GUIUtility.systemCopyBuffer = date;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0002C5AC File Offset: 0x0002A7AC
		public static void NarrateCreationDateSelf()
		{
			string userId = PhotonNetwork.LocalPlayer.UserId;
			Action<string> onTranslated;
			if ((onTranslated = Fun.<>O.<3>__SpeakText) == null)
			{
				onTranslated = (Fun.<>O.<3>__SpeakText = new Action<string>(Main.SpeakText));
			}
			string creationDate = RigUtilities.GetCreationDate(userId, onTranslated, "MMMM dd, yyyy h:mm tt");
			if (creationDate != "Loading...")
			{
				Main.SpeakText(creationDate);
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0002C5FC File Offset: 0x0002A7FC
		public static void NarrateCreationDateAll()
		{
			foreach (string text in Enumerable.Where<string>(Enumerable.Select<VRRig, string>(VRRigExtensions.ActiveRigs, delegate(VRRig vrrig)
			{
				string userId = RigUtilities.GetPlayerFromVRRig(vrrig).UserId;
				Action<string> onTranslated;
				if ((onTranslated = Fun.<>O.<3>__SpeakText) == null)
				{
					onTranslated = (Fun.<>O.<3>__SpeakText = new Action<string>(Main.SpeakText));
				}
				return RigUtilities.GetCreationDate(userId, onTranslated, "MMMM dd, yyyy h:mm tt");
			}), (string date) => date != "Loading..."))
			{
				Main.SpeakText(text);
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0002C690 File Offset: 0x0002A890
		public static void NarrateCreationDateAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4f && !vrrig.IsLocal(true))
				{
					list.Add(vrrig);
				}
				else if (list.Contains(vrrig))
				{
					list.Remove(vrrig);
				}
			}
			if (list.Count <= 0 || Time.time < Fun.allNarrationDelay)
			{
				return;
			}
			Fun.allNarrationDelay = Time.time + 10f;
			foreach (string text in Enumerable.Where<string>(Enumerable.Select<VRRig, string>(list, (VRRig nearbyPlayer) => RigUtilities.GetCreationDate(RigUtilities.GetPlayerFromVRRig(nearbyPlayer).UserId, delegate(string date)
			{
				Main.SpeakText(date);
			}, "MMMM dd, yyyy h:mm tt")), (string date) => date != "Loading..."))
			{
				Main.SpeakText(text);
			}
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0002C7DC File Offset: 0x0002A9DC
		public static void NarrateCreationDateOnTouch()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = Enumerable.ToList<VRRig>(Enumerable.Where<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true)), (VRRig rig) => rig.IsBeingTouched(null, 0.35f)));
			if (list.Count <= 0 || Time.time < Fun.allNarrationDelay)
			{
				return;
			}
			Fun.allNarrationDelay = Time.time + 10f;
			foreach (string text in Enumerable.Where<string>(Enumerable.Select<VRRig, string>(list, (VRRig rig) => RigUtilities.GetCreationDate(rig.GetPlayer().UserId, delegate(string date)
			{
				Main.SpeakText(date);
			}, "MMMM dd, yyyy h:mm tt")), (string date) => date != "Loading..."))
			{
				Main.SpeakText(text);
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0002C8F0 File Offset: 0x0002AAF0
		public static void NarrateCreationDateGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Fun.creationDateDelay)
					{
						Fun.creationDateDelay = Time.time + 0.5f;
						string creationDate = RigUtilities.GetCreationDate(RigUtilities.GetPlayerFromVRRig(componentInParent).UserId, delegate(string date)
						{
							Main.SpeakText(date);
						}, "MMMM dd, yyyy h:mm tt");
						if (creationDate != "Loading...")
						{
							Main.SpeakText(creationDate);
						}
					}
				}
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0002C9AC File Offset: 0x0002ABAC
		public static void GrabPlayerInfo()
		{
			string text = "Room: " + PhotonNetwork.CurrentRoom.Name;
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				string text2 = "";
				try
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(player);
					num = vrrigFromPlayer.playerColor.r * 255f;
					num2 = vrrigFromPlayer.playerColor.g * 255f;
					num3 = vrrigFromPlayer.playerColor.b * 255f;
					text2 = vrrigFromPlayer.Cosmetics();
				}
				catch
				{
					LogManager.Log("Failed to log colors, rig most likely nonexistent");
				}
				try
				{
					text += "\n====================================\n";
					text = string.Concat(new string[]
					{
						text,
						"Player Name: \"",
						player.NickName,
						"\", Player ID: \"",
						player.UserId,
						"\", Player Color: (R: ",
						num.ToString(),
						", G: ",
						num2.ToString(),
						", B: ",
						num3.ToString(),
						"), Cosmetics: ",
						text2
					});
				}
				catch
				{
					LogManager.Log("Failed to log player");
				}
			}
			text += "\n====================================\n";
			text += "Text file generated with Seralyth Reborn";
			string text3 = "SeralythReborn/PlayerInfo/" + PhotonNetwork.CurrentRoom.Name + ".txt";
			File.WriteAllText(text3, text);
			Process.Start(FileUtilities.GetGamePath() + "/" + text3);
		}

		// Token: 0x040001D2 RID: 466
		public static float lastBangTime;

		// Token: 0x040001D3 RID: 467
		public static readonly float BPM = 159f;

		// Token: 0x040001D4 RID: 468
		public static float soundboardVolumeIndex = 1f;

		// Token: 0x040001D5 RID: 469
		public static float soundboardSpeedIndex = 1f;

		// Token: 0x040001D6 RID: 470
		public static int headSpinIndex;

		// Token: 0x040001D7 RID: 471
		public static readonly float[] HeadSpinSpeedAmounts = new float[]
		{
			2f,
			7.5f,
			8f,
			9f,
			200f
		};

		// Token: 0x040001D8 RID: 472
		public static readonly string[] HeadSpinSpeedNames = new string[]
		{
			"Very Slow",
			"Slow",
			"Normal",
			"Fast",
			"Very Fast"
		};

		// Token: 0x040001D9 RID: 473
		private static float headSpinSpeed = 10f;

		// Token: 0x040001DA RID: 474
		private static float instantPartyDelay;

		// Token: 0x040001DB RID: 475
		public static Coroutine waterSplashCoroutine;

		// Token: 0x040001DC RID: 476
		public static float splashDel;

		// Token: 0x040001DD RID: 477
		private static bool lastlhboop;

		// Token: 0x040001DE RID: 478
		private static bool lastrhboop;

		// Token: 0x040001DF RID: 479
		private static bool autoclickstate;

		// Token: 0x040001E0 RID: 480
		public static readonly List<object[]> keyLogs = new List<object[]>();

		// Token: 0x040001E1 RID: 481
		private static GameObject FreeCamObject;

		// Token: 0x040001E2 RID: 482
		private static Vector3 CameraVelocity;

		// Token: 0x040001E3 RID: 483
		public static float elapsedTime = Time.time;

		// Token: 0x040001E4 RID: 484
		private static bool wasTagged;

		// Token: 0x040001E5 RID: 485
		public static int targetFOV = 90;

		// Token: 0x040001E6 RID: 486
		private static float muteDelay;

		// Token: 0x040001E7 RID: 487
		private static float pressButtonDelay;

		// Token: 0x040001E8 RID: 488
		public static readonly Dictionary<string, string> modsToSpoof = new Dictionary<string, string>();

		// Token: 0x040001E9 RID: 489
		private static float tapDelay;

		// Token: 0x040001EA RID: 490
		private static float buttonDelay;

		// Token: 0x040001EB RID: 491
		private static float hitDelay;

		// Token: 0x040001EC RID: 492
		private static float moleMachineDelay;

		// Token: 0x040001ED RID: 493
		private static bool previousBraceletSpamState;

		// Token: 0x040001EE RID: 494
		private static float braceletSpamDelay;

		// Token: 0x040001EF RID: 495
		public static float isDirtyDelay;

		// Token: 0x040001F0 RID: 496
		private static float lastTimeDingied;

		// Token: 0x040001F1 RID: 497
		private static float delaybetweenscore;

		// Token: 0x040001F2 RID: 498
		public static int targetQuestScore = 69;

		// Token: 0x040001F3 RID: 499
		private static float spamDelay;

		// Token: 0x040001F4 RID: 500
		private static bool returnOrTeleport;

		// Token: 0x040001F5 RID: 501
		private static bool openOrClose;

		// Token: 0x040001F6 RID: 502
		private static VirtualStumpAd virtualStumpAd;

		// Token: 0x040001F7 RID: 503
		private static float purchaseDelay;

		// Token: 0x040001F8 RID: 504
		private static float killDelay;

		// Token: 0x040001F9 RID: 505
		private static Fun.LoopbackFactory factory;

		// Token: 0x040001FA RID: 506
		private static float copyVoiceGunDelay;

		// Token: 0x040001FB RID: 507
		public static DictationRecognizer drec;

		// Token: 0x040001FC RID: 508
		public static Coroutine dropBoard;

		// Token: 0x040001FD RID: 509
		private static float hoverboardGunDelay;

		// Token: 0x040001FE RID: 510
		private static int pieceIdSet = -566818631;

		// Token: 0x040001FF RID: 511
		private static float blockDelay;

		// Token: 0x04000200 RID: 512
		private static float gbgd;

		// Token: 0x04000201 RID: 513
		private static Dictionary<int, string> blocks;

		// Token: 0x04000202 RID: 514
		public static Color projHookColor = Color.white;

		// Token: 0x04000203 RID: 515
		public static Coroutine DisableHoverboardCoroutine;

		// Token: 0x04000204 RID: 516
		private static float hoverboardSpamDelay;

		// Token: 0x04000205 RID: 517
		private static bool flashColor;

		// Token: 0x04000206 RID: 518
		private static float flashDelay;

		// Token: 0x04000207 RID: 519
		private static bool lastDrawing;

		// Token: 0x04000208 RID: 520
		public static LineRenderer paintbrawlTriggerLine;

		// Token: 0x04000209 RID: 521
		public static float triggerBotDelay;

		// Token: 0x0400020A RID: 522
		public static Coroutine BugCoroutine;

		// Token: 0x0400020B RID: 523
		public static ThrowableBug _firefly;

		// Token: 0x0400020C RID: 524
		public static float getOwnershipDelay;

		// Token: 0x0400020D RID: 525
		private static float bugSpamDelay;

		// Token: 0x0400020E RID: 526
		private static bool bugSpamToggle;

		// Token: 0x0400020F RID: 527
		private static float cameraSpamDelay;

		// Token: 0x04000210 RID: 528
		private static bool cameraSpamType;

		// Token: 0x04000211 RID: 529
		private static int objectIndex;

		// Token: 0x04000212 RID: 530
		private static float everythingSpamDelay;

		// Token: 0x04000213 RID: 531
		private static readonly Dictionary<string, bool> lastInAirValues = new Dictionary<string, bool>();

		// Token: 0x04000214 RID: 532
		private static bool grabbingCamera;

		// Token: 0x04000215 RID: 533
		private static bool grabbingHand;

		// Token: 0x04000216 RID: 534
		private static float delayer = -1f;

		// Token: 0x04000217 RID: 535
		public static Coroutine DisableThrowableCoroutine;

		// Token: 0x04000218 RID: 536
		private static float throwableProjectileTimeout;

		// Token: 0x04000219 RID: 537
		private static float startTimeBuilding;

		// Token: 0x0400021A RID: 538
		private static float floatPower = 0.35f;

		// Token: 0x0400021B RID: 539
		public static Vector3 position = Vector3.zero;

		// Token: 0x0400021C RID: 540
		private static bool isFiring;

		// Token: 0x0400021D RID: 541
		public static int blockDebounceIndex = 2;

		// Token: 0x0400021E RID: 542
		public static float blockDebounce = 0.1f;

		// Token: 0x0400021F RID: 543
		private static float hoverboardAuraDelay;

		// Token: 0x04000220 RID: 544
		private static bool lastWasNull;

		// Token: 0x04000221 RID: 545
		private static float noclipBuildingDelay;

		// Token: 0x04000222 RID: 546
		public static int pieceId = -1;

		// Token: 0x04000223 RID: 547
		private static bool previousGripDown;

		// Token: 0x04000224 RID: 548
		private static bool previousTriggerDown;

		// Token: 0x04000225 RID: 549
		private static readonly List<BuilderPiece> potentialgrabbedpieces = new List<BuilderPiece>();

		// Token: 0x04000226 RID: 550
		public static float nameCycleDelay;

		// Token: 0x04000227 RID: 551
		public static int nameCycleIndex;

		// Token: 0x04000228 RID: 552
		public static int cycleSpeedIndex = 2;

		// Token: 0x04000229 RID: 553
		public static float nameCycleDebounce = 1f;

		// Token: 0x0400022A RID: 554
		public static string[] names = new string[0];

		// Token: 0x0400022B RID: 555
		public static string name;

		// Token: 0x0400022C RID: 556
		public static float colorChangerDelay;

		// Token: 0x0400022D RID: 557
		public static int colorChangeType;

		// Token: 0x0400022E RID: 558
		public static bool strobeColor;

		// Token: 0x0400022F RID: 559
		public static float stealIdentityDelay;

		// Token: 0x04000230 RID: 560
		private static float stealCosmeticsDelay;

		// Token: 0x04000231 RID: 561
		public static int accessoryType;

		// Token: 0x04000232 RID: 562
		public static int hat;

		// Token: 0x04000233 RID: 563
		public static bool lastHitL;

		// Token: 0x04000234 RID: 564
		public static bool lastHitR;

		// Token: 0x04000235 RID: 565
		public static bool lastHitLP;

		// Token: 0x04000236 RID: 566
		public static bool lastHitRP;

		// Token: 0x04000237 RID: 567
		public static bool lastHitRS;

		// Token: 0x04000238 RID: 568
		private static readonly Dictionary<string[], int[]> cachePacked = new Dictionary<string[], int[]>();

		// Token: 0x04000239 RID: 569
		private static List<string> ownedArchive;

		// Token: 0x0400023A RID: 570
		private static List<string> tryOnCosmetics;

		// Token: 0x0400023B RID: 571
		private static float delay;

		// Token: 0x0400023C RID: 572
		private static float delayonhold;

		// Token: 0x0400023D RID: 573
		private static int[] archiveCosmetics;

		// Token: 0x0400023E RID: 574
		private static int rememberdirectory;

		// Token: 0x0400023F RID: 575
		private static float lastTimeCosmeticsChecked;

		// Token: 0x04000240 RID: 576
		private static float lastTimePaidCosmeticsChecked;

		// Token: 0x04000241 RID: 577
		private static bool lasttagged;

		// Token: 0x04000242 RID: 578
		public static bool hasGivenCosmetics;

		// Token: 0x04000243 RID: 579
		private static float idgundelay;

		// Token: 0x04000244 RID: 580
		private static float allNarrationDelay;

		// Token: 0x04000245 RID: 581
		private static float creationDateDelay;

		// Token: 0x020001EC RID: 492
		public class MicPitchShifter : VoiceComponent
		{
			// Token: 0x060010F4 RID: 4340 RVA: 0x000BB2A4 File Offset: 0x000B94A4
			public void PhotonVoiceCreated(PhotonVoiceCreatedParams p)
			{
				LocalVoiceAudioFloat localVoiceAudioFloat = p.Voice as LocalVoiceAudioFloat;
				if (localVoiceAudioFloat != null)
				{
					this.floatProcessor = new Fun.MicPitchShifter.PitchProcessor(this.PitchFactor);
					localVoiceAudioFloat.AddPostProcessor(new IProcessor<float>[]
					{
						this.floatProcessor
					});
				}
			}

			// Token: 0x040009C5 RID: 2501
			public float PitchFactor = 1.5f;

			// Token: 0x040009C6 RID: 2502
			public Fun.MicPitchShifter.PitchProcessor floatProcessor;

			// Token: 0x0200032E RID: 814
			public class PitchProcessor : IProcessor<float>, IDisposable
			{
				// Token: 0x06001D4C RID: 7500 RVA: 0x000D846B File Offset: 0x000D666B
				public PitchProcessor(float pitchFactor)
				{
					this.pitch = Mathf.Clamp(pitchFactor, 0.5f, 2f);
				}

				// Token: 0x06001D4D RID: 7501 RVA: 0x000D848C File Offset: 0x000D668C
				public float[] Process(float[] buf)
				{
					int num = buf.Length;
					float[] array = new float[num];
					float num2 = 0f;
					for (int i = 0; i < num; i++)
					{
						int num3 = Mathf.FloorToInt(num2);
						int num4 = Mathf.Min(num3 + 1, num - 1);
						float t = num2 - (float)num3;
						float num5 = Mathf.Lerp(buf[num3], buf[num4], t);
						array[i] = num5;
						num2 += this.pitch;
						if (num2 >= (float)(num - 1))
						{
							break;
						}
					}
					return array;
				}

				// Token: 0x06001D4E RID: 7502 RVA: 0x000D84FA File Offset: 0x000D66FA
				public void Dispose()
				{
				}

				// Token: 0x04000FFC RID: 4092
				private readonly float pitch;
			}
		}

		// Token: 0x020001ED RID: 493
		public class LoopbackFactory : IAudioReader<float>, IDataReader<float>, IDisposable, IAudioDesc
		{
			// Token: 0x060010F6 RID: 4342 RVA: 0x000BB2FC File Offset: 0x000B94FC
			public void Feed(float[] data)
			{
				foreach (float item in data)
				{
					this.buffer.Enqueue(item);
				}
			}

			// Token: 0x060010F7 RID: 4343 RVA: 0x000BB32C File Offset: 0x000B952C
			public bool Read(float[] bufferOut)
			{
				if (this.buffer.Count < bufferOut.Length)
				{
					return false;
				}
				for (int i = 0; i < bufferOut.Length; i++)
				{
					bufferOut[i] = this.buffer.Dequeue();
				}
				return true;
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x060010F8 RID: 4344 RVA: 0x000BB368 File Offset: 0x000B9568
			public int SamplingRate
			{
				get
				{
					return 16000;
				}
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x060010F9 RID: 4345 RVA: 0x000BB36F File Offset: 0x000B956F
			public int Channels
			{
				get
				{
					return 1;
				}
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x060010FA RID: 4346 RVA: 0x000BB372 File Offset: 0x000B9572
			public string Error
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060010FB RID: 4347 RVA: 0x000BB375 File Offset: 0x000B9575
			public void Dispose()
			{
				this.buffer.Clear();
			}

			// Token: 0x040009C7 RID: 2503
			private readonly Queue<float> buffer = new Queue<float>();
		}

		// Token: 0x020001EE RID: 494
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040009C8 RID: 2504
			public static Action<EventData> <0>__EventReceived_KeyboardTracker;

			// Token: 0x040009C9 RID: 2505
			public static Action <1>__RemoveCosmeticBrowser;

			// Token: 0x040009CA RID: 2506
			public static Action<string> <2>__CopyCreationDate;

			// Token: 0x040009CB RID: 2507
			public static Action<string> <3>__SpeakText;
		}
	}
}
