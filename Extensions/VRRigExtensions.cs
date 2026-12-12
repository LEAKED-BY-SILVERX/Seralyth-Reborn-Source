using System;
using System.Collections.Generic;
using System.Linq;
using GorillaGameModes;
using GorillaTagScripts;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Menu;
using SeralythReborn.Mods;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Extensions
{
	// Token: 0x0200011E RID: 286
	public static class VRRigExtensions
	{
		// Token: 0x06000E5A RID: 3674 RVA: 0x000B28C2 File Offset: 0x000B0AC2
		public static bool IsLocal(this VRRig rig, bool ghostRig = true)
		{
			return rig != null && (rig.isLocal || (Main.GhostRig != null && rig == Main.GhostRig));
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x000B28F3 File Offset: 0x000B0AF3
		public static bool IsLeftHandGrabbable(this VRRig rig)
		{
			return rig != null && rig.leftHandLink.CanBeGrabbed();
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x000B290B File Offset: 0x000B0B0B
		public static bool IsRightHandGrabbable(this VRRig rig)
		{
			return rig != null && rig.rightHandLink.CanBeGrabbed();
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x000B2923 File Offset: 0x000B0B23
		public static bool IsHoldingLeftIndex(this VRRig rig)
		{
			return rig != null && rig.leftIndex.calcT > 0.8f;
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x000B2942 File Offset: 0x000B0B42
		public static bool IsHoldingRightIndex(this VRRig rig)
		{
			return rig != null && rig.rightIndex.calcT > 0.8f;
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x000B2961 File Offset: 0x000B0B61
		public static bool IsHoldingLeftGrip(this VRRig rig)
		{
			return rig != null && rig.leftMiddle.calcT > 0.8f;
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x000B2980 File Offset: 0x000B0B80
		public static bool IsHoldingRightGrip(this VRRig rig)
		{
			return rig != null && rig.rightMiddle.calcT > 0.8f;
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x000B29A0 File Offset: 0x000B0BA0
		public static float GetRecorderLoudness(this VRRig rig)
		{
			GorillaSpeakerLoudness component = rig.GetComponent<GorillaSpeakerLoudness>();
			if (component != null)
			{
				return component.Loudness * 3f;
			}
			return 0f;
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x000B29D0 File Offset: 0x000B0BD0
		public static bool IsBeingTouched(this VRRig rig, VRRig otherRig = null, float distance = 0.35f)
		{
			if (rig == null)
			{
				return false;
			}
			VRRig vrrig = otherRig ?? VRRig.LocalRig;
			return rig.Distance(vrrig.leftHand.rigTarget.position) <= distance || rig.Distance(vrrig.rightHand.rigTarget.position) <= distance;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x000B2A2C File Offset: 0x000B0C2C
		public static bool IsNear(this VRRig rig, VRRig otherRig = null, float distance = 3f)
		{
			if (rig == null)
			{
				return false;
			}
			VRRig vrrig = otherRig ?? VRRig.LocalRig;
			return rig.Distance(vrrig.transform.position) <= distance;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x000B2A68 File Offset: 0x000B0C68
		public static bool IsTouchingMe(this VRRig rig, float distance = 0.35f)
		{
			return !(rig == null) && (rig.Distance(VRRig.LocalRig.leftHand.rigTarget.position) <= distance || rig.Distance(VRRig.LocalRig.rightHand.rigTarget.position) <= distance);
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x000B2AC0 File Offset: 0x000B0CC0
		public static bool IsTagged(this VRRig rig)
		{
			if (rig == null)
			{
				return false;
			}
			List<NetPlayer> list = GameModeUtilities.InfectedList();
			NetPlayer player = rig.GetPlayer();
			return list.Contains(player);
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x000B2AEA File Offset: 0x000B0CEA
		public static bool IsSteam(this VRRig rig)
		{
			return rig.GetPlatform() != "Standalone";
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x000B2AFC File Offset: 0x000B0CFC
		public static bool IsKIDRestricted(this VRRig rig)
		{
			return !rig.IsMicEnabled && rig.GetName().ToLower().StartsWith("gorilla");
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x000B2B20 File Offset: 0x000B0D20
		public static string GetPlatform(this VRRig rig)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			string text = rig.Cosmetics();
			if (text.Contains("S. FIRST LOGIN"))
			{
				num++;
			}
			if (text.Contains("FIRST LOGIN") || rig.GetPhotonPlayer().CustomProperties.Count >= 2)
			{
				num2++;
			}
			if (rig.currentRankedSubTierPC > 0)
			{
				num2++;
			}
			else if (rig.currentRankedSubTierQuest > 0)
			{
				num3++;
			}
			if (num > num2 && num > num3)
			{
				return "Steam";
			}
			if (num2 > num && num2 > num3)
			{
				return "PC";
			}
			if (num3 > num)
			{
				return "Standalone";
			}
			return "Standalone";
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x000B2BB8 File Offset: 0x000B0DB8
		public static string GetCreationDate(this VRRig rig, Action<string> onTranslated = null, string format = "MMMM dd, yyyy h:mm tt")
		{
			return RigUtilities.GetCreationDate(rig.Creator.UserId, onTranslated, format);
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x000B2BCC File Offset: 0x000B0DCC
		public static Color GetColor(this VRRig rig)
		{
			if (Buttons.GetIndex("Follow Player Colors").enabled)
			{
				return rig.playerColor;
			}
			if (rig.bodyRenderer.cosmeticBodyType == GorillaBodyType.Skeleton)
			{
				return Color.green;
			}
			int setMatIndex = rig.setMatIndex;
			switch (setMatIndex)
			{
			case 1:
				return Color.red;
			case 2:
				break;
			case 3:
			case 7:
				return Color.blue;
			case 4:
			case 5:
			case 6:
				goto IL_90;
			default:
				if (setMatIndex != 11)
				{
					if (setMatIndex != 12)
					{
						goto IL_90;
					}
					return Color.green;
				}
				break;
			}
			return new Color32(byte.MaxValue, 128, 0, byte.MaxValue);
			IL_90:
			return rig.playerColor;
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x000B2C6F File Offset: 0x000B0E6F
		public static bool Active(this VRRig rig)
		{
			return rig != null && VRRigExtensions.ActiveRigs.Contains(rig);
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x000B2C87 File Offset: 0x000B0E87
		public static float Distance(this VRRig rig, Vector3 position)
		{
			return Vector3.Distance(rig.transform.position, position);
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x000B2C9A File Offset: 0x000B0E9A
		public static float Distance(this VRRig rig, VRRig otherRig)
		{
			return rig.Distance(otherRig.transform.position);
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x000B2CAD File Offset: 0x000B0EAD
		public static float Distance(this VRRig rig)
		{
			return rig.Distance(GorillaTagger.Instance.bodyCollider.transform.position);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x000B2CCC File Offset: 0x000B0ECC
		public static VRRig GetClosest(this VRRig rig)
		{
			return Enumerable.FirstOrDefault<VRRig>(Enumerable.OrderBy<VRRig, float>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig targetRig) => targetRig != null && targetRig != rig), new Func<VRRig, float>(rig.Distance)));
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x000B2D18 File Offset: 0x000B0F18
		public static int GetPing(this VRRig rig)
		{
			int result;
			if (!Main.playerPing.TryGetValue(rig, out result))
			{
				return PhotonNetwork.GetPing();
			}
			return result;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x000B2D3C File Offset: 0x000B0F3C
		public static int GetTruePing(this VRRig rig)
		{
			return (int)Math.Clamp(Math.Round(Math.Abs((rig.velocityHistoryList[0].time - PhotonNetwork.Time) * 1000.0)), 0.0, 2147483647.0);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x000B2D8C File Offset: 0x000B0F8C
		public static string GetName(this VRRig rig)
		{
			NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(rig);
			return ((playerFromVRRig != null) ? playerFromVRRig.NickName : null) ?? string.Empty;
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x000B2DA9 File Offset: 0x000B0FA9
		public static NetPlayer GetPlayer(this VRRig rig)
		{
			return RigUtilities.GetPlayerFromVRRig(rig);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x000B2DB1 File Offset: 0x000B0FB1
		public static Player GetPhotonPlayer(this VRRig rig)
		{
			return RigUtilities.NetPlayerToPlayer(RigUtilities.GetPlayerFromVRRig(rig));
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000B2DBE File Offset: 0x000B0FBE
		public static NetworkView GetNetView(this VRRig rig)
		{
			return rig.netView;
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x000B2DC6 File Offset: 0x000B0FC6
		public static PhotonView GetPhotonView(this VRRig rig)
		{
			return rig.netView.GetView;
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x000B2DD3 File Offset: 0x000B0FD3
		public static ProjectileWeapon GetSlingshot(this VRRig rig)
		{
			return rig.projectileWeapon;
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x000B2DDC File Offset: 0x000B0FDC
		public static float[] GetSpeed(this VRRig rig)
		{
			NetPlayer player = rig.GetPlayer();
			GameModeType gameModeType = GorillaGameManager.instance.GameType();
			if (gameModeType != GameModeType.Infection && gameModeType != GameModeType.FreezeTag && gameModeType - GameModeType.PropHunt > 1)
			{
				return new float[]
				{
					6.5f,
					1.1f
				};
			}
			GorillaTagManager gorillaTagManager = (GorillaTagManager)GorillaGameManager.instance;
			if (!gorillaTagManager.isCurrentlyTag)
			{
				if (!gorillaTagManager.currentInfected.Contains(player))
				{
					return new float[]
					{
						gorillaTagManager.InterpolatedNoobJumpSpeed(gorillaTagManager.currentInfected.Count),
						gorillaTagManager.InterpolatedNoobJumpMultiplier(gorillaTagManager.currentInfected.Count)
					};
				}
				return new float[]
				{
					gorillaTagManager.InterpolatedInfectedJumpSpeed(gorillaTagManager.currentInfected.Count),
					gorillaTagManager.InterpolatedInfectedJumpMultiplier(gorillaTagManager.currentInfected.Count)
				};
			}
			else
			{
				if (player != gorillaTagManager.currentIt)
				{
					return new float[]
					{
						gorillaTagManager.slowJumpLimit,
						gorillaTagManager.slowJumpMultiplier
					};
				}
				return new float[]
				{
					gorillaTagManager.fastJumpLimit,
					gorillaTagManager.fastJumpMultiplier
				};
			}
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x000B2EDD File Offset: 0x000B10DD
		public static float GetMaxSpeed(this VRRig rig)
		{
			return rig.GetSpeed()[0];
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x000B2EE7 File Offset: 0x000B10E7
		public static float GetSpeedMultiplier(this VRRig rig)
		{
			return rig.GetSpeed()[1];
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x000B2EF1 File Offset: 0x000B10F1
		public static string Cosmetics(this VRRig rig)
		{
			return rig._playerOwnedCosmetics.Concat();
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x000B2EFE File Offset: 0x000B10FE
		public static bool IsVIMSubscriber(this VRRig rig)
		{
			return SubscriptionManager.Instance.subData[rig.GetPlayer()].active;
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000B2F1C File Offset: 0x000B111C
		public static List<VRRig> ActiveRigs
		{
			get
			{
				int frameCount = Time.frameCount;
				if (frameCount == VRRigExtensions._lastFrame)
				{
					return VRRigExtensions._rigs;
				}
				object @lock = VRRigExtensions._lock;
				lock (@lock)
				{
					if (frameCount == VRRigExtensions._lastFrame)
					{
						return VRRigExtensions._rigs;
					}
					VRRigExtensions._lastFrame = frameCount;
					VRRigExtensions._rigs.Clear();
					foreach (VRRig vrrig in VRRigCache.ActiveRigs)
					{
						if (vrrig != null && !Settings.Blocked.Contains(vrrig))
						{
							VRRigExtensions._rigs.Add(vrrig);
						}
					}
				}
				return VRRigExtensions._rigs;
			}
		}

		// Token: 0x040007B7 RID: 1975
		private static readonly List<VRRig> _rigs = new List<VRRig>();

		// Token: 0x040007B8 RID: 1976
		private static int _lastFrame = -1;

		// Token: 0x040007B9 RID: 1977
		private static readonly object _lock = new object();
	}
}
