using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaGameModes;
using GorillaLocomotion;
using GorillaLocomotion.Gameplay;
using GorillaNetworking;
using GorillaTagScripts;
using GorillaTagScripts.VirtualStumpCustomMaps;
using Ionic.Zlib;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice;
using Photon.Voice.PUN;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Mods.CustomMaps;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A8 RID: 168
	public static class Overpowered
	{
		// Token: 0x060006E3 RID: 1763 RVA: 0x0003F358 File Offset: 0x0003D558
		public static void VIMKickGun()
		{
			if (!VRRig.LocalRig.IsVIMSubscriber())
			{
				Main.PromptSingle("You are not a VIM subscriber, so this mod will not function.", null, "Ok");
				Buttons.GetIndex("VIM Kick Gun").SetEnabled(false, true);
				return;
			}
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						RoomControls.KickPlayer(componentInParent.GetPlayer().ActorNumber);
					}
				}
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0003F3E8 File Offset: 0x0003D5E8
		public static void VIMKickAll()
		{
			if (!VRRig.LocalRig.IsVIMSubscriber())
			{
				Main.PromptSingle("You are not a VIM subscriber, so this mod will not function.", null, "Ok");
				return;
			}
			NetworkSystem.Instance.PlayerListOthers.ForEach(delegate(NetPlayer p)
			{
				RoomControls.KickPlayer(p.ActorNumber);
			});
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0003F444 File Offset: 0x0003D644
		public static void VIMBlockGun()
		{
			if (!VRRig.LocalRig.IsVIMSubscriber())
			{
				Main.PromptSingle("You are not a VIM subscriber, so this mod will not function.", null, "Ok");
				Buttons.GetIndex("VIM Block Gun").SetEnabled(false, true);
				return;
			}
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						RoomControls.KickAndBlockPlayer(componentInParent.GetPlayer().ActorNumber, -1);
					}
				}
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0003F4D4 File Offset: 0x0003D6D4
		public static void VIMBlockAll()
		{
			if (!VRRig.LocalRig.IsVIMSubscriber())
			{
				Main.PromptSingle("You are not a VIM subscriber, so this mod will not function.", null, "Ok");
				return;
			}
			NetworkSystem.Instance.PlayerListOthers.ForEach(delegate(NetPlayer p)
			{
				RoomControls.KickAndBlockPlayer(p.ActorNumber, -1);
			});
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0003F530 File Offset: 0x0003D730
		public static void VIMMuteGun()
		{
			if (!VRRig.LocalRig.IsVIMSubscriber())
			{
				Main.PromptSingle("You are not a VIM subscriber, so this mod will not function.", null, "Ok");
				Buttons.GetIndex("VIM Mute Gun").SetEnabled(false, true);
				return;
			}
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && !RoomControls.MutedPlayers.ContainsKey(Main.lockTarget.GetPlayer().UserId))
				{
					RoomControls.MutePlayer(Main.lockTarget.GetPlayer().ActorNumber, -1);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && !componentInParent.IsTagged() && PhotonNetwork.IsMasterClient)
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

		// Token: 0x060006E8 RID: 1768 RVA: 0x0003F620 File Offset: 0x0003D820
		public static void VIMMuteAll()
		{
			if (!VRRig.LocalRig.IsVIMSubscriber())
			{
				Main.PromptSingle("You are not a VIM subscriber, so this mod will not function.", null, "Ok");
				return;
			}
			NetworkSystem.Instance.PlayerListOthers.ForEach(delegate(NetPlayer p)
			{
				RoomControls.MutePlayer(p.ActorNumber, -1);
			});
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0003F679 File Offset: 0x0003D879
		public static void VIMUnmuteAll()
		{
			NetworkSystem.Instance.PlayerListOthers.ForEach(delegate(NetPlayer p)
			{
				RoomControls.UnmutePlayer(p.UserId);
			});
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0003F6AC File Offset: 0x0003D8AC
		public static void SetGuardianTarget(NetPlayer target)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(target))
			{
				return;
			}
			foreach (TappableGuardianIdol tappableGuardianIdol in Main.GetAllType<TappableGuardianIdol>(5f))
			{
				if (tappableGuardianIdol.manager && tappableGuardianIdol.manager.photonView && !tappableGuardianIdol.isChangingPositions)
				{
					GorillaGuardianZoneManager zoneManager = tappableGuardianIdol.zoneManager;
					if (zoneManager.IsZoneValid() && tappableGuardianIdol.manager && zoneManager.CurrentGuardian == null)
					{
						zoneManager.SetGuardian(target);
						return;
					}
				}
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0003F755 File Offset: 0x0003D955
		public static void GuardianSelf()
		{
			Overpowered.SetGuardianTarget(PhotonNetwork.LocalPlayer);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0003F768 File Offset: 0x0003D968
		public static void GuardianGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.guardianDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Overpowered.SetGuardianTarget(RigUtilities.GetPlayerFromVRRig(componentInParent));
						Overpowered.guardianDelay = Time.time + 0.1f;
					}
				}
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0003F7E0 File Offset: 0x0003D9E0
		public static void GuardianAll()
		{
			if (NetworkSystem.Instance.IsMasterClient)
			{
				int num = 0;
				using (IEnumerator<GorillaGuardianZoneManager> enumerator = Enumerable.Where<GorillaGuardianZoneManager>(GorillaGuardianZoneManager.zoneManagers, (GorillaGuardianZoneManager gorillaGuardianZoneManager) => gorillaGuardianZoneManager.enabled && gorillaGuardianZoneManager.IsZoneValid()).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GorillaGuardianZoneManager gorillaGuardianZoneManager2 = enumerator.Current;
						gorillaGuardianZoneManager2.SetGuardian(PhotonNetwork.PlayerList[num]);
						num++;
					}
					return;
				}
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0003F878 File Offset: 0x0003DA78
		public static void UnguardianSelf()
		{
			if (NetworkSystem.Instance.IsMasterClient)
			{
				using (IEnumerator<GorillaGuardianZoneManager> enumerator = Enumerable.Where<GorillaGuardianZoneManager>(Enumerable.Where<GorillaGuardianZoneManager>(GorillaGuardianZoneManager.zoneManagers, (GorillaGuardianZoneManager gorillaGuardianZoneManager) => gorillaGuardianZoneManager.enabled && gorillaGuardianZoneManager.IsZoneValid()), (GorillaGuardianZoneManager gorillaGuardianZoneManager) => gorillaGuardianZoneManager.CurrentGuardian == NetworkSystem.Instance.LocalPlayer).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GorillaGuardianZoneManager gorillaGuardianZoneManager2 = enumerator.Current;
						gorillaGuardianZoneManager2.SetGuardian(null);
					}
					return;
				}
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0003F924 File Offset: 0x0003DB24
		public static void UnguardianGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.guardianDelay)
				{
					VRRig gunTarget = item.collider.GetComponentInParent<VRRig>();
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						if (NetworkSystem.Instance.IsMasterClient)
						{
							IEnumerable<GorillaGuardianZoneManager> enumerable = Enumerable.Where<GorillaGuardianZoneManager>(GorillaGuardianZoneManager.zoneManagers, (GorillaGuardianZoneManager gorillaGuardianZoneManager) => gorillaGuardianZoneManager.enabled && gorillaGuardianZoneManager.IsZoneValid());
							Func<GorillaGuardianZoneManager, bool> func;
							Func<GorillaGuardianZoneManager, bool> <>9__1;
							if ((func = <>9__1) == null)
							{
								func = (<>9__1 = ((GorillaGuardianZoneManager gorillaGuardianZoneManager) => gorillaGuardianZoneManager.CurrentGuardian == RigUtilities.GetPlayerFromVRRig(gunTarget)));
							}
							using (IEnumerator<GorillaGuardianZoneManager> enumerator = Enumerable.Where<GorillaGuardianZoneManager>(enumerable, func).GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									GorillaGuardianZoneManager gorillaGuardianZoneManager2 = enumerator.Current;
									gorillaGuardianZoneManager2.SetGuardian(null);
								}
								goto IL_101;
							}
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						IL_101:
						Overpowered.guardianDelay = Time.time + 0.1f;
					}
				}
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0003FA54 File Offset: 0x0003DC54
		public static void UnguardianAll()
		{
			if (NetworkSystem.Instance.IsMasterClient)
			{
				using (IEnumerator<GorillaGuardianZoneManager> enumerator = Enumerable.Where<GorillaGuardianZoneManager>(GorillaGuardianZoneManager.zoneManagers, (GorillaGuardianZoneManager gorillaGuardianZoneManager) => gorillaGuardianZoneManager.enabled && gorillaGuardianZoneManager.IsZoneValid()).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GorillaGuardianZoneManager gorillaGuardianZoneManager2 = enumerator.Current;
						gorillaGuardianZoneManager2.SetGuardian(null);
					}
					return;
				}
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0003FADC File Offset: 0x0003DCDC
		public static void SetPlayerColors(Dictionary<int, int> colors)
		{
			IEnumerable<NetPlayer> enumerable = Enumerable.Where<NetPlayer>(NetworkSystem.Instance.AllNetPlayers, (NetPlayer p) => colors.ContainsKey(p.ActorNumber));
			PhotonView photonView = MonkeBallGame.Instance.photonView;
			string methodName = "RequestSetGameStateRPC";
			RpcTarget target = RpcTarget.All;
			object[] array = new object[7];
			array[0] = 2;
			array[1] = PhotonNetwork.Time + (double)(MonkeBallGame.Instance.gameDuration - 1f);
			array[2] = Enumerable.ToArray<int>(Enumerable.Select<NetPlayer, int>(enumerable, (NetPlayer p) => p.ActorNumber));
			array[3] = Enumerable.ToArray<int>(Enumerable.Select<NetPlayer, int>(enumerable, (NetPlayer p) => colors[p.ActorNumber]));
			array[4] = new int[MonkeBallGame.Instance.team.Count];
			array[5] = Enumerable.ToArray<long>(Enumerable.Select<MonkeBall, long>(MonkeBallGame.Instance.startingBalls, (MonkeBall ball) => BitPackUtils.PackHandPosRotForNetwork(ball.transform.position, ball.transform.rotation)));
			array[6] = Enumerable.ToArray<long>(Enumerable.Select<MonkeBall, long>(MonkeBallGame.Instance.startingBalls, (MonkeBall ball) => BitPackUtils.PackWorldPosForNetwork(ball.gameBall.GetVelocity())));
			photonView.RPC(methodName, target, array);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0003FC1F File Offset: 0x0003DE1F
		public static void SetColorSelf(int color)
		{
			Overpowered.SetPlayerColors(new Dictionary<int, int>
			{
				{
					NetworkSystem.Instance.LocalPlayer.ActorNumber,
					color
				}
			});
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0003FC44 File Offset: 0x0003DE44
		public static void SetColorGun(int color)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.playerColorDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Overpowered.playerColorDelay = Time.time + 0.1f;
						if (PhotonNetwork.IsMasterClient)
						{
							Overpowered.SetPlayerColors(new Dictionary<int, int>
							{
								{
									RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber,
									color
								}
							});
							return;
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
				}
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0003FCE4 File Offset: 0x0003DEE4
		public static void SetColorAll(int color)
		{
			if (PhotonNetwork.IsMasterClient)
			{
				Overpowered.SetPlayerColors(Enumerable.ToDictionary<NetPlayer, int, int>(NetworkSystem.Instance.AllNetPlayers, (NetPlayer p) => p.ActorNumber, (NetPlayer p) => color));
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0003FD54 File Offset: 0x0003DF54
		public static void StrobeColorSelf()
		{
			if (Time.time > Overpowered.playerColorDelay)
			{
				Overpowered.playerColorDelay = Time.time + 0.1f;
				if (NetworkSystem.Instance.IsMasterClient)
				{
					Overpowered.SetColorSelf((Time.time % 0.2f > 0.1f) ? 1 : 0);
					return;
				}
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0003FDB0 File Offset: 0x0003DFB0
		public static void StrobeColorGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Overpowered.playerColorDelay)
				{
					Overpowered.playerColorDelay = Time.time + 0.1f;
					if (NetworkSystem.Instance.IsMasterClient)
					{
						Overpowered.SetPlayerColors(new Dictionary<int, int>
						{
							{
								Main.lockTarget.GetPlayer().ActorNumber,
								(Time.time % 0.2f > 0.1f) ? 1 : 0
							}
						});
					}
					else
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && !componentInParent.IsTagged() && PhotonNetwork.IsMasterClient)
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

		// Token: 0x060006F7 RID: 1783 RVA: 0x0003FEA8 File Offset: 0x0003E0A8
		public static void StrobeColorAll()
		{
			if (Time.time > Overpowered.playerColorDelay)
			{
				Overpowered.playerColorDelay = Time.time + 0.1f;
				if (NetworkSystem.Instance.IsMasterClient)
				{
					Overpowered.SetColorAll((Time.time % 0.2f > 0.1f) ? 1 : 0);
					return;
				}
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0003FF04 File Offset: 0x0003E104
		public static bool InStump()
		{
			if (!ZoneManagement.IsInZone(GTZone.forest))
			{
				return false;
			}
			if (Overpowered.rainbowMonkeyAnchor == null)
			{
				GameObject gameObject = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/StumpVRHeadset") ?? Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom");
				if (gameObject == null)
				{
					return true;
				}
				Overpowered.rainbowMonkeyAnchor = gameObject.transform;
			}
			GorillaTagger instance = GorillaTagger.Instance;
			return !(((instance != null) ? instance.bodyCollider : null) == null) && Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, Overpowered.rainbowMonkeyAnchor.position) <= 25f;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0003FFA0 File Offset: 0x0003E1A0
		private static void PushMonkeyColor(Color color)
		{
			GorillaTagger.Instance.UpdateColor(color.r, color.g, color.b);
			NetworkView myVRRig = GorillaTagger.Instance.myVRRig;
			if (myVRRig != null && NetworkSystem.Instance.InRoom)
			{
				myVRRig.SendRPC("RPC_InitializeNoobMaterial", RpcTarget.All, new object[]
				{
					color.r,
					color.g,
					color.b
				});
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00040028 File Offset: 0x0003E228
		public static void RainbowMonkey()
		{
			if (!Overpowered.InStump())
			{
				return;
			}
			if (Time.time <= Overpowered.rainbowMonkeyDelay)
			{
				return;
			}
			Overpowered.rainbowMonkeyDelay = Time.time + 0.1f;
			Overpowered.PushMonkeyColor(Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f));
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00040080 File Offset: 0x0003E280
		public static void DisableRainbowMonkey()
		{
			Overpowered.rainbowMonkeyDelay = 0f;
			Overpowered.rainbowMonkeyAnchor = null;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00040094 File Offset: 0x0003E294
		public static void MaterialTarget(VRRig rig)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			NetPlayer player = rig.GetPlayer();
			int num;
			Overpowered.materialState.TryGetValue(rig, out num);
			num++;
			num %= 6;
			if (GorillaGameManager.instance.GameType() == GameModeType.Casual && num < 4)
			{
				num = 4;
			}
			Overpowered.materialState[rig] = num;
			switch (num)
			{
			case 0:
				GameModeUtilities.AddInfected(player);
				return;
			case 1:
				GameModeUtilities.RemoveInfected(player);
				return;
			case 2:
				GameModeUtilities.AddRock(player);
				return;
			case 3:
				GameModeUtilities.RemoveRock(player);
				return;
			case 4:
				Overpowered.SetPlayerColors(new Dictionary<int, int>
				{
					{
						player.ActorNumber,
						0
					}
				});
				return;
			case 5:
				Overpowered.SetPlayerColors(new Dictionary<int, int>
				{
					{
						player.ActorNumber,
						1
					}
				});
				return;
			default:
				return;
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00040160 File Offset: 0x0003E360
		public static void MaterialGun()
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
					else if (Time.time > Overpowered.materialDelay)
					{
						Overpowered.materialDelay = Time.time + 0.1f;
						Overpowered.MaterialTarget(Main.lockTarget);
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && !componentInParent.IsTagged() && PhotonNetwork.IsMasterClient)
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

		// Token: 0x060006FE RID: 1790 RVA: 0x00040230 File Offset: 0x0003E430
		public static void MaterialAll()
		{
			if (Time.time > Overpowered.materialDelay)
			{
				Overpowered.materialDelay = Time.time + 0.1f;
				foreach (VRRig rig in VRRigExtensions.ActiveRigs)
				{
					Overpowered.MaterialTarget(rig);
				}
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0004029C File Offset: 0x0003E49C
		public static void GuardianSpaz()
		{
			if (Time.time > Overpowered.guardianSpazDelay)
			{
				Overpowered.guardianSpazDelay = Time.time + 0.1f;
				Overpowered.guardianSpazToggle = !Overpowered.guardianSpazToggle;
				if (Overpowered.guardianSpazToggle)
				{
					Overpowered.GuardianAll();
					return;
				}
				Overpowered.UnguardianAll();
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000402DC File Offset: 0x0003E4DC
		public static void AlwaysGuardian()
		{
			if (NetworkSystem.Instance.InRoom)
			{
				if (GorillaGameManager.instance.GameType() != GameModeType.Guardian)
				{
					return;
				}
				if (NetworkSystem.Instance.IsMasterClient)
				{
					if (!VRRig.LocalRig.enabled)
					{
						VRRig.LocalRig.enabled = true;
					}
					if (!((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(PhotonNetwork.LocalPlayer))
					{
						Overpowered.SetGuardianTarget(PhotonNetwork.LocalPlayer);
						return;
					}
				}
				else
				{
					GorillaGuardianManager gorillaGuardianManager = (GorillaGuardianManager)GorillaGameManager.instance;
					foreach (TappableGuardianIdol tappableGuardianIdol in Main.GetAllType<TappableGuardianIdol>(5f))
					{
						if (tappableGuardianIdol.manager && tappableGuardianIdol.manager.photonView && !tappableGuardianIdol.isChangingPositions)
						{
							GorillaGuardianZoneManager zoneManager = tappableGuardianIdol.zoneManager;
							if (!gorillaGuardianManager.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer) && zoneManager.IsZoneValid() && tappableGuardianIdol.manager)
							{
								VRRig.LocalRig.enabled = false;
								VRRig.LocalRig.transform.position = tappableGuardianIdol.transform.position;
								VRRig.LocalRig.leftHand.rigTarget.transform.position = tappableGuardianIdol.transform.position;
								VRRig.LocalRig.rightHand.rigTarget.transform.position = tappableGuardianIdol.transform.position;
								if (Time.time > Overpowered.alwaysGuardianDelay)
								{
									Overpowered.alwaysGuardianDelay = Time.time + ((zoneManager._currentActivationTime >= zoneManager.requiredActivationTime - 1f) ? 0f : 0.2f);
									tappableGuardianIdol.OnTap(1f);
									Main.RPCProtection();
								}
							}
						}
						else
						{
							VRRig.LocalRig.enabled = true;
						}
					}
				}
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000404B4 File Offset: 0x0003E6B4
		public static void GuardianProtector()
		{
			if (NetworkSystem.Instance.InRoom)
			{
				if (!((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(PhotonNetwork.LocalPlayer))
				{
					return;
				}
				TappableGuardianIdol[] allType = Main.GetAllType<TappableGuardianIdol>(5f);
				for (int i = 0; i < allType.Length; i++)
				{
					TappableGuardianIdol tgi = allType[i];
					if (tgi.manager && tgi.manager.photonView)
					{
						IEnumerable<VRRig> activeRigs = VRRigExtensions.ActiveRigs;
						Func<VRRig, bool> func;
						Func<VRRig, bool> <>9__0;
						if ((func = <>9__0) == null)
						{
							func = (<>9__0 = ((VRRig rig) => !rig.isLocal && Vector3.Distance(rig.transform.position, tgi.transform.position) < 2f && Time.time > Overpowered.guardianProtectorDelay));
						}
						foreach (VRRig vrrig in Enumerable.Where<VRRig>(activeRigs, func))
						{
							Overpowered.BetaSetVelocityPlayer(vrrig.GetPlayer(), (vrrig.transform.position - tgi.transform.position).normalized * 50f);
							Overpowered.guardianProtectorDelay = Time.time + 0.1f;
						}
					}
				}
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000405F8 File Offset: 0x0003E7F8
		public static void GuardianKickTarget(NetPlayer target)
		{
			if (Time.time > Overpowered.crashAllDelay)
			{
				Overpowered.crashAllDelay = Time.time + 0.1f;
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(target);
				Overpowered.BetaSetVelocityPlayer(target, (vrrigFromPlayer.transform.position.z < -28.5f) ? ((new Vector3(-47.82025f, 6.460508f, -29.04836f) - vrrigFromPlayer.transform.position).normalized * 50f) : ((vrrigFromPlayer.transform.position.z < -23f) ? new Vector3(-50f, 0f, 50f) : (Vector3.left * 50f)));
				Main.RPCProtection();
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000406C4 File Offset: 0x0003E8C4
		public static void GuardianKickGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Overpowered.crashAllDelay)
				{
					Overpowered.crashAllDelay = Time.time + 0.1f;
					Overpowered.BetaSetVelocityPlayer(Main.lockTarget.GetPlayer(), (Main.lockTarget.transform.position.z < -28.5f) ? ((new Vector3(-47.82025f, 6.460508f, -29.04836f) - Main.lockTarget.transform.position).normalized * 50f) : ((Main.lockTarget.transform.position.z < -23f) ? new Vector3(-50f, 0f, 50f) : (Vector3.left * 50f)));
					Main.RPCProtection();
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

		// Token: 0x06000704 RID: 1796 RVA: 0x00040814 File Offset: 0x0003EA14
		public static void GuardianKickAll()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.crashAllDelay)
			{
				Overpowered.crashAllDelay = Time.time + 0.1f;
				foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal))
				{
					Overpowered.BetaSetVelocityPlayer(vrrig.GetPlayer(), (vrrig.transform.position.z < -28.5f) ? ((new Vector3(-47.82025f, 6.460508f, -29.04836f) - vrrig.transform.position).normalized * 50f) : ((vrrig.transform.position.z < -23f) ? new Vector3(-50f, 0f, 50f) : (Vector3.left * 50f)));
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0004094C File Offset: 0x0003EB4C
		public static void GuardianCrashPlayer(NetPlayer target)
		{
			VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(target);
			if (Time.time > Overpowered.crashAllDelay && vrrigFromPlayer.transform.position.x < -5f)
			{
				Overpowered.crashAllDelay = Time.time + 0.1f;
				Overpowered.BetaSetVelocityPlayer(target, ((vrrigFromPlayer.transform.position.y > 55f) ? Vector3.right : Vector3.up) * 50f);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x000409CC File Offset: 0x0003EBCC
		public static void GuardianCrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Overpowered.crashAllDelay && Main.lockTarget.transform.position.x < -5f)
				{
					Overpowered.crashAllDelay = Time.time + 0.1f;
					Overpowered.BetaSetVelocityPlayer(Main.lockTarget.GetPlayer(), ((Main.lockTarget.transform.position.y > 55f) ? Vector3.right : Vector3.up) * 50f);
					Main.RPCProtection();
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

		// Token: 0x06000707 RID: 1799 RVA: 0x00040ACC File Offset: 0x0003ECCC
		public static void GuardianCrashAll()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.crashAllDelay)
			{
				Overpowered.crashAllDelay = Time.time + 0.1f;
				foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal && rig.transform.position.x < -5f))
				{
					Overpowered.BetaSetVelocityPlayer(vrrig.GetPlayer(), ((vrrig.transform.position.y > 55f) ? Vector3.right : Vector3.up) * 50f);
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00040BA0 File Offset: 0x0003EDA0
		public static void DriverStatus(bool locked)
		{
			if (PhotonNetwork.IsMasterClient)
			{
				CustomMapsTerminal.SetTerminalControlStatus(locked, PhotonNetwork.LocalPlayer.ActorNumber, true);
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00040BC8 File Offset: 0x0003EDC8
		public static void SpazDriver()
		{
			if (PhotonNetwork.IsMasterClient && Time.time > Overpowered.spazDriverDelay)
			{
				Overpowered.spazDriverDelay = Time.time + 0.1f;
				CustomMapsTerminal.SetTerminalControlStatus(true, PhotonNetwork.LocalPlayer.ActorNumber, true);
				CustomMapsTerminal.SetTerminalControlStatus(false, PhotonNetwork.LocalPlayer.ActorNumber, true);
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00040C1C File Offset: 0x0003EE1C
		public static void DriverStatusGun(bool locked)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && PhotonNetwork.IsMasterClient)
				{
					CustomMapsTerminal.SetTerminalControlStatus(locked, Main.lockTarget.GetPlayer().ActorNumber, true);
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

		// Token: 0x0600070B RID: 1803 RVA: 0x00040CB8 File Offset: 0x0003EEB8
		public static void SpazDriverStatusGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && PhotonNetwork.IsMasterClient && Time.time > Overpowered.spazDriverDelay)
				{
					Overpowered.spazDriverDelay = Time.time + 0.1f;
					CustomMapsTerminal.SetTerminalControlStatus(true, Main.lockTarget.GetPlayer().ActorNumber, true);
					CustomMapsTerminal.SetTerminalControlStatus(false, Main.lockTarget.GetPlayer().ActorNumber, true);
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

		// Token: 0x0600070C RID: 1804 RVA: 0x00040D87 File Offset: 0x0003EF87
		public static void BecomeDriver()
		{
			if (PhotonNetwork.IsMasterClient)
			{
				CustomMapsTerminal.SetTerminalControlStatus(true, PhotonNetwork.LocalPlayer.ActorNumber, true);
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00040DB0 File Offset: 0x0003EFB0
		public static void VirtualStumpKickGun()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				Overpowered.id = null;
				return;
			}
			if (!PhotonNetwork.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				Buttons.GetIndex("Virtual Stump Kick Gun").SetEnabled(false, true);
				return;
			}
			if (Overpowered.id == null && Time.time > Overpowered.setMapDelay)
			{
				Overpowered.setMapDelay = Time.time + 1f;
				if (CustomMapsTerminal.GetDriverID() != PhotonNetwork.LocalPlayer.ActorNumber)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>VSTUMP</color><color=grey>]</color> Gaining control of the terminal, please wait...", -1, true);
					Overpowered.BecomeDriver();
					return;
				}
				if (CustomMapManager.IsRemotePlayerInVirtualStump(NetworkSystem.Instance.LocalPlayer.UserId))
				{
					long? currentMapId = Manager.currentMapId;
					long num = 4977315L;
					Overpowered.id = new long?((currentMapId.GetValueOrDefault() == num & currentMapId != null) ? 5024157L : 4977315L);
					VirtualStumpSerializer.Instance.GetComponent<PhotonView>().RPC("UpdateScreen_RPC", Main.lockTarget.GetPhotonPlayer(), new object[]
					{
						6,
						Overpowered.id.Value,
						CustomMapsTerminal.GetDriverID()
					});
					NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> You now have access to use the gun.", -1, true);
				}
				else
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Please temporarily enter the Virtual Stump.", -1, true);
				}
			}
			if (Main.GetGunInput(false) && Overpowered.id != null)
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						VirtualStumpSerializer.Instance.GetComponent<PhotonView>().RPC("SetRoomMap_RPC", Main.lockTarget.GetPhotonPlayer(), new object[]
						{
							Overpowered.id.Value
						});
					}
				}
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00040F8C File Offset: 0x0003F18C
		public static void VirtualStumpKickAll()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				Overpowered.id = null;
				return;
			}
			if (!PhotonNetwork.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				Main.Toggle("Virtual Stump Kick All", false, false);
				return;
			}
			if (Overpowered.id == null && Time.time > Overpowered.setMapDelay)
			{
				Overpowered.setMapDelay = Time.time + 1f;
				if (CustomMapsTerminal.GetDriverID() != PhotonNetwork.LocalPlayer.ActorNumber)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>INFO</color><color=grey>]</color> Gaining control of the terminal, please wait...", -1, true);
					Overpowered.BecomeDriver();
					return;
				}
				if (CustomMapManager.IsRemotePlayerInVirtualStump(NetworkSystem.Instance.LocalPlayer.UserId))
				{
					long? currentMapId = Manager.currentMapId;
					long num = 4977315L;
					Overpowered.id = new long?((currentMapId.GetValueOrDefault() == num & currentMapId != null) ? 5024157L : 4977315L);
					VirtualStumpSerializer.Instance.GetComponent<PhotonView>().RPC("UpdateScreen_RPC", RpcTarget.Others, new object[]
					{
						6,
						Overpowered.id.Value,
						CustomMapsTerminal.GetDriverID()
					});
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>INFO</color><color=grey>]</color> Kicking...", -1, true);
				}
				else
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Please temporarily enter the Virtual Stump.", -1, true);
				}
			}
			VirtualStumpSerializer.Instance.GetComponent<PhotonView>().RPC("SetRoomMap_RPC", RpcTarget.Others, new object[]
			{
				Overpowered.id.Value
			});
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully kicked others.", -1, true);
			Main.Toggle("Virtual Stump Kick All", false, false);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00041118 File Offset: 0x0003F318
		public static void GameEntityCrash(GameEntityManager manager, object target, Vector3? targetPosition = null)
		{
			if (manager == null)
			{
				return;
			}
			Vector3 value = targetPosition.GetValueOrDefault();
			if (targetPosition == null)
			{
				value = GorillaTagger.Instance.bodyCollider.transform.position;
				targetPosition = new Vector3?(value);
			}
			int[] array = Enumerable.ToArray<int>(GameEntityManager.itemPrefabFactory.Keys);
			int[] array2 = new int[500];
			Vector3[] array3 = new Vector3[500];
			Quaternion[] array4 = new Quaternion[500];
			for (int i = 0; i < 500; i++)
			{
				array2[i] = array[Random.Range(0, array.Length)];
				array3[i] = targetPosition.Value;
				array4[i] = Quaternion.identity;
			}
			Overpowered.CreateItems(target, array2, array3, array4, null, manager);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x000411DB File Offset: 0x0003F3DB
		public static void ApplyMasterVisualizationType(int index)
		{
			Overpowered.masterVisualizationType = index;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000411E4 File Offset: 0x0003F3E4
		public static void VisualizeMasterClient()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (NetworkSystem.Instance.IsMasterClient)
			{
				return;
			}
			VRRig vrrig = NetworkSystem.Instance.MasterClient.VRRig();
			if (vrrig == null)
			{
				return;
			}
			long value = 2017928L;
			switch (Overpowered.masterVisualizationType)
			{
			case 0:
				Visuals.Visualize(PrimitiveType.Sphere, vrrig.transform.position, Quaternion.identity, new Vector3(0.15f, 0.15f, 0.15f), Color.blue, new long?(value), 0.1f, 0f);
				return;
			case 1:
				Visuals.Visualize(PrimitiveType.Cube, vrrig.transform.position, Quaternion.Euler(Time.time * 90f, Time.time * 60f, Time.time * 30f), new Vector3(0.3f, 0.3f, 0.3f), Color.blue, null, 0.25f, 0f);
				return;
			case 2:
			{
				LineRenderer lineRender = Visuals.GetLineRender();
				lineRender.startColor = Color.blue;
				lineRender.endColor = Color.blue;
				float num = 0.025f;
				lineRender.startWidth = num;
				lineRender.endWidth = num;
				lineRender.SetPosition(0, vrrig.transform.position);
				lineRender.SetPosition(1, GorillaTagger.Instance.rightHandTransform.position);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0004133C File Offset: 0x0003F53C
		public static void VirtualStumpCrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.GameEntityCrash(ManagerRegistry.CustomMaps.GameEntityManager, Main.lockTarget.GetPhotonPlayer(), new Vector3?(Main.lockTarget.transform.position));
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

		// Token: 0x06000713 RID: 1811 RVA: 0x000413E4 File Offset: 0x0003F5E4
		public static void VirtualStumpCrashAll()
		{
			Overpowered.GameEntityCrash(ManagerRegistry.CustomMaps.GameEntityManager, RpcTarget.Others, null);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0004140C File Offset: 0x0003F60C
		public static void GhostReactorCrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.GameEntityCrash(ManagerRegistry.GhostReactor.GameEntityManager, Main.lockTarget.GetPhotonPlayer(), new Vector3?(Main.lockTarget.transform.position));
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

		// Token: 0x06000715 RID: 1813 RVA: 0x000414B4 File Offset: 0x0003F6B4
		public static void GhostReactorCrashAll()
		{
			Overpowered.GameEntityCrash(ManagerRegistry.GhostReactor.GameEntityManager, RpcTarget.Others, null);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x000414DC File Offset: 0x0003F6DC
		public static void SuperInfectionCrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.GameEntityCrash(ManagerRegistry.SuperInfection.GameEntityManager, Main.lockTarget.GetPhotonPlayer(), new Vector3?(Main.lockTarget.transform.position));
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

		// Token: 0x06000717 RID: 1815 RVA: 0x00041584 File Offset: 0x0003F784
		public static void SuperInfectionCrashAll()
		{
			Overpowered.GameEntityCrash(ManagerRegistry.SuperInfection.GameEntityManager, RpcTarget.Others, null);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x000415AC File Offset: 0x0003F7AC
		public static void SuperInfectionBreakAudioGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.CreateItem(Main.lockTarget.GetPlayer(), Overpowered.GadgetByName["WristJetGadgetPropellor"], Main.lockTarget.transform.position, RandomUtilities.RandomQuaternion(360f), Vector3.zero, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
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

		// Token: 0x06000719 RID: 1817 RVA: 0x00041674 File Offset: 0x0003F874
		public static void SuperInfectionBreakAudioAll()
		{
			Overpowered.CreateItem(RpcTarget.Others, Overpowered.GadgetByName["WristJetGadgetPropellor"], GorillaTagger.Instance.bodyCollider.transform.position, RandomUtilities.RandomQuaternion(360f), Vector3.zero, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x000416CC File Offset: 0x0003F8CC
		public static void DelayBanGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && !Main.gunLocked)
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						if (VRRig.LocalRig.IsTagged())
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must not be tagged.", -1, true);
							return;
						}
						if (!Main.lockTarget.IsTagged())
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> The target must be tagged.", -1, true);
							return;
						}
						if (PhotonNetwork.IsMasterClient)
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must not be master client.", -1, true);
							return;
						}
						if (Time.time > Overpowered.reportDelay)
						{
							Overpowered.reportDelay = Time.time + 0.5f;
							GorillaPlayerScoreboardLine.ReportPlayer(Main.lockTarget.GetPlayer().UserId, GorillaPlayerLineButton.ButtonType.Cheating, Main.lockTarget.GetPlayer().NickName);
						}
						SerializePatch.OverrideSerialization = delegate()
						{
							Main.lockTarget.GetPlayer();
							Main.MassSerialize(true, new PhotonView[]
							{
								VRRig.LocalRig.GetPhotonView()
							}, 0, 0f);
							Vector3 position = VRRig.LocalRig.transform.position;
							PhotonView photonView = VRRig.LocalRig.GetPhotonView();
							RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
							raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player plr) => !new int[]
							{
								PhotonNetwork.MasterClient.ActorNumber,
								Main.lockTarget.GetPlayer().ActorNumber
							}.Contains(plr.ActorNumber)), (Player plr) => plr.ActorNumber));
							Main.SendSerialize(photonView, raiseEventOptions, 0, 0f);
							VRRig.LocalRig.transform.position = new Vector3(99999f, 99999f, 99999f);
							Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									PhotonNetwork.MasterClient.ActorNumber
								}
							}, 0, 0f);
							VRRig.LocalRig.transform.position = Main.lockTarget.rightHandTransform.position;
							Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									Main.lockTarget.GetPlayer().ActorNumber
								}
							}, 0, 0f);
							Main.RPCProtection();
							VRRig.LocalRig.transform.position = position;
							return false;
						};
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				SerializePatch.OverrideSerialization = null;
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x000417FB File Offset: 0x0003F9FB
		public static void DelayBanAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				if (VRRig.LocalRig.IsTagged())
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must not be tagged.", -1, true);
					return true;
				}
				if (PhotonNetwork.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must not be master client.", -1, true);
					return true;
				}
				Main.lockTarget.GetPlayer();
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				PhotonView photonView = VRRig.LocalRig.GetPhotonView();
				RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
				raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player player) => !player.IsMasterClient && player.VRRig().IsTagged()), (Player player) => player.ActorNumber));
				Main.SendSerialize(photonView, raiseEventOptions, 0, 0f);
				VRRig.LocalRig.transform.position = new Vector3(99999f, 99999f, 99999f);
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
				{
					TargetActors = new int[]
					{
						PhotonNetwork.MasterClient.ActorNumber
					}
				}, 0, 0f);
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					if (!netPlayer.IsMasterClient && vrrigFromPlayer.IsTagged())
					{
						VRRig.LocalRig.transform.position = vrrigFromPlayer.rightHandTransform.position;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer.ActorNumber
							}
						}, 0, 0f);
					}
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				return false;
			};
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00041824 File Offset: 0x0003FA24
		public static void GuardianObliteratePlayer(NetPlayer target)
		{
			if (Time.time > Overpowered.crashAllDelay)
			{
				Overpowered.crashAllDelay = Time.time + 0.1f;
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(target);
				Overpowered.BetaSetVelocityPlayer(target, ((vrrigFromPlayer.transform.position.y > 55f) ? Vector3.right : Vector3.up) * 50f);
				Main.RPCProtection();
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0004188C File Offset: 0x0003FA8C
		public static void GiveFlyOnGrab()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal && (vrrig.leftHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer || vrrig.rightHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer) && ((VRRig.LocalRig.leftHandLink.grabbedPlayer == vrrig.GetPlayer()) ? (vrrig.leftIndex.calcT > 0f) : (vrrig.rightIndex.calcT > 0f)))
				{
					GTPlayer.Instance.transform.position += vrrig.headMesh.transform.forward * (Time.deltaTime * Movement.FlySpeed);
					GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
				}
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x000419A8 File Offset: 0x0003FBA8
		public static void ForceGrab(Vector3 targetTransform)
		{
			foreach (VRRig rig in VRRigExtensions.ActiveRigs)
			{
				Overpowered.ForceGrab(rig, targetTransform, false, false);
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000419FC File Offset: 0x0003FBFC
		public static bool ForceGrab(VRRig rig, Vector3 targetTransform, bool returnOnGrab = false, bool enableRigOnceDone = false)
		{
			if (rig == null || rig.IsLocal(true))
			{
				return false;
			}
			bool flag = rig.IsLeftHandGrabbable();
			bool flag2 = rig.IsRightHandGrabbable();
			if (!flag && !flag2)
			{
				VRRig.LocalRig.enabled = true;
				return false;
			}
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = rig.syncPos;
			TakeMyHand_HandLink takeMyHand_HandLink = flag ? VRRig.LocalRig.leftHandLink : VRRig.LocalRig.rightHandLink;
			TakeMyHand_HandLink takeMyHand_HandLink2 = flag ? rig.leftHandLink : rig.rightHandLink;
			if (takeMyHand_HandLink2.grabbedPlayer != NetworkSystem.Instance.LocalPlayer)
			{
				if (Overpowered.grabDelay == 0f)
				{
					Overpowered.grabDelay = ((takeMyHand_HandLink2.rejectGrabsUntilTimestamp > Time.time) ? takeMyHand_HandLink2.rejectGrabsUntilTimestamp : (Time.time + 1f));
				}
				if (Time.time > Overpowered.grabDelay)
				{
					takeMyHand_HandLink.TentacleTryCreateLink(takeMyHand_HandLink2);
					VRRig.LocalRig.transform.position = targetTransform;
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>MENU</color><color=grey>]</color> Tried to grab " + rig.GetPlayer().NickName + ".", -1, true);
					Overpowered.grabDelay = ((takeMyHand_HandLink2.rejectGrabsUntilTimestamp > Time.time) ? takeMyHand_HandLink2.rejectGrabsUntilTimestamp : (Time.time + 1f));
				}
			}
			else if (returnOnGrab)
			{
				if (enableRigOnceDone && !VRRig.LocalRig.enabled)
				{
					VRRig.LocalRig.enabled = true;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00041B5C File Offset: 0x0003FD5C
		public static void FlingOnGrab()
		{
			if (!NetworkSystem.Instance.InRoom || VRRig.LocalRig == null)
			{
				return;
			}
			NetPlayer netPlayer = null;
			if (VRRig.LocalRig.leftHandLink.IsLinkActive() && VRRig.LocalRig.leftHandLink.grabbedPlayer != null)
			{
				netPlayer = VRRig.LocalRig.leftHandLink.grabbedPlayer;
			}
			else if (VRRig.LocalRig.rightHandLink.IsLinkActive() && VRRig.LocalRig.rightHandLink.grabbedPlayer != null)
			{
				netPlayer = VRRig.LocalRig.rightHandLink.grabbedPlayer;
			}
			if (netPlayer != null && !netPlayer.IsLocal && netPlayer != Overpowered.flingOnGrabPlayer)
			{
				VRRig x = netPlayer.VRRig();
				if (x != null)
				{
					Overpowered.flingOnGrabPlayer = netPlayer;
					Overpowered.flingOnGrabTarget = x;
					Overpowered.flingOnGrabPrimed = false;
					Overpowered.flingOnGrabNextPush = Time.time + 0.06f;
					Overpowered.flingOnGrabNextRegrab = Overpowered.flingOnGrabNextPush;
					Overpowered.flingOnGrabLaunchUntil = Time.time + 0.06f + 5f;
				}
			}
			if (Overpowered.flingOnGrabPlayer == null)
			{
				return;
			}
			if (Time.time > Overpowered.flingOnGrabLaunchUntil)
			{
				Overpowered.flingOnGrabTarget = null;
				Overpowered.flingOnGrabPlayer = null;
				return;
			}
			if (Overpowered.flingOnGrabTarget == null || Overpowered.flingOnGrabTarget.GetPlayer() != Overpowered.flingOnGrabPlayer)
			{
				Overpowered.flingOnGrabTarget = RigUtilities.GetVRRigFromPlayer(Overpowered.flingOnGrabPlayer);
			}
			if (Overpowered.flingOnGrabTarget == null)
			{
				Overpowered.flingOnGrabPlayer = null;
				return;
			}
			if (Time.time < Overpowered.flingOnGrabNextPush)
			{
				return;
			}
			bool flag = !Overpowered.flingOnGrabPrimed;
			Overpowered.flingOnGrabNextPush = Time.time + 0.1f;
			Vector3 forward = VRRig.LocalRig.transform.forward;
			Vector3 vector = Overpowered.flingOnGrabTarget.transform.position - VRRig.LocalRig.transform.position;
			Vector3 a = (vector.sqrMagnitude > 0.01f) ? vector.normalized : forward;
			Vector3 vector2 = VRRig.LocalRig.LatestVelocity();
			if (vector2.sqrMagnitude > 1f)
			{
				a = Vector3.Lerp(a, vector2.normalized, 0.3f);
			}
			if (a.sqrMagnitude < 0.0001f)
			{
				a = forward;
			}
			float d = flag ? 0.55f : 0.08f;
			Vector3 vector3 = (a.normalized + Vector3.up * d).normalized * 20f;
			NetworkView netView = Overpowered.flingOnGrabTarget.GetNetView();
			if (netView == null)
			{
				return;
			}
			if (flag || Time.time >= Overpowered.flingOnGrabNextRegrab)
			{
				netView.SendRPC("GrabbedByPlayer", Overpowered.flingOnGrabPlayer, new object[]
				{
					true,
					false,
					false
				});
				Overpowered.flingOnGrabPrimed = true;
				Overpowered.flingOnGrabNextRegrab = Time.time + 1.05f;
			}
			netView.SendRPC("DroppedByPlayer", Overpowered.flingOnGrabPlayer, new object[]
			{
				vector3
			});
			Main.RPCProtection();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00041E3C File Offset: 0x0004003C
		public static void SpazPropHuntObjects()
		{
			if (Time.time > Overpowered.propHuntSpazDelay)
			{
				Overpowered.propHuntSpazDelay = Time.time + 0.1f;
				Overpowered.propHuntSpazMode = !Overpowered.propHuntSpazMode;
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				if (NetworkSystem.Instance.InRoom && GorillaGameManager.instance.GameType() == GameModeType.PropHunt)
				{
					GorillaPropHuntGameManager gorillaPropHuntGameManager = (GorillaPropHuntGameManager)GorillaGameManager.instance;
					gorillaPropHuntGameManager._ph_timeRoundStartedMillis = (Overpowered.propHuntSpazMode ? 1L : 2L);
					gorillaPropHuntGameManager._ph_randomSeed = Random.Range(1, int.MaxValue);
				}
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00041ED4 File Offset: 0x000400D4
		public static void SpazPropHunt()
		{
			if (Time.time > Overpowered.propHuntSpazDelay)
			{
				Overpowered.propHuntSpazDelay = Time.time + 0.1f;
				Overpowered.propHuntSpazMode = !Overpowered.propHuntSpazMode;
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				if (NetworkSystem.Instance.InRoom && GorillaGameManager.instance.GameType() == GameModeType.PropHunt)
				{
					((GorillaPropHuntGameManager)GorillaGameManager.instance)._ph_timeRoundStartedMillis = ((!Overpowered.propHuntSpazMode) ? 1L : 0L);
				}
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00041F58 File Offset: 0x00040158
		public static void CreateItem(object target, int hash, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angVelocity, long sendData = 0L, GameEntityManager manager = null)
		{
			Overpowered.<>c__DisplayClass98_0 CS$<>8__locals1 = new Overpowered.<>c__DisplayClass98_0();
			CS$<>8__locals1.hash = hash;
			CS$<>8__locals1.gameEntityManager = (manager ?? ManagerRegistry.GhostReactor.GameEntityManager);
			if (NetworkSystem.Instance.IsMasterClient)
			{
				if (CS$<>8__locals1.gameEntityManager.m_RpcSpamChecks.m_callLimiters[0].CanCallNow(null, false))
				{
					int num = CS$<>8__locals1.gameEntityManager.CreateTypeNetId(CS$<>8__locals1.hash);
					NetPlayer netPlayer = target as NetPlayer;
					if (netPlayer != null)
					{
						target = RigUtilities.NetPlayerToPlayer(netPlayer);
					}
					object[] parameters = new object[]
					{
						new int[]
						{
							num
						},
						new int[]
						{
							CS$<>8__locals1.hash
						},
						new long[]
						{
							BitPackUtils.PackWorldPosForNetwork(position)
						},
						new int[]
						{
							BitPackUtils.PackQuaternionForNetwork(rotation)
						},
						new long[]
						{
							sendData
						},
						new int[]
						{
							CS$<>8__locals1.gameEntityManager.GetInvalidNetId()
						}
					};
					if (target is RpcTarget)
					{
						RpcTarget target2 = (RpcTarget)target;
						CS$<>8__locals1.gameEntityManager.photonView.RPC("CreateItemRPC", target2, parameters);
					}
					else
					{
						Player player = target as Player;
						if (player != null)
						{
							CS$<>8__locals1.gameEntityManager.photonView.RPC("CreateItemRPC", player, parameters);
						}
					}
					if ((velocity != Vector3.zero || angVelocity != Vector3.zero || Buttons.GetIndex("Entity Gravity").enabled) && CS$<>8__locals1.gameEntityManager.m_RpcSpamChecks.m_callLimiters[5].CanCallNow(null, false))
					{
						velocity = velocity.ClampSqrMagnitude(1600f);
						object[] parameters2 = new object[]
						{
							num,
							true,
							position,
							rotation,
							velocity,
							angVelocity,
							PhotonNetwork.LocalPlayer,
							PhotonNetwork.Time
						};
						if (target is RpcTarget)
						{
							RpcTarget target3 = (RpcTarget)target;
							CS$<>8__locals1.gameEntityManager.photonView.RPC("ThrowEntityRPC", target3, parameters2);
						}
						else
						{
							Player player2 = target as Player;
							if (player2 != null)
							{
								CS$<>8__locals1.gameEntityManager.photonView.RPC("ThrowEntityRPC", player2, parameters2);
							}
						}
					}
				}
				Main.RPCProtection();
				return;
			}
			float maxDistance = 12f;
			if (Vector3.Distance(Main.ServerLeftHandPos, position) > maxDistance)
			{
				position = Main.ServerLeftHandPos + (position - Main.ServerLeftHandPos).normalized * maxDistance;
			}
			GamePlayer gamePlayer = GamePlayer.GetGamePlayer(PhotonNetwork.LocalPlayer);
			if (gamePlayer.IsHoldingEntity(CS$<>8__locals1.gameEntityManager, true) && CS$<>8__locals1.gameEntityManager.m_RpcSpamChecks.m_callLimiters[0].CanCallNow(null, false))
			{
				VRRig.LocalRig.enabled = true;
				if (Main.ServerLeftHandPos.Distance(position) >= maxDistance)
				{
					return;
				}
				CS$<>8__locals1.gameEntityManager.GetGameEntity(gamePlayer.GetGrabbedGameEntityId(GamePlayer.GetHandIndex(true))).RequestThrow(true, position, rotation, velocity, angVelocity, CS$<>8__locals1.gameEntityManager);
			}
			List<GameEntity> list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(CS$<>8__locals1.gameEntityManager.entities, (GameEntity e) => e != null && e.typeId == CS$<>8__locals1.hash && Vector3.Distance(Main.ServerLeftHandPos, e.transform.position) < maxDistance && Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, e.transform.position) > 3f && CS$<>8__locals1.gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)));
			if (list.Count <= 0)
			{
				list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(CS$<>8__locals1.gameEntityManager.entities, (GameEntity e) => e != null && e.typeId == CS$<>8__locals1.hash && Vector3.Distance(Main.ServerLeftHandPos, e.transform.position) < maxDistance && CS$<>8__locals1.gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)));
			}
			if (list.Count <= 0)
			{
				list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(CS$<>8__locals1.gameEntityManager.entities, (GameEntity e) => e != null && e.typeId == CS$<>8__locals1.hash && CS$<>8__locals1.gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)));
			}
			if (list.Count <= 0)
			{
				list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(CS$<>8__locals1.gameEntityManager.entities, (GameEntity e) => e != null && e.typeId == CS$<>8__locals1.hash));
			}
			if (list.Count <= 0)
			{
				return;
			}
			GameEntity gameEntity = Enumerable.FirstOrDefault<GameEntity>(Enumerable.OrderByDescending<GameEntity, float>(list, (GameEntity entity) => entity.transform.position.Distance(GorillaTagger.Instance.bodyCollider.transform.position)));
			if (Vector3.Distance(gameEntity.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > maxDistance)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = gameEntity.transform.position - Vector3.one * 5f;
				if (Overpowered.CritterCoroutine != null)
				{
					CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
				}
				Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
			}
			if (Vector3.Distance(gameEntity.transform.position, Main.ServerPos) < maxDistance && CS$<>8__locals1.gameEntityManager.m_RpcSpamChecks.m_callLimiters[0].CanCallNow(null, false))
			{
				gameEntity.transform.position = GorillaTagger.Instance.rightHandTransform.position;
				gameEntity.transform.rotation = RandomUtilities.RandomQuaternion(360f);
				gameEntity.RequestGrab(true, Vector3.zero, Quaternion.identity, CS$<>8__locals1.gameEntityManager);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x000424EC File Offset: 0x000406EC
		public static void CreateItems(object target, int[] hashes, Vector3[] positions, Quaternion[] rotations, long[] sendData = null, GameEntityManager manager = null)
		{
			GameEntityManager gameEntityManager = manager ?? ManagerRegistry.GhostReactor.GameEntityManager;
			if (NetworkSystem.Instance.IsMasterClient)
			{
				if (gameEntityManager.m_RpcSpamChecks.m_callLimiters[1].CanCallNow(null, false))
				{
					NetPlayer netPlayer = target as NetPlayer;
					if (netPlayer != null)
					{
						target = RigUtilities.NetPlayerToPlayer(netPlayer);
					}
					if (sendData == null)
					{
						sendData = Enumerable.ToArray<long>(Enumerable.Repeat<long>(0L, hashes.Length));
					}
					byte[] array = new byte[15360];
					BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
					binaryWriter.Write(hashes.Length);
					for (int i = 0; i < hashes.Length; i++)
					{
						binaryWriter.Write(manager.CreateTypeNetId(hashes[i]));
						binaryWriter.Write(hashes[i]);
						binaryWriter.Write(BitPackUtils.PackWorldPosForNetwork(positions[i]));
						binaryWriter.Write(BitPackUtils.PackQuaternionForNetwork(rotations[i]));
						binaryWriter.Write(sendData[i]);
						binaryWriter.Write(gameEntityManager.GetInvalidNetId());
					}
					byte[] array2 = GZipStream.CompressBuffer(array);
					object[] parameters = new object[]
					{
						(int)manager.zone,
						array2
					};
					if (target is RpcTarget)
					{
						RpcTarget target2 = (RpcTarget)target;
						gameEntityManager.photonView.RPC("CreateItemsRPC", target2, parameters);
					}
					else
					{
						Player player = target as Player;
						if (player != null)
						{
							gameEntityManager.photonView.RPC("CreateItemsRPC", player, parameters);
						}
					}
					Main.RPCProtection();
					return;
				}
			}
			else
			{
				Overpowered.CreateItem(target, hashes[0], positions[0], rotations[0], Vector3.zero, Vector3.zero, (sendData.Length != 0) ? sendData[1] : 0L, manager);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00042694 File Offset: 0x00040894
		public static Dictionary<string, int> ObjectByName
		{
			get
			{
				return Enumerable.ToDictionary<KeyValuePair<int, GameObject>, string, int>(GameEntityManager.itemPrefabFactory, (KeyValuePair<int, GameObject> prefab) => prefab.Value.name, (KeyValuePair<int, GameObject> prefab) => prefab.Key);
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x000426EC File Offset: 0x000408EC
		public static void SpamObjectGrip(int objectId)
		{
			if (Main.rightGrab)
			{
				Overpowered.CreateItem(RpcTarget.All, objectId, GorillaTagger.Instance.rightHandTransform.position, RandomUtilities.RandomQuaternion(360f), GorillaTagger.Instance.rightHandTransform.forward * Main.ShootStrength, Vector3.zero, 0L, null);
			}
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00042748 File Offset: 0x00040948
		public static void SpamEntityGrip()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.ObjectByName, (KeyValuePair<string, int> x) => x.Value));
			Overpowered.SpamObjectGrip(array[Random.Range(0, array.Length)]);
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00042794 File Offset: 0x00040994
		public static void ToolSpamGrip()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Enumerable.Where<KeyValuePair<string, int>>(Overpowered.ObjectByName, (KeyValuePair<string, int> x) => x.Key.Contains("Tool")), (KeyValuePair<string, int> x) => x.Value));
			Overpowered.SpamObjectGrip(array[Random.Range(0, array.Length)]);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00042804 File Offset: 0x00040A04
		public static void ToolSpamGun()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Enumerable.Where<KeyValuePair<string, int>>(Overpowered.ObjectByName, (KeyValuePair<string, int> x) => x.Key.Contains("Tool")), (KeyValuePair<string, int> x) => x.Value));
			Overpowered.SpamObjectGun(array[Random.Range(0, array.Length)]);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00042874 File Offset: 0x00040A74
		public static void SpamObjectGun(int objectId)
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					Overpowered.CreateItem(RpcTarget.All, objectId, item.transform.position, RandomUtilities.RandomQuaternion(360f), Vector3.zero, Vector3.zero, 0L, null);
				}
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x000428D4 File Offset: 0x00040AD4
		public static void SpamEntityGun()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.ObjectByName, (KeyValuePair<string, int> x) => x.Value));
			Overpowered.SpamObjectGun(array[Random.Range(0, array.Length)]);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00042920 File Offset: 0x00040B20
		public static void RainEntities()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.ObjectByName, (KeyValuePair<string, int> x) => x.Value));
			Overpowered.CreateItem(RpcTarget.All, array[Random.Range(0, array.Length)], VRRig.LocalRig.transform.position + new Vector3(Random.Range(-3f, 3f), 4f, Random.Range(-3f, 3f)), Quaternion.identity, Vector3.down, Vector3.zero, 0L, null);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x000429C0 File Offset: 0x00040BC0
		public static void EntityAura()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.ObjectByName, (KeyValuePair<string, int> x) => x.Value));
			Overpowered.CreateItem(RpcTarget.All, array[Random.Range(0, array.Length)], VRRig.LocalRig.transform.position + RandomUtilities.RandomVector3(1f).normalized * 2f, Quaternion.identity, Vector3.down, Vector3.zero, 0L, null);
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00042A54 File Offset: 0x00040C54
		public static void EntityFountain()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.ObjectByName, (KeyValuePair<string, int> x) => x.Value));
			Overpowered.CreateItem(RpcTarget.All, array[Random.Range(0, array.Length)], VRRig.LocalRig.transform.position + Vector3.up * 3f, Quaternion.identity, RandomUtilities.RandomVector3(15f), Vector3.zero, 0L, null);
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00042AE0 File Offset: 0x00040CE0
		public static void GhostReactorTextGun()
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
						Overpowered.CreateItems(RpcTarget.All, Enumerable.ToArray<int>(Enumerable.Repeat<int>(Overpowered.ObjectByName["GhostReactorCollectibleFlower"], list.Count)), list.ToArray(), Enumerable.ToArray<Quaternion>(Enumerable.Repeat<Quaternion>(Quaternion.identity, list.Count)), null, null);
						Overpowered.characterIndex++;
						return;
					}
				}
				else
				{
					Overpowered.characterIndex = 0;
					Overpowered.basePosition = null;
				}
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00042C64 File Offset: 0x00040E64
		public static void SuperInfectionTextGun()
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
						Overpowered.CreateItems(RpcTarget.All, Enumerable.ToArray<int>(Enumerable.Repeat<int>(Overpowered.GadgetByName["SIGadgetDashYoyo"], list.Count)), list.ToArray(), Enumerable.ToArray<Quaternion>(Enumerable.Repeat<Quaternion>(Quaternion.identity, list.Count)), null, ManagerRegistry.SuperInfection.GameEntityManager);
						Overpowered.characterIndex++;
						return;
					}
				}
				else
				{
					Overpowered.characterIndex = 0;
					Overpowered.basePosition = null;
				}
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00042DEB File Offset: 0x00040FEB
		public static IEnumerator DrawSmallDelay(Vector3 position, int id, GameEntityManager manager)
		{
			Overpowered.<DrawSmallDelay>d__118 <DrawSmallDelay>d__ = new Overpowered.<DrawSmallDelay>d__118(0);
			<DrawSmallDelay>d__.position = position;
			<DrawSmallDelay>d__.id = id;
			<DrawSmallDelay>d__.manager = manager;
			return <DrawSmallDelay>d__;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00042E08 File Offset: 0x00041008
		public static void GhostReactorDrawGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					CoroutineManager.instance.StartCoroutine(Overpowered.DrawSmallDelay(item.transform.position, Overpowered.ObjectByName["GhostReactorCollectibleCore"], ManagerRegistry.GhostReactor.GameEntityManager));
				}
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00042E68 File Offset: 0x00041068
		public static void SuperInfectionDrawGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.GadgetByName, (KeyValuePair<string, int> element) => element.Value));
					CoroutineManager.instance.StartCoroutine(Overpowered.DrawSmallDelay(item.transform.position, array[Random.Range(0, array.Length)], ManagerRegistry.SuperInfection.GameEntityManager));
				}
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00042EF4 File Offset: 0x000410F4
		public static void DestroyEntityGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Overpowered.destroyDelay)
				{
					GameEntity gameEntity = null;
					float num = float.MaxValue;
					foreach (GameEntity gameEntity2 in ManagerRegistry.GhostReactor.GameEntityManager.entities)
					{
						if (gameEntity2 != null)
						{
							float num2 = Vector3.Distance(item.transform.position, gameEntity2.transform.position);
							if (num2 < 0.75f && num2 < num)
							{
								gameEntity = gameEntity2;
								num = num2;
							}
						}
					}
					if (gameEntity != null)
					{
						Overpowered.destroyDelay = Time.time + 0.02f;
						if (NetworkSystem.Instance.IsMasterClient)
						{
							ManagerRegistry.GhostReactor.GameEntityManager.photonView.RPC("DestroyItemRPC", RpcTarget.All, new object[]
							{
								new int[]
								{
									gameEntity.GetNetId()
								}
							});
							Main.RPCProtection();
							return;
						}
						gameEntity.RequestGrab(true, Vector3.zero, Quaternion.identity, null);
						gameEntity.RequestThrow(true, GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 14f, Quaternion.identity, Vector3.zero, Vector3.zero, null);
					}
				}
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00043070 File Offset: 0x00041270
		public static void InfiniteResources()
		{
			SIPlayer siplayer = SIPlayer.Get(NetworkSystem.Instance.LocalPlayer.ActorNumber);
			for (int i = 0; i < siplayer.CurrentProgression.resourceArray.Length; i++)
			{
				siplayer.CurrentProgression.resourceArray[i] = int.MaxValue;
			}
			if (Time.time > Overpowered.resourceIncrementDelay)
			{
				Overpowered.resourceIncrementDelay = Time.time + 1f;
				for (int j = 0; j < 6; j++)
				{
					SIResource.ResourceType resourceType = (SIResource.ResourceType)j;
					ProgressionManager.Instance.IncrementSIResource(resourceType.ToString(), null, delegate(string error)
					{
						Overpowered.resourceIncrementDelay = Time.time + 10f;
					});
				}
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00043120 File Offset: 0x00041320
		public static void CompleteAllQuests()
		{
			for (int i = 0; i < SIProgression.Instance.activeQuestIds.Length; i++)
			{
				RotatingQuest questById = SIProgression.Instance.questSourceList.GetQuestById(SIProgression.Instance.activeQuestIds[i]);
				questById.SetProgress(questById.requiredOccurenceCount);
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0004316C File Offset: 0x0004136C
		public static void ClaimAllTerminals()
		{
			foreach (SICombinedTerminal sicombinedTerminal in ManagerRegistry.SuperInfection.ZoneSuperInfection.siTerminals)
			{
				if (sicombinedTerminal != null)
				{
					sicombinedTerminal.PlayerHandScanned(NetworkSystem.Instance.LocalPlayer.ActorNumber);
				}
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x000431B0 File Offset: 0x000413B0
		public static void UnlockAllGadgets()
		{
			SIGadgetAllowedPatch.enabled = true;
			SIGadgetSlotPatch.enabled = true;
			SIProgression instance = SIProgression.Instance;
			if (instance == null)
			{
				return;
			}
			bool[][] unlockedTechTreeData = instance.unlockedTechTreeData;
			if (unlockedTechTreeData == null)
			{
				return;
			}
			bool flag = false;
			foreach (bool[] array in unlockedTechTreeData)
			{
				if (array != null)
				{
					for (int j = 0; j < array.Length; j++)
					{
						if (!array[j])
						{
							array[j] = true;
							flag = true;
						}
					}
				}
			}
			if (flag && NetworkSystem.Instance.InRoom && SIPlayer.LocalPlayer != null)
			{
				SIPlayer.SetAndBroadcastProgression();
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00043240 File Offset: 0x00041440
		public static void DisableUnlockAllGadgets()
		{
			SIGadgetAllowedPatch.enabled = false;
			SIGadgetSlotPatch.enabled = false;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00043250 File Offset: 0x00041450
		public static void DebugBlasterAimbot()
		{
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

		// Token: 0x0600073B RID: 1851 RVA: 0x000433AC File Offset: 0x000415AC
		public static SIGadgetChargeBlaster GetBlaster()
		{
			ControllerInputPoller.instance.leftGrab = true;
			ControllerInputPoller.instance.leftControllerGripFloat = 1f;
			int hash = Overpowered.GadgetByName["MegaChargeBlasterGadget"];
			GameEntityManager gameEntityManager = ManagerRegistry.SuperInfection.GameEntityManager;
			GamePlayer gamePlayer = GamePlayer.GetGamePlayer(PhotonNetwork.LocalPlayer);
			if (gamePlayer.IsHoldingEntity(gameEntityManager, true))
			{
				GameEntity gameEntity = gameEntityManager.GetGameEntity(gamePlayer.GetGrabbedGameEntityId(GamePlayer.GetHandIndex(true)));
				SIGadgetChargeBlaster result;
				if (gameEntity.gameObject.TryGetComponent<SIGadgetChargeBlaster>(out result))
				{
					return result;
				}
				gameEntity.RequestThrow(true, gameEntity.transform.position, gameEntity.transform.rotation, Vector3.zero, Vector3.zero, gameEntityManager);
			}
			else if (NetworkSystem.Instance.IsMasterClient)
			{
				if (Overpowered.spawnedNetId != null && Overpowered.spawnedFrame > Time.frameCount - 10)
				{
					GameEntity gameEntity2 = gameEntityManager.GetGameEntity(Overpowered.spawnedNetId.Value);
					gameEntity2.RequestGrab(true, Vector3.zero, Quaternion.identity, gameEntityManager);
					SIGadgetChargeBlaster result2;
					if (gameEntity2.gameObject.TryGetComponent<SIGadgetChargeBlaster>(out result2))
					{
						return result2;
					}
				}
				if (!gameEntityManager.m_RpcSpamChecks.m_callLimiters[0].CanCallNow(null, false))
				{
					return null;
				}
				int num = gameEntityManager.CreateTypeNetId(hash);
				object[] parameters = new object[]
				{
					new int[]
					{
						num
					},
					new int[]
					{
						hash
					},
					new long[]
					{
						BitPackUtils.PackWorldPosForNetwork(GorillaTagger.Instance.leftHandTransform.position)
					},
					new int[]
					{
						BitPackUtils.PackQuaternionForNetwork(GorillaTagger.Instance.leftHandTransform.rotation)
					},
					new long[1],
					new int[]
					{
						gameEntityManager.GetInvalidNetId()
					}
				};
				gameEntityManager.photonView.RPC("CreateItemRPC", RpcTarget.All, parameters);
				Overpowered.spawnedNetId = new int?(num);
				Overpowered.spawnedFrame = Time.frameCount;
				Main.RPCProtection();
			}
			else
			{
				Vector3 vector = GorillaTagger.Instance.leftHandTransform.position;
				float maxDistance = 12f;
				if (Vector3.Distance(Main.ServerLeftHandPos, vector) > maxDistance)
				{
					vector = Main.ServerLeftHandPos + (vector - Main.ServerLeftHandPos).normalized * maxDistance;
				}
				List<GameEntity> list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(gameEntityManager.entities, (GameEntity e) => e != null && e.typeId == hash && Vector3.Distance(Main.ServerLeftHandPos, e.transform.position) < maxDistance && Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, e.transform.position) > 3f && gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)));
				if (list.Count <= 0)
				{
					list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(gameEntityManager.entities, (GameEntity e) => e != null && e.typeId == hash && Vector3.Distance(Main.ServerLeftHandPos, e.transform.position) < maxDistance && gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)));
				}
				if (list.Count <= 0)
				{
					list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(gameEntityManager.entities, (GameEntity e) => e != null && e.typeId == hash && gameEntityManager.ValidateGrab(e, PhotonNetwork.LocalPlayer.actorNumber, true)));
				}
				if (list.Count <= 0)
				{
					list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(gameEntityManager.entities, (GameEntity e) => e != null && e.typeId == hash));
				}
				if (list.Count <= 0)
				{
					return null;
				}
				GameEntity gameEntity3 = Enumerable.FirstOrDefault<GameEntity>(Enumerable.OrderByDescending<GameEntity, float>(list, (GameEntity entity) => entity.transform.position.Distance(GorillaTagger.Instance.bodyCollider.transform.position)));
				if (Vector3.Distance(gameEntity3.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > maxDistance)
				{
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = gameEntity3.transform.position - Vector3.one * 5f;
					if (Overpowered.CritterCoroutine != null)
					{
						CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
					}
					Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
				}
				if (Vector3.Distance(gameEntity3.transform.position, Main.ServerPos) < maxDistance && gameEntityManager.m_RpcSpamChecks.m_callLimiters[0].CanCallNow(null, false))
				{
					gameEntity3.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					gameEntity3.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					gameEntity3.RequestGrab(true, Vector3.zero, Quaternion.identity, gameEntityManager);
					Main.RPCProtection();
				}
			}
			return null;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0004387C File Offset: 0x00041A7C
		public static void BetaFireBlaster(Vector3 position, Vector3 direction)
		{
			SIGadgetChargeBlaster blaster = Overpowered.GetBlaster();
			if (blaster == null)
			{
				return;
			}
			Quaternion rotation = Quaternion.LookRotation(direction);
			if (Time.time < Overpowered.blasterDelay)
			{
				return;
			}
			Overpowered.blasterDelay = Time.time + SIPlayer.LocalPlayer.clientToClientRPCLimiter.GetDelay(false);
			if ((position - GorillaTagger.Instance.leftHandTransform.position).magnitude > blaster.blaster.maxLagDistance)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = position - Vector3.one;
				if (Overpowered.BlasterCoroutine != null)
				{
					CoroutineManager.instance.StopCoroutine(Overpowered.BlasterCoroutine);
				}
				Overpowered.BlasterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
			}
			blaster.blaster.lastFired = 0f;
			blaster.FireProjectile(blaster.maxChargeDiff, blaster.blaster.NextFireId(), position, rotation);
			Main.RPCProtection();
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00043970 File Offset: 0x00041B70
		public static void BetaFireBlaster(Vector3 position, Vector3 direction, NetPlayer target, bool ignoreDistnace = false)
		{
			float num;
			Overpowered.perPlayerDictionary.TryGetValue(target, out num);
			Quaternion quaternion = Quaternion.LookRotation(direction);
			if (Time.time < num)
			{
				return;
			}
			SIGadgetChargeBlaster blaster = Overpowered.GetBlaster();
			if (blaster == null)
			{
				return;
			}
			Overpowered.perPlayerDictionary[target] = Time.time + SIPlayer.LocalPlayer.clientToClientRPCLimiter.GetDelay(false);
			if (!ignoreDistnace && (position - GorillaTagger.Instance.leftHandTransform.position).magnitude > blaster.blaster.maxLagDistance)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = position - Vector3.one;
				if (Overpowered.BlasterCoroutine != null)
				{
					CoroutineManager.instance.StopCoroutine(Overpowered.BlasterCoroutine);
				}
				Overpowered.BlasterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
			}
			blaster.blaster.lastFired = 0f;
			SuperInfectionManager simanagerForZone = SuperInfectionManager.GetSIManagerForZone(blaster.blaster.gameEntity.manager.zone);
			if (simanagerForZone != null)
			{
				simanagerForZone.photonView.RPC("SIClientToClientRPC", target.GetPlayer(), new object[]
				{
					3,
					new object[]
					{
						blaster.blaster.gameEntity.GetNetId(),
						0,
						new object[]
						{
							blaster.maxChargeDiff,
							blaster.blaster.NextFireId(),
							position,
							quaternion
						}
					}
				});
			}
			Main.RPCProtection();
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00043B0A File Offset: 0x00041D0A
		public static void BlasterLaserSpam()
		{
			if (Main.rightGrab)
			{
				Overpowered.BetaFireBlaster(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.forward);
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00043B38 File Offset: 0x00041D38
		public static void BlasterFlingGun(Vector3 direction)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.BetaFireBlaster(Main.lockTarget.transform.position, direction.normalized);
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

		// Token: 0x06000740 RID: 1856 RVA: 0x00043BD0 File Offset: 0x00041DD0
		public static void BlasterFlingAll(Vector3 direction)
		{
			if (Overpowered.GetBlaster() == null)
			{
				SerializePatch.OverrideSerialization = null;
			}
			else if (SerializePatch.OverrideSerialization == null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 position = VRRig.LocalRig.transform.position;
					foreach (NetPlayer netPlayer2 in NetworkSystem.Instance.PlayerListOthers)
					{
						VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer2);
						VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position - Vector3.up;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer2.ActorNumber
							}
						}, 0, 0f);
					}
					Main.RPCProtection();
					VRRig.LocalRig.transform.position = position;
					return false;
				};
			}
			foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
			{
				Overpowered.BetaFireBlaster(RigUtilities.GetVRRigFromPlayer(netPlayer).transform.position, direction, netPlayer, true);
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00043C54 File Offset: 0x00041E54
		public static void BlasterFlingTowardsGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.BetaFireBlaster(Main.lockTarget.transform.position, GorillaTagger.Instance.bodyCollider.transform.position - Main.lockTarget.transform.position);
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

		// Token: 0x06000742 RID: 1858 RVA: 0x00043D10 File Offset: 0x00041F10
		public static void BlasterFlingTowardsAll()
		{
			if (Overpowered.GetBlaster() == null)
			{
				SerializePatch.OverrideSerialization = null;
			}
			else if (SerializePatch.OverrideSerialization == null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 position = VRRig.LocalRig.transform.position;
					foreach (NetPlayer netPlayer2 in NetworkSystem.Instance.PlayerListOthers)
					{
						VRRig vrrigFromPlayer2 = RigUtilities.GetVRRigFromPlayer(netPlayer2);
						VRRig.LocalRig.transform.position = vrrigFromPlayer2.transform.position - Vector3.up;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer2.ActorNumber
							}
						}, 0, 0f);
					}
					Main.RPCProtection();
					VRRig.LocalRig.transform.position = position;
					return false;
				};
			}
			foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
			{
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
				Overpowered.BetaFireBlaster(vrrigFromPlayer.transform.position, GorillaTagger.Instance.bodyCollider.transform.position - vrrigFromPlayer.transform.position, netPlayer, true);
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00043DB8 File Offset: 0x00041FB8
		public static void BlasterFlingAwayGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.BetaFireBlaster(Main.lockTarget.transform.position, Main.lockTarget.transform.position - GorillaTagger.Instance.bodyCollider.transform.position);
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

		// Token: 0x06000744 RID: 1860 RVA: 0x00043E74 File Offset: 0x00042074
		public static void BlasterFlingAwayAll()
		{
			if (Overpowered.GetBlaster() == null)
			{
				SerializePatch.OverrideSerialization = null;
			}
			else if (SerializePatch.OverrideSerialization == null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 position = VRRig.LocalRig.transform.position;
					foreach (NetPlayer netPlayer2 in NetworkSystem.Instance.PlayerListOthers)
					{
						VRRig vrrigFromPlayer2 = RigUtilities.GetVRRigFromPlayer(netPlayer2);
						VRRig.LocalRig.transform.position = vrrigFromPlayer2.transform.position - Vector3.up;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer2.ActorNumber
							}
						}, 0, 0f);
					}
					Main.RPCProtection();
					VRRig.LocalRig.transform.position = position;
					return false;
				};
			}
			foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
			{
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
				Overpowered.BetaFireBlaster(vrrigFromPlayer.transform.position, vrrigFromPlayer.transform.position - GorillaTagger.Instance.bodyCollider.transform.position, netPlayer, true);
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00043F1C File Offset: 0x0004211C
		public static void BlasterKickGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.BetaFireBlaster(Main.lockTarget.transform.position, (Main.lockTarget.transform.position.z < -28.5f) ? (new Vector3(-47.82025f, 6.460508f, -29.04836f) - Main.lockTarget.transform.position).normalized : ((Main.lockTarget.transform.position.z < -23f) ? new Vector3(-50f, 0f, 50f) : Vector3.left));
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

		// Token: 0x06000746 RID: 1862 RVA: 0x0004403C File Offset: 0x0004223C
		public static void BlasterKickAll()
		{
			if (Overpowered.GetBlaster() == null)
			{
				SerializePatch.OverrideSerialization = null;
			}
			else if (SerializePatch.OverrideSerialization == null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 position = VRRig.LocalRig.transform.position;
					foreach (NetPlayer netPlayer2 in NetworkSystem.Instance.PlayerListOthers)
					{
						VRRig vrrigFromPlayer2 = RigUtilities.GetVRRigFromPlayer(netPlayer2);
						VRRig.LocalRig.transform.position = vrrigFromPlayer2.transform.position - Vector3.up;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer2.ActorNumber
							}
						}, 0, 0f);
					}
					Main.RPCProtection();
					VRRig.LocalRig.transform.position = position;
					return false;
				};
			}
			foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
			{
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
				Overpowered.BetaFireBlaster(vrrigFromPlayer.transform.position, (vrrigFromPlayer.transform.position.z < -28.5f) ? (new Vector3(-47.82025f, 6.460508f, -29.04836f) - vrrigFromPlayer.transform.position).normalized : ((vrrigFromPlayer.transform.position.z < -23f) ? new Vector3(-50f, 0f, 50f) : Vector3.left), netPlayer, true);
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00044140 File Offset: 0x00042340
		public static void BlasterCrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.BetaFireBlaster(Main.lockTarget.transform.position, (Main.lockTarget.transform.position.y > 55f) ? Vector3.right : Vector3.up);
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

		// Token: 0x06000748 RID: 1864 RVA: 0x000441FC File Offset: 0x000423FC
		public static void BlasterCrashAll()
		{
			if (Overpowered.GetBlaster() == null)
			{
				SerializePatch.OverrideSerialization = null;
			}
			else if (SerializePatch.OverrideSerialization == null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 position = VRRig.LocalRig.transform.position;
					foreach (NetPlayer netPlayer2 in NetworkSystem.Instance.PlayerListOthers)
					{
						VRRig vrrigFromPlayer2 = RigUtilities.GetVRRigFromPlayer(netPlayer2);
						VRRig.LocalRig.transform.position = vrrigFromPlayer2.transform.position - Vector3.up;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer2.ActorNumber
							}
						}, 0, 0f);
					}
					Main.RPCProtection();
					VRRig.LocalRig.transform.position = position;
					return false;
				};
			}
			foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
			{
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
				Overpowered.BetaFireBlaster(vrrigFromPlayer.transform.position, (vrrigFromPlayer.transform.position.y > 55f) ? Vector3.right : Vector3.up, netPlayer, true);
			}
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000442A4 File Offset: 0x000424A4
		public static void BlasterControlGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Main.lockTarget.Distance(GorillaTagger.Instance.bodyCollider.transform.position) > 0.5f)
				{
					Overpowered.BetaFireBlaster(Main.lockTarget.transform.position, GorillaTagger.Instance.bodyCollider.transform.position - Main.lockTarget.transform.position);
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00044388 File Offset: 0x00042588
		public static Dictionary<string, int> GadgetByName
		{
			get
			{
				return Enumerable.ToDictionary<KeyValuePair<int, GameObject>, string, int>(GameEntityManager.itemPrefabFactory, (KeyValuePair<int, GameObject> prefab) => prefab.Value.name, (KeyValuePair<int, GameObject> prefab) => prefab.Key);
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000443E0 File Offset: 0x000425E0
		public static void SpamGadgetGrip(int objectId)
		{
			if (Main.rightGrab)
			{
				Overpowered.CreateItem(RpcTarget.All, objectId, GorillaTagger.Instance.rightHandTransform.position, RandomUtilities.RandomQuaternion(360f), GorillaTagger.Instance.rightHandTransform.forward * Main.ShootStrength, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00044440 File Offset: 0x00042640
		public static void SpamGadgetGun(int objectId)
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					Overpowered.CreateItem(RpcTarget.All, objectId, item.transform.position, RandomUtilities.RandomQuaternion(360f), Vector3.zero, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
				}
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000444A4 File Offset: 0x000426A4
		public static void GadgetSpamGrip()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.GadgetByName, (KeyValuePair<string, int> element) => element.Value));
			Overpowered.SpamGadgetGrip(array[Random.Range(0, array.Length)]);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x000444F0 File Offset: 0x000426F0
		public static void GadgetSpamGun()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.GadgetByName, (KeyValuePair<string, int> element) => element.Value));
			Overpowered.SpamGadgetGun(array[Random.Range(0, array.Length)]);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0004453C File Offset: 0x0004273C
		public static void RainGadgets()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.GadgetByName, (KeyValuePair<string, int> element) => element.Value));
			Overpowered.CreateItem(RpcTarget.All, array[Random.Range(0, array.Length)], VRRig.LocalRig.transform.position + new Vector3(Random.Range(-3f, 3f), 4f, Random.Range(-3f, 3f)), Quaternion.identity, Vector3.down, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x000445E0 File Offset: 0x000427E0
		public static void GadgetAura()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.GadgetByName, (KeyValuePair<string, int> element) => element.Value));
			Overpowered.CreateItem(RpcTarget.All, array[Random.Range(0, array.Length)], VRRig.LocalRig.transform.position + RandomUtilities.RandomVector3(1f).normalized * 2f, Quaternion.identity, Vector3.down, Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00044678 File Offset: 0x00042878
		public static void GadgetFountain()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Overpowered.GadgetByName, (KeyValuePair<string, int> element) => element.Value));
			Overpowered.CreateItem(RpcTarget.All, array[Random.Range(0, array.Length)], VRRig.LocalRig.transform.position + Vector3.up * 3f, Quaternion.identity, RandomUtilities.RandomVector3(15f), Vector3.zero, 0L, ManagerRegistry.SuperInfection.GameEntityManager);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00044708 File Offset: 0x00042908
		public static void ResourceSpamGrip()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Enumerable.Where<KeyValuePair<string, int>>(Overpowered.GadgetByName, (KeyValuePair<string, int> x) => x.Key.Contains("Resource")), (KeyValuePair<string, int> x) => x.Value));
			Overpowered.SpamGadgetGrip(array[Random.Range(0, array.Length)]);
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00044778 File Offset: 0x00042978
		public static void ResourceSpamGun()
		{
			int[] array = Enumerable.ToArray<int>(Enumerable.Select<KeyValuePair<string, int>, int>(Enumerable.Where<KeyValuePair<string, int>>(Overpowered.GadgetByName, (KeyValuePair<string, int> x) => x.Key.Contains("Resource")), (KeyValuePair<string, int> x) => x.Value));
			Overpowered.SpamGadgetGun(array[Random.Range(0, array.Length)]);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x000447E8 File Offset: 0x000429E8
		public static void DestroyGadgetGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Overpowered.destroyDelay)
				{
					GameEntity gameEntity = null;
					float num = float.MaxValue;
					foreach (GameEntity gameEntity2 in ManagerRegistry.SuperInfection.GameEntityManager.entities)
					{
						if (gameEntity2 != null)
						{
							float num2 = Vector3.Distance(item.transform.position, gameEntity2.transform.position);
							if (num2 < 0.75f && num2 < num)
							{
								gameEntity = gameEntity2;
								num = num2;
							}
						}
					}
					if (gameEntity != null)
					{
						Overpowered.destroyDelay = Time.time + 0.02f;
						if (NetworkSystem.Instance.IsMasterClient)
						{
							ManagerRegistry.SuperInfection.GameEntityManager.photonView.RPC("DestroyItemRPC", RpcTarget.All, new object[]
							{
								new int[]
								{
									gameEntity.GetNetId()
								}
							});
							Main.RPCProtection();
							return;
						}
						gameEntity.RequestGrab(true, Vector3.zero, Quaternion.identity, ManagerRegistry.SuperInfection.GameEntityManager);
						gameEntity.RequestThrow(true, GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 14f, Quaternion.identity, Vector3.zero, Vector3.zero, ManagerRegistry.SuperInfection.GameEntityManager);
					}
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x0004496C File Offset: 0x00042B6C
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x0004498E File Offset: 0x00042B8E
		public static HalloweenGhostChaser Lucy
		{
			get
			{
				if (Overpowered._lucy == null)
				{
					Overpowered._lucy = Main.GetObject("Environment Objects/05Maze_PersistentObjects/2025_Halloween1_PersistentObjects/Halloween Ghosts/Lucy/Halloween Ghost/FloatingChaseSkeleton").GetComponent<HalloweenGhostChaser>();
				}
				return Overpowered._lucy;
			}
			set
			{
				Overpowered._lucy = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00044996 File Offset: 0x00042B96
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x000449B8 File Offset: 0x00042BB8
		public static LurkerGhost Lurker
		{
			get
			{
				if (Overpowered._lurker == null)
				{
					Overpowered._lurker = Main.GetObject("Environment Objects/05Maze_PersistentObjects/2025_Halloween1_PersistentObjects/Halloween Ghosts/Lurker Ghost/GhostLurker_Prefab").GetComponent<LurkerGhost>();
				}
				return Overpowered._lurker;
			}
			set
			{
				Overpowered._lurker = value;
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x000449C0 File Offset: 0x00042BC0
		public static void SpawnBlueLucy()
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				lucy.timeGongStarted = Time.time;
				lucy.currentState = HalloweenGhostChaser.ChaseState.Gong;
				lucy.isSummoned = false;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00044A04 File Offset: 0x00042C04
		public static void SpawnRedLucy()
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				lucy.timeGongStarted = Time.time;
				lucy.currentState = HalloweenGhostChaser.ChaseState.Gong;
				lucy.isSummoned = true;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00044A48 File Offset: 0x00042C48
		public static void DespawnLucy()
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				lucy.currentState = HalloweenGhostChaser.ChaseState.Dormant;
				lucy.isSummoned = false;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00044A80 File Offset: 0x00042C80
		public static void LucyChase(NetPlayer player)
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				lucy.currentState = HalloweenGhostChaser.ChaseState.Chasing;
				lucy.targetPlayer = player;
				lucy.followTarget = GorillaTagger.Instance.offlineVRRig.transform;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00044ACC File Offset: 0x00042CCC
		public static void LucyChaseGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Overpowered.LucyChase(componentInParent.GetPlayer());
					}
				}
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00044B28 File Offset: 0x00042D28
		public static void LucyAttack(NetPlayer player)
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				if (Time.time > lucy.grabTime + lucy.grabDuration + 0.1f)
				{
					if (lucy.targetPlayer != player)
					{
						lucy.currentState = HalloweenGhostChaser.ChaseState.Dormant;
						Main.SendSerialize(lucy.GetView, null, 0, 0f);
					}
					lucy.currentState = HalloweenGhostChaser.ChaseState.Grabbing;
					lucy.grabTime = Time.time;
					lucy.targetPlayer = player;
					return;
				}
			}
			else
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00044BA8 File Offset: 0x00042DA8
		public static void LucyAttackGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.LucyAttack(Main.lockTarget.GetPlayer());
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

		// Token: 0x06000760 RID: 1888 RVA: 0x00044C34 File Offset: 0x00042E34
		public static void LucyHarassGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					HalloweenGhostChaser lucy = Overpowered.Lucy;
					if (lucy.IsMine)
					{
						if (Time.time > Overpowered.lucyDelay)
						{
							lucy.currentState = ((lucy.currentState == HalloweenGhostChaser.ChaseState.Grabbing) ? HalloweenGhostChaser.ChaseState.Chasing : HalloweenGhostChaser.ChaseState.Grabbing);
							lucy.transform.position = Main.lockTarget.transform.position + Vector3.up;
							lucy.currentSpeed = 0f;
							lucy.targetPlayer = Main.lockTarget.GetPlayer();
							lucy.followTarget = Main.lockTarget.transform;
							Overpowered.lucyDelay = Time.time + 0.1f;
						}
					}
					else
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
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

		// Token: 0x06000761 RID: 1889 RVA: 0x00044D5C File Offset: 0x00042F5C
		public static void LucyAttackAll()
		{
			HalloweenGhostChaser hgc = Overpowered.Lucy;
			if (SerializePatch.OverrideSerialization != null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						hgc.GetView
					}, 0, 0f);
					return false;
				};
			}
			if (hgc.IsMine)
			{
				if (Time.time > hgc.grabTime + hgc.grabDuration + 0.1f)
				{
					foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
					{
						hgc.currentState = HalloweenGhostChaser.ChaseState.Grabbing;
						hgc.grabTime = Time.time;
						hgc.targetPlayer = netPlayer;
						Main.SendSerialize(Overpowered.Lucy.GetView, new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer.ActorNumber
							}
						}, 0, 0f);
					}
					return;
				}
			}
			else
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00044E50 File Offset: 0x00043050
		public static void SpazLucy()
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				if (Time.time > Overpowered.lucyDelay)
				{
					lucy.timeGongStarted = ((lucy.timeGongStarted == 0f) ? Time.time : 0f);
					lucy.currentState = HalloweenGhostChaser.ChaseState.Gong;
					lucy.isSummoned = true;
					Overpowered.lucyDelay = Time.time + 0.1f;
					return;
				}
			}
			else
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00044EC4 File Offset: 0x000430C4
		public static void AnnoyingLucy()
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				if (Time.time > Overpowered.lucyDelay)
				{
					lucy.timeGongStarted = Time.time;
					lucy.grabTime = Time.time;
					lucy.currentState = ((lucy.currentState == HalloweenGhostChaser.ChaseState.Gong) ? HalloweenGhostChaser.ChaseState.Grabbing : HalloweenGhostChaser.ChaseState.Gong);
					lucy.targetPlayer = RigUtilities.GetRandomPlayer(true);
					Overpowered.lucyDelay = Time.time + 0.1f;
					return;
				}
			}
			else
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00044F44 File Offset: 0x00043144
		public static void BecomeLucy()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			if (Overpowered.Lucy != null)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
				Overpowered.Lucy.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
				Overpowered.Lucy.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
				Overpowered.Lucy.currentState = HalloweenGhostChaser.ChaseState.Chasing;
				Overpowered.Lucy.targetPlayer = null;
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00045018 File Offset: 0x00043218
		public static void MoveLucyGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					if (Overpowered.Lucy.IsMine)
					{
						Overpowered.Lucy.transform.position = item.transform.position + Vector3.up;
						return;
					}
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				}
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00045088 File Offset: 0x00043288
		public static void FastLucy()
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				lucy.currentSpeed = 10f;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000450BC File Offset: 0x000432BC
		public static void SlowLucy()
		{
			HalloweenGhostChaser lucy = Overpowered.Lucy;
			if (lucy.IsMine)
			{
				lucy.currentSpeed = 1f;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x000450EF File Offset: 0x000432EF
		public static void SpawnLurker()
		{
			if (Overpowered.Lurker.IsMine)
			{
				Overpowered.Lurker.currentState = LurkerGhost.ghostState.patrol;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00045118 File Offset: 0x00043318
		public static void MoveLurkerGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					if (Overpowered.Lurker.IsMine)
					{
						Overpowered.Lurker.transform.position = item.transform.position + Vector3.up;
						return;
					}
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				}
			}
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00045186 File Offset: 0x00043386
		public static void DespawnLurker()
		{
			if (Overpowered.Lurker.IsMine)
			{
				Overpowered.Lurker.currentState = LurkerGhost.ghostState.patrol;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x000451AC File Offset: 0x000433AC
		public static void LurkerAttack(NetPlayer player)
		{
			if (Overpowered.Lurker.IsMine)
			{
				if (Overpowered.Lurker.targetPlayer != player)
				{
					Overpowered.Lurker.ChangeState(LurkerGhost.ghostState.patrol);
					Main.SendSerialize(Overpowered.Lurker.GetView, null, 0, 0f);
				}
				Overpowered.Lurker.currentState = LurkerGhost.ghostState.possess;
				Overpowered.Lurker.targetPlayer = player;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00045218 File Offset: 0x00043418
		public static void LurkerAttackGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.LurkerAttack(Main.lockTarget.GetPlayer());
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

		// Token: 0x0600076D RID: 1901 RVA: 0x000452A4 File Offset: 0x000434A4
		public static void LurkerAttackAll()
		{
			if (SerializePatch.OverrideSerialization != null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						Overpowered.Lurker.GetView
					}, 0, 0f);
					return false;
				};
			}
			if (Overpowered.Lurker.IsMine)
			{
				if (Overpowered.Lurker.currentState != LurkerGhost.ghostState.possess)
				{
					foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
					{
						Overpowered.Lurker.currentState = LurkerGhost.ghostState.possess;
						Overpowered.Lurker.targetPlayer = netPlayer;
						Main.SendSerialize(Overpowered.Lucy.GetView, new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer.ActorNumber
							}
						}, 0, 0f);
					}
					return;
				}
			}
			else
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00045368 File Offset: 0x00043568
		public static void SpazLurker()
		{
			if (Overpowered.Lurker.IsMine)
			{
				if (Time.time > Overpowered.lurkerDelay)
				{
					Overpowered.Lurker.currentState = ((Overpowered.Lurker.currentState == LurkerGhost.ghostState.charge) ? LurkerGhost.ghostState.seek : LurkerGhost.ghostState.charge);
					Overpowered.Lurker.targetPlayer = RigUtilities.GetRandomPlayer(true);
					Overpowered.lurkerDelay = Time.time + 0.1f;
					return;
				}
			}
			else
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000453DC File Offset: 0x000435DC
		public static void BreakLurker()
		{
			if (Overpowered.Lurker.IsMine)
			{
				Overpowered.Lurker.currentState = ((Overpowered.Lurker.currentState == LurkerGhost.ghostState.charge) ? LurkerGhost.ghostState.possess : LurkerGhost.ghostState.charge);
				Overpowered.Lurker.targetPlayer = RigUtilities.GetRandomPlayer(true);
				Main.SendSerialize(Overpowered.Lurker.GetView, null, 0, 0f);
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00045448 File Offset: 0x00043648
		public static void AnnoyingLurker()
		{
			if (Overpowered.Lurker.IsMine)
			{
				if (Time.time > Overpowered.lurkerDelay)
				{
					Overpowered.Lurker.currentState = ((Overpowered.Lurker.currentState == LurkerGhost.ghostState.possess) ? LurkerGhost.ghostState.charge : LurkerGhost.ghostState.possess);
					Overpowered.Lurker.targetPlayer = RigUtilities.GetRandomPlayer(true);
					Overpowered.lurkerDelay = Time.time + 0.1f;
					return;
				}
			}
			else
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x000454BC File Offset: 0x000436BC
		public static void BecomeLurker()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			if (Overpowered.Lurker != null)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
				Overpowered.Lurker.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
				Overpowered.Lurker.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
				Overpowered.Lurker.currentState = LurkerGhost.ghostState.seek;
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
					{
						Overpowered.Lurker.targetPlayer = netPlayer;
						Main.SendSerialize(Overpowered.Lurker.GetView, new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer.ActorNumber
							}
						}, 0, 0f);
					}
					Main.RPCProtection();
					return false;
				};
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000455AC File Offset: 0x000437AC
		public static void BetaSetVelocityPlayer(NetPlayer victim, Vector3 velocity)
		{
			if (velocity.sqrMagnitude > 20f)
			{
				velocity = Vector3.Normalize(velocity) * 20f;
			}
			if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
			{
				RigUtilities.GetNetworkViewFromVRRig(RigUtilities.GetVRRigFromPlayer(victim)).SendRPC("GrabbedByPlayer", victim, new object[]
				{
					true,
					false,
					false
				});
				RigUtilities.GetNetworkViewFromVRRig(RigUtilities.GetVRRigFromPlayer(victim)).SendRPC("DroppedByPlayer", victim, new object[]
				{
					velocity
				});
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00045660 File Offset: 0x00043860
		public static void BetaSetVelocityTargetGroup(RpcTarget victim, Vector3 velocity)
		{
			if (velocity.sqrMagnitude > 20f)
			{
				velocity = Vector3.Normalize(velocity) * 20f;
			}
			if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
			{
				switch (victim)
				{
				case RpcTarget.All:
					using (List<VRRig>.Enumerator enumerator = VRRigExtensions.ActiveRigs.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							VRRig vrrig = enumerator.Current;
							RigUtilities.GetNetworkViewFromVRRig(vrrig).SendRPC("GrabbedByPlayer", vrrig.GetPlayer(), new object[]
							{
								true,
								false,
								false
							});
							RigUtilities.GetNetworkViewFromVRRig(vrrig).SendRPC("DroppedByPlayer", vrrig.GetPlayer(), new object[]
							{
								velocity
							});
						}
						return;
					}
					break;
				case RpcTarget.Others:
					break;
				case RpcTarget.MasterClient:
					goto IL_189;
				default:
					return;
				}
				using (IEnumerator<VRRig> enumerator2 = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						VRRig vrrig2 = enumerator2.Current;
						RigUtilities.GetNetworkViewFromVRRig(vrrig2).SendRPC("GrabbedByPlayer", vrrig2.GetPlayer(), new object[]
						{
							true,
							false,
							false
						});
						RigUtilities.GetNetworkViewFromVRRig(vrrig2).SendRPC("DroppedByPlayer", vrrig2.GetPlayer(), new object[]
						{
							velocity
						});
					}
					return;
				}
				IL_189:
				RigUtilities.GetNetworkViewFromVRRig(RigUtilities.GetVRRigFromPlayer(NetworkSystem.Instance.MasterClient)).SendRPC("GrabbedByPlayer", RpcTarget.Others, new object[]
				{
					true,
					false,
					false
				});
				RigUtilities.GetNetworkViewFromVRRig(RigUtilities.GetVRRigFromPlayer(NetworkSystem.Instance.MasterClient)).SendRPC("DroppedByPlayer", RpcTarget.Others, new object[]
				{
					velocity
				});
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00045890 File Offset: 0x00043A90
		public static void GuardianGrabGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.grabDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
						{
							RigUtilities.GetNetworkViewFromVRRig(componentInParent).SendRPC("GrabbedByPlayer", RpcTarget.Others, new object[]
							{
								true,
								false,
								false
							});
							Main.RPCProtection();
						}
						else
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
						}
						Overpowered.grabDelay = Time.time + 0.1f;
					}
				}
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00045964 File Offset: 0x00043B64
		public static void GuardianGrabAll()
		{
			if (Main.rightGrab && Time.time > Overpowered.grabDelay)
			{
				Overpowered.grabDelay = Time.time + 0.1f;
				if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
				{
					using (IEnumerator<VRRig> enumerator = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig plr) => !plr.isLocal).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							VRRig p = enumerator.Current;
							RigUtilities.GetNetworkViewFromVRRig(p).SendRPC("GrabbedByPlayer", RpcTarget.Others, new object[]
							{
								true,
								false,
								false
							});
							Main.RPCProtection();
						}
						return;
					}
				}
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00045A58 File Offset: 0x00043C58
		public static void GuardianReleaseGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.releaseDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
						{
							RigUtilities.GetNetworkViewFromVRRig(componentInParent).SendRPC("DroppedByPlayer", RpcTarget.Others, new object[]
							{
								new Vector3(0f, 0f, 0f)
							});
							Main.RPCProtection();
						}
						else
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
						}
						Overpowered.releaseDelay = Time.time + 0.1f;
					}
				}
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00045B30 File Offset: 0x00043D30
		public static void GuardianReleaseAll()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.releaseDelay)
			{
				Overpowered.releaseDelay = Time.time + 0.1f;
				if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
				{
					using (IEnumerator<VRRig> enumerator = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig plr) => !plr.isLocal).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							VRRig p = enumerator.Current;
							RigUtilities.GetNetworkViewFromVRRig(p).SendRPC("DroppedByPlayer", RpcTarget.Others, new object[]
							{
								new Vector3(0f, 0f, 0f)
							});
							Main.RPCProtection();
						}
						return;
					}
				}
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
			}
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00045C28 File Offset: 0x00043E28
		public static void GuardianFlingGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.flingDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Overpowered.BetaSetVelocityPlayer(RigUtilities.GetPlayerFromVRRig(componentInParent), new Vector3(0f, 19.9f, 0f));
						Main.RPCProtection();
						Overpowered.flingDelay = Time.time + 0.1f;
					}
				}
			}
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00045CB8 File Offset: 0x00043EB8
		public static void GuardianFlingAll()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.flingDelay)
			{
				Overpowered.flingDelay = Time.time + 0.1f;
				Overpowered.BetaSetVelocityTargetGroup(RpcTarget.Others, new Vector3(0f, 19.9f, 0f));
				Main.RPCProtection();
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00045D0C File Offset: 0x00043F0C
		public static void GuardianSpazPlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Overpowered.flingDelay)
				{
					Overpowered.BetaSetVelocityPlayer(Main.lockTarget.GetPlayer(), RandomUtilities.RandomVector3(50f));
					Main.RPCProtection();
					Overpowered.flingDelay = Time.time + 0.1f;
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

		// Token: 0x0600077B RID: 1915 RVA: 0x00045DC6 File Offset: 0x00043FC6
		public static void GuardianSpazAllPlayers()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.flingDelay)
			{
				Overpowered.flingDelay = Time.time + 0.1f;
				Overpowered.BetaSetVelocityTargetGroup(RpcTarget.Others, RandomUtilities.RandomVector3(50f));
				Main.RPCProtection();
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00045E08 File Offset: 0x00044008
		public static void BlockCrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (!NetworkSystem.Instance.IsMasterClient)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						return;
					}
					Fun.RequestCreatePiece(1934114066, new Vector3(-127.6248f, 16.99441f, -217.2094f), Quaternion.identity, 0, RigUtilities.NetPlayerToPlayer(Main.lockTarget.GetPlayer()), false, true, null, null);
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

		// Token: 0x0600077D RID: 1917 RVA: 0x00045EE8 File Offset: 0x000440E8
		public static void BlockCrashAll()
		{
			if (Main.rightTrigger > 0.5f)
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				Fun.RequestCreatePiece(1934114066, new Vector3(-127.6248f, 16.99441f, -217.2094f), Quaternion.identity, 0, RpcTarget.Others, false, true, null, null);
			}
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00045F58 File Offset: 0x00044158
		public static void AntiReportFling()
		{
			if (Time.time > Overpowered.antiReportFlingDelay)
			{
				Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
				{
					Overpowered.antiReportFlingDelay = Time.time + 0.1f;
					Overpowered.BetaSetVelocityPlayer(RigUtilities.GetPlayerFromVRRig(vrrig), (vrrig.transform.position - position) * 50f);
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName + " attempted to report you, they have been flung.", -1, true);
				});
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00045F8C File Offset: 0x0004418C
		public static bool SpecialTimeRPC(PhotonView photonView, int timeOffset, string method, RaiseEventOptions options, params object[] parameters)
		{
			if (photonView != null && parameters != null && !string.IsNullOrEmpty(method))
			{
				Hashtable hashtable = new Hashtable
				{
					{
						0,
						photonView.ViewID
					},
					{
						2,
						PhotonNetwork.ServerTimestamp + timeOffset
					},
					{
						3,
						method
					},
					{
						4,
						parameters
					}
				};
				if (photonView.Prefix > 0)
				{
					hashtable[1] = (short)photonView.Prefix;
				}
				if (PhotonNetwork.PhotonServerSettings.RpcList.Contains(method))
				{
					hashtable[5] = (byte)PhotonNetwork.PhotonServerSettings.RpcList.IndexOf(method);
				}
				if (options.Receivers == ReceiverGroup.All || (options.TargetActors != null && options.TargetActors.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber)))
				{
					if (options.Receivers == ReceiverGroup.All)
					{
						options.Receivers = ReceiverGroup.Others;
					}
					if (options.TargetActors != null && options.TargetActors.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber))
					{
						options.TargetActors = Enumerable.ToArray<int>(Enumerable.Where<int>(options.TargetActors, (int id) => id != NetworkSystem.Instance.LocalPlayer.ActorNumber));
					}
					PhotonNetwork.ExecuteRpc(hashtable, PhotonNetwork.LocalPlayer);
				}
				else
				{
					PhotonNetwork.NetworkingClient.LoadBalancingPeer.OpRaiseEvent(200, hashtable, options, new SendOptions
					{
						Reliability = true,
						DeliveryMode = DeliveryMode.ReliableUnsequenced,
						Encrypt = false
					});
				}
			}
			return false;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00046120 File Offset: 0x00044320
		public static void GuardianPhysicalFreezeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Overpowered.flingDelay)
				{
					Overpowered.BetaSetVelocityPlayer(Main.lockTarget.GetPlayer(), Vector3.zero);
					Main.RPCProtection();
					Overpowered.flingDelay = Time.time + 0.1f;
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

		// Token: 0x06000781 RID: 1921 RVA: 0x000461D5 File Offset: 0x000443D5
		public static void GuardianPhysicalFreezeAll()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.flingDelay)
			{
				Overpowered.flingDelay = Time.time + 0.1f;
				Overpowered.BetaSetVelocityTargetGroup(RpcTarget.Others, Vector3.zero);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00046210 File Offset: 0x00044410
		public static void GuardianBringPlayer(NetPlayer player)
		{
			if (Time.time > Overpowered.flingDelay)
			{
				Overpowered.BetaSetVelocityPlayer(player, (GorillaTagger.Instance.bodyCollider.transform.position - RigUtilities.GetVRRigFromPlayer(player).transform.position).normalized * 20f);
				Main.RPCProtection();
				Overpowered.flingDelay = Time.time + 0.1f;
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00046280 File Offset: 0x00044480
		public static void GuardianBringPlayerGun(NetPlayer player)
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Overpowered.flingDelay)
				{
					Overpowered.BetaSetVelocityPlayer(player, Vector3.Normalize(item.transform.position - RigUtilities.GetVRRigFromPlayer(player).transform.position) * 50f);
					Main.RPCProtection();
					Overpowered.flingDelay = Time.time + 0.2f;
				}
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00046308 File Offset: 0x00044508
		public static void GuardianBringGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Overpowered.flingDelay)
				{
					Overpowered.BetaSetVelocityPlayer(Main.lockTarget.GetPlayer(), (GorillaTagger.Instance.bodyCollider.transform.position - Main.lockTarget.transform.position).normalized * 20f);
					Main.RPCProtection();
					Overpowered.flingDelay = Time.time + 0.1f;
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

		// Token: 0x06000785 RID: 1925 RVA: 0x000463F4 File Offset: 0x000445F4
		public static void GuardianBringAll()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.flingDelay)
			{
				Overpowered.flingDelay = Time.time + 0.2f;
				foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig plr) => !plr.isLocal))
				{
					Overpowered.BetaSetVelocityPlayer(RigUtilities.GetPlayerFromVRRig(vrrig), (GorillaTagger.Instance.bodyCollider.transform.position - vrrig.transform.position).normalized * 20f);
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000464D4 File Offset: 0x000446D4
		public static void GuardianBringAwayGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Overpowered.flingDelay)
				{
					Overpowered.BetaSetVelocityPlayer(Main.lockTarget.GetPlayer(), (Main.lockTarget.transform.position - GorillaTagger.Instance.bodyCollider.transform.position).normalized * 20f);
					Main.RPCProtection();
					Overpowered.flingDelay = Time.time + 0.1f;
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

		// Token: 0x06000787 RID: 1927 RVA: 0x000465C0 File Offset: 0x000447C0
		public static void GuardianBringAwayAll()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.flingDelay)
			{
				Overpowered.flingDelay = Time.time + 0.2f;
				foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig plr) => !plr.isLocal))
				{
					Overpowered.BetaSetVelocityPlayer(RigUtilities.GetPlayerFromVRRig(vrrig), (vrrig.transform.position - GorillaTagger.Instance.bodyCollider.transform.position).normalized * 20f);
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000466A0 File Offset: 0x000448A0
		public static void GuardianOrbitAll()
		{
			float num = 5f;
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.flingDelay)
			{
				Overpowered.flingDelay = Time.time + 0.2f;
				int num2 = 0;
				VRRig[] array = Enumerable.ToArray<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal));
				foreach (VRRig vrrig in array)
				{
					float num3 = 360f / (float)array.Length * (float)num2;
					Vector3 a = GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(num3 + Time.time) * num, 2f, MathF.Sin(num3 + Time.time) * num);
					Overpowered.BetaSetVelocityPlayer(vrrig.GetPlayer(), (a - vrrig.transform.position) * 1f);
					Main.RPCProtection();
					num2++;
				}
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000467B8 File Offset: 0x000449B8
		public static void GuardianGiveFlyGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Overpowered.thingdeb)
				{
					if (Main.lockTarget.rightThumb.calcT > 0.5f)
					{
						Overpowered.BetaSetVelocityPlayer(Main.lockTarget.GetPlayer(), Main.lockTarget.headMesh.transform.forward * Movement._flySpeed);
						Main.RPCProtection();
					}
					Overpowered.thingdeb = Time.time + 0.1f;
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

		// Token: 0x0600078A RID: 1930 RVA: 0x0004689C File Offset: 0x00044A9C
		public static void GuardianGiveFlyAll()
		{
			if (Time.time > Overpowered.thingdeb)
			{
				Overpowered.thingdeb = Time.time + 0.1f;
				foreach (VRRig vrrig in Enumerable.Where<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig plr) => !plr.isLocal), (VRRig plr) => plr.rightThumb.calcT > 0.5f))
				{
					Overpowered.BetaSetVelocityPlayer(RigUtilities.GetPlayerFromVRRig(vrrig), vrrig.headMesh.transform.forward * Movement._flySpeed);
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00046974 File Offset: 0x00044B74
		public static void GuardianPunchMod()
		{
			if (Time.time > Overpowered.thingdeb)
			{
				foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
				{
					bool flag = Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, vrrig.headMesh.transform.position) < 0.25f;
					bool flag2 = Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, vrrig.headMesh.transform.position) < 0.25f;
					if (!vrrig.isLocal && (flag || flag2))
					{
						Vector3 velocity = flag2 ? GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false) : GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0f, false);
						Overpowered.BetaSetVelocityPlayer(vrrig.GetPlayer(), velocity);
						Overpowered.thingdeb = Time.time + 0.1f;
						if (Buttons.GetIndex("Graphic Punch Mod").enabled)
						{
							Projectiles.SendProjectile(Projectiles.FindProjectile("Apple"), vrrig.headMesh.transform.position, Vector3.down * 600f, new Color?(new Color32(100, 0, 0, byte.MaxValue)), null, Projectiles.ThrowableHand.Dynamic, false);
						}
					}
				}
			}
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00046B00 File Offset: 0x00044D00
		public static void GuardianBoxing()
		{
			using (List<VRRig>.Enumerator enumerator = VRRigExtensions.ActiveRigs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					VRRig rig1 = enumerator.Current;
					if (Time.time >= Projectiles.GetBoxingDelay(rig1))
					{
						IEnumerable<VRRig> activeRigs = VRRigExtensions.ActiveRigs;
						Func<VRRig, bool> func;
						Func<VRRig, bool> <>9__0;
						if ((func = <>9__0) == null)
						{
							func = (<>9__0 = ((VRRig rig2) => rig2 != rig1));
						}
						IEnumerable<VRRig> enumerable = Enumerable.Where<VRRig>(activeRigs, func);
						Func<VRRig, bool> func2;
						Func<VRRig, bool> <>9__1;
						if ((func2 = <>9__1) == null)
						{
							func2 = (<>9__1 = ((VRRig rig2) => Vector3.Distance(rig2.leftHandTransform.position, rig1.headMesh.transform.position) < 0.25f || Vector3.Distance(rig2.rightHandTransform.position, rig1.headMesh.transform.position) < 0.25f));
						}
						IEnumerable<VRRig> enumerable2 = Enumerable.Where<VRRig>(enumerable, func2);
						Func<VRRig, Vector3> func3;
						Func<VRRig, Vector3> <>9__2;
						if ((func3 = <>9__2) == null)
						{
							func3 = (<>9__2 = ((VRRig rig2) => (rig1.headMesh.transform.position - rig2.headMesh.transform.position) * 20f));
						}
						foreach (Vector3 velocity in Enumerable.Select<VRRig, Vector3>(enumerable2, func3))
						{
							Overpowered.BetaSetVelocityPlayer(RigUtilities.GetPlayerFromVRRig(rig1), velocity);
							Projectiles.SetBoxingDelay(rig1);
						}
					}
				}
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00046C34 File Offset: 0x00044E34
		public static void GuardianBringAllGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Overpowered.flingDelay)
				{
					foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig plr) => !plr.isLocal))
					{
						Overpowered.BetaSetVelocityPlayer(RigUtilities.GetPlayerFromVRRig(vrrig), Vector3.Normalize(item.transform.position - vrrig.transform.position) * 50f);
					}
					Main.RPCProtection();
					Overpowered.flingDelay = Time.time + 0.2f;
				}
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00046D20 File Offset: 0x00044F20
		public static void GuardianBringAwayAllGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Overpowered.flingDelay)
				{
					foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig plr) => !plr.isLocal))
					{
						Overpowered.BetaSetVelocityPlayer(RigUtilities.GetPlayerFromVRRig(vrrig), Vector3.Normalize(vrrig.transform.position - item.transform.position) * 50f);
					}
					Main.RPCProtection();
					Overpowered.flingDelay = Time.time + 0.2f;
				}
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00046E0C File Offset: 0x0004500C
		public static void GuardianAntiStump()
		{
			if (Time.time > Overpowered.flingDelay)
			{
				foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
				{
					if (!vrrig.isLocal)
					{
						Vector3 vector = new Vector3(-66f, 12f, -79f);
						if (Vector3.Distance(vector, vrrig.transform.position) < 3f)
						{
							Overpowered.BetaSetVelocityPlayer(vrrig.GetPlayer(), (vrrig.transform.position - vector).normalized * 20f);
							Overpowered.flingDelay = Time.time + 0.2f;
						}
					}
				}
			}
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00046EE0 File Offset: 0x000450E0
		public static void GuardianEffectSpamHands()
		{
			if (Main.rightGrab && Time.time > Overpowered.slamDel)
			{
				if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
				{
					GameMode.ActiveNetworkHandler.NetView.GetView.RPC(Overpowered.flip ? "ShowSlamEffect" : "ShowSlapEffects", RpcTarget.All, new object[]
					{
						GorillaTagger.Instance.rightHandTransform.position,
						new Vector3((float)Random.Range(0, 360), (float)Random.Range(0, 360), (float)Random.Range(0, 360))
					});
					Main.RPCProtection();
					Overpowered.flip = !Overpowered.flip;
				}
				else
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
				}
				Overpowered.slamDel = Time.time + 0.05f;
			}
			if (Main.leftGrab && Time.time > Overpowered.slamDel)
			{
				if (((GorillaGuardianManager)GorillaGameManager.instance).IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
				{
					GameMode.ActiveNetworkHandler.NetView.GetView.RPC(Overpowered.flip ? "ShowSlamEffect" : "ShowSlapEffects", RpcTarget.All, new object[]
					{
						GorillaTagger.Instance.leftHandTransform.position,
						new Vector3((float)Random.Range(0, 360), (float)Random.Range(0, 360), (float)Random.Range(0, 360))
					});
					Main.RPCProtection();
					Overpowered.flip = !Overpowered.flip;
				}
				else
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
				}
				Overpowered.slamDel = Time.time + 0.05f;
			}
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x000470A8 File Offset: 0x000452A8
		public static void GuardianEffectSpamGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					GorillaGuardianManager gorillaGuardianManager = (GorillaGuardianManager)GorillaGameManager.instance;
					if (Time.time > Overpowered.slamDel)
					{
						if (gorillaGuardianManager.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
						{
							GameMode.ActiveNetworkHandler.NetView.GetView.RPC(Overpowered.flip ? "ShowSlamEffect" : "ShowSlapEffects", RpcTarget.All, new object[]
							{
								item.transform.position,
								new Vector3((float)Random.Range(0, 360), (float)Random.Range(0, 360), (float)Random.Range(0, 360))
							});
							Main.RPCProtection();
							Overpowered.flip = !Overpowered.flip;
						}
						else
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be guardian.", -1, true);
						}
						Overpowered.slamDel = Time.time + 0.05f;
					}
				}
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x000471B0 File Offset: 0x000453B0
		public static void FreezeServer(float delay = 1f, int eventCount = 11, RaiseEventOptions options = null)
		{
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000471B4 File Offset: 0x000453B4
		public static void CloseRoom()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Time.time < Overpowered.closeRoomDelay)
			{
				return;
			}
			Overpowered.closeRoomDelay = Time.time + 0.1f;
			for (int i = 0; i < 40; i++)
			{
				WebFlags flags = new WebFlags(byte.MaxValue);
				RaiseEventOptions raiseEventOptions = new RaiseEventOptions
				{
					Flags = flags,
					Receivers = ReceiverGroup.All,
					CachingOption = EventCaching.AddToRoomCacheGlobal
				};
				PhotonNetwork.RaiseEvent(51, new object[]
				{
					Main.serverLink
				}, raiseEventOptions, SendOptions.SendUnreliable);
			}
			Main.RPCProtection();
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00047240 File Offset: 0x00045440
		public static void ZaWarudo_enableMethod()
		{
			AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Overpowered/Timestop/start.ogg", "Audio/Mods/Overpowered/Timestop/start.ogg", delegate(AudioClip clip)
			{
				Overpowered.ZaWarudo_Start = clip;
			});
			AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Overpowered/Timestop/end.ogg", "Audio/Mods/Overpowered/Timestop/end.ogg", delegate(AudioClip clip)
			{
				Overpowered.ZaWarudo_Stop = clip;
			});
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x000472AC File Offset: 0x000454AC
		public static void ZaWarudo()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Main.rightTrigger > 0.5f)
			{
				if (Buttons.GetIndex("No Freeze Za Warudo").enabled)
				{
					if (!Buttons.GetIndex("No Freeze Za Warudo").enabled)
					{
						SerializePatch.OverrideSerialization = (() => false);
					}
					if (!Overpowered.zaWarudoTrigger)
					{
						if (Overpowered.ZaWarudo_StartCoroutineVariable != null)
						{
							CoroutineManager.instance.StopCoroutine(Overpowered.ZaWarudo_StartCoroutineVariable);
							Overpowered.ZaWarudo_StartCoroutineVariable = null;
						}
						if (Overpowered.ZaWarudo_EndCoroutineVariable != null)
						{
							CoroutineManager.instance.StopCoroutine(Overpowered.ZaWarudo_StartCoroutineVariable);
							Overpowered.ZaWarudo_EndCoroutineVariable = null;
						}
						Overpowered.ZaWarudo_StartCoroutineVariable = CoroutineManager.instance.StartCoroutine(Overpowered.ZaWarudo_StartCoroutine());
					}
					Overpowered.zaWarudoTrigger = true;
					Movement.LowGravity();
					if (!Buttons.GetIndex("No Freeze Za Warudo").enabled)
					{
						Overpowered.FreezeServer(1f, 11, null);
						return;
					}
				}
			}
			else
			{
				if (Overpowered.zaWarudoTrigger)
				{
					if (Overpowered.ZaWarudo_StartCoroutineVariable != null)
					{
						CoroutineManager.instance.StopCoroutine(Overpowered.ZaWarudo_StartCoroutineVariable);
						Overpowered.ZaWarudo_StartCoroutineVariable = null;
					}
					if (Overpowered.ZaWarudo_EndCoroutineVariable != null)
					{
						CoroutineManager.instance.StopCoroutine(Overpowered.ZaWarudo_EndCoroutineVariable);
						Overpowered.ZaWarudo_EndCoroutineVariable = null;
					}
					Overpowered.ZaWarudo_EndCoroutineVariable = CoroutineManager.instance.StartCoroutine(Overpowered.ZaWarudo_StopCoroutine());
				}
				SerializePatch.OverrideSerialization = null;
				Overpowered.zaWarudoTrigger = false;
			}
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x000473FA File Offset: 0x000455FA
		public static IEnumerator ZaWarudo_StartCoroutine()
		{
			return new Overpowered.<ZaWarudo_StartCoroutine>d__247(0);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00047402 File Offset: 0x00045602
		public static IEnumerator ZaWarudo_StopCoroutine()
		{
			return new Overpowered.<ZaWarudo_StopCoroutine>d__248(0);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0004740A File Offset: 0x0004560A
		public static void ApplyLagPower(int index)
		{
			Overpowered.lagIndex = index;
			Overpowered.lagAmount = Overpowered.LagAmounts[index];
			Overpowered.lagDelay = Overpowered.LagDelays[index];
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0004742A File Offset: 0x0004562A
		public static void ApplyLagType(int index)
		{
			Overpowered.lagTypeIndex = index;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00047434 File Offset: 0x00045634
		public static byte LagEvent
		{
			get
			{
				int num = Overpowered.lagTypeIndex;
				byte result;
				if (num != 0)
				{
					if (num != 1)
					{
						result = 3;
					}
					else
					{
						result = 186;
					}
				}
				else
				{
					result = 3;
				}
				return result;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00047460 File Offset: 0x00045660
		public static object LagData
		{
			get
			{
				int num = Overpowered.lagTypeIndex;
				object[] result;
				if (num != 0)
				{
					if (num != 1)
					{
						result = null;
					}
					else
					{
						result = new object[]
						{
							float.NaN
						};
					}
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0004749C File Offset: 0x0004569C
		public static void LagPlayer(object target)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Time.time < Overpowered.lagDebounce)
			{
				return;
			}
			VRRig vrrig = target as VRRig;
			if (vrrig != null)
			{
				target = vrrig.GetPhotonPlayer();
			}
			NetPlayer netPlayer = target as NetPlayer;
			if (netPlayer != null)
			{
				target = netPlayer.GetPlayer();
			}
			Overpowered.lagDebounce = Time.time + Overpowered.lagDelay;
			byte lagEvent = Overpowered.LagEvent;
			object lagData = Overpowered.LagData;
			SendOptions sendUnreliable = SendOptions.SendUnreliable;
			RaiseEventOptions @default = RaiseEventOptions.Default;
			if (target is RpcTarget)
			{
				RpcTarget rpcTarget = (RpcTarget)target;
				@default.Receivers = ((rpcTarget == RpcTarget.All) ? ReceiverGroup.All : ((rpcTarget == RpcTarget.MasterClient) ? ReceiverGroup.MasterClient : ReceiverGroup.Others));
			}
			else
			{
				Player player = target as Player;
				if (player == null)
				{
					int[] array = target as int[];
					if (array != null)
					{
						@default.TargetActors = array;
					}
				}
				else
				{
					@default.TargetActors = new int[]
					{
						player.ActorNumber
					};
				}
			}
			@default.CachingOption = EventCaching.DoNotCache;
			for (int i = 0; i < Overpowered.lagAmount; i++)
			{
				PhotonNetwork.NetworkingClient.OpRaiseEvent(lagEvent, lagData, @default, sendUnreliable);
			}
			Main.RPCProtection();
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x000475AA File Offset: 0x000457AA
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x000475B1 File Offset: 0x000457B1
		public static bool GrabStatus
		{
			get
			{
				return HandLinkPatch.enabled;
			}
			set
			{
				HandLinkPatch.enabled = value;
				if (!value && !VRRig.LocalRig.enabled)
				{
					VRRig.LocalRig.enabled = true;
				}
			}
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x000475D4 File Offset: 0x000457D4
		public static void ForceGrabGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.ForceGrab(Main.lockTarget, VRRig.LocalRig.transform.position, false, false);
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
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00047678 File Offset: 0x00045878
		public static void GrabFlingGun()
		{
			if (!NetworkSystem.Instance.InRoom || VRRig.LocalRig == null)
			{
				return;
			}
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && !Overpowered.grabFlingGunTrigger)
				{
					Overpowered.grabFlingGunTrigger = true;
					VRRig vrrig = (item.collider != null) ? item.collider.GetComponentInParent<VRRig>() : Overpowered.FindGrabFlingTarget();
					if (Overpowered.IsGrabFlingTarget(vrrig) && Time.time - Overpowered.grabFlingLastFling >= 0.6f)
					{
						Overpowered.grabFlingLastFling = Time.time;
						Main.gunLocked = true;
						Main.lockTarget = vrrig;
						Overpowered.grabFlingStates[vrrig] = new Overpowered.GrabFlingState
						{
							GrabbedAt = Time.time
						};
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				Main.lockTarget = null;
			}
			if (!Main.GetGunInput(true))
			{
				Overpowered.grabFlingGunTrigger = false;
			}
			Overpowered.TickGrabFling();
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00047774 File Offset: 0x00045974
		public static void GrabFlingAll()
		{
			if (!NetworkSystem.Instance.InRoom || VRRig.LocalRig == null)
			{
				return;
			}
			bool flag = Main.rightGrab || Main.leftGrab;
			if (flag && !Overpowered.grabFlingLatched)
			{
				Overpowered.grabFlingLatched = true;
				if (Time.time - Overpowered.grabFlingLastFling < 0.6f)
				{
					goto IL_B5;
				}
				Overpowered.grabFlingLastFling = Time.time;
				using (List<VRRig>.Enumerator enumerator = VRRigExtensions.ActiveRigs.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						VRRig vrrig = enumerator.Current;
						if (Overpowered.IsGrabFlingTarget(vrrig))
						{
							Overpowered.grabFlingStates[vrrig] = new Overpowered.GrabFlingState
							{
								GrabbedAt = Time.time
							};
						}
					}
					goto IL_B5;
				}
			}
			if (!flag)
			{
				Overpowered.grabFlingLatched = false;
			}
			IL_B5:
			Overpowered.TickGrabFling();
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0004784C File Offset: 0x00045A4C
		private static bool IsGrabFlingTarget(VRRig rig)
		{
			if (rig == null || rig.IsLocal(true))
			{
				return false;
			}
			NetPlayer player = rig.GetPlayer();
			return player != null && !player.IsLocal;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00047884 File Offset: 0x00045A84
		private static VRRig FindGrabFlingTarget()
		{
			Transform rightHandTransform = GorillaTagger.Instance.rightHandTransform;
			if (rightHandTransform == null)
			{
				return null;
			}
			VRRig result = null;
			float num = 1.8f;
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Overpowered.IsGrabFlingTarget(vrrig))
				{
					float num2 = Vector3.Distance(rightHandTransform.position, vrrig.transform.position);
					if (num2 < num)
					{
						num = num2;
						result = vrrig;
					}
				}
			}
			return result;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0004791C File Offset: 0x00045B1C
		private static void TickGrabFling()
		{
			if (Overpowered.grabFlingStates.Count == 0)
			{
				return;
			}
			foreach (VRRig vrrig in new List<VRRig>(Overpowered.grabFlingStates.Keys))
			{
				Overpowered.GrabFlingState grabFlingState = Overpowered.grabFlingStates[vrrig];
				if (!Overpowered.IsGrabFlingTarget(vrrig))
				{
					Overpowered.grabFlingStates.Remove(vrrig);
				}
				else
				{
					Overpowered.HoldGrabFlingLink(vrrig);
					if (!grabFlingState.Launched && Time.time - grabFlingState.GrabbedAt >= 1f)
					{
						grabFlingState.Launched = true;
						Overpowered.grabFlingLastFling = Time.time;
						Overpowered.LaunchGrabFling(vrrig);
					}
					Overpowered.grabFlingStates[vrrig] = grabFlingState;
				}
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x000479E8 File Offset: 0x00045BE8
		private static void HoldGrabFlingLink(VRRig rig)
		{
			bool flag = rig.leftHandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer || (rig.rightHandLink.grabbedPlayer != NetworkSystem.Instance.LocalPlayer && (rig.IsLeftHandGrabbable() || !rig.IsRightHandGrabbable()));
			TakeMyHand_HandLink takeMyHand_HandLink = flag ? rig.leftHandLink : rig.rightHandLink;
			if (takeMyHand_HandLink.grabbedPlayer == NetworkSystem.Instance.LocalPlayer)
			{
				return;
			}
			TakeMyHand_HandLink takeMyHand_HandLink2 = flag ? VRRig.LocalRig.leftHandLink : VRRig.LocalRig.rightHandLink;
			if (Overpowered.grabFlingLocalCreateLink == null)
			{
				Overpowered.grabFlingLocalCreateLink = typeof(TakeMyHand_HandLink).GetMethod("LocalCreateLink", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			if (Overpowered.grabFlingLocalCreateLink != null)
			{
				Overpowered.grabFlingLocalCreateLink.Invoke(takeMyHand_HandLink2, new object[]
				{
					takeMyHand_HandLink
				});
				return;
			}
			takeMyHand_HandLink2.TentacleTryCreateLink(takeMyHand_HandLink);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00047AD0 File Offset: 0x00045CD0
		private static void LaunchGrabFling(VRRig rig)
		{
			NetPlayer player = rig.GetPlayer();
			if (player == null)
			{
				return;
			}
			Vector3 b = (GorillaTagger.Instance.rightHandTransform != null) ? GorillaTagger.Instance.rightHandTransform.position : VRRig.LocalRig.transform.position;
			Vector3 vector = rig.transform.position - b;
			Vector3 a = (vector.sqrMagnitude > 0.0001f) ? (vector.normalized + Vector3.up * 0.45f).normalized : (VRRig.LocalRig.transform.forward + Vector3.up * 0.45f).normalized;
			NetworkView netView = rig.GetNetView();
			netView.SendRPC("GrabbedByPlayer", player, new object[]
			{
				true,
				false,
				false
			});
			netView.SendRPC("DroppedByPlayer", player, new object[]
			{
				a * 20f
			});
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00047BEC File Offset: 0x00045DEC
		public static void ReleaseGrabFling()
		{
			if (VRRig.LocalRig != null && Overpowered.grabFlingStates.Count > 0)
			{
				foreach (VRRig vrrig in Overpowered.grabFlingStates.Keys)
				{
					if (!(vrrig == null))
					{
						NetPlayer player = vrrig.GetPlayer();
						if (player != null)
						{
							if (VRRig.LocalRig.leftHandLink.grabbedPlayer == player)
							{
								VRRig.LocalRig.leftHandLink.BreakLink();
							}
							if (VRRig.LocalRig.rightHandLink.grabbedPlayer == player)
							{
								VRRig.LocalRig.rightHandLink.BreakLink();
							}
						}
					}
				}
			}
			if (VRRig.LocalRig != null && !VRRig.LocalRig.enabled)
			{
				VRRig.LocalRig.enabled = true;
			}
			Overpowered.grabFlingLatched = false;
			Overpowered.grabFlingStates.Clear();
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00047CE8 File Offset: 0x00045EE8
		public static void BringPlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.ForceGrab(Main.lockTarget, VRRig.LocalRig.transform.position - VRRig.LocalRig.transform.forward * 10f, false, false);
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

		// Token: 0x060007A9 RID: 1961 RVA: 0x00047DA2 File Offset: 0x00045FA2
		public static void BringAllPlayers()
		{
			Overpowered.ForceGrab(VRRig.LocalRig.transform.position - VRRig.LocalRig.transform.forward * 10f);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00047DD8 File Offset: 0x00045FD8
		public static void PushPlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.ForceGrab(Main.lockTarget, VRRig.LocalRig.transform.position = Main.lockTarget.transform.position - Main.lockTarget.transform.forward * 10f, false, false);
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
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00047EB0 File Offset: 0x000460B0
		public static void PushAllPlayers()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				Overpowered.ForceGrab(vrrig, vrrig.transform.position - vrrig.transform.forward * 10f, false, false);
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00047F2C File Offset: 0x0004612C
		public static void GrabCrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				float num = 8.5070587E+37f;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.ForceGrab(Main.lockTarget, new Vector3(num, -num, num), false, false);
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
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00047FD0 File Offset: 0x000461D0
		public static void GrabCrashAll()
		{
			float num = 8.5070587E+37f;
			Overpowered.ForceGrab(new Vector3(num, -num, num));
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00047FF4 File Offset: 0x000461F4
		public static void LagGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.LagPlayer(Main.lockTarget.GetPlayer());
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

		// Token: 0x060007AF RID: 1967 RVA: 0x00048080 File Offset: 0x00046280
		public static void LagAll()
		{
			Overpowered.LagPlayer(RpcTarget.Others);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00048090 File Offset: 0x00046290
		public static void LagAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<int> list = new List<int>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Vector3.Distance(vrrig.transform.position, VRRig.LocalRig.transform.position) < 4f && !vrrig.IsTagged())
				{
					list.Add(RigUtilities.GetPlayerFromVRRig(vrrig).ActorNumber);
				}
				else if (list.Contains(RigUtilities.GetPlayerFromVRRig(vrrig).ActorNumber))
				{
					list.Remove(RigUtilities.GetPlayerFromVRRig(vrrig).ActorNumber);
				}
			}
			if (list.Count > 0)
			{
				Overpowered.LagPlayer(list);
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00048164 File Offset: 0x00046364
		public static void LagOnTouch()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<int> list = new List<int>();
			foreach (VRRig rig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true)))
			{
				if (rig2.IsBeingTouched(null, 0.35f))
				{
					list.Add(rig2.GetPlayer().ActorNumber);
				}
			}
			if (list.Count > 0)
			{
				Overpowered.LagPlayer(list);
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00048210 File Offset: 0x00046410
		public static void MuteTarget(object target)
		{
			RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
			if (target is ReceiverGroup)
			{
				ReceiverGroup receivers = (ReceiverGroup)target;
				raiseEventOptions.Receivers = receivers;
			}
			else
			{
				int[] array = target as int[];
				if (array != null)
				{
					raiseEventOptions.TargetActors = array;
				}
				else
				{
					RaiseEventOptions raiseEventOptions2 = target as RaiseEventOptions;
					if (raiseEventOptions2 == null)
					{
						return;
					}
					raiseEventOptions = raiseEventOptions2;
				}
			}
			SendOptions sendOptions = new SendOptions
			{
				Reliability = false,
				Channel = 0
			};
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>
			{
				{
					1,
					255
				},
				{
					2,
					VoiceManager.Get(1, null).SamplingRate
				},
				{
					3,
					2
				},
				{
					4,
					20000
				},
				{
					5,
					30000
				},
				{
					10,
					null
				},
				{
					11,
					0
				},
				{
					12,
					Codec.AudioOpus
				}
			};
			object[] customEventContent = new object[]
			{
				0,
				1,
				new object[]
				{
					dictionary
				}
			};
			PhotonVoiceNetwork.Instance.Client.OpRaiseEvent(202, customEventContent, raiseEventOptions, sendOptions);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00048344 File Offset: 0x00046544
		public static void ServerMuteAll()
		{
			for (int i = 0; i < 2; i++)
			{
				Overpowered.MuteTarget(ReceiverGroup.All);
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00048368 File Offset: 0x00046568
		public static void DeafenGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					for (int i = 0; i < 2; i++)
					{
						Overpowered.MuteTarget(new int[]
						{
							Main.lockTarget.GetPlayer().ActorNumber
						});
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

		// Token: 0x060007B5 RID: 1973 RVA: 0x0004841C File Offset: 0x0004661C
		public static void DeafenAll()
		{
			for (int i = 0; i < 2; i++)
			{
				Overpowered.MuteTarget(ReceiverGroup.Others);
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00048440 File Offset: 0x00046640
		public static bool IsModded(bool notify)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return false;
			}
			bool flag = NetworkSystem.Instance.GameModeString.Contains("MODDED_");
			if (!flag && notify && Time.time > Overpowered.notifyTime)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a modded gamemode. Use Utilla to create one, or join an already existing modded room.", -1, true);
				Overpowered.notifyTime = Time.time + 1f;
			}
			return flag;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x000484A0 File Offset: 0x000466A0
		public static void BetaNearbyFollowCommand(GorillaFriendCollider friendCollider, Player player)
		{
			PhotonNetworkController.Instance.FriendIDList.Add(player.UserId);
			object[] evData = new object[]
			{
				PhotonNetworkController.Instance.shuffler,
				PhotonNetworkController.Instance.keyStr
			};
			NetEventOptions netEventOptions = new NetEventOptions
			{
				TargetActors = new int[]
				{
					player.ActorNumber
				}
			};
			if (friendCollider.playerIDsCurrentlyTouching.Contains(PhotonNetwork.LocalPlayer.UserId) && friendCollider.playerIDsCurrentlyTouching.Contains(player.UserId) && player != PhotonNetwork.LocalPlayer)
			{
				RoomSystem.SendEvent(4, evData, netEventOptions, false);
				return;
			}
			if (!friendCollider.playerIDsCurrentlyTouching.Contains(PhotonNetwork.LocalPlayer.UserId))
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in stump.", -1, true);
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00048575 File Offset: 0x00046775
		public static IEnumerator StumpKickDelay(Action action, Action action2, float extraDelay = 0f, bool changeQueue = false)
		{
			Overpowered.<StumpKickDelay>d__306 <StumpKickDelay>d__ = new Overpowered.<StumpKickDelay>d__306(0);
			<StumpKickDelay>d__.action = action;
			<StumpKickDelay>d__.action2 = action2;
			<StumpKickDelay>d__.extraDelay = extraDelay;
			<StumpKickDelay>d__.changeQueue = changeQueue;
			return <StumpKickDelay>d__;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0004859C File Offset: 0x0004679C
		public static void CreateKickRoom()
		{
			if (Overpowered.rejoinOnKick)
			{
				Important.BroadcastRoom(Overpowered.specificRoom ?? RandomUtilities.RandomString(4), true, PhotonNetworkController.Instance.keyToFollow, PhotonNetworkController.Instance.shuffler);
				Important.Reconnect();
				return;
			}
			Important.CreateRoom(Overpowered.specificRoom ?? RandomUtilities.RandomString(4), Overpowered.kickToPublic, 0, JoinType.JoinWithNearby);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00048600 File Offset: 0x00046800
		public static void StumpKickGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.kickDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						NetPlayer player = RigUtilities.GetPlayerFromVRRig(componentInParent);
						Overpowered.kickDelay = Time.time + 0.5f;
						if (!GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(player.UserId))
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> The player must be in stump.", -1, true);
							return;
						}
						if (!NetworkSystem.Instance.SessionIsPrivate)
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be in a private room.", -1, true);
							return;
						}
						CoroutineManager.instance.StartCoroutine(Overpowered.StumpKickDelay(delegate
						{
							PhotonNetworkController.Instance.shuffler = Random.Range(0, 99).ToString().PadLeft(2, '0') + Random.Range(0, 99999999).ToString().PadLeft(8, '0');
							PhotonNetworkController.Instance.keyStr = Random.Range(0, 99999999).ToString().PadLeft(8, '0');
							Overpowered.BetaNearbyFollowCommand(GorillaComputer.instance.friendJoinCollider, RigUtilities.NetPlayerToPlayer(player));
							Main.RPCProtection();
						}, delegate
						{
							Overpowered.CreateKickRoom();
						}, 0f, false));
					}
				}
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0004871C File Offset: 0x0004691C
		public static void StumpKickAll()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a room.", -1, true);
				return;
			}
			if (!NetworkSystem.Instance.SessionIsPrivate)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must be in a private room.", -1, true);
				return;
			}
			CoroutineManager.instance.StartCoroutine(Overpowered.StumpKickDelay(delegate
			{
				PhotonNetworkController.Instance.shuffler = Random.Range(0, 99).ToString().PadLeft(2, '0') + Random.Range(0, 99999999).ToString().PadLeft(8, '0');
				PhotonNetworkController.Instance.keyStr = Random.Range(0, 99999999).ToString().PadLeft(8, '0');
				foreach (VRRig rig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true) && GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(rig.GetPlayer().UserId)))
				{
					Overpowered.BetaNearbyFollowCommand(GorillaComputer.instance.friendJoinCollider, RigUtilities.NetPlayerToPlayer(rig2.GetPlayer()));
				}
				Main.RPCProtection();
			}, delegate
			{
				Overpowered.CreateKickRoom();
			}, 0f, false));
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x000487B0 File Offset: 0x000469B0
		public static void ElevatorKickGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Overpowered.elevatorKickDelay)
					{
						Overpowered.elevatorKickDelay = Time.time + 0.5f;
						if (PhotonNetwork.IsMasterClient)
						{
							Overpowered.SpecialTimeRPC(GRElevatorManager._instance.photonView, -750, "RemoteActivateTeleport", new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									componentInParent.GetPlayer().ActorNumber
								}
							}, new object[]
							{
								(int)GRElevatorManager._instance.currentLocation,
								3,
								GRElevatorManager.LowestActorNumberInElevator()
							});
						}
						else
						{
							GRElevatorManager._instance.SendRPC("RemoteElevatorButtonPress", RpcTarget.MasterClient, new object[]
							{
								new int[]
								{
									3,
									(int)GRElevatorManager._instance.currentLocation
								}
							});
						}
						Main.RPCProtection();
					}
				}
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000488D4 File Offset: 0x00046AD4
		public static void ElevatorKickAll()
		{
			if (PhotonNetwork.IsMasterClient)
			{
				Overpowered.SpecialTimeRPC(GRElevatorManager._instance.photonView, -750, "RemoteActivateTeleport", new RaiseEventOptions
				{
					Receivers = ReceiverGroup.Others
				}, new object[]
				{
					(int)GRElevatorManager._instance.currentLocation,
					2,
					GRElevatorManager.LowestActorNumberInElevator()
				});
				return;
			}
			GRElevatorManager._instance.SendRPC("RemoteElevatorButtonPress", RpcTarget.MasterClient, new object[]
			{
				new int[]
				{
					3,
					(int)GRElevatorManager._instance.currentLocation
				}
			});
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00048970 File Offset: 0x00046B70
		public static void ElevatorKickAura()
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
				foreach (VRRig rig in list)
				{
					if (PhotonNetwork.IsMasterClient)
					{
						Overpowered.SpecialTimeRPC(GRElevatorManager._instance.photonView, -750, "RemoteActivateTeleport", new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								rig.GetPlayer().ActorNumber
							}
						}, new object[]
						{
							(int)GRElevatorManager._instance.currentLocation,
							3,
							GRElevatorManager.LowestActorNumberInElevator()
						});
					}
					else
					{
						GRElevatorManager._instance.SendRPC("RemoteElevatorButtonPress", RpcTarget.MasterClient, new object[]
						{
							new int[]
							{
								3,
								(int)GRElevatorManager._instance.currentLocation
							}
						});
					}
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00048B0C File Offset: 0x00046D0C
		public static void ElevatorKickOnTouch()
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
				foreach (VRRig rig in list)
				{
					if (PhotonNetwork.IsMasterClient)
					{
						Overpowered.SpecialTimeRPC(GRElevatorManager._instance.photonView, -750, "RemoteActivateTeleport", new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								rig.GetPlayer().ActorNumber
							}
						}, new object[]
						{
							(int)GRElevatorManager._instance.currentLocation,
							3,
							GRElevatorManager.LowestActorNumberInElevator()
						});
					}
					else
					{
						GRElevatorManager._instance.SendRPC("RemoteElevatorButtonPress", RpcTarget.MasterClient, new object[]
						{
							new int[]
							{
								3,
								(int)GRElevatorManager._instance.currentLocation
							}
						});
					}
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00048C7C File Offset: 0x00046E7C
		public static void CreatePeerBase()
		{
			PhotonNetwork.NetworkingClient.LoadBalancingPeer.TransportProtocol = ConnectionProtocol.Tcp;
			PhotonNetwork.NetworkingClient.LoadBalancingPeer.peerBase = new TPeer
			{
				DoFraming = true,
				photonPeer = PhotonNetwork.NetworkingClient.LoadBalancingPeer,
				usedTransportProtocol = ConnectionProtocol.Tcp
			};
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00048CCC File Offset: 0x00046ECC
		public static void UnloadPeerBase()
		{
			PhotonNetwork.NetworkingClient.LoadBalancingPeer.TransportProtocol = ConnectionProtocol.Udp;
			PhotonNetwork.NetworkingClient.LoadBalancingPeer.peerBase = new EnetPeer
			{
				photonPeer = PhotonNetwork.NetworkingClient.LoadBalancingPeer,
				usedTransportProtocol = ConnectionProtocol.Udp
			};
			NetworkSystem.Instance.ReturnToSinglePlayer();
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00048D1F File Offset: 0x00046F1F
		public static void TransparentRig()
		{
			if (!Overpowered.didWarnForTransparentRig)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>WARNING</color><color=grey>]</color> This mod can not make yourself visible again for other players, even when turned off. You must rejoin the room with the mod off.", 15000, true);
				Overpowered.didWarnForTransparentRig = true;
			}
			Overpowered.SetTransparent(true, null);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00048D48 File Offset: 0x00046F48
		public static void SetTransparent(bool status, VRRig receiver = null)
		{
			ManagerRegistry.GhostReactor.GhostReactorManager.GetView.RPC("PlayerStateChangeRPC", (receiver != null) ? receiver.GetPhotonPlayer() : RpcTarget.All, new object[]
			{
				NetworkSystem.Instance.LocalPlayer.ActorNumber,
				NetworkSystem.Instance.LocalPlayer.ActorNumber,
				GRPlayer.GRPlayerState.Ghost
			});
			VRRig.LocalRig.bodyRenderer.SetGameModeBodyType(status ? GorillaBodyType.Invisible : GorillaBodyType.Default);
			VRRig.LocalRig.SetInvisibleToLocalPlayer(status);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00048DE0 File Offset: 0x00046FE0
		public static void BetaShuttleFollowCommand(Player player)
		{
			PhotonNetworkController.Instance.FriendIDList.Add(player.UserId);
			object[] evData = new object[]
			{
				PhotonNetworkController.Instance.shuffler,
				PhotonNetworkController.Instance.keyStr
			};
			NetEventOptions netEventOptions = new NetEventOptions
			{
				TargetActors = new int[]
				{
					player.ActorNumber
				}
			};
			RoomSystem.SendEvent(11, evData, netEventOptions, false);
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00048E54 File Offset: 0x00047054
		public static void ActivateGreyZoneGun(bool status)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Overpowered.greyZoneDelay)
					{
						Overpowered.greyZoneDelay = Time.time + 0.1f;
						Overpowered.ActivateGreyZone(status, componentInParent.GetPhotonPlayer());
					}
				}
			}
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x00048ECB File Offset: 0x000470CB
		public static IEnumerator ClearOverride()
		{
			return new Overpowered.<ClearOverride>d__328(0);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00048ED4 File Offset: 0x000470D4
		public static void ActivateGreyZone(bool status, Player target)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					GreyZoneManager.Instance.photonView
				}, 0, 0f);
				SerializePatch.OverrideSerialization = null;
				return false;
			};
			if (Overpowered.wipeOverride == null)
			{
				Overpowered.wipeOverride = CoroutineManager.instance.StartCoroutine(Overpowered.ClearOverride());
			}
			GreyZoneManager.Instance.greyZoneActive = status;
			GreyZoneManager.Instance.photonConnectedDuringActivation = NetworkSystem.Instance.InRoom;
			GreyZoneManager.Instance.greyZoneActivationTime = (GreyZoneManager.Instance.photonConnectedDuringActivation ? PhotonNetwork.Time : ((double)Time.time));
			Main.SendSerialize(GreyZoneManager.Instance.photonView, new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					target.ActorNumber
				}
			}, 0, 0f);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00048FB8 File Offset: 0x000471B8
		public static void ActivateGreyZone(bool status)
		{
			if (NetworkSystem.Instance.InRoom)
			{
				if (!NetworkSystem.Instance.IsMasterClient)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					return;
				}
				if (status)
				{
					GreyZoneManager.Instance.ActivateGreyZoneAuthority();
					return;
				}
				if (!status)
				{
					GreyZoneManager.Instance.DeactivateGreyZoneAuthority();
				}
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00049009 File Offset: 0x00047209
		public static void SpazGreyZoneGun()
		{
			if (Time.time > Overpowered.spazGreyDelay)
			{
				Overpowered.greyState = !Overpowered.greyState;
				Overpowered.spazGreyDelay = Time.time + 0.1f;
			}
			Overpowered.ActivateGreyZoneGun(Overpowered.greyState);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0004903E File Offset: 0x0004723E
		public static void SpazGreyZone()
		{
			if (Time.time > Overpowered.spazGreyDelay)
			{
				Overpowered.greyState = !Overpowered.greyState;
				Overpowered.ActivateGreyZone(Overpowered.greyState);
				Overpowered.spazGreyDelay = Time.time + 0.1f;
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00049074 File Offset: 0x00047274
		public static void KickAllInParty()
		{
			if (FriendshipGroupDetection.Instance.IsInParty)
			{
				Main.partyLastCode = PhotonNetwork.CurrentRoom.Name;
				Main.waitForPlayerJoin = false;
				PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(Important.RandomRoomName(), JoinType.ForceJoinWithParty);
				Main.partyTime = Time.time + 0.25f;
				Main.partyKickReconnecting = false;
				Main.amountPartying = FriendshipGroupDetection.Instance.myPartyMemberIDs.Count - 1;
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>PARTY</color><color=grey>]</color> Kicking " + Main.amountPartying.ToString() + " party members, please be patient..", -1, true);
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a party.", -1, true);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00049110 File Offset: 0x00047310
		public static void BanAllInParty()
		{
			if (FriendshipGroupDetection.Instance.IsInParty)
			{
				Main.partyLastCode = PhotonNetwork.CurrentRoom.Name;
				Main.waitForPlayerJoin = true;
				PhotonNetworkController.Instance.AttemptToJoinSpecificRoom("KKK", JoinType.ForceJoinWithParty);
				Main.partyTime = Time.time + 0.25f;
				Main.partyKickReconnecting = false;
				Main.amountPartying = FriendshipGroupDetection.Instance.myPartyMemberIDs.Count - 1;
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>PARTY</color><color=grey>]</color> Banning " + Main.amountPartying.ToString() + " party members, please be patient..", -1, true);
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a party.", -1, true);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000491A9 File Offset: 0x000473A9
		public static IEnumerator PartyKickDelay(bool ban)
		{
			Overpowered.<PartyKickDelay>d__338 <PartyKickDelay>d__ = new Overpowered.<PartyKickDelay>d__338(0);
			<PartyKickDelay>d__.ban = ban;
			return <PartyKickDelay>d__;
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x000491B8 File Offset: 0x000473B8
		public static void AutoPartyKick()
		{
			if (FriendshipGroupDetection.Instance.IsInParty && !Overpowered.previousInParty && Overpowered.partyKickDelayCoroutine == null)
			{
				Overpowered.partyKickDelayCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.PartyKickDelay(false));
			}
			Overpowered.previousInParty = FriendshipGroupDetection.Instance.IsInParty;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x000491F8 File Offset: 0x000473F8
		public static void AutoPartyBan()
		{
			if (FriendshipGroupDetection.Instance.IsInParty && !Overpowered.previousInParty && Overpowered.partyKickDelayCoroutine == null)
			{
				Overpowered.partyKickDelayCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.PartyKickDelay(true));
			}
			Overpowered.previousInParty = FriendshipGroupDetection.Instance.IsInParty;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00049238 File Offset: 0x00047438
		public static void PartyBreakNetworkTriggers()
		{
			if (FriendshipGroupDetection.Instance.IsInParty && Time.time > Overpowered.breakDelay)
			{
				Overpowered.breakDelay = Time.time + 1f;
				FriendshipGroupDetection.Instance.photonView.RPC("PartyMemberIsAboutToGroupJoin", RpcTarget.All, Array.Empty<object>());
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00049287 File Offset: 0x00047487
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x00049290 File Offset: 0x00047490
		public static bool OptimizeEvents
		{
			get
			{
				return Overpowered._optimizeEvents;
			}
			set
			{
				if (Overpowered._optimizeEvents != value)
				{
					Overpowered._optimizeEvents = value;
					if (Overpowered._optimizeEvents)
					{
						if (Overpowered.legacyKickFreeze)
						{
							SerializePatch.OverrideSerialization = (() => false);
							return;
						}
						PhotonNetwork.SerializationRate = 2;
						RPCFilter.FilteredRPCs["OnHandTapRPC"] = (() => false);
						RPCFilter.FilteredRPCs["RPC_UpdateCosmeticsWithTryonPacked"] = (() => false);
						SerializePatch.OverrideSerialization = delegate()
						{
							VRRig.LocalRig.GetPhotonView().Serialize(null, 0);
							return true;
						};
						return;
					}
					else
					{
						if (SerializePatch.OverrideSerialization != null)
						{
							SerializePatch.OverrideSerialization = null;
						}
						PhotonNetwork.SerializationRate = 10;
						RPCFilter.FilteredRPCs.Remove("OnHandTapRPC");
						RPCFilter.FilteredRPCs.Remove("RPC_UpdateCosmeticsWithTryonPacked");
					}
				}
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000493A0 File Offset: 0x000475A0
		public static void PartyKickGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Overpowered.OptimizeEvents = true;
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (Main.lockTarget == null && FriendshipGroupDetection.Instance.IsInMyGroup(componentInParent.GetPlayer().UserId))
						{
							for (int i = 0; i < 3970; i++)
							{
								FriendshipGroupDetection.Instance.photonView.RPC("RequestPartyGameMode", componentInParent.GetPhotonPlayer(), new object[]
								{
									Enumerable.ToArray<string>(GameMode.gameModeKeyByName.Keys)[Random.Range(0, GameMode.gameModeKeyByName.Keys.Count)]
								});
							}
							Main.RPCProtection();
						}
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Overpowered.OptimizeEvents = false;
				if (Main.gunLocked)
				{
					Main.gunLocked = false;
				}
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x000494B8 File Offset: 0x000476B8
		public static void PartyKickAll()
		{
			SerializePatch.OverrideSerialization = (() => false);
			if (Time.time > Overpowered.kickDelay)
			{
				Overpowered.kickDelay = Time.time + 10f;
				for (int i = 0; i < 3950; i++)
				{
					PhotonView photonView = FriendshipGroupDetection.Instance.photonView;
					string methodName = "RequestPartyGameMode";
					RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
					raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<NetPlayer, int>(Enumerable.Where<NetPlayer>(NetworkSystem.Instance.PlayerListOthers, (NetPlayer plr) => FriendshipGroupDetection.Instance.IsInMyGroup(plr.UserId)), (NetPlayer plr) => plr.ActorNumber));
					photonView.RPC(methodName, raiseEventOptions, new object[]
					{
						Enumerable.ToArray<string>(GameMode.gameModeKeyByName.Keys)[Random.Range(0, GameMode.gameModeKeyByName.Keys.Count)]
					});
				}
				Main.RPCProtection();
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000495C8 File Offset: 0x000477C8
		public static void PartyKickAura()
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
				SerializePatch.OverrideSerialization = (() => false);
				using (List<VRRig>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						VRRig rig = enumerator.Current;
						for (int i = 0; i < 3950; i++)
						{
							FriendshipGroupDetection.Instance.photonView.RPC("RequestPartyGameMode", rig.GetPhotonPlayer(), new object[]
							{
								Enumerable.ToArray<string>(GameMode.gameModeKeyByName.Keys)[Random.Range(0, GameMode.gameModeKeyByName.Keys.Count)]
							});
						}
						Main.RPCProtection();
					}
					return;
				}
			}
			Overpowered.OptimizeEvents = false;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0004973C File Offset: 0x0004793C
		public static void PartyKickOnTouch()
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
				SerializePatch.OverrideSerialization = (() => false);
				using (List<VRRig>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						VRRig rig = enumerator.Current;
						for (int i = 0; i < 3950; i++)
						{
							FriendshipGroupDetection.Instance.photonView.RPC("RequestPartyGameMode", rig.GetPhotonPlayer(), new object[]
							{
								Enumerable.ToArray<string>(GameMode.gameModeKeyByName.Keys)[Random.Range(0, GameMode.gameModeKeyByName.Keys.Count)]
							});
						}
						Main.RPCProtection();
					}
					return;
				}
			}
			Overpowered.OptimizeEvents = false;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00049888 File Offset: 0x00047A88
		public static void AntiReportLag()
		{
			if (Time.time > Overpowered.antiReportLagDelay)
			{
				List<int> actors = new List<int>();
				Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
				{
					Overpowered.antiReportLagDelay = Time.time + 0.1f;
					actors.Add(RigUtilities.GetPlayerFromVRRig(vrrig).ActorNumber);
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName + " attempted to report you, they are being lagged.", -1, true);
				});
				if (actors.Count > 0)
				{
					Overpowered.LagPlayer(actors);
				}
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x000498DC File Offset: 0x00047ADC
		public static void SetMasterClient(bool skip = false)
		{
			if (NetworkSystem.Instance.IsMasterClient)
			{
				return;
			}
			if (PhotonNetwork.PlayerList.Length > 5)
			{
				if (!skip)
				{
					NotificationManager.SendNotification(string.Format("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> {0} people must leave for this mod to work.", PhotonNetwork.PlayerList.Length - 5), -1, true);
				}
				return;
			}
			if (Time.time > Overpowered.setMasterDelay)
			{
				PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
				Overpowered.setMasterDelay = Time.time + 5f;
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0004994C File Offset: 0x00047B4C
		public static void SetRoomStatus(bool status)
		{
			Dictionary<byte, object> operationParameters = new Dictionary<byte, object>
			{
				{
					251,
					new Hashtable
					{
						{
							253,
							status
						},
						{
							254,
							status
						},
						{
							byte.MaxValue,
							(int)(status ? 0 : PhotonNetworkController.Instance.currentJoinTrigger.GetRoomSize(SubscriptionManager.IsLocalSubscribed()))
						}
					}
				},
				{
					231,
					null
				}
			};
			PhotonNetwork.CurrentRoom.LoadBalancingClient.LoadBalancingPeer.SendOperation(252, operationParameters, SendOptions.SendReliable);
			GorillaScoreboardTotalUpdater.instance.UpdateActiveScoreboards();
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000499F4 File Offset: 0x00047BF4
		public static void DestroyGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.destroyDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Overpowered.DestroyPlayer(RigUtilities.NetPlayerToPlayer(RigUtilities.GetPlayerFromVRRig(componentInParent)));
						Overpowered.destroyDelay = Time.time + 0.5f;
					}
				}
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00049A74 File Offset: 0x00047C74
		public static void DestroyAll()
		{
			Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
			for (int i = 0; i < playerListOthers.Length; i++)
			{
				Overpowered.DestroyPlayer(playerListOthers[i]);
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00049AA4 File Offset: 0x00047CA4
		public static void DestroyAura()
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
				foreach (VRRig p in list)
				{
					Overpowered.DestroyPlayer(RigUtilities.NetPlayerToPlayer(RigUtilities.GetPlayerFromVRRig(p)));
				}
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00049BA0 File Offset: 0x00047DA0
		public static void DestroyOnTouch()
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
				foreach (VRRig rig in list)
				{
					Overpowered.DestroyPlayer(RigUtilities.NetPlayerToPlayer(rig.GetPlayer()));
				}
			}
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00049C70 File Offset: 0x00047E70
		public static void DestroyPlayer(NetPlayer player)
		{
			PhotonNetwork.OpRemoveCompleteCacheOfPlayer(player.ActorNumber);
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00049C80 File Offset: 0x00047E80
		public static void ChangeLavaState(InfectionLavaController.RisingLavaState state)
		{
			InfectionLavaController infectionLavaController = Enumerable.FirstOrDefault<InfectionLavaController>(InfectionLavaController.ActiveControllers);
			if (infectionLavaController != null)
			{
				infectionLavaController.JumpToState(state);
				infectionLavaController.reliableState.stateStartTime = (NetworkSystem.Instance.InRoom ? NetworkSystem.Instance.SimTime : Time.timeAsDouble);
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00049CD0 File Offset: 0x00047ED0
		public static void TargetSpam()
		{
			if (NetworkSystem.Instance.IsMasterClient)
			{
				foreach (HitTargetNetworkState hitTargetNetworkState in Main.GetAllType<HitTargetNetworkState>(5f))
				{
					hitTargetNetworkState.hitCooldownTime = 0;
					hitTargetNetworkState.TargetHit(Vector3.zero, Vector3.zero);
				}
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00049D28 File Offset: 0x00047F28
		public static void InfectionToTag()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			((GorillaTagManager)GorillaGameManager.instance).infectedModeThreshold = (int)(PhotonNetwork.CurrentRoom.MaxPlayers + 1);
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00049D5E File Offset: 0x00047F5E
		public static void TagToInfection()
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			((GorillaTagManager)GorillaGameManager.instance).infectedModeThreshold = 1;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00049D89 File Offset: 0x00047F89
		public static void FixThreshold()
		{
			((GorillaTagManager)GorillaGameManager.instance).infectedModeThreshold = 4;
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00049D9B File Offset: 0x00047F9B
		public static void RockSelf()
		{
			if (PhotonNetwork.IsMasterClient)
			{
				GameModeUtilities.AddRock(NetworkSystem.Instance.LocalPlayer);
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00049DC0 File Offset: 0x00047FC0
		public static void RockGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Overpowered.rockDebounce)
					{
						Overpowered.rockDebounce = Time.time + 0.1f;
						if (PhotonNetwork.IsMasterClient)
						{
							GameModeUtilities.AddRock(RigUtilities.GetPlayerFromVRRig(componentInParent));
							return;
						}
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
					}
				}
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00049E4C File Offset: 0x0004804C
		public static void RockAura()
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
				foreach (VRRig p in list)
				{
					if (Time.time > Overpowered.rockDebounce)
					{
						Overpowered.rockDebounce = Time.time + 0.1f;
						if (PhotonNetwork.IsMasterClient)
						{
							GameModeUtilities.AddRock(RigUtilities.GetPlayerFromVRRig(p));
						}
						else
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						}
					}
				}
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00049F70 File Offset: 0x00048170
		public static void RockOnTouch()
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
				foreach (VRRig rig in list)
				{
					if (Time.time > Overpowered.rockDebounce)
					{
						Overpowered.rockDebounce = Time.time + 0.1f;
						if (PhotonNetwork.IsMasterClient)
						{
							GameModeUtilities.AddRock(rig.GetPlayer());
						}
						else
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
						}
					}
				}
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0004A068 File Offset: 0x00048268
		public static void RockAll()
		{
			if (Time.time > Overpowered.rockDebounce)
			{
				Overpowered.rockDebounce = Time.time + 0.1f;
				if (PhotonNetwork.IsMasterClient)
				{
					GameModeUtilities.AddRock(RigUtilities.GetRandomPlayer(true));
					return;
				}
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
			}
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0004A0B8 File Offset: 0x000482B8
		public static void BetaSetStatus(RoomSystem.StatusEffects state, RaiseEventOptions reo)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			object[] array = new object[]
			{
				(int)state
			};
			PhotonNetwork.RaiseEvent(3, new object[]
			{
				NetworkSystem.Instance.ServerTimestamp,
				2,
				array
			}, reo, SendOptions.SendUnreliable);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0004A124 File Offset: 0x00048324
		public static void SlowSelf()
		{
			NetPlayer netPlayer = PhotonNetwork.LocalPlayer;
			Overpowered.BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					netPlayer.ActorNumber
				}
			});
			Main.RPCProtection();
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0004A164 File Offset: 0x00048364
		public static void SlowGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.slowDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(componentInParent);
						Overpowered.BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								playerFromVRRig.ActorNumber
							}
						});
						Main.RPCProtection();
						Overpowered.slowDelay = Time.time + 1f;
					}
				}
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0004A204 File Offset: 0x00048404
		public static void SlowAura()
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
				foreach (VRRig p in list)
				{
					NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(p);
					Overpowered.BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							playerFromVRRig.ActorNumber
						}
					});
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0004A31C File Offset: 0x0004851C
		public static void SlowOnTouch()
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
				foreach (VRRig rig in list)
				{
					NetPlayer player = rig.GetPlayer();
					Overpowered.BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							player.ActorNumber
						}
					});
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0004A408 File Offset: 0x00048608
		public static void SlowAll()
		{
			if (Time.time > Overpowered.slowDelay)
			{
				Overpowered.BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.Others
				});
				Main.RPCProtection();
				Overpowered.slowDelay = Time.time + 1f;
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0004A440 File Offset: 0x00048640
		public static void VibrateSelf()
		{
			NetPlayer netPlayer = PhotonNetwork.LocalPlayer;
			Overpowered.BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					netPlayer.ActorNumber
				}
			});
			Main.RPCProtection();
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0004A480 File Offset: 0x00048680
		public static void VibrateGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Overpowered.vibrateDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(componentInParent);
						Overpowered.BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								playerFromVRRig.ActorNumber
							}
						});
						Main.RPCProtection();
						Overpowered.vibrateDelay = Time.time + 0.5f;
					}
				}
			}
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0004A520 File Offset: 0x00048720
		public static void VibrateAura()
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
				foreach (VRRig p in list)
				{
					NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(p);
					Overpowered.BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							playerFromVRRig.ActorNumber
						}
					});
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0004A638 File Offset: 0x00048838
		public static void VibrateOnTouch()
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
				foreach (VRRig rig in list)
				{
					NetPlayer player = rig.GetPlayer();
					Overpowered.BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							player.ActorNumber
						}
					});
					Main.RPCProtection();
				}
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0004A724 File Offset: 0x00048924
		public static void VibrateAll()
		{
			if (Time.time > Overpowered.vibrateDelay)
			{
				Overpowered.BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.Others
				});
				Main.RPCProtection();
				Overpowered.vibrateDelay = Time.time + 0.5f;
			}
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0004A75C File Offset: 0x0004895C
		public static void GliderBlindGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
					}
				}
				if (Main.gunLocked)
				{
					foreach (GliderHoldable gliderHoldable in Main.GetAllType<GliderHoldable>(5f))
					{
						if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
						{
							gliderHoldable.gameObject.transform.position = Main.lockTarget.headMesh.transform.position;
							gliderHoldable.gameObject.transform.rotation = Quaternion.Euler(new Vector3((float)Random.Range(0, 360), (float)Random.Range(0, 360), (float)Random.Range(0, 360)));
						}
						else
						{
							gliderHoldable.OnHover(null, null);
						}
					}
					return;
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0004A880 File Offset: 0x00048A80
		public static void GliderBlindAll()
		{
			GliderHoldable[] allType = Main.GetAllType<GliderHoldable>(5f);
			int num = 0;
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				try
				{
					GliderHoldable gliderHoldable = allType[num];
					if (gliderHoldable.GetView.Owner == PhotonNetwork.LocalPlayer)
					{
						gliderHoldable.gameObject.transform.position = vrrig2.headMesh.transform.position;
						gliderHoldable.gameObject.transform.rotation = Quaternion.Euler(new Vector3((float)Random.Range(0, 360), (float)Random.Range(0, 360), (float)Random.Range(0, 360)));
					}
					else
					{
						gliderHoldable.OnHover(null, null);
					}
				}
				catch
				{
				}
				num++;
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0004A994 File Offset: 0x00048B94
		public static void BreakAudioGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", Main.lockTarget.GetPlayer(), new object[]
					{
						111,
						false,
						999999f
					});
					Main.RPCProtection();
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

		// Token: 0x060007F7 RID: 2039 RVA: 0x0004AA68 File Offset: 0x00048C68
		public static void BreakAudioAll()
		{
			if (Main.rightTrigger > 0.5f)
			{
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.Others, new object[]
				{
					111,
					false,
					999999f
				});
			}
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0004AABC File Offset: 0x00048CBC
		public static IEnumerator RopeEnableRig()
		{
			return new Overpowered.<RopeEnableRig>d__392(0);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0004AAC4 File Offset: 0x00048CC4
		public static void BetaSetRopeVelocity(int RopeId, Vector3 Velocity)
		{
			Velocity = Velocity.ClampMagnitudeSafe(15f);
			GorillaRopeSwing gorillaRopeSwing;
			if (RopeSwingManager.instance.ropes.TryGetValue(RopeId, out gorillaRopeSwing))
			{
				var <>f__AnonymousType = Enumerable.First(Enumerable.OrderBy(Enumerable.Select(Enumerable.Skip<Transform>(gorillaRopeSwing.nodes, 1), (Transform v, int i) => new
				{
					index = i,
					transform = v,
					distance = Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, v.transform.position)
				}), x => x.distance));
				if (<>f__AnonymousType.distance > 5f)
				{
					if (Overpowered.RopeCoroutine != null)
					{
						CoroutineManager.instance.StopCoroutine(Overpowered.RopeCoroutine);
					}
					Overpowered.RopeCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = <>f__AnonymousType.transform.position;
				}
				if (Vector3.Distance(Main.ServerPos, <>f__AnonymousType.transform.position) < 5f)
				{
					RopeSwingManager.instance.SendSetVelocity_RPC(RopeId, <>f__AnonymousType.index, Velocity, true);
				}
				else
				{
					Overpowered.RopeDelay = 0f;
				}
				Main.RPCProtection();
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0004ABEC File Offset: 0x00048DEC
		public static void BetaSetRopeVelocity(GorillaRopeSwing Rope, Vector3 Velocity)
		{
			Overpowered.BetaSetRopeVelocity(Enumerable.FirstOrDefault<KeyValuePair<int, GorillaRopeSwing>>(RopeSwingManager.instance.ropes, (KeyValuePair<int, GorillaRopeSwing> x) => x.Value == Rope).Key, Velocity);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0004AC30 File Offset: 0x00048E30
		public static GorillaRopeSwing GetRandomRope()
		{
			if (Time.time > Overpowered.randomRopeDelay)
			{
				Overpowered.randomRopeDelay = Time.time + 0.5f;
				Overpowered.randomRope = Enumerable.FirstOrDefault<GorillaRopeSwing>(Enumerable.OrderBy<GorillaRopeSwing, float>(RopeSwingManager.instance.ropes.Values, (GorillaRopeSwing _) => Random.value));
			}
			return Overpowered.randomRope;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0004AC9C File Offset: 0x00048E9C
		public static void JoystickRopeControl()
		{
			Vector2 rightJoystick = Main.rightJoystick;
			Vector2 leftJoystick = Main.leftJoystick;
			Vector2 vector = (leftJoystick.sqrMagnitude > rightJoystick.sqrMagnitude) ? leftJoystick : rightJoystick;
			if (vector.sqrMagnitude > 0.0025f && Time.time > Overpowered.RopeDelay)
			{
				Overpowered.RopeDelay = Time.time + 0.125f;
				Overpowered.BetaSetRopeVelocity(Main.GetRandomType<GorillaRopeSwing>(0.25f), new Vector3(vector.x * 100f, vector.y * 100f, 0f));
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0004AD28 File Offset: 0x00048F28
		public static void SpazRopeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					GorillaRopeSwing componentInParent = item.collider.GetComponentInParent<GorillaRopeSwing>();
					if (componentInParent && Time.time > Overpowered.RopeDelay)
					{
						Overpowered.RopeDelay = Time.time + 0.25f;
						Overpowered.BetaSetRopeVelocity(componentInParent, RandomUtilities.RandomVector3(100f));
					}
				}
			}
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0004AD9A File Offset: 0x00048F9A
		public static void SpazAllRopes()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Overpowered.RopeDelay)
			{
				Overpowered.RopeDelay = Time.time + 0.125f;
				Overpowered.BetaSetRopeVelocity(Overpowered.GetRandomRope(), RandomUtilities.RandomVector3(100f));
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0004ADD8 File Offset: 0x00048FD8
		public static void SpazGrabbedRopes()
		{
			if (Time.time > Overpowered.RopeDelay)
			{
				Overpowered.RopeDelay = Time.time + 0.125f;
				VRRig vrrig = Enumerable.FirstOrDefault<VRRig>(Enumerable.OrderBy<VRRig, float>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => rig.currentRopeSwing != null), (VRRig _) => Random.value));
				if (vrrig != null)
				{
					Overpowered.BetaSetRopeVelocity(vrrig.currentRopeSwing, RandomUtilities.RandomVector3(100f));
				}
			}
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0004AE78 File Offset: 0x00049078
		public static void FlingRopeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					GorillaRopeSwing componentInParent = item.collider.GetComponentInParent<GorillaRopeSwing>();
					if (componentInParent && Time.time > Overpowered.RopeDelay)
					{
						Overpowered.RopeDelay = Time.time + 0.125f;
						Overpowered.BetaSetRopeVelocity(componentInParent, RandomUtilities.RandomVector3(100f));
					}
				}
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0004AEEC File Offset: 0x000490EC
		public static void FlingAllRopesGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Overpowered.RopeDelay)
				{
					Overpowered.RopeDelay = Time.time + 0.125f;
					GorillaRopeSwing gorillaRopeSwing = Overpowered.GetRandomRope();
					Overpowered.BetaSetRopeVelocity(gorillaRopeSwing, (item.transform.position - gorillaRopeSwing.transform.position).normalized * 100f);
				}
			}
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0004AF74 File Offset: 0x00049174
		public static void EffectSpam(CrittersManager.CritterEvent critterEvent)
		{
			if (Main.rightGrab)
			{
				if (PhotonNetwork.IsMasterClient)
				{
					CrittersPawn[] array = CrittersManager.instance.crittersPawns.ToArray();
					if (array.Length != 0)
					{
						CrittersPawn crittersPawn = array[0];
						crittersPawn.transform.position = GorillaTagger.Instance.rightHandTransform.position;
						int actorId = crittersPawn.actorId;
						CrittersManager.instance.TriggerEvent(critterEvent, actorId, crittersPawn.transform.position, Quaternion.LookRotation(crittersPawn.transform.up));
						return;
					}
				}
				else
				{
					CrittersActor.CrittersActorType type = CrittersActor.CrittersActorType.StickyTrap;
					Vector3 vector = Vector3.down * 20f;
					switch (critterEvent)
					{
					case CrittersManager.CritterEvent.StunExplosion:
						type = CrittersActor.CrittersActorType.StunBomb;
						break;
					case CrittersManager.CritterEvent.NoiseMakerTriggered:
						type = CrittersActor.CrittersActorType.NoiseMaker;
						break;
					case CrittersManager.CritterEvent.StickyDeployed:
					case CrittersManager.CritterEvent.StickyTriggered:
						type = CrittersActor.CrittersActorType.StickyTrap;
						break;
					}
					CrittersGrabber crittersGrabber = Enumerable.FirstOrDefault<CrittersGrabber>(Enumerable.Where<CrittersGrabber>(Main.GetAllType<CrittersGrabber>(5f), (CrittersGrabber grabber) => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft));
					List<CrittersActor> list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					if (list.Count <= 0)
					{
						list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					if (list.Count <= 0)
					{
						list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					CrittersActor crittersActor = list[Random.Range(0, list.Count)];
					if (Vector3.Distance(crittersActor.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
					{
						VRRig.LocalRig.enabled = false;
						VRRig.LocalRig.transform.position = crittersActor.transform.position - Vector3.one * 5f;
						if (Overpowered.CritterCoroutine != null)
						{
							CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
						}
						Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
					}
					if (Vector3.Distance(crittersActor.transform.position, Main.ServerPos) < 25f && Time.time > Overpowered.critterGrabDelay)
					{
						Overpowered.critterGrabDelay = Time.time + 0.1f;
						crittersActor.transform.position = GorillaTagger.Instance.rightHandTransform.position;
						crittersActor.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
						if (crittersActor)
						{
							crittersActor.SetImpulseVelocity(vector, Vector3.zero);
						}
						if (crittersGrabber != null)
						{
							CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby", CrittersManager.instance.guard.currentOwner, new object[]
							{
								crittersActor.actorId,
								crittersGrabber.actorId,
								Quaternion.identity,
								Vector3.zero,
								false
							});
						}
						CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, new object[]
						{
							crittersActor.actorId,
							false,
							crittersActor.transform.rotation,
							crittersActor.transform.position,
							vector,
							Vector3.zero
						});
					}
				}
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0004B38C File Offset: 0x0004958C
		public static void EffectGun(CrittersManager.CritterEvent critterEvent)
		{
			if (Main.GetGunInput(false))
			{
				ValueTuple<RaycastHit, GameObject> valueTuple = Main.RenderGun(null);
				RaycastHit item = valueTuple.Item1;
				GameObject item2 = valueTuple.Item2;
				if (Main.GetGunInput(true))
				{
					if (PhotonNetwork.IsMasterClient)
					{
						CrittersPawn[] array = CrittersManager.instance.crittersPawns.ToArray();
						if (array.Length != 0)
						{
							CrittersPawn crittersPawn = array[0];
							crittersPawn.transform.position = item2.transform.position;
							int actorId = crittersPawn.actorId;
							CrittersManager.instance.TriggerEvent(critterEvent, actorId, crittersPawn.transform.position, Quaternion.LookRotation(crittersPawn.transform.up));
							return;
						}
					}
					else
					{
						CrittersActor.CrittersActorType type = CrittersActor.CrittersActorType.StickyTrap;
						Vector3 vector = -item.normal * 50f;
						switch (critterEvent)
						{
						case CrittersManager.CritterEvent.StunExplosion:
							type = CrittersActor.CrittersActorType.StunBomb;
							break;
						case CrittersManager.CritterEvent.NoiseMakerTriggered:
							type = CrittersActor.CrittersActorType.NoiseMaker;
							break;
						case CrittersManager.CritterEvent.StickyDeployed:
						case CrittersManager.CritterEvent.StickyTriggered:
							type = CrittersActor.CrittersActorType.StickyTrap;
							break;
						}
						CrittersGrabber crittersGrabber = Enumerable.FirstOrDefault<CrittersGrabber>(Enumerable.Where<CrittersGrabber>(Main.GetAllType<CrittersGrabber>(5f), (CrittersGrabber grabber) => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft));
						List<CrittersActor> list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
						if (list.Count <= 0)
						{
							list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
						}
						if (list.Count <= 0)
						{
							list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
						}
						CrittersActor crittersActor = list[Random.Range(0, list.Count)];
						if (Vector3.Distance(crittersActor.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
						{
							VRRig.LocalRig.enabled = false;
							VRRig.LocalRig.transform.position = crittersActor.transform.position - Vector3.one * 5f;
							if (Overpowered.CritterCoroutine != null)
							{
								CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
							}
							Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
						}
						if (Vector3.Distance(crittersActor.transform.position, Main.ServerPos) < 25f && Time.time > Overpowered.critterGrabDelay)
						{
							Overpowered.critterGrabDelay = Time.time + 0.05f;
							crittersActor.transform.position = item2.transform.position + item.normal;
							crittersActor.transform.rotation = RandomUtilities.RandomQuaternion(360f);
							if (crittersActor)
							{
								crittersActor.SetImpulseVelocity(vector, Vector3.zero);
							}
							if (crittersGrabber != null)
							{
								CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby", CrittersManager.instance.guard.currentOwner, new object[]
								{
									crittersActor.actorId,
									crittersGrabber.actorId,
									Quaternion.identity,
									Vector3.zero,
									false
								});
							}
							CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, new object[]
							{
								crittersActor.actorId,
								false,
								crittersActor.transform.rotation,
								crittersActor.transform.position,
								vector,
								Vector3.zero
							});
						}
					}
				}
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0004B7E0 File Offset: 0x000499E0
		public static void CritterSpam()
		{
			if (Main.rightGrab)
			{
				if (PhotonNetwork.IsMasterClient)
				{
					List<CrittersPawn> list = Enumerable.ToList<CrittersPawn>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null));
					CrittersPawn crittersPawn = list[Random.Range(0, list.Count)];
					crittersPawn.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					crittersPawn.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					return;
				}
				CrittersGrabber crittersGrabber = Enumerable.FirstOrDefault<CrittersGrabber>(Enumerable.Where<CrittersGrabber>(Main.GetAllType<CrittersGrabber>(5f), (CrittersGrabber grabber) => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft));
				List<CrittersPawn> list2 = Enumerable.ToList<CrittersPawn>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f));
				if (list2.Count <= 0)
				{
					list2 = Enumerable.ToList<CrittersPawn>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f));
				}
				if (list2.Count <= 0)
				{
					list2 = Enumerable.ToList<CrittersPawn>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null));
				}
				if (list2.Count <= 0)
				{
					return;
				}
				CrittersPawn crittersPawn2 = list2[Random.Range(0, list2.Count)];
				if (Vector3.Distance(crittersPawn2.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
				{
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = crittersPawn2.transform.position - Vector3.one * 5f;
					if (Overpowered.CritterCoroutine != null)
					{
						CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
					}
					Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
				}
				if (Vector3.Distance(crittersPawn2.transform.position, Main.ServerPos) < 25f && crittersPawn2.currentState != CrittersPawn.CreatureState.Grabbed && Time.time > Overpowered.critterGrabDelay)
				{
					Overpowered.critterGrabDelay = Time.time + 0.05f;
					crittersPawn2.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					crittersPawn2.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					if (crittersGrabber != null)
					{
						CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby", CrittersManager.instance.guard.currentOwner, new object[]
						{
							crittersPawn2.actorId,
							crittersGrabber.actorId,
							Quaternion.identity,
							Vector3.zero,
							false
						});
					}
					CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, new object[]
					{
						crittersPawn2.actorId,
						false,
						crittersPawn2.transform.rotation,
						crittersPawn2.transform.position,
						Vector3.zero,
						Vector3.zero
					});
				}
			}
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0004BB70 File Offset: 0x00049D70
		public static void CritterMinigun()
		{
			if (Main.rightGrab)
			{
				if (PhotonNetwork.IsMasterClient)
				{
					List<CrittersPawn> list = Enumerable.ToList<CrittersPawn>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null));
					CrittersPawn crittersPawn = list[Random.Range(0, list.Count)];
					crittersPawn.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					crittersPawn.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					if (crittersPawn.usesRB)
					{
						crittersPawn.SetImpulseVelocity(Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength, RandomUtilities.RandomVector3(100f));
						return;
					}
				}
				else
				{
					CrittersGrabber crittersGrabber = Enumerable.FirstOrDefault<CrittersGrabber>(Enumerable.Where<CrittersGrabber>(Main.GetAllType<CrittersGrabber>(5f), (CrittersGrabber grabber) => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft));
					List<CrittersPawn> list2 = Enumerable.ToList<CrittersPawn>(Enumerable.OrderByDescending<CrittersPawn, float>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f), (CrittersPawn critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					if (list2.Count <= 0)
					{
						list2 = Enumerable.ToList<CrittersPawn>(Enumerable.OrderByDescending<CrittersPawn, float>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f), (CrittersPawn critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					if (list2.Count <= 0)
					{
						list2 = Enumerable.ToList<CrittersPawn>(Enumerable.OrderByDescending<CrittersPawn, float>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null), (CrittersPawn critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					CrittersPawn crittersPawn2 = list2[Random.Range(0, list2.Count)];
					if (Vector3.Distance(crittersPawn2.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
					{
						VRRig.LocalRig.enabled = false;
						VRRig.LocalRig.transform.position = crittersPawn2.transform.position - Vector3.one * 5f;
						if (Overpowered.CritterCoroutine != null)
						{
							CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
						}
						Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
					}
					if (Vector3.Distance(crittersPawn2.transform.position, Main.ServerPos) < 25f && Time.time > Overpowered.critterGrabDelay)
					{
						Overpowered.critterGrabDelay = Time.time + 0.05f;
						crittersPawn2.transform.position = GorillaTagger.Instance.rightHandTransform.position;
						crittersPawn2.transform.rotation = RandomUtilities.RandomQuaternion(360f);
						if (crittersGrabber != null)
						{
							CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby", CrittersManager.instance.guard.currentOwner, new object[]
							{
								crittersPawn2.actorId,
								crittersGrabber.actorId,
								Quaternion.identity,
								Vector3.zero,
								false
							});
						}
						CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, new object[]
						{
							crittersPawn2.actorId,
							false,
							crittersPawn2.transform.rotation,
							crittersPawn2.transform.position,
							Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength,
							Vector3.zero
						});
					}
				}
			}
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0004BFB0 File Offset: 0x0004A1B0
		public static void CritterGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					if (PhotonNetwork.IsMasterClient)
					{
						List<CrittersPawn> list = Enumerable.ToList<CrittersPawn>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null));
						CrittersPawn crittersPawn = list[Random.Range(0, list.Count)];
						crittersPawn.transform.position = item.transform.position;
						crittersPawn.transform.rotation = RandomUtilities.RandomQuaternion(360f);
						return;
					}
					CrittersGrabber crittersGrabber = Enumerable.FirstOrDefault<CrittersGrabber>(Enumerable.Where<CrittersGrabber>(Main.GetAllType<CrittersGrabber>(5f), (CrittersGrabber grabber) => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft));
					List<CrittersPawn> list2 = Enumerable.ToList<CrittersPawn>(Enumerable.OrderByDescending<CrittersPawn, float>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f), (CrittersPawn critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					if (list2.Count <= 0)
					{
						list2 = Enumerable.ToList<CrittersPawn>(Enumerable.OrderByDescending<CrittersPawn, float>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f), (CrittersPawn critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					if (list2.Count <= 0)
					{
						list2 = Enumerable.ToList<CrittersPawn>(Enumerable.OrderByDescending<CrittersPawn, float>(Enumerable.Where<CrittersPawn>(CrittersManager.instance.crittersPawns, (CrittersPawn critter) => critter != null), (CrittersPawn critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					CrittersPawn crittersPawn2 = list2[Random.Range(0, list2.Count)];
					if (Vector3.Distance(crittersPawn2.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
					{
						VRRig.LocalRig.enabled = false;
						VRRig.LocalRig.transform.position = crittersPawn2.transform.position - Vector3.one * 5f;
						if (Overpowered.CritterCoroutine != null)
						{
							CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
						}
						Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
					}
					if (Vector3.Distance(crittersPawn2.transform.position, Main.ServerPos) < 25f && Time.time > Overpowered.critterGrabDelay)
					{
						Overpowered.critterGrabDelay = Time.time + 0.05f;
						crittersPawn2.transform.position = item.transform.position + Vector3.up;
						crittersPawn2.transform.rotation = RandomUtilities.RandomQuaternion(360f);
						if (crittersGrabber != null)
						{
							CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby", CrittersManager.instance.guard.currentOwner, new object[]
							{
								crittersPawn2.actorId,
								crittersGrabber.actorId,
								Quaternion.identity,
								Vector3.zero,
								false
							});
						}
						CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, new object[]
						{
							crittersPawn2.actorId,
							false,
							crittersPawn2.transform.rotation,
							crittersPawn2.transform.position,
							Vector3.zero,
							Vector3.zero
						});
					}
				}
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0004C3CC File Offset: 0x0004A5CC
		public static void ObjectSpam(CrittersActor.CrittersActorType type)
		{
			if (Main.rightGrab)
			{
				if (PhotonNetwork.IsMasterClient)
				{
					CrittersActor crittersActor = CrittersManager.instance.SpawnActor(type, -1);
					crittersActor.MoveActor(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation, false, true, true);
					if (crittersActor.usesRB)
					{
						crittersActor.SetImpulseVelocity(Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength, RandomUtilities.RandomVector3(100f));
						return;
					}
				}
				else
				{
					Vector3 vector = Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
					CrittersActor.CrittersActorType type2 = type;
					if (type2 != CrittersActor.CrittersActorType.LoudNoise)
					{
						if (type2 == CrittersActor.CrittersActorType.StickyGoo)
						{
							type = CrittersActor.CrittersActorType.StickyTrap;
							vector = Vector3.down * 50f;
						}
					}
					else
					{
						type = CrittersActor.CrittersActorType.NoiseMaker;
						vector = Vector3.down * 50f;
					}
					CrittersGrabber crittersGrabber = Enumerable.FirstOrDefault<CrittersGrabber>(Enumerable.Where<CrittersGrabber>(Main.GetAllType<CrittersGrabber>(5f), (CrittersGrabber grabber) => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft));
					List<CrittersActor> list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					if (list.Count <= 0)
					{
						list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					if (list.Count <= 0)
					{
						list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					CrittersActor crittersActor2 = list[Random.Range(0, list.Count)];
					if (Vector3.Distance(crittersActor2.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
					{
						VRRig.LocalRig.enabled = false;
						VRRig.LocalRig.transform.position = crittersActor2.transform.position - Vector3.one * 5f;
						if (Overpowered.CritterCoroutine != null)
						{
							CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
						}
						Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
					}
					if (Vector3.Distance(crittersActor2.transform.position, Main.ServerPos) < 25f && Time.time > Overpowered.critterGrabDelay)
					{
						Overpowered.critterGrabDelay = Time.time + 0.05f;
						crittersActor2.transform.position = GorillaTagger.Instance.rightHandTransform.position;
						crittersActor2.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
						if (crittersActor2)
						{
							crittersActor2.SetImpulseVelocity(vector, Vector3.zero);
						}
						if (crittersGrabber != null)
						{
							CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby", CrittersManager.instance.guard.currentOwner, new object[]
							{
								crittersActor2.actorId,
								crittersGrabber.actorId,
								Quaternion.identity,
								Vector3.zero,
								false
							});
						}
						CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, new object[]
						{
							crittersActor2.actorId,
							false,
							crittersActor2.transform.rotation,
							crittersActor2.transform.position,
							vector,
							Vector3.zero
						});
					}
				}
			}
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0004C804 File Offset: 0x0004AA04
		public static void ObjectGun(CrittersActor.CrittersActorType type)
		{
			if (Main.GetGunInput(false))
			{
				ValueTuple<RaycastHit, GameObject> valueTuple = Main.RenderGun(null);
				RaycastHit item = valueTuple.Item1;
				GameObject item2 = valueTuple.Item2;
				if (Main.GetGunInput(true))
				{
					if (PhotonNetwork.IsMasterClient)
					{
						CrittersManager.instance.SpawnActor(type, -1).MoveActor(item2.transform.position + Vector3.up, RandomUtilities.RandomQuaternion(360f), false, true, true);
						return;
					}
					Vector3 vector = Vector3.zero;
					Vector3 position = item2.transform.position + Vector3.up;
					CrittersActor.CrittersActorType type2 = type;
					if (type2 != CrittersActor.CrittersActorType.LoudNoise)
					{
						if (type2 == CrittersActor.CrittersActorType.StickyGoo)
						{
							type = CrittersActor.CrittersActorType.StickyTrap;
							vector = item.normal * -20f;
							position = item2.transform.position + item.normal;
						}
					}
					else
					{
						type = CrittersActor.CrittersActorType.NoiseMaker;
						vector = item.normal * -20f;
						position = item2.transform.position + item.normal;
					}
					CrittersGrabber crittersGrabber = Enumerable.FirstOrDefault<CrittersGrabber>(Enumerable.Where<CrittersGrabber>(Main.GetAllType<CrittersGrabber>(5f), (CrittersGrabber grabber) => grabber.rigPlayerId == PhotonNetwork.LocalPlayer.ActorNumber && grabber.isLeft));
					List<CrittersActor> list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 3f), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					if (list.Count <= 0)
					{
						list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type && Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 25f), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					if (list.Count <= 0)
					{
						list = Enumerable.ToList<CrittersActor>(Enumerable.OrderByDescending<CrittersActor, float>(Enumerable.Where<CrittersActor>(Main.GetAllType<CrittersActor>(5f), (CrittersActor critter) => critter != null && critter.crittersActorType == type), (CrittersActor critter) => Vector3.Distance(critter.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
					}
					CrittersActor crittersActor = list[Random.Range(0, list.Count)];
					if (Vector3.Distance(crittersActor.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 25f)
					{
						VRRig.LocalRig.enabled = false;
						VRRig.LocalRig.transform.position = crittersActor.transform.position - Vector3.one * 5f;
						if (Overpowered.CritterCoroutine != null)
						{
							CoroutineManager.instance.StopCoroutine(Overpowered.CritterCoroutine);
						}
						Overpowered.CritterCoroutine = CoroutineManager.instance.StartCoroutine(Overpowered.RopeEnableRig());
					}
					if (Vector3.Distance(crittersActor.transform.position, Main.ServerPos) < 25f && Time.time > Overpowered.critterGrabDelay)
					{
						Overpowered.critterGrabDelay = Time.time + 0.1f;
						crittersActor.transform.position = position;
						crittersActor.transform.rotation = RandomUtilities.RandomQuaternion(360f);
						if (crittersActor)
						{
							crittersActor.SetImpulseVelocity(vector, Vector3.zero);
						}
						if (crittersGrabber != null)
						{
							CrittersManager.instance.SendRPC("RemoteCrittersActorGrabbedby", CrittersManager.instance.guard.currentOwner, new object[]
							{
								crittersActor.actorId,
								crittersGrabber.actorId,
								Quaternion.identity,
								Vector3.zero,
								false
							});
						}
						CrittersManager.instance.SendRPC("RemoteCritterActorReleased", CrittersManager.instance.guard.currentOwner, new object[]
						{
							crittersActor.actorId,
							false,
							crittersActor.transform.rotation,
							crittersActor.transform.position,
							vector,
							Vector3.zero
						});
					}
				}
			}
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0004CC5C File Offset: 0x0004AE5C
		// Note: this type is marked as 'beforefieldinit'.
		static Overpowered()
		{
			Dictionary<string, bool[][]> dictionary = new Dictionary<string, bool[][]>();
			dictionary.Add("A", new bool[][]
			{
				new bool[]
				{
					false,
					true,
					true,
					true,
					false
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					true,
					true,
					true,
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				}
			});
			dictionary.Add("B", new bool[][]
			{
				new bool[]
				{
					true,
					true,
					true,
					true,
					false
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					true,
					true,
					true,
					false
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					true,
					true,
					true,
					true
				}
			});
			Dictionary<string, bool[][]> dictionary2 = dictionary;
			string key = "C";
			bool[][] array = new bool[5][];
			array[0] = new bool[]
			{
				false,
				true,
				true,
				true,
				true
			};
			int num = 1;
			bool[] array2 = new bool[5];
			array2[0] = true;
			array[num] = array2;
			int num2 = 2;
			bool[] array3 = new bool[5];
			array3[0] = true;
			array[num2] = array3;
			int num3 = 3;
			bool[] array4 = new bool[5];
			array4[0] = true;
			array[num3] = array4;
			array[4] = new bool[]
			{
				false,
				true,
				true,
				true,
				true
			};
			dictionary2.Add(key, array);
			dictionary.Add("D", new bool[][]
			{
				new bool[]
				{
					true,
					true,
					true,
					true,
					false
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					true,
					true,
					true,
					false
				}
			});
			Dictionary<string, bool[][]> dictionary3 = dictionary;
			string key2 = "E";
			bool[][] array5 = new bool[5][];
			array5[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			int num4 = 1;
			bool[] array6 = new bool[5];
			array6[0] = true;
			array5[num4] = array6;
			array5[2] = new bool[]
			{
				true,
				true,
				true,
				false,
				false
			};
			int num5 = 3;
			bool[] array7 = new bool[5];
			array7[0] = true;
			array5[num5] = array7;
			array5[4] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			dictionary3.Add(key2, array5);
			Dictionary<string, bool[][]> dictionary4 = dictionary;
			string key3 = "F";
			bool[][] array8 = new bool[5][];
			array8[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			int num6 = 1;
			bool[] array9 = new bool[5];
			array9[0] = true;
			array8[num6] = array9;
			array8[2] = new bool[]
			{
				true,
				true,
				true,
				false,
				false
			};
			int num7 = 3;
			bool[] array10 = new bool[5];
			array10[0] = true;
			array8[num7] = array10;
			int num8 = 4;
			bool[] array11 = new bool[5];
			array11[0] = true;
			array8[num8] = array11;
			dictionary4.Add(key3, array8);
			Dictionary<string, bool[][]> dictionary5 = dictionary;
			string key4 = "G";
			bool[][] array12 = new bool[5][];
			array12[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			int num9 = 1;
			bool[] array13 = new bool[5];
			array13[0] = true;
			array12[num9] = array13;
			array12[2] = new bool[]
			{
				true,
				false,
				false,
				true,
				true
			};
			array12[3] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array12[4] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			dictionary5.Add(key4, array12);
			dictionary.Add("H", new bool[][]
			{
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					true,
					true,
					true,
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				}
			});
			Dictionary<string, bool[][]> dictionary6 = dictionary;
			string key5 = "I";
			bool[][] array14 = new bool[5][];
			array14[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			int num10 = 1;
			bool[] array15 = new bool[5];
			array15[2] = true;
			array14[num10] = array15;
			int num11 = 2;
			bool[] array16 = new bool[5];
			array16[2] = true;
			array14[num11] = array16;
			int num12 = 3;
			bool[] array17 = new bool[5];
			array17[2] = true;
			array14[num12] = array17;
			array14[4] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			dictionary6.Add(key5, array14);
			dictionary.Add("J", new bool[][]
			{
				new bool[]
				{
					default(bool),
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					default(bool),
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					default(bool),
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					false,
					true,
					true,
					true,
					false
				}
			});
			Dictionary<string, bool[][]> dictionary7 = dictionary;
			string key6 = "K";
			bool[][] array18 = new bool[5][];
			array18[0] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			int num13 = 1;
			bool[] array19 = new bool[5];
			array19[0] = true;
			array19[3] = true;
			array18[num13] = array19;
			array18[2] = new bool[]
			{
				true,
				true,
				true,
				false,
				false
			};
			int num14 = 3;
			bool[] array20 = new bool[5];
			array20[0] = true;
			array20[3] = true;
			array18[num14] = array20;
			array18[4] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			dictionary7.Add(key6, array18);
			Dictionary<string, bool[][]> dictionary8 = dictionary;
			string key7 = "L";
			bool[][] array21 = new bool[5][];
			int num15 = 0;
			bool[] array22 = new bool[5];
			array22[0] = true;
			array21[num15] = array22;
			int num16 = 1;
			bool[] array23 = new bool[5];
			array23[0] = true;
			array21[num16] = array23;
			int num17 = 2;
			bool[] array24 = new bool[5];
			array24[0] = true;
			array21[num17] = array24;
			int num18 = 3;
			bool[] array25 = new bool[5];
			array25[0] = true;
			array21[num18] = array25;
			array21[4] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			dictionary8.Add(key7, array21);
			dictionary.Add("M", new bool[][]
			{
				new bool[]
				{
					true,
					true,
					false,
					true,
					true
				},
				new bool[]
				{
					true,
					false,
					true,
					false,
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				}
			});
			dictionary.Add("N", new bool[][]
			{
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					true,
					false,
					false,
					true
				},
				new bool[]
				{
					true,
					false,
					true,
					false,
					true
				},
				new bool[]
				{
					true,
					false,
					false,
					true,
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				}
			});
			dictionary.Add("O", new bool[][]
			{
				new bool[]
				{
					false,
					true,
					true,
					true,
					false
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					false,
					true,
					true,
					true,
					false
				}
			});
			Dictionary<string, bool[][]> dictionary9 = dictionary;
			string key8 = "P";
			bool[][] array26 = new bool[5][];
			array26[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				false
			};
			array26[1] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array26[2] = new bool[]
			{
				true,
				true,
				true,
				true,
				false
			};
			int num19 = 3;
			bool[] array27 = new bool[5];
			array27[0] = true;
			array26[num19] = array27;
			int num20 = 4;
			bool[] array28 = new bool[5];
			array28[0] = true;
			array26[num20] = array28;
			dictionary9.Add(key8, array26);
			Dictionary<string, bool[][]> dictionary10 = dictionary;
			string key9 = "Q";
			bool[][] array29 = new bool[5][];
			array29[0] = new bool[]
			{
				false,
				true,
				true,
				true,
				false
			};
			array29[1] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array29[2] = new bool[]
			{
				true,
				false,
				true,
				false,
				true
			};
			int num21 = 3;
			bool[] array30 = new bool[5];
			array30[0] = true;
			array30[3] = true;
			array29[num21] = array30;
			array29[4] = new bool[]
			{
				false,
				true,
				true,
				false,
				true
			};
			dictionary10.Add(key9, array29);
			Dictionary<string, bool[][]> dictionary11 = dictionary;
			string key10 = "R";
			bool[][] array31 = new bool[5][];
			array31[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			array31[1] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array31[2] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			int num22 = 3;
			bool[] array32 = new bool[5];
			array32[0] = true;
			array32[3] = true;
			array31[num22] = array32;
			array31[4] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			dictionary11.Add(key10, array31);
			Dictionary<string, bool[][]> dictionary12 = dictionary;
			string key11 = "S";
			bool[][] array33 = new bool[5][];
			array33[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			int num23 = 1;
			bool[] array34 = new bool[5];
			array34[0] = true;
			array33[num23] = array34;
			array33[2] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			array33[3] = new bool[]
			{
				default(bool),
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array33[4] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			dictionary12.Add(key11, array33);
			Dictionary<string, bool[][]> dictionary13 = dictionary;
			string key12 = "T";
			bool[][] array35 = new bool[5][];
			array35[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			int num24 = 1;
			bool[] array36 = new bool[5];
			array36[2] = true;
			array35[num24] = array36;
			int num25 = 2;
			bool[] array37 = new bool[5];
			array37[2] = true;
			array35[num25] = array37;
			int num26 = 3;
			bool[] array38 = new bool[5];
			array38[2] = true;
			array35[num26] = array38;
			int num27 = 4;
			bool[] array39 = new bool[5];
			array39[2] = true;
			array35[num27] = array39;
			dictionary13.Add(key12, array35);
			dictionary.Add("U", new bool[][]
			{
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					true,
					default(bool),
					default(bool),
					default(bool),
					true
				},
				new bool[]
				{
					false,
					true,
					true,
					true,
					false
				}
			});
			Dictionary<string, bool[][]> dictionary14 = dictionary;
			string key13 = "V";
			bool[][] array40 = new bool[5][];
			array40[0] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array40[1] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			int num28 = 2;
			bool[] array41 = new bool[5];
			array41[1] = true;
			array41[3] = true;
			array40[num28] = array41;
			int num29 = 3;
			bool[] array42 = new bool[5];
			array42[1] = true;
			array42[3] = true;
			array40[num29] = array42;
			int num30 = 4;
			bool[] array43 = new bool[5];
			array43[2] = true;
			array40[num30] = array43;
			dictionary14.Add(key13, array40);
			Dictionary<string, bool[][]> dictionary15 = dictionary;
			string key14 = "W";
			bool[][] array44 = new bool[5][];
			array44[0] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array44[1] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array44[2] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			array44[3] = new bool[]
			{
				true,
				false,
				true,
				false,
				true
			};
			int num31 = 4;
			bool[] array45 = new bool[5];
			array45[1] = true;
			array45[3] = true;
			array44[num31] = array45;
			dictionary15.Add(key14, array44);
			Dictionary<string, bool[][]> dictionary16 = dictionary;
			string key15 = "X";
			bool[][] array46 = new bool[5][];
			array46[0] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			int num32 = 1;
			bool[] array47 = new bool[5];
			array47[1] = true;
			array47[3] = true;
			array46[num32] = array47;
			int num33 = 2;
			bool[] array48 = new bool[5];
			array48[2] = true;
			array46[num33] = array48;
			int num34 = 3;
			bool[] array49 = new bool[5];
			array49[1] = true;
			array49[3] = true;
			array46[num34] = array49;
			array46[4] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			dictionary16.Add(key15, array46);
			Dictionary<string, bool[][]> dictionary17 = dictionary;
			string key16 = "Y";
			bool[][] array50 = new bool[5][];
			array50[0] = new bool[]
			{
				true,
				default(bool),
				default(bool),
				default(bool),
				true
			};
			int num35 = 1;
			bool[] array51 = new bool[5];
			array51[1] = true;
			array51[3] = true;
			array50[num35] = array51;
			int num36 = 2;
			bool[] array52 = new bool[5];
			array52[2] = true;
			array50[num36] = array52;
			int num37 = 3;
			bool[] array53 = new bool[5];
			array53[2] = true;
			array50[num37] = array53;
			int num38 = 4;
			bool[] array54 = new bool[5];
			array54[2] = true;
			array50[num38] = array54;
			dictionary17.Add(key16, array50);
			Dictionary<string, bool[][]> dictionary18 = dictionary;
			string key17 = "Z";
			bool[][] array55 = new bool[5][];
			array55[0] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			int num39 = 1;
			bool[] array56 = new bool[5];
			array56[3] = true;
			array55[num39] = array56;
			int num40 = 2;
			bool[] array57 = new bool[5];
			array57[2] = true;
			array55[num40] = array57;
			int num41 = 3;
			bool[] array58 = new bool[5];
			array58[1] = true;
			array55[num41] = array58;
			array55[4] = new bool[]
			{
				true,
				true,
				true,
				true,
				true
			};
			dictionary18.Add(key17, array55);
			Dictionary<string, bool[][]> dictionary19 = dictionary;
			string key18 = ".";
			bool[][] array59 = new bool[5][];
			array59[0] = new bool[5];
			array59[1] = new bool[5];
			array59[2] = new bool[5];
			array59[3] = new bool[5];
			int num42 = 4;
			bool[] array60 = new bool[5];
			array60[2] = true;
			array59[num42] = array60;
			dictionary19.Add(key18, array59);
			Dictionary<string, bool[][]> dictionary20 = dictionary;
			string key19 = "/";
			bool[][] array61 = new bool[5][];
			array61[0] = new bool[]
			{
				default(bool),
				default(bool),
				default(bool),
				default(bool),
				true
			};
			int num43 = 1;
			bool[] array62 = new bool[5];
			array62[3] = true;
			array61[num43] = array62;
			int num44 = 2;
			bool[] array63 = new bool[5];
			array63[2] = true;
			array61[num44] = array63;
			int num45 = 3;
			bool[] array64 = new bool[5];
			array64[1] = true;
			array61[num45] = array64;
			int num46 = 4;
			bool[] array65 = new bool[5];
			array65[0] = true;
			array61[num46] = array65;
			dictionary20.Add(key19, array61);
			dictionary.Add(" ", new bool[][]
			{
				new bool[5],
				new bool[5],
				new bool[5],
				new bool[5],
				new bool[5]
			});
			Overpowered.Letters = dictionary;
			Overpowered.perPlayerDictionary = new Dictionary<NetPlayer, float>();
			Overpowered.grabDelay = 0f;
			Overpowered.lagIndex = 2;
			Overpowered.LagPowerNames = new string[]
			{
				"Light",
				"Heavy",
				"Spike",
				"Stutter",
				"Freeze"
			};
			Overpowered.LagAmounts = new int[]
			{
				40,
				113,
				425,
				1000,
				3800
			};
			Overpowered.LagDelays = new float[]
			{
				0.1f,
				0.25f,
				1f,
				3f,
				8f
			};
			Overpowered.LagTypeNames = new string[]
			{
				"Default",
				"Backup"
			};
			Overpowered.grabFlingStates = new Dictionary<VRRig, Overpowered.GrabFlingState>();
		}

		// Token: 0x0400033C RID: 828
		private static float guardianDelay;

		// Token: 0x0400033D RID: 829
		private static float playerColorDelay;

		// Token: 0x0400033E RID: 830
		private static Transform rainbowMonkeyAnchor;

		// Token: 0x0400033F RID: 831
		private static float rainbowMonkeyDelay;

		// Token: 0x04000340 RID: 832
		private const float RainbowMonkeyRadius = 25f;

		// Token: 0x04000341 RID: 833
		private static readonly Dictionary<VRRig, int> materialState = new Dictionary<VRRig, int>();

		// Token: 0x04000342 RID: 834
		public static float materialDelay;

		// Token: 0x04000343 RID: 835
		private static float guardianSpazDelay;

		// Token: 0x04000344 RID: 836
		private static bool guardianSpazToggle;

		// Token: 0x04000345 RID: 837
		public static float alwaysGuardianDelay;

		// Token: 0x04000346 RID: 838
		public static float guardianProtectorDelay;

		// Token: 0x04000347 RID: 839
		private static float crashAllDelay;

		// Token: 0x04000348 RID: 840
		private static float spazDriverDelay;

		// Token: 0x04000349 RID: 841
		private static long? id;

		// Token: 0x0400034A RID: 842
		private static float setMapDelay;

		// Token: 0x0400034B RID: 843
		public const int ItemCrashCount = 500;

		// Token: 0x0400034C RID: 844
		public static int masterVisualizationType;

		// Token: 0x0400034D RID: 845
		public static readonly string[] VisualizationTypeNames = new string[]
		{
			"Sphere",
			"Cube",
			"Tracer"
		};

		// Token: 0x0400034E RID: 846
		private static float reportDelay;

		// Token: 0x0400034F RID: 847
		private const float FlingOnGrabForce = 20f;

		// Token: 0x04000350 RID: 848
		private const float FlingOnGrabUpPop = 0.55f;

		// Token: 0x04000351 RID: 849
		private const float FlingOnGrabUpCarry = 0.08f;

		// Token: 0x04000352 RID: 850
		private const float FlingOnGrabWindup = 0.06f;

		// Token: 0x04000353 RID: 851
		private const float FlingOnGrabPushInterval = 0.1f;

		// Token: 0x04000354 RID: 852
		private const float FlingOnGrabWindow = 5f;

		// Token: 0x04000355 RID: 853
		private const float FlingOnGrabRegrabInterval = 1.05f;

		// Token: 0x04000356 RID: 854
		private static float flingOnGrabNextPush;

		// Token: 0x04000357 RID: 855
		private static float flingOnGrabNextRegrab;

		// Token: 0x04000358 RID: 856
		private static float flingOnGrabLaunchUntil;

		// Token: 0x04000359 RID: 857
		private static VRRig flingOnGrabTarget;

		// Token: 0x0400035A RID: 858
		private static NetPlayer flingOnGrabPlayer;

		// Token: 0x0400035B RID: 859
		private static bool flingOnGrabPrimed;

		// Token: 0x0400035C RID: 860
		private static float propHuntSpazDelay;

		// Token: 0x0400035D RID: 861
		private static bool propHuntSpazMode;

		// Token: 0x0400035E RID: 862
		public static Dictionary<string, bool[][]> Letters;

		// Token: 0x0400035F RID: 863
		public static string textToRender;

		// Token: 0x04000360 RID: 864
		public static float textDelay;

		// Token: 0x04000361 RID: 865
		public static int characterIndex;

		// Token: 0x04000362 RID: 866
		public static Vector3? basePosition;

		// Token: 0x04000363 RID: 867
		private static float destroyDelay;

		// Token: 0x04000364 RID: 868
		private static float resourceIncrementDelay;

		// Token: 0x04000365 RID: 869
		public static int? spawnedNetId;

		// Token: 0x04000366 RID: 870
		public static int spawnedFrame;

		// Token: 0x04000367 RID: 871
		public static float blasterDelay;

		// Token: 0x04000368 RID: 872
		public static Coroutine BlasterCoroutine;

		// Token: 0x04000369 RID: 873
		public static readonly Dictionary<NetPlayer, float> perPlayerDictionary;

		// Token: 0x0400036A RID: 874
		public static HalloweenGhostChaser _lucy;

		// Token: 0x0400036B RID: 875
		public static LurkerGhost _lurker;

		// Token: 0x0400036C RID: 876
		public static float lucyDelay;

		// Token: 0x0400036D RID: 877
		public static float lurkerDelay;

		// Token: 0x0400036E RID: 878
		private static float grabDelay;

		// Token: 0x0400036F RID: 879
		private static float releaseDelay;

		// Token: 0x04000370 RID: 880
		private static float flingDelay;

		// Token: 0x04000371 RID: 881
		private static float antiReportFlingDelay;

		// Token: 0x04000372 RID: 882
		private static float thingdeb;

		// Token: 0x04000373 RID: 883
		private static float slamDel;

		// Token: 0x04000374 RID: 884
		private static bool flip;

		// Token: 0x04000375 RID: 885
		private static float closeRoomDelay;

		// Token: 0x04000376 RID: 886
		public static float zaWarudoNotificationDelay;

		// Token: 0x04000377 RID: 887
		public static Coroutine ZaWarudo_StartCoroutineVariable;

		// Token: 0x04000378 RID: 888
		public static Coroutine ZaWarudo_EndCoroutineVariable;

		// Token: 0x04000379 RID: 889
		public static AudioClip ZaWarudo_Start;

		// Token: 0x0400037A RID: 890
		public static AudioClip ZaWarudo_Stop;

		// Token: 0x0400037B RID: 891
		private static bool zaWarudoTrigger;

		// Token: 0x0400037C RID: 892
		public static int lagIndex;

		// Token: 0x0400037D RID: 893
		public static int lagAmount;

		// Token: 0x0400037E RID: 894
		public static float lagDelay;

		// Token: 0x0400037F RID: 895
		public static readonly string[] LagPowerNames;

		// Token: 0x04000380 RID: 896
		public static readonly int[] LagAmounts;

		// Token: 0x04000381 RID: 897
		public static readonly float[] LagDelays;

		// Token: 0x04000382 RID: 898
		public static int lagTypeIndex;

		// Token: 0x04000383 RID: 899
		public static readonly string[] LagTypeNames;

		// Token: 0x04000384 RID: 900
		private static float lagDebounce;

		// Token: 0x04000385 RID: 901
		private const float GrabFlingRange = 1.8f;

		// Token: 0x04000386 RID: 902
		private const float GrabFlingForce = 20f;

		// Token: 0x04000387 RID: 903
		private const float GrabFlingUpBias = 0.45f;

		// Token: 0x04000388 RID: 904
		private const float GrabFlingCooldown = 0.6f;

		// Token: 0x04000389 RID: 905
		private const float GrabFlingHoldDuration = 1f;

		// Token: 0x0400038A RID: 906
		private static readonly Dictionary<VRRig, Overpowered.GrabFlingState> grabFlingStates;

		// Token: 0x0400038B RID: 907
		private static bool grabFlingLatched;

		// Token: 0x0400038C RID: 908
		private static bool grabFlingGunTrigger;

		// Token: 0x0400038D RID: 909
		private static float grabFlingLastFling;

		// Token: 0x0400038E RID: 910
		private static MethodInfo grabFlingLocalCreateLink;

		// Token: 0x0400038F RID: 911
		private static float notifyTime;

		// Token: 0x04000390 RID: 912
		public static float delay;

		// Token: 0x04000391 RID: 913
		public static bool kickToPublic;

		// Token: 0x04000392 RID: 914
		public static bool rejoinOnKick;

		// Token: 0x04000393 RID: 915
		public static string specificRoom;

		// Token: 0x04000394 RID: 916
		private static float kickDelay;

		// Token: 0x04000395 RID: 917
		private static float elevatorKickDelay;

		// Token: 0x04000396 RID: 918
		private static bool didWarnForTransparentRig;

		// Token: 0x04000397 RID: 919
		private static float greyZoneDelay;

		// Token: 0x04000398 RID: 920
		private static Coroutine wipeOverride;

		// Token: 0x04000399 RID: 921
		public static float spazGreyDelay;

		// Token: 0x0400039A RID: 922
		public static bool greyState;

		// Token: 0x0400039B RID: 923
		public static Coroutine partyKickDelayCoroutine;

		// Token: 0x0400039C RID: 924
		public static bool previousInParty;

		// Token: 0x0400039D RID: 925
		private static float breakDelay;

		// Token: 0x0400039E RID: 926
		public static bool legacyKickFreeze;

		// Token: 0x0400039F RID: 927
		private static bool _optimizeEvents;

		// Token: 0x040003A0 RID: 928
		private static float antiReportLagDelay;

		// Token: 0x040003A1 RID: 929
		public static float setMasterDelay;

		// Token: 0x040003A2 RID: 930
		private static float rockDebounce;

		// Token: 0x040003A3 RID: 931
		private static float slowDelay;

		// Token: 0x040003A4 RID: 932
		private static float vibrateDelay;

		// Token: 0x040003A5 RID: 933
		public static Coroutine RopeCoroutine;

		// Token: 0x040003A6 RID: 934
		private static float randomRopeDelay;

		// Token: 0x040003A7 RID: 935
		private static GorillaRopeSwing randomRope;

		// Token: 0x040003A8 RID: 936
		private static float RopeDelay;

		// Token: 0x040003A9 RID: 937
		private static Coroutine CritterCoroutine;

		// Token: 0x040003AA RID: 938
		private static float critterGrabDelay;

		// Token: 0x02000240 RID: 576
		private struct GrabFlingState
		{
			// Token: 0x04000B7F RID: 2943
			public float GrabbedAt;

			// Token: 0x04000B80 RID: 2944
			public bool Launched;
		}
	}
}
