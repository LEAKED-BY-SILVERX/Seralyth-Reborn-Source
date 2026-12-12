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
	// Token: 0x020000B7 RID: 183
	public class MonkeMagic : CustomMap
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0007298F File Offset: 0x00070B8F
		public override long MapID
		{
			get
			{
				return 5107228L;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00072998 File Offset: 0x00070B98
		public override ButtonInfo[] Buttons
		{
			get
			{
				ButtonInfo[] array = new ButtonInfo[15];
				int num = 0;
				ButtonInfo buttonInfo = new ButtonInfo();
				buttonInfo.buttonText = "Lightning Strike Self";
				Action method;
				if ((method = MonkeMagic.<>O.<0>__LightningStrikeSelf) == null)
				{
					method = (MonkeMagic.<>O.<0>__LightningStrikeSelf = new Action(MonkeMagic.LightningStrikeSelf));
				}
				buttonInfo.method = method;
				buttonInfo.toolTip = "Strikes yourself with lightning.";
				array[num] = buttonInfo;
				int num2 = 1;
				ButtonInfo buttonInfo2 = new ButtonInfo();
				buttonInfo2.buttonText = "Lightning Strike Gun";
				Action method2;
				if ((method2 = MonkeMagic.<>O.<1>__LightningStrikeGun) == null)
				{
					method2 = (MonkeMagic.<>O.<1>__LightningStrikeGun = new Action(MonkeMagic.LightningStrikeGun));
				}
				buttonInfo2.method = method2;
				buttonInfo2.toolTip = "Strikes whoever your hand desires with lightning.";
				array[num2] = buttonInfo2;
				int num3 = 2;
				ButtonInfo buttonInfo3 = new ButtonInfo();
				buttonInfo3.buttonText = "Lightning Strike All";
				Action method3;
				if ((method3 = MonkeMagic.<>O.<2>__LightningStrikeAll) == null)
				{
					method3 = (MonkeMagic.<>O.<2>__LightningStrikeAll = new Action(MonkeMagic.LightningStrikeAll));
				}
				buttonInfo3.method = method3;
				buttonInfo3.toolTip = "Strikes everyone in the room with lightning.";
				array[num3] = buttonInfo3;
				int num4 = 3;
				ButtonInfo buttonInfo4 = new ButtonInfo();
				buttonInfo4.buttonText = "Change Material Self";
				Action method4;
				if ((method4 = MonkeMagic.<>O.<3>__ChangeMaterialSelf) == null)
				{
					method4 = (MonkeMagic.<>O.<3>__ChangeMaterialSelf = new Action(MonkeMagic.ChangeMaterialSelf));
				}
				buttonInfo4.method = method4;
				buttonInfo4.toolTip = "Changes your material.";
				array[num4] = buttonInfo4;
				int num5 = 4;
				ButtonInfo buttonInfo5 = new ButtonInfo();
				buttonInfo5.buttonText = "Change Material Gun";
				Action method5;
				if ((method5 = MonkeMagic.<>O.<4>__ChangeMaterialGun) == null)
				{
					method5 = (MonkeMagic.<>O.<4>__ChangeMaterialGun = new Action(MonkeMagic.ChangeMaterialGun));
				}
				buttonInfo5.method = method5;
				buttonInfo5.toolTip = "Changes the material of whoever your hand desires.";
				array[num5] = buttonInfo5;
				int num6 = 5;
				ButtonInfo buttonInfo6 = new ButtonInfo();
				buttonInfo6.buttonText = "Change Material All";
				Action method6;
				if ((method6 = MonkeMagic.<>O.<5>__ChangeMaterialAll) == null)
				{
					method6 = (MonkeMagic.<>O.<5>__ChangeMaterialAll = new Action(MonkeMagic.ChangeMaterialAll));
				}
				buttonInfo6.method = method6;
				buttonInfo6.toolTip = "Changes the material of everyone in the room.";
				array[num6] = buttonInfo6;
				int num7 = 6;
				ButtonInfo buttonInfo7 = new ButtonInfo();
				buttonInfo7.buttonText = "Spawn Lucy Self";
				buttonInfo7.isTogglable = false;
				Action method7;
				if ((method7 = MonkeMagic.<>O.<6>__SpawnLucySelf) == null)
				{
					method7 = (MonkeMagic.<>O.<6>__SpawnLucySelf = new Action(MonkeMagic.SpawnLucySelf));
				}
				buttonInfo7.method = method7;
				buttonInfo7.toolTip = "Spawns lucy on yourself.";
				array[num7] = buttonInfo7;
				int num8 = 7;
				ButtonInfo buttonInfo8 = new ButtonInfo();
				buttonInfo8.buttonText = "Spawn Lucy Gun";
				Action method8;
				if ((method8 = MonkeMagic.<>O.<7>__SpawnLucyGun) == null)
				{
					method8 = (MonkeMagic.<>O.<7>__SpawnLucyGun = new Action(MonkeMagic.SpawnLucyGun));
				}
				buttonInfo8.method = method8;
				buttonInfo8.toolTip = "Spawns lucy on whoever your hand desires.";
				array[num8] = buttonInfo8;
				int num9 = 8;
				ButtonInfo buttonInfo9 = new ButtonInfo();
				buttonInfo9.buttonText = "Spawn Lucy All";
				buttonInfo9.isTogglable = false;
				Action method9;
				if ((method9 = MonkeMagic.<>O.<8>__SpawnLucyAll) == null)
				{
					method9 = (MonkeMagic.<>O.<8>__SpawnLucyAll = new Action(MonkeMagic.SpawnLucyAll));
				}
				buttonInfo9.method = method9;
				buttonInfo9.toolTip = "Spawns lucy on everyone in the room.";
				array[num9] = buttonInfo9;
				int num10 = 9;
				ButtonInfo buttonInfo10 = new ButtonInfo();
				buttonInfo10.buttonText = "Monke Magic Crash Gun";
				buttonInfo10.overlapText = "Crash Gun";
				Action method10;
				if ((method10 = MonkeMagic.<>O.<9>__CrashGun) == null)
				{
					method10 = (MonkeMagic.<>O.<9>__CrashGun = new Action(MonkeMagic.CrashGun));
				}
				buttonInfo10.method = method10;
				buttonInfo10.toolTip = "Crashes whoever your hand desires in the custom map.";
				array[num10] = buttonInfo10;
				int num11 = 10;
				ButtonInfo buttonInfo11 = new ButtonInfo();
				buttonInfo11.buttonText = "Monke Magic Crash All";
				buttonInfo11.overlapText = "Crash All";
				Action method11;
				if ((method11 = MonkeMagic.<>O.<10>__CrashAll) == null)
				{
					method11 = (MonkeMagic.<>O.<10>__CrashAll = new Action(MonkeMagic.CrashAll));
				}
				buttonInfo11.method = method11;
				buttonInfo11.isTogglable = false;
				buttonInfo11.toolTip = "Crashes everyone in the custom map.";
				array[num11] = buttonInfo11;
				int num12 = 11;
				ButtonInfo buttonInfo12 = new ButtonInfo();
				buttonInfo12.buttonText = "Monke Magic Anti Report";
				buttonInfo12.overlapText = "Anti Report <color=grey>[</color><color=green>Crash</color><color=grey>]</color>";
				Action method12;
				if ((method12 = MonkeMagic.<>O.<11>__AntiReportCrash) == null)
				{
					method12 = (MonkeMagic.<>O.<11>__AntiReportCrash = new Action(MonkeMagic.AntiReportCrash));
				}
				buttonInfo12.method = method12;
				buttonInfo12.toolTip = "Crashes everyone who tries to report you.";
				array[num12] = buttonInfo12;
				int num13 = 12;
				ButtonInfo buttonInfo13 = new ButtonInfo();
				buttonInfo13.buttonText = "Monke Magic Crash Aura";
				buttonInfo13.overlapText = "Crash Aura";
				Action method13;
				if ((method13 = MonkeMagic.<>O.<12>__CrashAura) == null)
				{
					method13 = (MonkeMagic.<>O.<12>__CrashAura = new Action(MonkeMagic.CrashAura));
				}
				buttonInfo13.method = method13;
				buttonInfo13.toolTip = "Crashes players nearby you in the custom map.";
				array[num13] = buttonInfo13;
				int num14 = 13;
				ButtonInfo buttonInfo14 = new ButtonInfo();
				buttonInfo14.buttonText = "Monke Magic Crash On Touch";
				buttonInfo14.overlapText = "Crash On Touch";
				Action method14;
				if ((method14 = MonkeMagic.<>O.<13>__CrashOnTouch) == null)
				{
					method14 = (MonkeMagic.<>O.<13>__CrashOnTouch = new Action(MonkeMagic.CrashOnTouch));
				}
				buttonInfo14.method = method14;
				buttonInfo14.toolTip = "Crashes whoever you touch in the custom map.";
				array[num14] = buttonInfo14;
				int num15 = 14;
				ButtonInfo buttonInfo15 = new ButtonInfo();
				buttonInfo15.buttonText = "Monke Magic Crash When Touched";
				buttonInfo15.overlapText = "Crash When Touched";
				Action method15;
				if ((method15 = MonkeMagic.<>O.<14>__CrashWhenTouched) == null)
				{
					method15 = (MonkeMagic.<>O.<14>__CrashWhenTouched = new Action(MonkeMagic.CrashWhenTouched));
				}
				buttonInfo15.method = method15;
				buttonInfo15.toolTip = "Crashes whoever touches you in the custom map.";
				array[num15] = buttonInfo15;
				return array;
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00072DBC File Offset: 0x00070FBC
		public static void LightningStrikeSelf()
		{
			if (Time.time <= MonkeMagic.lightningDelay)
			{
				return;
			}
			MonkeMagic.lightningDelay = Time.time + 0.2f;
			PhotonNetwork.RaiseEvent(180, new object[]
			{
				"SummonThunder",
				(double)PhotonNetwork.LocalPlayer.ActorNumber
			}, new RaiseEventOptions
			{
				Receivers = ReceiverGroup.All
			}, SendOptions.SendReliable);
			Main.RPCProtection();
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00072E28 File Offset: 0x00071028
		public static void LightningStrikeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > MonkeMagic.lightningDelay)
				{
					MonkeMagic.lightningDelay = Time.time + 0.1f;
					PhotonNetwork.RaiseEvent(180, new object[]
					{
						"SummonThunder",
						(double)Main.lockTarget.GetPlayer().ActorNumber
					}, new RaiseEventOptions
					{
						Receivers = ReceiverGroup.All
					}, SendOptions.SendReliable);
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

		// Token: 0x06000A58 RID: 2648 RVA: 0x00072F0C File Offset: 0x0007110C
		public static void LightningStrikeAll()
		{
			if (Time.time > MonkeMagic.lightningDelay)
			{
				MonkeMagic.lightningDelay = Time.time + 0.1f;
				PhotonNetwork.RaiseEvent(180, new object[]
				{
					"SummonThunder",
					(double)RigUtilities.GetRandomPlayer(false).ActorNumber
				}, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.All
				}, SendOptions.SendReliable);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00072F78 File Offset: 0x00071178
		public static void ChangeMaterialSelf()
		{
			if (Time.time > MonkeMagic.materialDelay)
			{
				MonkeMagic.materialDelay = Time.time + 0.1f;
				PhotonNetwork.RaiseEvent(180, new object[]
				{
					"ChangingMaterial",
					(double)PhotonNetwork.LocalPlayer.ActorNumber,
					(double)Random.Range(0, VRRig.LocalRig.materialsToChangeTo.Length)
				}, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.All
				}, SendOptions.SendReliable);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00073000 File Offset: 0x00071200
		public static void ChangeMaterialGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > MonkeMagic.materialDelay)
				{
					MonkeMagic.materialDelay = Time.time + 0.1f;
					PhotonNetwork.RaiseEvent(180, new object[]
					{
						"ChangingMaterial",
						(double)PhotonNetwork.LocalPlayer.ActorNumber,
						(double)Random.Range(0, VRRig.LocalRig.materialsToChangeTo.Length)
					}, new RaiseEventOptions
					{
						Receivers = ReceiverGroup.All
					}, SendOptions.SendReliable);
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

		// Token: 0x06000A5B RID: 2651 RVA: 0x000730FC File Offset: 0x000712FC
		public static void ChangeMaterialAll()
		{
			if (Time.time > MonkeMagic.materialDelay)
			{
				MonkeMagic.materialDelay = Time.time + 0.2f;
				PhotonNetwork.RaiseEvent(180, new object[]
				{
					"ChangingMaterial",
					(double)Main.lockTarget.GetPlayer().ActorNumber,
					(double)Random.Range(0, VRRig.LocalRig.materialsToChangeTo.Length)
				}, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.All
				}, SendOptions.SendReliable);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00073188 File Offset: 0x00071388
		public static void SpawnLucySelf()
		{
			PhotonNetwork.RaiseEvent(180, new object[]
			{
				"SummonLucy",
				(double)PhotonNetwork.LocalPlayer.ActorNumber
			}, new RaiseEventOptions
			{
				Receivers = ReceiverGroup.All
			}, SendOptions.SendReliable);
			Main.RPCProtection();
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x000731D8 File Offset: 0x000713D8
		public static void SpawnLucyGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > MonkeMagic.lucyDelay)
					{
						MonkeMagic.lucyDelay = Time.time + 0.2f;
						PhotonNetwork.RaiseEvent(180, new object[]
						{
							"SummonLucy",
							(double)Main.lockTarget.GetPlayer().ActorNumber
						}, new RaiseEventOptions
						{
							Receivers = ReceiverGroup.All
						}, SendOptions.SendReliable);
						Main.RPCProtection();
					}
				}
			}
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00073290 File Offset: 0x00071490
		public static void SpawnLucyAll()
		{
			foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
			{
				PhotonNetwork.RaiseEvent(180, new object[]
				{
					"SummonLucy",
					(double)netPlayer.ActorNumber
				}, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.All
				}, SendOptions.SendReliable);
				Main.RPCProtection();
			}
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x000732F8 File Offset: 0x000714F8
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

		// Token: 0x06000A60 RID: 2656 RVA: 0x0007335C File Offset: 0x0007155C
		public static void CrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > MonkeMagic.crashDelay)
				{
					MonkeMagic.CrashPlayer(Main.lockTarget.GetPlayer().ActorNumber);
					MonkeMagic.crashDelay = Time.time + 0.2f;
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

		// Token: 0x06000A61 RID: 2657 RVA: 0x0007340C File Offset: 0x0007160C
		public static void CrashAura()
		{
			if (Time.time < MonkeMagic.crashDelay)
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
			if (list.Count > 0)
			{
				foreach (VRRig rig in list)
				{
					MonkeMagic.CrashPlayer(rig.GetPlayer().ActorNumber);
					MonkeMagic.crashDelay = Time.time + 0.2f;
				}
			}
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00073520 File Offset: 0x00071720
		public static void CrashOnTouch()
		{
			if (Time.time < MonkeMagic.crashDelay)
			{
				return;
			}
			foreach (NetPlayer netPlayer in Enumerable.Select<VRRig, NetPlayer>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal && (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, rig.headMesh.transform.position) < 0.25f || Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, rig.headMesh.transform.position) < 0.25f)), (VRRig rig) => rig.GetPlayer()))
			{
				MonkeMagic.CrashPlayer(netPlayer.ActorNumber);
				MonkeMagic.crashDelay = Time.time + 0.2f;
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x000735D4 File Offset: 0x000717D4
		public static void CrashWhenTouched()
		{
			if (Time.time < MonkeMagic.crashDelay)
			{
				return;
			}
			foreach (NetPlayer netPlayer in Enumerable.Select<VRRig, NetPlayer>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isMyPlayer && !vrrig.isOfflineVRRig && ((double)Vector3.Distance(vrrig.rightHandTransform.position, GorillaTagger.Instance.offlineVRRig.transform.position) <= 0.5 || (double)Vector3.Distance(vrrig.leftHandTransform.position, GorillaTagger.Instance.offlineVRRig.transform.position) <= 0.5 || (double)Vector3.Distance(vrrig.transform.position, GorillaTagger.Instance.offlineVRRig.transform.position) <= 0.5)), (VRRig vrrig) => RigUtilities.GetPlayerFromVRRig(vrrig)))
			{
				MonkeMagic.CrashPlayer(netPlayer.ActorNumber);
				MonkeMagic.crashDelay = Time.time + 0.2f;
			}
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00073688 File Offset: 0x00071888
		public static void CrashAll()
		{
			if (Time.time > MonkeMagic.crashDelay)
			{
				NetPlayer[] playerListOthers = NetworkSystem.Instance.PlayerListOthers;
				for (int i = 0; i < playerListOthers.Length; i++)
				{
					MonkeMagic.CrashPlayer(playerListOthers[i].ActorNumber);
				}
				MonkeMagic.crashDelay = Time.time + 0.1f;
			}
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x000736D7 File Offset: 0x000718D7
		public static void AntiReportCrash()
		{
			Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
			{
				if (Time.time > MonkeMagic.crashDelay)
				{
					MonkeMagic.CrashPlayer(RigUtilities.GetPlayerFromVRRig(vrrig).ActorNumber);
					MonkeMagic.crashDelay = Time.time + 0.5f;
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName + " attempted to report you, they have been crashed.", -1, true);
				}
			});
		}

		// Token: 0x040004A9 RID: 1193
		private static float lightningDelay;

		// Token: 0x040004AA RID: 1194
		private static float materialDelay;

		// Token: 0x040004AB RID: 1195
		private static float lucyDelay;

		// Token: 0x040004AC RID: 1196
		public static float crashDelay;

		// Token: 0x020002A1 RID: 673
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000DDC RID: 3548
			public static Action <0>__LightningStrikeSelf;

			// Token: 0x04000DDD RID: 3549
			public static Action <1>__LightningStrikeGun;

			// Token: 0x04000DDE RID: 3550
			public static Action <2>__LightningStrikeAll;

			// Token: 0x04000DDF RID: 3551
			public static Action <3>__ChangeMaterialSelf;

			// Token: 0x04000DE0 RID: 3552
			public static Action <4>__ChangeMaterialGun;

			// Token: 0x04000DE1 RID: 3553
			public static Action <5>__ChangeMaterialAll;

			// Token: 0x04000DE2 RID: 3554
			public static Action <6>__SpawnLucySelf;

			// Token: 0x04000DE3 RID: 3555
			public static Action <7>__SpawnLucyGun;

			// Token: 0x04000DE4 RID: 3556
			public static Action <8>__SpawnLucyAll;

			// Token: 0x04000DE5 RID: 3557
			public static Action <9>__CrashGun;

			// Token: 0x04000DE6 RID: 3558
			public static Action <10>__CrashAll;

			// Token: 0x04000DE7 RID: 3559
			public static Action <11>__AntiReportCrash;

			// Token: 0x04000DE8 RID: 3560
			public static Action <12>__CrashAura;

			// Token: 0x04000DE9 RID: 3561
			public static Action <13>__CrashOnTouch;

			// Token: 0x04000DEA RID: 3562
			public static Action <14>__CrashWhenTouched;
		}
	}
}
