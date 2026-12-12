using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Mods.CustomMaps.Maps
{
	// Token: 0x020000B4 RID: 180
	public class ChimpCombat : CustomMap
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00071B01 File Offset: 0x0006FD01
		public override long MapID
		{
			get
			{
				return 5135423L;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00071B0C File Offset: 0x0006FD0C
		public override ButtonInfo[] Buttons
		{
			get
			{
				ButtonInfo[] array = new ButtonInfo[16];
				int num = 0;
				ButtonInfo buttonInfo = new ButtonInfo();
				buttonInfo.buttonText = "Kill Self Player";
				buttonInfo.overlapText = "Kill Self";
				Action method;
				if ((method = ChimpCombat.<>O.<0>__KillSelf) == null)
				{
					method = (ChimpCombat.<>O.<0>__KillSelf = new Action(ChimpCombat.KillSelf));
				}
				buttonInfo.method = method;
				buttonInfo.isTogglable = false;
				buttonInfo.toolTip = "Kills yourself.";
				array[num] = buttonInfo;
				int num2 = 1;
				ButtonInfo buttonInfo2 = new ButtonInfo();
				buttonInfo2.buttonText = "Kill Player Gun";
				buttonInfo2.overlapText = "Kill Gun";
				Action method2;
				if ((method2 = ChimpCombat.<>O.<1>__KillGun) == null)
				{
					method2 = (ChimpCombat.<>O.<1>__KillGun = new Action(ChimpCombat.KillGun));
				}
				buttonInfo2.method = method2;
				buttonInfo2.toolTip = "Kills whoever your hand desires.";
				array[num2] = buttonInfo2;
				int num3 = 2;
				ButtonInfo buttonInfo3 = new ButtonInfo();
				buttonInfo3.buttonText = "Kill All Players";
				buttonInfo3.overlapText = "Kill All";
				Action method3;
				if ((method3 = ChimpCombat.<>O.<2>__KillAll) == null)
				{
					method3 = (ChimpCombat.<>O.<2>__KillAll = new Action(ChimpCombat.KillAll));
				}
				buttonInfo3.method = method3;
				buttonInfo3.isTogglable = false;
				buttonInfo3.toolTip = "Kills everyone in the room.";
				array[num3] = buttonInfo3;
				int num4 = 3;
				ButtonInfo buttonInfo4 = new ButtonInfo();
				buttonInfo4.buttonText = "God Mode_";
				buttonInfo4.overlapText = "God Mode";
				Action enableMethod;
				if ((enableMethod = ChimpCombat.<>O.<3>__GodMode) == null)
				{
					enableMethod = (ChimpCombat.<>O.<3>__GodMode = new Action(ChimpCombat.GodMode));
				}
				buttonInfo4.enableMethod = enableMethod;
				Action disableMethod;
				if ((disableMethod = ChimpCombat.<>O.<4>__DisableGodMode) == null)
				{
					disableMethod = (ChimpCombat.<>O.<4>__DisableGodMode = new Action(ChimpCombat.DisableGodMode));
				}
				buttonInfo4.disableMethod = disableMethod;
				buttonInfo4.toolTip = "Prevents you from getting killed.";
				array[num4] = buttonInfo4;
				int num5 = 4;
				ButtonInfo buttonInfo5 = new ButtonInfo();
				buttonInfo5.buttonText = "No Grenade Cooldown";
				Action enableMethod2;
				if ((enableMethod2 = ChimpCombat.<>O.<5>__NoGrenadeCooldown) == null)
				{
					enableMethod2 = (ChimpCombat.<>O.<5>__NoGrenadeCooldown = new Action(ChimpCombat.NoGrenadeCooldown));
				}
				buttonInfo5.enableMethod = enableMethod2;
				Action disableMethod2;
				if ((disableMethod2 = ChimpCombat.<>O.<6>__DisableNoGrenadeCooldown) == null)
				{
					disableMethod2 = (ChimpCombat.<>O.<6>__DisableNoGrenadeCooldown = new Action(ChimpCombat.DisableNoGrenadeCooldown));
				}
				buttonInfo5.disableMethod = disableMethod2;
				buttonInfo5.toolTip = "Disables the cooldown on spawning grenades.";
				array[num5] = buttonInfo5;
				int num6 = 5;
				ButtonInfo buttonInfo6 = new ButtonInfo();
				buttonInfo6.buttonText = "No Shoot Cooldown";
				Action enableMethod3;
				if ((enableMethod3 = ChimpCombat.<>O.<7>__NoShootCooldown) == null)
				{
					enableMethod3 = (ChimpCombat.<>O.<7>__NoShootCooldown = new Action(ChimpCombat.NoShootCooldown));
				}
				buttonInfo6.enableMethod = enableMethod3;
				Action disableMethod3;
				if ((disableMethod3 = ChimpCombat.<>O.<8>__DisableNoShootCooldown) == null)
				{
					disableMethod3 = (ChimpCombat.<>O.<8>__DisableNoShootCooldown = new Action(ChimpCombat.DisableNoShootCooldown));
				}
				buttonInfo6.disableMethod = disableMethod3;
				buttonInfo6.toolTip = "Disables the cooldown on shooting.";
				array[num6] = buttonInfo6;
				int num7 = 6;
				ButtonInfo buttonInfo7 = new ButtonInfo();
				buttonInfo7.buttonText = "Rapid Fire";
				Action enableMethod4;
				if ((enableMethod4 = ChimpCombat.<>O.<9>__RapidFire) == null)
				{
					enableMethod4 = (ChimpCombat.<>O.<9>__RapidFire = new Action(ChimpCombat.RapidFire));
				}
				buttonInfo7.enableMethod = enableMethod4;
				Action disableMethod4;
				if ((disableMethod4 = ChimpCombat.<>O.<10>__DisableRapidFire) == null)
				{
					disableMethod4 = (ChimpCombat.<>O.<10>__DisableRapidFire = new Action(ChimpCombat.DisableRapidFire));
				}
				buttonInfo7.disableMethod = disableMethod4;
				buttonInfo7.toolTip = "Automatically shoots when holding down right trigger.";
				array[num7] = buttonInfo7;
				int num8 = 7;
				ButtonInfo buttonInfo8 = new ButtonInfo();
				buttonInfo8.buttonText = "Instant Kill";
				Action enableMethod5;
				if ((enableMethod5 = ChimpCombat.<>O.<11>__InstantKill) == null)
				{
					enableMethod5 = (ChimpCombat.<>O.<11>__InstantKill = new Action(ChimpCombat.InstantKill));
				}
				buttonInfo8.enableMethod = enableMethod5;
				Action disableMethod5;
				if ((disableMethod5 = ChimpCombat.<>O.<12>__DisableInstantKill) == null)
				{
					disableMethod5 = (ChimpCombat.<>O.<12>__DisableInstantKill = new Action(ChimpCombat.DisableInstantKill));
				}
				buttonInfo8.disableMethod = disableMethod5;
				buttonInfo8.toolTip = "Makes your gun instant kill players.";
				array[num8] = buttonInfo8;
				int num9 = 8;
				ButtonInfo buttonInfo9 = new ButtonInfo();
				buttonInfo9.buttonText = "Infinite Points";
				Action enableMethod6;
				if ((enableMethod6 = ChimpCombat.<>O.<13>__InfinitePoints) == null)
				{
					enableMethod6 = (ChimpCombat.<>O.<13>__InfinitePoints = new Action(ChimpCombat.InfinitePoints));
				}
				buttonInfo9.enableMethod = enableMethod6;
				Action disableMethod6;
				if ((disableMethod6 = ChimpCombat.<>O.<14>__DisableInfinitePoints) == null)
				{
					disableMethod6 = (ChimpCombat.<>O.<14>__DisableInfinitePoints = new Action(ChimpCombat.DisableInfinitePoints));
				}
				buttonInfo9.disableMethod = disableMethod6;
				buttonInfo9.toolTip = "Gives you an infinite amount of points.";
				array[num9] = buttonInfo9;
				int num10 = 9;
				ButtonInfo buttonInfo10 = new ButtonInfo();
				buttonInfo10.buttonText = "Infinite Ammo";
				Action enableMethod7;
				if ((enableMethod7 = ChimpCombat.<>O.<15>__InfiniteAmmo) == null)
				{
					enableMethod7 = (ChimpCombat.<>O.<15>__InfiniteAmmo = new Action(ChimpCombat.InfiniteAmmo));
				}
				buttonInfo10.enableMethod = enableMethod7;
				Action disableMethod7;
				if ((disableMethod7 = ChimpCombat.<>O.<16>__DisableInfiniteAmmo) == null)
				{
					disableMethod7 = (ChimpCombat.<>O.<16>__DisableInfiniteAmmo = new Action(ChimpCombat.DisableInfiniteAmmo));
				}
				buttonInfo10.disableMethod = disableMethod7;
				buttonInfo10.toolTip = "Gives you an infinite amount of ammo.";
				array[num10] = buttonInfo10;
				int num11 = 10;
				ButtonInfo buttonInfo11 = new ButtonInfo();
				buttonInfo11.buttonText = "Chimp Combat Crash Gun";
				buttonInfo11.overlapText = "Crash Gun";
				Action method4;
				if ((method4 = ChimpCombat.<>O.<17>__CrashGun) == null)
				{
					method4 = (ChimpCombat.<>O.<17>__CrashGun = new Action(ChimpCombat.CrashGun));
				}
				buttonInfo11.method = method4;
				buttonInfo11.toolTip = "Crashes whoever your hand desires in the custom map.";
				array[num11] = buttonInfo11;
				int num12 = 11;
				ButtonInfo buttonInfo12 = new ButtonInfo();
				buttonInfo12.buttonText = "Chimp Combat Crash All";
				buttonInfo12.overlapText = "Crash All";
				Action method5;
				if ((method5 = ChimpCombat.<>O.<18>__CrashAll) == null)
				{
					method5 = (ChimpCombat.<>O.<18>__CrashAll = new Action(ChimpCombat.CrashAll));
				}
				buttonInfo12.method = method5;
				buttonInfo12.isTogglable = false;
				buttonInfo12.toolTip = "Crashes everyone in the custom map.";
				array[num12] = buttonInfo12;
				int num13 = 12;
				ButtonInfo buttonInfo13 = new ButtonInfo();
				buttonInfo13.buttonText = "Chimp Combat Anti Report";
				buttonInfo13.overlapText = "Anti Report <color=grey>[</color><color=green>Crash</color><color=grey>]</color>";
				Action method6;
				if ((method6 = ChimpCombat.<>O.<19>__AntiReportCrash) == null)
				{
					method6 = (ChimpCombat.<>O.<19>__AntiReportCrash = new Action(ChimpCombat.AntiReportCrash));
				}
				buttonInfo13.method = method6;
				buttonInfo13.toolTip = "Crashes everyone who tries to report you.";
				array[num13] = buttonInfo13;
				int num14 = 13;
				ButtonInfo buttonInfo14 = new ButtonInfo();
				buttonInfo14.buttonText = "Chimp Combat Crash Aura";
				buttonInfo14.overlapText = "Crash Aura";
				Action method7;
				if ((method7 = ChimpCombat.<>O.<20>__CrashAura) == null)
				{
					method7 = (ChimpCombat.<>O.<20>__CrashAura = new Action(ChimpCombat.CrashAura));
				}
				buttonInfo14.method = method7;
				buttonInfo14.toolTip = "Crashes players nearby you in the custom map.";
				array[num14] = buttonInfo14;
				int num15 = 14;
				ButtonInfo buttonInfo15 = new ButtonInfo();
				buttonInfo15.buttonText = "Chimp Combat Crash On Touch";
				buttonInfo15.overlapText = "Crash On Touch";
				Action method8;
				if ((method8 = ChimpCombat.<>O.<21>__CrashOnTouch) == null)
				{
					method8 = (ChimpCombat.<>O.<21>__CrashOnTouch = new Action(ChimpCombat.CrashOnTouch));
				}
				buttonInfo15.method = method8;
				buttonInfo15.toolTip = "Crashes whoever you touch in the custom map.";
				array[num15] = buttonInfo15;
				int num16 = 15;
				ButtonInfo buttonInfo16 = new ButtonInfo();
				buttonInfo16.buttonText = "Chimp Combat Crash When Touched";
				buttonInfo16.overlapText = "Crash When Touched";
				Action method9;
				if ((method9 = ChimpCombat.<>O.<22>__CrashWhenTouched) == null)
				{
					method9 = (ChimpCombat.<>O.<22>__CrashWhenTouched = new Action(ChimpCombat.CrashWhenTouched));
				}
				buttonInfo16.method = method9;
				buttonInfo16.toolTip = "Crashes whoever touches you in the custom map.";
				array[num16] = buttonInfo16;
				return array;
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00072084 File Offset: 0x00070284
		public static void KillPlayer(int ActorNumber)
		{
			PhotonNetwork.RaiseEvent(180, new object[]
			{
				"HitPlayer",
				(double)ActorNumber,
				false,
				(double)ActorNumber
			}, new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					ActorNumber
				}
			}, SendOptions.SendReliable);
			Main.RPCProtection();
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x000720E8 File Offset: 0x000702E8
		public static void KillSelf()
		{
			ChimpCombat.KillPlayer(PhotonNetwork.LocalPlayer.ActorNumber);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00072100 File Offset: 0x00070300
		public static void KillGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > ChimpCombat.killDelay)
				{
					ChimpCombat.KillPlayer(Main.lockTarget.GetPlayer().ActorNumber);
					ChimpCombat.killDelay = Time.time + 0.2f;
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

		// Token: 0x06000A2F RID: 2607 RVA: 0x000721B0 File Offset: 0x000703B0
		public static void KillAll()
		{
			if (Time.time <= ChimpCombat.killDelay)
			{
				return;
			}
			NetPlayer[] playerListOthers = NetworkSystem.Instance.PlayerListOthers;
			for (int i = 0; i < playerListOthers.Length; i++)
			{
				ChimpCombat.KillPlayer(playerListOthers[i].ActorNumber);
			}
			ChimpCombat.killDelay = Time.time + 0.1f;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00072200 File Offset: 0x00070400
		public static void GodMode()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					957,
					"if not IsMe then PlayerData[Player.playerID].Health -= Modules.roundToQuarter(dmg) end"
				}
			});
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0007221C File Offset: 0x0007041C
		public static void DisableGodMode()
		{
			Manager.RevertCustomScript(957);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00072228 File Offset: 0x00070428
		public static void NoGrenadeCooldown()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					1296,
					"grenadeCooldown = 0"
				}
			});
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00072244 File Offset: 0x00070444
		public static void DisableNoGrenadeCooldown()
		{
			Manager.RevertCustomScript(1296);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00072250 File Offset: 0x00070450
		public static void NoShootCooldown()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					1243,
					"shootCooldown = 0"
				}
			});
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0007226C File Offset: 0x0007046C
		public static void DisableNoShootCooldown()
		{
			Manager.RevertCustomScript(1243);
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00072278 File Offset: 0x00070478
		public static void InfiniteAmmo()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					1244,
					""
				}
			});
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00072294 File Offset: 0x00070494
		public static void DisableInfiniteAmmo()
		{
			Manager.RevertCustomScript(1244);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000722A0 File Offset: 0x000704A0
		public static void InstantKill()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					1278,
					"emitAndOnEvent(\"HitPlayer\", {found.playerID, 99999.0, LocalPlayer.playerID})"
				}
			});
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x000722BC File Offset: 0x000704BC
		public static void DisableInstantKill()
		{
			Manager.RevertCustomScript(1278);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x000722C8 File Offset: 0x000704C8
		public static void InfinitePoints()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					496,
					"saveData[\"Points\"] = 999999"
				}
			});
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x000722E4 File Offset: 0x000704E4
		public static void DisableInfinitePoints()
		{
			Manager.RevertCustomScript(496);
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x000722F0 File Offset: 0x000704F0
		public static void RapidFire()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					2041,
					"needsLetGoR = false"
				}
			});
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0007230C File Offset: 0x0007050C
		public static void DisableRapidFire()
		{
			Manager.RevertCustomScript(2041);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00072318 File Offset: 0x00070518
		public static void CrashPlayer(int ActorNumber)
		{
			PhotonNetwork.RaiseEvent(180, new object[]
			{
				"leaveGame",
				(double)ActorNumber,
				false,
				(double)ActorNumber
			}, new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					ActorNumber
				}
			}, SendOptions.SendReliable);
			Main.RPCProtection();
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0007237C File Offset: 0x0007057C
		public static void CrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > ChimpCombat.crashDelay)
				{
					ChimpCombat.CrashPlayer(Main.lockTarget.GetPlayer().ActorNumber);
					ChimpCombat.crashDelay = Time.time + 0.2f;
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

		// Token: 0x06000A40 RID: 2624 RVA: 0x0007242C File Offset: 0x0007062C
		public static void CrashAura()
		{
			if (Time.time < ChimpCombat.crashDelay)
			{
				return;
			}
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
			foreach (VRRig rig in list)
			{
				ChimpCombat.CrashPlayer(rig.GetPlayer().ActorNumber);
				ChimpCombat.crashDelay = Time.time + 0.2f;
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00072540 File Offset: 0x00070740
		public static void CrashOnTouch()
		{
			if (Time.time < ChimpCombat.crashDelay)
			{
				return;
			}
			foreach (NetPlayer netPlayer in Enumerable.Select<VRRig, NetPlayer>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal && (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, rig.headMesh.transform.position) < 0.25f || Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, rig.headMesh.transform.position) < 0.25f)), (VRRig rig) => rig.GetPlayer()))
			{
				ChimpCombat.CrashPlayer(netPlayer.ActorNumber);
				ChimpCombat.crashDelay = Time.time + 0.2f;
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x000725F4 File Offset: 0x000707F4
		public static void CrashWhenTouched()
		{
			if (Time.time < ChimpCombat.crashDelay)
			{
				return;
			}
			foreach (NetPlayer netPlayer in Enumerable.Select<VRRig, NetPlayer>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isMyPlayer && !vrrig.isOfflineVRRig && ((double)Vector3.Distance(vrrig.rightHandTransform.position, GorillaTagger.Instance.offlineVRRig.transform.position) <= 0.5 || (double)Vector3.Distance(vrrig.leftHandTransform.position, GorillaTagger.Instance.offlineVRRig.transform.position) <= 0.5 || (double)Vector3.Distance(vrrig.transform.position, GorillaTagger.Instance.offlineVRRig.transform.position) <= 0.5)), (VRRig vrrig) => RigUtilities.GetPlayerFromVRRig(vrrig)))
			{
				ChimpCombat.CrashPlayer(netPlayer.ActorNumber);
				ChimpCombat.crashDelay = Time.time + 0.2f;
			}
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x000726A8 File Offset: 0x000708A8
		public static void CrashAll()
		{
			if (Time.time <= ChimpCombat.crashDelay)
			{
				return;
			}
			NetPlayer[] playerListOthers = NetworkSystem.Instance.PlayerListOthers;
			for (int i = 0; i < playerListOthers.Length; i++)
			{
				ChimpCombat.CrashPlayer(playerListOthers[i].ActorNumber);
			}
			ChimpCombat.crashDelay = Time.time + 0.1f;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x000726F8 File Offset: 0x000708F8
		public static void AntiReportCrash()
		{
			Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
			{
				if (Time.time <= ChimpCombat.crashDelay)
				{
					return;
				}
				ChimpCombat.CrashPlayer(RigUtilities.GetPlayerFromVRRig(vrrig).ActorNumber);
				ChimpCombat.crashDelay = Time.time + 0.5f;
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName + " attempted to report you, they have been crashed.", -1, true);
			});
		}

		// Token: 0x040004A7 RID: 1191
		public static float killDelay;

		// Token: 0x040004A8 RID: 1192
		public static float crashDelay;

		// Token: 0x0200029D RID: 669
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000DB7 RID: 3511
			public static Action <0>__KillSelf;

			// Token: 0x04000DB8 RID: 3512
			public static Action <1>__KillGun;

			// Token: 0x04000DB9 RID: 3513
			public static Action <2>__KillAll;

			// Token: 0x04000DBA RID: 3514
			public static Action <3>__GodMode;

			// Token: 0x04000DBB RID: 3515
			public static Action <4>__DisableGodMode;

			// Token: 0x04000DBC RID: 3516
			public static Action <5>__NoGrenadeCooldown;

			// Token: 0x04000DBD RID: 3517
			public static Action <6>__DisableNoGrenadeCooldown;

			// Token: 0x04000DBE RID: 3518
			public static Action <7>__NoShootCooldown;

			// Token: 0x04000DBF RID: 3519
			public static Action <8>__DisableNoShootCooldown;

			// Token: 0x04000DC0 RID: 3520
			public static Action <9>__RapidFire;

			// Token: 0x04000DC1 RID: 3521
			public static Action <10>__DisableRapidFire;

			// Token: 0x04000DC2 RID: 3522
			public static Action <11>__InstantKill;

			// Token: 0x04000DC3 RID: 3523
			public static Action <12>__DisableInstantKill;

			// Token: 0x04000DC4 RID: 3524
			public static Action <13>__InfinitePoints;

			// Token: 0x04000DC5 RID: 3525
			public static Action <14>__DisableInfinitePoints;

			// Token: 0x04000DC6 RID: 3526
			public static Action <15>__InfiniteAmmo;

			// Token: 0x04000DC7 RID: 3527
			public static Action <16>__DisableInfiniteAmmo;

			// Token: 0x04000DC8 RID: 3528
			public static Action <17>__CrashGun;

			// Token: 0x04000DC9 RID: 3529
			public static Action <18>__CrashAll;

			// Token: 0x04000DCA RID: 3530
			public static Action <19>__AntiReportCrash;

			// Token: 0x04000DCB RID: 3531
			public static Action <20>__CrashAura;

			// Token: 0x04000DCC RID: 3532
			public static Action <21>__CrashOnTouch;

			// Token: 0x04000DCD RID: 3533
			public static Action <22>__CrashWhenTouched;
		}
	}
}
