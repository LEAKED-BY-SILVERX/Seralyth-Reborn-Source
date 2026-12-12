using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using GorillaGameModes;
using GorillaLocomotion;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x0200009D RID: 157
	public static class Advantages
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x00012CA0 File Offset: 0x00010EA0
		public static void TagSelf()
		{
			if (PhotonNetwork.IsMasterClient)
			{
				GameModeUtilities.AddInfected(PhotonNetwork.LocalPlayer);
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> You have been tagged.", -1, true);
				Advantages.<TagSelf>g__TurnOff|1_0();
				return;
			}
			if (GameModeUtilities.InfectedList().Contains(PhotonNetwork.LocalPlayer))
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> You have been tagged.", -1, true);
				VRRig.LocalRig.enabled = true;
				Advantages.<TagSelf>g__TurnOff|1_0();
				if (Advantages.instantTag)
				{
					SerializePatch.OverrideSerialization = null;
					return;
				}
			}
			else
			{
				VRRig rig = Enumerable.FirstOrDefault<VRRig>(Enumerable.OrderBy<VRRig, float>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig r) => !r.IsLocal(true) && r.IsTagged()), (VRRig r) => r.Distance(VRRig.LocalRig) + r.LatestVelocity().magnitude));
				if (Advantages.instantTag)
				{
					SerializePatch.OverrideSerialization = delegate()
					{
						if (VRRig.LocalRig.IsTagged())
						{
							return true;
						}
						Main.MassSerialize(true, new PhotonView[]
						{
							VRRig.LocalRig.GetPhotonView()
						}, 0, 0f);
						Vector3 position = VRRig.LocalRig.transform.position;
						VRRig.LocalRig.transform.position = rig.rightHandTransform.transform.position;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								PhotonNetwork.MasterClient.ActorNumber,
								rig.GetPlayer().ActorNumber
							}
						}, 0, 0f);
						Main.RPCProtection();
						VRRig.LocalRig.transform.position = position;
						return false;
					};
					return;
				}
				if (!rig.IsTagged())
				{
					return;
				}
				VRRig.LocalRig.enabled = false;
				if (rig != null)
				{
					VRRig.LocalRig.transform.position = rig.rightHandTransform.position;
				}
				if (!Buttons.GetIndex("Obnoxious Tag").enabled)
				{
					return;
				}
				Quaternion rotation = Quaternion.Euler(new Vector3(0f, (float)Random.Range(0, 360), 0f));
				VRRig.LocalRig.transform.rotation = rotation;
				VRRig.LocalRig.head.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
				VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + RandomUtilities.RandomVector3(1f);
				VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + RandomUtilities.RandomVector3(1f);
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00012EEF File Offset: 0x000110EF
		public static void UntagSelf()
		{
			if (NetworkSystem.Instance.IsMasterClient)
			{
				GameModeUtilities.RemoveInfected(PhotonNetwork.LocalPlayer);
			}
			else if (!NetworkSystem.Instance.IsMasterClient)
			{
				Important.Reconnect();
				Advantages.NoTagOnJoin();
			}
			GTPlayer.Instance.disableMovement = false;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00012F30 File Offset: 0x00011130
		public static void AntiTag()
		{
			if (NetworkSystem.Instance.InRoom)
			{
				if (PhotonNetwork.IsMasterClient)
				{
					if (!ReportTagPatch.invinciblePlayers.Contains(NetworkSystem.Instance.LocalPlayer))
					{
						ReportTagPatch.invinciblePlayers.Add(NetworkSystem.Instance.LocalPlayer);
						return;
					}
				}
				else if (VRRig.LocalRig.IsTagged())
				{
					Advantages.UntagSelf();
					return;
				}
			}
			else
			{
				Advantages.TagOnJoin();
				ReportTagPatch.invinciblePlayers.Clear();
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00012F9C File Offset: 0x0001119C
		public static void DisableAntiTag()
		{
			if (NetworkSystem.Instance.InRoom)
			{
				if (PhotonNetwork.IsMasterClient && ReportTagPatch.invinciblePlayers.Contains(NetworkSystem.Instance.LocalPlayer))
				{
					ReportTagPatch.invinciblePlayers.Remove(NetworkSystem.Instance.LocalPlayer);
				}
				Advantages.NoTagOnJoin();
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00012FEC File Offset: 0x000111EC
		public static void UntagAll()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				GameModeUtilities.RemoveInfected(playerList[i]);
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00013034 File Offset: 0x00011234
		public static void SpamTagSelf()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			if (Time.time <= Advantages.spamTagDelay)
			{
				return;
			}
			Advantages.spamTagDelay = Time.time + 0.1f;
			if (GameModeUtilities.InfectedList().Contains(PhotonNetwork.LocalPlayer))
			{
				GameModeUtilities.RemoveInfected(PhotonNetwork.LocalPlayer);
				return;
			}
			GameModeUtilities.AddInfected(PhotonNetwork.LocalPlayer);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000130AC File Offset: 0x000112AC
		public static void SpamTagGun()
		{
			if (!Main.GetGunInput(false))
			{
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
				return;
			}
			RaycastHit item = Main.RenderGun(null).Item1;
			if (Main.gunLocked && Main.lockTarget != null)
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				}
				else if (Time.time > Advantages.spamTagDelay)
				{
					Advantages.spamTagDelay = Time.time + 0.1f;
					if (GameModeUtilities.InfectedList().Contains(Main.lockTarget.GetPlayer()))
					{
						GameModeUtilities.RemoveInfected(Main.lockTarget.GetPlayer());
					}
					else
					{
						GameModeUtilities.AddInfected(Main.lockTarget.GetPlayer());
					}
				}
			}
			if (!Main.GetGunInput(true))
			{
				return;
			}
			VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
			if (!componentInParent || componentInParent.IsLocal(true))
			{
				return;
			}
			if (!PhotonNetwork.IsMasterClient)
			{
				return;
			}
			Main.gunLocked = true;
			Main.lockTarget = componentInParent;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x000131A4 File Offset: 0x000113A4
		public static void SpamTagAll()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			if (Time.time <= Advantages.spamTagDelay)
			{
				return;
			}
			Advantages.spamTagDelay = Time.time + 0.1f;
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				if (GameModeUtilities.InfectedList().Contains(player))
				{
					GameModeUtilities.AddInfected(player);
				}
				else
				{
					GameModeUtilities.RemoveInfected(player);
				}
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0001322C File Offset: 0x0001142C
		public static void TagLagGun()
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
							if (Main.lockTarget != null)
							{
								ReportTagPatch.blacklistedPlayers.Remove(Main.lockTarget.GetPlayer());
							}
							Main.gunLocked = true;
							Main.lockTarget = componentInParent;
							ReportTagPatch.blacklistedPlayers.Add(RigUtilities.GetPlayerFromVRRig(componentInParent));
							return;
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				ReportTagPatch.blacklistedPlayers.Remove(Main.lockTarget.GetPlayer());
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000132F8 File Offset: 0x000114F8
		public static void GiveTagLagGun()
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
							if (Main.lockTarget != null)
							{
								ReportTagPatch.invinciblePlayers.Remove(Main.lockTarget.GetPlayer());
							}
							Main.gunLocked = true;
							Main.lockTarget = componentInParent;
							ReportTagPatch.invinciblePlayers.Add(RigUtilities.GetPlayerFromVRRig(componentInParent));
							return;
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				ReportTagPatch.invinciblePlayers.Remove(Main.lockTarget.GetPlayer());
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x000133C4 File Offset: 0x000115C4
		public static void SetTagCooldown(float value)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a room.", -1, true);
				return;
			}
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			((GorillaTagManager)GorillaGameManager.instance).tagCoolDown = value;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00013413 File Offset: 0x00011613
		public static void ApplyTagAuraRange(int index)
		{
			Advantages.tagAuraIndex = index;
			Advantages.tagAuraDistance = Advantages.TagAuraRangeDistances[index];
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00013427 File Offset: 0x00011627
		public static void ApplyTagReachDistance(int index)
		{
			Advantages.tagRangeIndex = index;
			Advantages.tagReachDistance = Advantages.TagReachDistances[index];
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0001343C File Offset: 0x0001163C
		public static void TagAura()
		{
			Color color = Color.red;
			foreach (VRRig rig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => VRRig.LocalRig.IsTagged() && !vrrig.IsTagged() && !GTPlayer.Instance.disableMovement && vrrig.Distance(VRRig.LocalRig) < Advantages.tagAuraDistance))
			{
				color = Color.green;
				Advantages.ReportTag(rig);
			}
			if (Buttons.GetIndex("Visualize Tag Aura").enabled)
			{
				Visuals.Visualize(PrimitiveType.Cylinder, VRRig.LocalRig.bodyTransform.position, Quaternion.identity, new Vector3(Advantages.tagAuraDistance, 0.01f, Advantages.tagAuraDistance), Buttons.GetIndex("Prettier Visualize").enabled ? color : Main.backgroundColor.GetCurrentColor(0f), new long?(-20170121181L), 0.1f, 0f);
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00013530 File Offset: 0x00011730
		public static void GripTagAura()
		{
			if (Main.rightGrab)
			{
				Advantages.TagAura();
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00013540 File Offset: 0x00011740
		public static void TagAuraPlayer(VRRig giving)
		{
			IEnumerable<VRRig> activeRigs = VRRigExtensions.ActiveRigs;
			Func<VRRig, <>f__AnonymousType8<VRRig, float>> <>9__0;
			var func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = ((VRRig vrrig) => new
				{
					vrrig = vrrig,
					distance = Vector3.Distance(vrrig.headMesh.transform.position, giving.transform.position)
				}));
			}
			var enumerable = Enumerable.Select(activeRigs, func);
			Func<<>f__AnonymousType8<VRRig, float>, bool> <>9__1;
			var func2;
			if ((func2 = <>9__1) == null)
			{
				func2 = (<>9__1 = (<>h__TransparentIdentifier0 => giving.IsTagged() && !<>h__TransparentIdentifier0.vrrig.IsTagged() && !GTPlayer.Instance.disableMovement && <>h__TransparentIdentifier0.distance < Advantages.tagAuraDistance && !VRRig.LocalRig.IsLocal(true) && VRRig.LocalRig.IsTagged()));
			}
			foreach (VRRig p in Enumerable.Select(Enumerable.Where(enumerable, func2), <>h__TransparentIdentifier0 => <>h__TransparentIdentifier0.vrrig))
			{
				Advantages.TagPlayer(RigUtilities.GetPlayerFromVRRig(p));
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00013608 File Offset: 0x00011808
		public static void TagAuraGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Advantages.TagAuraPlayer(Main.lockTarget);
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

		// Token: 0x060002C1 RID: 705 RVA: 0x00013690 File Offset: 0x00011890
		public static void TagAuraAll()
		{
			foreach (VRRig giving in VRRigExtensions.ActiveRigs)
			{
				Advantages.TagAuraPlayer(giving);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x000136E0 File Offset: 0x000118E0
		public static void TagReach()
		{
			if (!VRRig.LocalRig.IsTagged())
			{
				return;
			}
			GorillaTagger.Instance.maxTagDistance = float.MaxValue;
			GorillaTagger.Instance.tagRadiusOverride = new float?(Advantages.tagReachDistance);
			GorillaTagger.Instance.tagRadiusOverrideFrame = Time.frameCount + 16;
			if (Buttons.GetIndex("Visualize Tag Reach").enabled)
			{
				Visuals.Visualize(PrimitiveType.Sphere, GorillaTagger.Instance.leftHandTransform.position, Quaternion.identity, new Vector3(Advantages.tagReachDistance, 0.01f, Advantages.tagReachDistance), Main.backgroundColor.GetCurrentColor(0f), new long?(-149286L), 0.1f, 0f);
				Visuals.Visualize(PrimitiveType.Sphere, GorillaTagger.Instance.rightHandTransform.position, Quaternion.identity, new Vector3(Advantages.tagReachDistance, 0.01f, Advantages.tagReachDistance), Main.backgroundColor.GetCurrentColor(0f), new long?(-149285L), 0.1f, 0f);
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x000137E7 File Offset: 0x000119E7
		public static bool ValidateTag(VRRig Rig)
		{
			return Vector3.Distance(Main.ServerSyncPos, Rig.transform.position) < 6f;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00013808 File Offset: 0x00011A08
		public static void TagGun()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Advantages.instantTag)
			{
				Advantages.InstantTagGun();
				return;
			}
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (!Main.lockTarget.IsTagged())
					{
						VRRig.LocalRig.enabled = false;
						if (!Buttons.GetIndex("Obnoxious Tag").enabled)
						{
							VRRig.LocalRig.transform.position = Main.lockTarget.transform.position - new Vector3(0f, 3f, 0f);
						}
						else
						{
							Vector3 position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
							VRRig.LocalRig.transform.position = position;
							VRRig.LocalRig.head.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							VRRig.LocalRig.leftHand.rigTarget.transform.position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
							VRRig.LocalRig.rightHand.rigTarget.transform.position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
							VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							VRRig.LocalRig.leftIndex.calcT = 0f;
							VRRig.LocalRig.leftMiddle.calcT = 0f;
							VRRig.LocalRig.leftThumb.calcT = 0f;
							VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
							VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
							VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
							VRRig.LocalRig.rightIndex.calcT = 0f;
							VRRig.LocalRig.rightMiddle.calcT = 0f;
							VRRig.LocalRig.rightThumb.calcT = 0f;
							VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
							VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
							VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
						}
						if (Advantages.ValidateTag(Main.lockTarget))
						{
							Advantages.ReportTag(Main.lockTarget);
						}
					}
					else
					{
						Main.gunLocked = false;
						VRRig.LocalRig.enabled = true;
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (PhotonNetwork.IsMasterClient)
						{
							GameModeUtilities.AddInfected(RigUtilities.GetPlayerFromVRRig(componentInParent));
							return;
						}
						if (!VRRig.LocalRig.IsTagged())
						{
							return;
						}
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

		// Token: 0x060002C5 RID: 709 RVA: 0x00013B5F File Offset: 0x00011D5F
		public static void ReportTag(VRRig rig)
		{
			if (Time.time > Advantages.reportTagDelay)
			{
				Advantages.reportTagDelay = Time.time + 0.1f;
				GameMode.ReportTag(rig.GetPlayer());
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00013B88 File Offset: 0x00011D88
		public static void TagPlayer(NetPlayer player)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (PhotonNetwork.IsMasterClient)
			{
				GameModeUtilities.AddInfected(player);
				return;
			}
			if (!VRRig.LocalRig.IsTagged())
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be tagged.", -1, true);
				Advantages.<TagPlayer>g__TurnOff|33_0();
				return;
			}
			if (Advantages.instantTag)
			{
				Advantages.InstantTagPlayer(player);
				Advantages.<TagPlayer>g__TurnOff|33_0();
				return;
			}
			VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(player);
			if (!vrrigFromPlayer.IsTagged())
			{
				VRRig.LocalRig.enabled = false;
				if (!Buttons.GetIndex("Obnoxious Tag").enabled)
				{
					VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position - new Vector3(0f, 3f, 0f);
				}
				else
				{
					Vector3 position = vrrigFromPlayer.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.transform.position = position;
					VRRig.LocalRig.head.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.leftHand.rigTarget.transform.position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.rightHand.rigTarget.transform.position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.leftIndex.calcT = 0f;
					VRRig.LocalRig.leftMiddle.calcT = 0f;
					VRRig.LocalRig.leftThumb.calcT = 0f;
					VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
					VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
					VRRig.LocalRig.rightIndex.calcT = 0f;
					VRRig.LocalRig.rightMiddle.calcT = 0f;
					VRRig.LocalRig.rightThumb.calcT = 0f;
					VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
					VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
				}
				if (Advantages.ValidateTag(vrrigFromPlayer))
				{
					Advantages.ReportTag(vrrigFromPlayer);
					return;
				}
			}
			else
			{
				Advantages.<TagPlayer>g__TurnOff|33_0();
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00013E54 File Offset: 0x00012054
		public static void UntagGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && componentInParent.IsTagged())
					{
						if (PhotonNetwork.IsMasterClient)
						{
							GameModeUtilities.RemoveInfected(RigUtilities.GetPlayerFromVRRig(componentInParent));
							return;
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
				}
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00013ECC File Offset: 0x000120CC
		public static void FlickTagGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(new int?(GTPlayer.Instance.locomotionEnabledLayers)).Item2;
				if (Main.GetGunInput(true))
				{
					GTPlayer.Instance.GetControllerTransform(false).position = item.transform.position;
					if (Vector3.Distance(GTPlayer.Instance.GetControllerTransform(false).position, GorillaTagger.Instance.bodyCollider.transform.position) > 4f)
					{
						GTPlayer.Instance.GetControllerTransform(false).position = GorillaTagger.Instance.bodyCollider.transform.position + (GTPlayer.Instance.GetControllerTransform(false).position - GorillaTagger.Instance.bodyCollider.transform.position) * 4f;
					}
				}
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00013FB8 File Offset: 0x000121B8
		public static void TagAll()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (GorillaGameManager.instance.GameType() == GameModeType.HuntDown)
			{
				Advantages.HuntTagAll();
				return;
			}
			if (NetworkSystem.Instance.IsMasterClient)
			{
				Player[] playerList = PhotonNetwork.PlayerList;
				for (int i = 0; i < playerList.Length; i++)
				{
					GameModeUtilities.AddInfected(playerList[i]);
				}
				Advantages.<TagAll>g__TurnOff|36_0();
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Everyone is tagged!", -1, true);
				return;
			}
			if (Advantages.instantTag)
			{
				Advantages.InstantTagAll();
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Everyone is tagged!", -1, true);
				Advantages.<TagAll>g__TurnOff|36_0();
				return;
			}
			if (!VRRig.LocalRig.IsTagged())
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be tagged.", -1, true);
				Advantages.<TagAll>g__TurnOff|36_0();
				return;
			}
			if (Enumerable.Any<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.IsTagged()))
			{
				using (IEnumerator<VRRig> enumerator = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.IsTagged()).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						VRRig vrrig2 = enumerator.Current;
						VRRig.LocalRig.enabled = false;
						if (!Buttons.GetIndex("Obnoxious Tag").enabled)
						{
							VRRig.LocalRig.transform.position = vrrig2.transform.position - new Vector3(0f, 3f, 0f);
						}
						else
						{
							Vector3 position = vrrig2.transform.position + RandomUtilities.RandomVector3(1f);
							VRRig.LocalRig.transform.position = position;
							VRRig.LocalRig.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							VRRig.LocalRig.head.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrig2.transform.position + RandomUtilities.RandomVector3(1f);
							VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrig2.transform.position + RandomUtilities.RandomVector3(1f);
							VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							VRRig.LocalRig.leftIndex.calcT = 0f;
							VRRig.LocalRig.leftMiddle.calcT = 0f;
							VRRig.LocalRig.leftThumb.calcT = 0f;
							VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
							VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
							VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
							VRRig.LocalRig.rightIndex.calcT = 0f;
							VRRig.LocalRig.rightMiddle.calcT = 0f;
							VRRig.LocalRig.rightThumb.calcT = 0f;
							VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
							VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
							VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
						}
						if (Advantages.ValidateTag(vrrig2))
						{
							Advantages.ReportTag(vrrig2);
						}
					}
					return;
				}
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Everyone is tagged!", -1, true);
			VRRig.LocalRig.enabled = true;
			Advantages.<TagAll>g__TurnOff|36_0();
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00014388 File Offset: 0x00012588
		public static void InstantTagPlayer(NetPlayer Target)
		{
			if (!VRRig.LocalRig.IsTagged() || Target.VRRig().IsTagged())
			{
				return;
			}
			Vector3 position = VRRig.LocalRig.transform.position;
			VRRig.LocalRig.transform.position = RigUtilities.GetVRRigFromPlayer(Target).transform.position;
			Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					PhotonNetwork.MasterClient.ActorNumber
				}
			}, 0, 0f);
			GameMode.ReportTag(Target);
			VRRig.LocalRig.transform.position = position;
			Main.RPCProtection();
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00014430 File Offset: 0x00012630
		public static void InstantTagGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Advantages.tagGunDelay)
				{
					try
					{
						VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
						if (componentInParent && !componentInParent.IsLocal(true))
						{
							Advantages.tagGunDelay = Time.time + 0.2f;
							Advantages.InstantTagPlayer(RigUtilities.NetPlayerToPlayer(RigUtilities.GetPlayerFromVRRig(componentInParent)));
						}
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000144C8 File Offset: 0x000126C8
		public static void InstantTagAll()
		{
			if (!VRRig.LocalRig.IsTagged())
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be tagged.", -1, true);
				return;
			}
			Vector3 position = VRRig.LocalRig.transform.position;
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.IsTagged()))
			{
				VRRig.LocalRig.transform.position = vrrig2.transform.position;
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
				{
					TargetActors = new int[]
					{
						PhotonNetwork.MasterClient.ActorNumber
					}
				}, 0, 0f);
				GameMode.ReportTag(RigUtilities.GetPlayerFromVRRig(vrrig2));
			}
			VRRig.LocalRig.transform.position = position;
			Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					PhotonNetwork.MasterClient.ActorNumber
				}
			}, 0, 0f);
			Main.RPCProtection();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00014600 File Offset: 0x00012800
		public static void HuntTagAll()
		{
			NetPlayer targetOf = ((GorillaHuntManager)GorillaGameManager.instance).GetTargetOf(PhotonNetwork.LocalPlayer);
			if (!GTPlayer.Instance.disableMovement)
			{
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(targetOf);
				VRRig.LocalRig.enabled = false;
				if (!Buttons.GetIndex("Obnoxious Tag").enabled)
				{
					VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position - new Vector3(0f, 3f, 0f);
				}
				else
				{
					Vector3 position = vrrigFromPlayer.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.transform.position = position;
					VRRig.LocalRig.head.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.leftIndex.calcT = 0f;
					VRRig.LocalRig.leftMiddle.calcT = 0f;
					VRRig.LocalRig.leftThumb.calcT = 0f;
					VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
					VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
					VRRig.LocalRig.rightIndex.calcT = 0f;
					VRRig.LocalRig.rightMiddle.calcT = 0f;
					VRRig.LocalRig.rightThumb.calcT = 0f;
					VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
					VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
				}
				if (Advantages.ValidateTag(vrrigFromPlayer))
				{
					Advantages.ReportTag(vrrigFromPlayer);
					return;
				}
			}
			else
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Everyone is tagged!", -1, true);
				VRRig.LocalRig.enabled = true;
				Buttons.GetIndex("Tag All").enabled = false;
				Main.ReloadMenu();
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000148BC File Offset: 0x00012ABC
		public static void TagBot()
		{
			if (NetworkSystem.Instance.InRoom)
			{
				if (!VRRig.LocalRig.IsTagged())
				{
					if (GameModeUtilities.InfectedList().Count > 0)
					{
						Advantages.TagSelf();
						return;
					}
				}
				else if (GameModeUtilities.InfectedList().Count != PhotonNetwork.PlayerList.Length)
				{
					Advantages.TagAll();
					return;
				}
			}
			else
			{
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00014918 File Offset: 0x00012B18
		public static void NoTagOnJoin()
		{
			object obj;
			PhotonNetwork.LocalPlayer.CustomProperties.TryGetValue("didTutorial", out obj);
			bool flag;
			bool flag2;
			if (obj is bool)
			{
				flag = (bool)obj;
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			if (flag2 && flag)
			{
				PhotonNetwork.LocalPlayer.SetCustomProperties(new Hashtable
				{
					{
						"didTutorial",
						false
					}
				}, null, null);
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00014976 File Offset: 0x00012B76
		public static void TagOnJoin()
		{
			NetworkSystem.Instance.SetMyTutorialComplete();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00014982 File Offset: 0x00012B82
		public static void ReportAntiTag()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				if (VRRig.LocalRig.IsTagged())
				{
					return true;
				}
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				PhotonView photonView = VRRig.LocalRig.GetPhotonView();
				RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
				raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player plr) => plr.ActorNumber != PhotonNetwork.MasterClient.ActorNumber), (Player plr) => plr.ActorNumber));
				Main.SendSerialize(photonView, raiseEventOptions, 0, 0f);
				VRRig.LocalRig.transform.position = new Vector3(99999f, 99999f, 99999f);
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
				{
					TargetActors = new int[]
					{
						PhotonNetwork.MasterClient.ActorNumber
					}
				}, 0, 0f);
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				return false;
			};
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000149A8 File Offset: 0x00012BA8
		public static void PaintbrawlStartGame()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			((GorillaPaintbrawlManager)GorillaGameManager.instance).StartBattle();
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000149D2 File Offset: 0x00012BD2
		public static void PaintbrawlEndGame()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			((GorillaPaintbrawlManager)GorillaGameManager.instance).BattleEnd();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000149FD File Offset: 0x00012BFD
		public static void PaintbrawlRestartGame()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			GorillaPaintbrawlManager gorillaPaintbrawlManager = (GorillaPaintbrawlManager)GorillaGameManager.instance;
			gorillaPaintbrawlManager.BattleEnd();
			gorillaPaintbrawlManager.StartBattle();
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00014A30 File Offset: 0x00012C30
		public static void PaintbrawlBalloonSpamSelf()
		{
			if (Time.time < Advantages.paintbrawlSpamDelay)
			{
				return;
			}
			Advantages.paintbrawlSpamDelay = Time.time + 0.1f;
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[PhotonNetwork.LocalPlayer.ActorNumber] = Random.Range(0, 4);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00014A98 File Offset: 0x00012C98
		public static void PaintbrawlBalloonSpamGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (!NetworkSystem.Instance.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
					else if (Time.time > Advantages.paintbrawlSpamDelay)
					{
						Advantages.paintbrawlSpamDelay = Time.time + 0.1f;
						if (!NetworkSystem.Instance.IsMasterClient)
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						}
						else
						{
							((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[PhotonNetwork.LocalPlayer.ActorNumber] = Random.Range(0, 4);
						}
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && PhotonNetwork.IsMasterClient)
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

		// Token: 0x060002D7 RID: 727 RVA: 0x00014B98 File Offset: 0x00012D98
		public static void PaintbrawlBalloonSpam()
		{
			if (Time.time < Advantages.paintbrawlSpamDelay)
			{
				return;
			}
			Advantages.paintbrawlSpamDelay = Time.time + 0.1f;
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			GorillaPaintbrawlManager gorillaPaintbrawlManager = (GorillaPaintbrawlManager)GorillaGameManager.instance;
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				gorillaPaintbrawlManager.playerLives[player.ActorNumber] = Random.Range(0, 4);
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00014C18 File Offset: 0x00012E18
		public static void PaintbrawlKillGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(componentInParent);
						if (!NetworkSystem.Instance.IsMasterClient)
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
							return;
						}
						((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[playerFromVRRig.ActorNumber] = 0;
					}
				}
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00014CA4 File Offset: 0x00012EA4
		public static void PaintbrawlKillPlayer(NetPlayer Target)
		{
			if (NetworkSystem.Instance.IsMasterClient)
			{
				((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[Target.ActorNumber] = 0;
				return;
			}
			float num;
			if (Advantages.paintbrawlKillDelays.TryGetValue(Target.ActorNumber, out num) && Time.time > num)
			{
				return;
			}
			Advantages.paintbrawlKillDelays[Target.ActorNumber] = Time.time + 3.1f;
			VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(Target);
			GameMode.ActiveNetworkHandler.SendRPC("RPC_ReportSlingshotHit", false, new object[]
			{
				RigUtilities.NetPlayerToPlayer(Target),
				vrrigFromPlayer.transform.position,
				Advantages.paintbrawlKillIndex
			});
			Main.RPCProtection();
			Advantages.paintbrawlKillIndex++;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00014D6B File Offset: 0x00012F6B
		public static void PaintbrawlKillSelf()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				Advantages.PaintbrawlKillPlayer(NetworkSystem.Instance.LocalPlayer);
				return;
			}
			((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[PhotonNetwork.LocalPlayer.ActorNumber] = 0;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00014DA8 File Offset: 0x00012FA8
		public static void PaintbrawlKillAll()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				Advantages.PaintbrawlKillPlayer(RigUtilities.GetRandomPlayer(false));
				return;
			}
			GorillaPaintbrawlManager gorillaPaintbrawlManager = (GorillaPaintbrawlManager)GorillaGameManager.instance;
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				gorillaPaintbrawlManager.playerLives[player.ActorNumber] = 0;
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00014E08 File Offset: 0x00013008
		public static void PaintbrawlReviveGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(componentInParent);
						if (!NetworkSystem.Instance.IsMasterClient)
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
							return;
						}
						((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[playerFromVRRig.ActorNumber] = 4;
					}
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00014E92 File Offset: 0x00013092
		public static void PaintbrawlReviveSelf()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[PhotonNetwork.LocalPlayer.ActorNumber] = 4;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00014ECC File Offset: 0x000130CC
		public static void PaintbrawlReviveAll()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			GorillaPaintbrawlManager gorillaPaintbrawlManager = (GorillaPaintbrawlManager)GorillaGameManager.instance;
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				gorillaPaintbrawlManager.playerLives[player.ActorNumber] = 4;
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00014F28 File Offset: 0x00013128
		public static void PaintbrawlNoDelay()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			GorillaPaintbrawlManager gorillaPaintbrawlManager = (GorillaPaintbrawlManager)GorillaGameManager.instance;
			gorillaPaintbrawlManager.hitCooldown = 0f;
			gorillaPaintbrawlManager.tagCoolDown = 0f;
			gorillaPaintbrawlManager.stunGracePeriod = 0f;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00014F78 File Offset: 0x00013178
		public static void DisablePaintbrawlNoDelay()
		{
			GorillaPaintbrawlManager gorillaPaintbrawlManager = (GorillaPaintbrawlManager)GorillaGameManager.instance;
			gorillaPaintbrawlManager.hitCooldown = 3f;
			gorillaPaintbrawlManager.tagCoolDown = 5f;
			gorillaPaintbrawlManager.stunGracePeriod = 2f;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00014FA4 File Offset: 0x000131A4
		public static void PaintbrawlGodMode()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[PhotonNetwork.LocalPlayer.ActorNumber] = 4;
			GTPlayer.Instance.disableMovement = false;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000150AD File Offset: 0x000132AD
		[CompilerGenerated]
		internal static void <TagSelf>g__TurnOff|1_0()
		{
			Buttons.GetIndex("Tag Self").SetEnabled(false, true);
			Main.ReloadMenu();
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000150C5 File Offset: 0x000132C5
		[CompilerGenerated]
		internal static void <TagPlayer>g__TurnOff|33_0()
		{
			Buttons.GetIndex("Tag Player").SetEnabled(false, true);
			Main.ReloadMenu();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000150DD File Offset: 0x000132DD
		[CompilerGenerated]
		internal static void <TagAll>g__TurnOff|36_0()
		{
			Buttons.GetIndex("Tag All").SetEnabled(false, true);
			Main.ReloadMenu();
		}

		// Token: 0x0400017B RID: 379
		public static bool instantTag = true;

		// Token: 0x0400017C RID: 380
		public static float spamTagDelay;

		// Token: 0x0400017D RID: 381
		public static float tagAuraDistance = 1.666f;

		// Token: 0x0400017E RID: 382
		public static int tagAuraIndex = 1;

		// Token: 0x0400017F RID: 383
		public static readonly string[] TagAuraRangeNames = new string[]
		{
			"Short",
			"Normal",
			"Far",
			"Maximum"
		};

		// Token: 0x04000180 RID: 384
		public static readonly float[] TagAuraRangeDistances = new float[]
		{
			0.777f,
			1.666f,
			3f,
			5.5f
		};

		// Token: 0x04000181 RID: 385
		public static int tagRangeIndex;

		// Token: 0x04000182 RID: 386
		private static float tagReachDistance = 0.3f;

		// Token: 0x04000183 RID: 387
		public static readonly string[] TagReachDistanceNames = new string[]
		{
			"Unnoticable",
			"Normal",
			"Far",
			"Maximum"
		};

		// Token: 0x04000184 RID: 388
		public static readonly float[] TagReachDistances = new float[]
		{
			0.3f,
			0.5f,
			1f,
			3f
		};

		// Token: 0x04000185 RID: 389
		private static float reportTagDelay;

		// Token: 0x04000186 RID: 390
		private static float tagGunDelay;

		// Token: 0x04000187 RID: 391
		public static float paintbrawlSpamDelay;

		// Token: 0x04000188 RID: 392
		public static int paintbrawlKillIndex;

		// Token: 0x04000189 RID: 393
		public static readonly Dictionary<int, float> paintbrawlKillDelays = new Dictionary<int, float>();
	}
}
