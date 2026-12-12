using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using GorillaLocomotion;
using GorillaNetworking;
using GorillaTagScripts;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice.Unity;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Patches.Safety;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x020000AB RID: 171
	public static class Safety
	{
		// Token: 0x0600087D RID: 2173 RVA: 0x000527B4 File Offset: 0x000509B4
		public static void GeneralSafety()
		{
			if (!Buttons.GetIndex("Anti Report <color=grey>[</color><color=green>Disconnect</color><color=grey>]</color>").enabled)
			{
				Safety.AntiReportDisconnect();
			}
			if (!Buttons.GetIndex("Anti Report <color=grey>[</color><color=green>Anti Cheat</color><color=grey>]</color>").enabled)
			{
				AntiCheatPatches.SendReportPatch.AntiACReport = true;
			}
			if (!Buttons.GetIndex("Anti Moderator").enabled)
			{
				Safety.AntiModerator();
			}
			if (!Buttons.GetIndex("Anti Report <color=grey>[</color><color=green>Oculus</color><color=grey>]</color>").enabled && !Safety.antiOculusReportHooked)
			{
				Safety.antiOculusReportHooked = true;
				Safety.EnableAntiOculusReport();
			}
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00052827 File Offset: 0x00050A27
		public static void DisableGeneral()
		{
			if (!Buttons.GetIndex("Anti Report <color=grey>[</color><color=green>Anti Cheat</color><color=grey>]</color>").enabled)
			{
				AntiCheatPatches.SendReportPatch.AntiACReport = false;
			}
			if (!Buttons.GetIndex("Anti Report <color=grey>[</color><color=green>Oculus</color><color=grey>]</color>").enabled)
			{
				Safety.DisableAntiOculusReport();
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00052858 File Offset: 0x00050A58
		public static void NoFinger()
		{
			ControllerInputPoller.instance.leftControllerGripFloat = 0f;
			ControllerInputPoller.instance.rightControllerGripFloat = 0f;
			ControllerInputPoller.instance.leftControllerIndexFloat = 0f;
			ControllerInputPoller.instance.rightControllerIndexFloat = 0f;
			ControllerInputPoller.instance.leftControllerPrimaryButton = false;
			ControllerInputPoller.instance.leftControllerSecondaryButton = false;
			ControllerInputPoller.instance.rightControllerPrimaryButton = false;
			ControllerInputPoller.instance.rightControllerSecondaryButton = false;
			ControllerInputPoller.instance.leftControllerPrimaryButtonTouch = false;
			ControllerInputPoller.instance.leftControllerSecondaryButtonTouch = false;
			ControllerInputPoller.instance.rightControllerPrimaryButtonTouch = false;
			ControllerInputPoller.instance.rightControllerSecondaryButtonTouch = false;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00052911 File Offset: 0x00050B11
		public static void SetGamemodeButtonActive(bool active = true)
		{
			Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/UI/ModeSelector_Group").SetActive(active);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00052923 File Offset: 0x00050B23
		public static void FakeOculusMenu()
		{
			if (Main.leftPrimary)
			{
				Safety.NoFinger();
				ConnectedControllerHandler.Instance.leftHandFollower.UpdatePositionRotation();
				ConnectedControllerHandler.Instance.rightHandFollower.UpdatePositionRotation();
			}
			Movement.SetHandEnabled(!Main.leftPrimary);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0005295C File Offset: 0x00050B5C
		public static void FakeReportMenu()
		{
			if (Main.leftSecondary)
			{
				Safety.NoFinger();
			}
			GTPlayer.Instance.inOverlay = Main.leftPrimary;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0005297C File Offset: 0x00050B7C
		public static void FakeBrokenController()
		{
			Vector3 position = Main.leftPrimary ? GorillaTagger.Instance.leftHandTransform.position : GorillaTagger.Instance.rightHandTransform.position;
			Quaternion rotation = Main.leftPrimary ? GorillaTagger.Instance.leftHandTransform.rotation : GorillaTagger.Instance.rightHandTransform.rotation;
			GTPlayer.Instance.GetControllerTransform(true).position = GTPlayer.Instance.headCollider.transform.position + GTPlayer.Instance.headCollider.transform.up * (-0.5f * GTPlayer.Instance.scale);
			GTPlayer.Instance.GetControllerTransform(true).rotation = Camera.main.transform.rotation * Quaternion.Euler(-55f, 90f, 0f);
			GTPlayer.Instance.GetControllerTransform(false).position = position;
			GTPlayer.Instance.GetControllerTransform(false).rotation = rotation;
			ControllerInputPoller.instance.leftControllerGripFloat = 0f;
			ControllerInputPoller.instance.leftControllerIndexFloat = 0f;
			ControllerInputPoller.instance.leftControllerPrimaryButton = false;
			ControllerInputPoller.instance.leftControllerSecondaryButton = false;
			ControllerInputPoller.instance.leftControllerPrimaryButtonTouch = false;
			ControllerInputPoller.instance.leftControllerSecondaryButtonTouch = false;
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00052ADC File Offset: 0x00050CDC
		public static void FakePowerOff()
		{
			if (Main.leftJoystickClick)
			{
				if (Safety.deadPosition == Vector3.zero)
				{
					Safety.deadPosition = GorillaTagger.Instance.rigidbody.transform.position;
					Safety.lvel = GorillaTagger.Instance.rigidbody.linearVelocity;
				}
				VRRig.LocalRig.enabled = false;
				GorillaTagger.Instance.rigidbody.transform.position = Safety.deadPosition;
				GorillaTagger.Instance.rigidbody.linearVelocity = Safety.lvel;
				return;
			}
			Safety.deadPosition = Vector3.zero;
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00052B7C File Offset: 0x00050D7C
		public static void FakeValveTracking()
		{
			if (Main.rightJoystickClick)
			{
				VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.identity;
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00052BA4 File Offset: 0x00050DA4
		public static void SpoofSupportPage()
		{
			GorillaComputer.instance.screenText.Set(GorillaComputer.instance.screenText.stringBuilder.ToString().Replace("STEAM", "QUEST").Replace(GorillaComputer.instance.buildDate, GorillaComputer.instance.buildDate + "\nBUILD CODE 4893\nMANAGED ACCOUNT: NO"));
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00052C10 File Offset: 0x00050E10
		public static void AntiNameBan()
		{
			if (Safety.previousNickName != PhotonNetwork.LocalPlayer.NickName && !BanPatches.CheckAutoBanListForName.CheckBanList(PhotonNetwork.LocalPlayer.NickName))
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>WARNING</color><color=grey>]</color> Your name, " + PhotonNetwork.LocalPlayer.NickName + ", is not allowed. It has been reset for your safety.", -1, true);
				Main.ChangeName(RandomUtilities.RandomString(8), false);
			}
			Safety.previousNickName = PhotonNetwork.LocalPlayer.NickName;
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00052C7F File Offset: 0x00050E7F
		public static void FlushRPCs()
		{
			if (Time.time > Safety.flushCooldown)
			{
				Main.RPCProtection();
				Safety.flushCooldown = Time.time + 5f;
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not meant to spam Flush RPCs. Only call it once after you are done spamming RPCs.", -1, true);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00052CB0 File Offset: 0x00050EB0
		public static void AntiLurker()
		{
			LurkerGhost lurker = Overpowered.Lurker;
			if (lurker.currentState == LurkerGhost.ghostState.possess && lurker.targetPlayer == NetworkSystem.Instance.LocalPlayer)
			{
				lurker.ChangeState(LurkerGhost.ghostState.patrol);
			}
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00052CE5 File Offset: 0x00050EE5
		public static void AutoClearCache()
		{
			if (Time.time > Safety.lastCacheClearedTime)
			{
				Safety.lastCacheClearedTime = Time.time + 60f;
				GC.Collect();
			}
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00052D08 File Offset: 0x00050F08
		public static void ApplyAntiReportRange(int index)
		{
			Safety.antiReportRangeIndex = index;
			Safety.threshold = Safety.AntiReportRangeDistances[index];
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00052D1C File Offset: 0x00050F1C
		public static bool SmartAntiReport(NetPlayer linePlayer)
		{
			return Safety.smartAntiReport && linePlayer.UserId == Safety.buttonClickPlayer && Time.frameCount == Safety.buttonClickTime && PhotonNetwork.CurrentRoom.IsVisible && !PhotonNetwork.CurrentRoom.CustomProperties.ToString().Contains("MODDED");
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00052D78 File Offset: 0x00050F78
		public static void EventReceived_SmartAntiReport(EventData data)
		{
			try
			{
				if (data.Code == 200)
				{
					string a = PhotonNetwork.PhotonServerSettings.RpcList[int.Parse(((Hashtable)data.CustomData)[5].ToString())];
					object[] array = (object[])((Hashtable)data.CustomData)[4];
					if (a == "RPC_PlayHandTap" && (int)array[0] == 67)
					{
						Safety.buttonClickTime = Time.frameCount;
						Safety.buttonClickPlayer = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender, false).UserId;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00052E30 File Offset: 0x00051030
		public static void EnableSmartAntiReport()
		{
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			Action<EventData> value;
			if ((value = Safety.<>O.<0>__EventReceived_SmartAntiReport) == null)
			{
				value = (Safety.<>O.<0>__EventReceived_SmartAntiReport = new Action<EventData>(Safety.EventReceived_SmartAntiReport));
			}
			networkingClient.EventReceived += value;
			Safety.smartAntiReport = true;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00052E5D File Offset: 0x0005105D
		public static void DisableSmartAntiReport()
		{
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			Action<EventData> value;
			if ((value = Safety.<>O.<0>__EventReceived_SmartAntiReport) == null)
			{
				value = (Safety.<>O.<0>__EventReceived_SmartAntiReport = new Action<EventData>(Safety.EventReceived_SmartAntiReport));
			}
			networkingClient.EventReceived -= value;
			Safety.smartAntiReport = false;
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00052E8C File Offset: 0x0005108C
		public static void VisualizeAntiReport()
		{
			foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in GorillaScoreboardTotalUpdater.allScoreboardLines)
			{
				if (gorillaPlayerScoreboardLine.linePlayer == NetworkSystem.Instance.LocalPlayer)
				{
					Transform transform = gorillaPlayerScoreboardLine.reportButton.gameObject.transform;
					Visuals.Visualize(PrimitiveType.Sphere, transform.position, Quaternion.identity, new Vector3(Safety.threshold, Safety.threshold, Safety.threshold), Color.red, null, 0.1f, 0f);
					if (Safety.antiMute)
					{
						Visuals.Visualize(PrimitiveType.Sphere, gorillaPlayerScoreboardLine.muteButton.gameObject.transform.position, Quaternion.identity, new Vector3(Safety.threshold, Safety.threshold, Safety.threshold), Color.red, new long?(-1L), 0.1f, 0f);
					}
				}
			}
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00052F94 File Offset: 0x00051194
		private static bool OverlappingButton(VRRig vrrig, Vector3 position)
		{
			return Enumerable.Any<Vector3>(new Vector3[]
			{
				vrrig.rightHandTransform.position,
				vrrig.leftHandTransform.position,
				vrrig.rightHand.syncPos,
				vrrig.leftHand.syncPos
			}, (Vector3 handPos) => Vector3.Distance(handPos, position) < Safety.threshold);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00053010 File Offset: 0x00051210
		public static void AntiReport(Action<VRRig, Vector3> onReport)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (!(Safety.reportRig != null))
			{
				using (List<GorillaPlayerScoreboardLine>.Enumerator enumerator = GorillaScoreboardTotalUpdater.allScoreboardLines.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Safety.<>c__DisplayClass36_0 CS$<>8__locals1 = new Safety.<>c__DisplayClass36_0();
						CS$<>8__locals1.line = enumerator.Current;
						if (CS$<>8__locals1.line.linePlayer == NetworkSystem.Instance.LocalPlayer)
						{
							Transform report = CS$<>8__locals1.line.reportButton.gameObject.transform;
							IEnumerable<VRRig> enumerable = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal);
							Func<VRRig, bool> func;
							Func<VRRig, bool> <>9__1;
							if ((func = <>9__1) == null)
							{
								func = (<>9__1 = ((VRRig vrrig) => Safety.OverlappingButton(vrrig, report.position) || (Safety.antiMute && Safety.OverlappingButton(vrrig, CS$<>8__locals1.line.muteButton.gameObject.transform.position))));
							}
							IEnumerable<VRRig> enumerable2 = Enumerable.Where<VRRig>(enumerable, func);
							Func<VRRig, bool> func2;
							if ((func2 = CS$<>8__locals1.<>9__2) == null)
							{
								func2 = (CS$<>8__locals1.<>9__2 = ((VRRig vrrig) => !Safety.smartAntiReport || Safety.SmartAntiReport(CS$<>8__locals1.line.linePlayer)));
							}
							foreach (VRRig arg in Enumerable.Where<VRRig>(enumerable2, func2))
							{
								if (onReport != null)
								{
									onReport(arg, report.transform.position);
								}
							}
						}
					}
				}
				return;
			}
			if (Safety.reportRig.IsLocal(true))
			{
				return;
			}
			if (onReport != null)
			{
				onReport(Safety.reportRig, Safety.reportRig.transform.position);
			}
			Safety.reportRig = null;
			AchievementManager.UnlockAchievement(new AchievementManager.Achievement
			{
				name = "Troublemaker",
				description = "Evade a player report.",
				icon = "Images/Achievements/troublemaker.png"
			});
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00053224 File Offset: 0x00051424
		public static void AntiReportDisconnect()
		{
			Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
			{
				NetworkSystem.Instance.ReturnToSinglePlayer();
				Main.RPCProtection();
				if (Time.time <= Safety.antiReportDelay)
				{
					return;
				}
				Safety.antiReportDelay = Time.time + 1f;
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName + " attempted to report you, you have been disconnected.", -1, true);
			});
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0005324A File Offset: 0x0005144A
		public static void AntiReportReconnect()
		{
			Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
			{
				if (Time.time <= Safety.antiReportDelay)
				{
					return;
				}
				Important.Reconnect();
				Main.RPCProtection();
				Safety.antiReportDelay = Time.time + 1f;
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName + " attempted to report you, you have been disconnected and will be reconnected shortly.", -1, true);
			});
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00053270 File Offset: 0x00051470
		public static void AntiReportJoinRandom()
		{
			Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
			{
				if (Time.time <= Safety.antiReportDelay)
				{
					return;
				}
				Important.JoinRandom();
				Main.RPCProtection();
				Safety.antiReportDelay = Time.time + 1f;
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName + " attempted to report you, you have been disconnected and will be reconnected shortly.", -1, true);
			});
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00053298 File Offset: 0x00051498
		public static void EventReceived_AntiOculusReport(EventData data)
		{
			try
			{
				if (data.Code == 200)
				{
					Player player = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender, false);
					if (!player.IsLocal)
					{
						string a = PhotonNetwork.PhotonServerSettings.RpcList[int.Parse(((Hashtable)data.CustomData)[5].ToString())];
						object[] array = (object[])((Hashtable)data.CustomData)[4];
						if (a == "RPC_PlayHandTap" && (int)array[0] == 67)
						{
							VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(player);
							if (Vector3.Distance(vrrigFromPlayer.leftHandTransform.position, vrrigFromPlayer.rightHandTransform.position) < 0.1f)
							{
								Safety.AntiReportFRT(PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender, false));
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00053390 File Offset: 0x00051590
		public static void EnableAntiOculusReport()
		{
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			Action<EventData> value;
			if ((value = Safety.<>O.<1>__EventReceived_AntiOculusReport) == null)
			{
				value = (Safety.<>O.<1>__EventReceived_AntiOculusReport = new Action<EventData>(Safety.EventReceived_AntiOculusReport));
			}
			networkingClient.EventReceived += value;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000533B7 File Offset: 0x000515B7
		public static void DisableAntiOculusReport()
		{
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			Action<EventData> value;
			if ((value = Safety.<>O.<1>__EventReceived_AntiOculusReport) == null)
			{
				value = (Safety.<>O.<1>__EventReceived_AntiOculusReport = new Action<EventData>(Safety.EventReceived_AntiOculusReport));
			}
			networkingClient.EventReceived -= value;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000533E0 File Offset: 0x000515E0
		public static void AntiReportNotify()
		{
			if (Time.time <= Safety.antiReportNotifyDelay)
			{
				return;
			}
			string notifyText = "";
			Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
			{
				Safety.antiReportNotifyDelay = Time.time + 0.1f;
				if (notifyText == "")
				{
					notifyText = RigUtilities.GetPlayerFromVRRig(vrrig).NickName;
					return;
				}
				if (notifyText.Contains("&"))
				{
					notifyText = RigUtilities.GetPlayerFromVRRig(vrrig).NickName + ", " + notifyText;
					return;
				}
				notifyText = notifyText + " & " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName;
			});
			if (notifyText != "")
			{
				NotificationManager.SendNotification(string.Concat(new string[]
				{
					"<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> ",
					notifyText,
					" ",
					(notifyText.Contains("&") || notifyText.Contains(",")) ? "are" : "is",
					" reporting you."
				}), -1, true);
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00053494 File Offset: 0x00051694
		public static void AntiReportOverlay()
		{
			if (Time.time <= Safety.antiReportNotifyDelay)
			{
				return;
			}
			string notifyText = null;
			Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
			{
				if (notifyText == null)
				{
					notifyText = RigUtilities.GetPlayerFromVRRig(vrrig).NickName;
					return;
				}
				if (notifyText.Contains("&"))
				{
					notifyText = RigUtilities.GetPlayerFromVRRig(vrrig).NickName + ", " + notifyText;
					return;
				}
				notifyText = notifyText + " & " + RigUtilities.GetPlayerFromVRRig(vrrig).NickName;
			});
			if (notifyText.IsNullOrEmpty())
			{
				NotificationManager.information.Remove("Anti-Report");
				return;
			}
			NotificationManager.information["Anti-Report"] = notifyText;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000534FF File Offset: 0x000516FF
		public static void AntiReportFRT(Player subject)
		{
			if (subject.IsLocal)
			{
				return;
			}
			Safety.reportRig = subject.VRRig();
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00053518 File Offset: 0x00051718
		public static void AntiModerator()
		{
			foreach (VRRig vrrig3 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => (!vrrig.isOfflineVRRig && vrrig.Cosmetics().Contains("LBAAK")) || vrrig.Cosmetics().Contains("LBAAD") || vrrig.Cosmetics().Contains("LMAPY")))
			{
				try
				{
					VRRig vrrig2 = vrrig3;
					NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(vrrig2);
					if (playerFromVRRig != null)
					{
						string text = "Room: " + PhotonNetwork.CurrentRoom.Name;
						float num = 0f;
						float num2 = 0f;
						float num3 = 0f;
						try
						{
							num = vrrig2.playerColor.r * 255f;
							num2 = vrrig2.playerColor.r * 255f;
							num3 = vrrig2.playerColor.r * 255f;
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
								playerFromVRRig.NickName,
								"\", Player ID: \"",
								playerFromVRRig.UserId,
								"\", Player Color: (R: ",
								num.ToString(),
								", G: ",
								num2.ToString(),
								", B: ",
								num3.ToString(),
								")"
							});
						}
						catch
						{
							LogManager.Log("Failed to log player");
						}
						text += "\n====================================\n";
						text += "Text file generated with Seralyth Reborn";
						File.WriteAllText("SeralythReborn/" + playerFromVRRig.NickName + " - Anti Moderator.txt", text);
					}
				}
				catch
				{
				}
				NetworkSystem.Instance.ReturnToSinglePlayer();
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-MODERATOR</color><color=grey>]</color> " + vrrig3.GetName() + " is a moderator, you have been disconnected. Their player ID and room code have been saved to a file.", -1, true);
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00053758 File Offset: 0x00051958
		public static void AntiContentCreator()
		{
			foreach (VRRig vrrig3 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isOfflineVRRig && Enumerable.Any<string>(Visuals.specialCosmetics.Keys, (string x) => vrrig.Cosmetics().Contains(x))))
			{
				try
				{
					VRRig vrrig2 = vrrig3;
					NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(vrrig2);
					if (playerFromVRRig != null)
					{
						string text = "Room: " + PhotonNetwork.CurrentRoom.Name;
						float num = 0f;
						float num2 = 0f;
						float num3 = 0f;
						try
						{
							num = vrrig2.playerColor.r * 255f;
							num2 = vrrig2.playerColor.r * 255f;
							num3 = vrrig2.playerColor.r * 255f;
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
								playerFromVRRig.NickName,
								"\", Player ID: \"",
								playerFromVRRig.UserId,
								"\", Player Color: (R: ",
								num.ToString(),
								", G: ",
								num2.ToString(),
								", B: ",
								num3.ToString(),
								")"
							});
						}
						catch
						{
							LogManager.Log("Failed to log player");
						}
						text += "\n====================================\n";
						text += "Text file generated with Seralyth Reborn";
						File.WriteAllText("SeralythReborn/" + playerFromVRRig.NickName + " - Anti Content Creator.txt", text);
					}
				}
				catch
				{
				}
				NetworkSystem.Instance.ReturnToSinglePlayer();
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-CONTENT CREATOR</color><color=grey>]</color> " + vrrig3.GetName() + " is a content creator, you have been disconnected. Their player ID and room code have been saved to a file.", -1, true);
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00053998 File Offset: 0x00051B98
		public static void CosmeticNotifications()
		{
			VRRig vrrig = null;
			string text = null;
			using (IEnumerator<VRRig> enumerator = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					VRRig rig = enumerator.Current;
					IEnumerable<KeyValuePair<string, string>> specialCosmetics = Visuals.specialCosmetics;
					Func<KeyValuePair<string, string>, bool> func;
					Func<KeyValuePair<string, string>, bool> <>9__1;
					if ((func = <>9__1) == null)
					{
						func = (<>9__1 = ((KeyValuePair<string, string> cosmetic) => rig.Cosmetics().Contains(cosmetic.Key)));
					}
					using (IEnumerator<KeyValuePair<string, string>> enumerator2 = Enumerable.Where<KeyValuePair<string, string>>(specialCosmetics, func).GetEnumerator())
					{
						if (enumerator2.MoveNext())
						{
							KeyValuePair<string, string> keyValuePair = enumerator2.Current;
							vrrig = rig;
							text = keyValuePair.Value;
						}
					}
					if (vrrig != null)
					{
						break;
					}
				}
			}
			if (vrrig != null && !Safety.previousSpecial)
			{
				NotificationManager.SendNotification(string.Concat(new string[]
				{
					"<color=grey>[</color><color=#",
					vrrig.GetColor().ToHex(),
					">COSMETIC</color><color=grey>]</color> ",
					vrrig.GetName(),
					" has ",
					text,
					"."
				}), -1, true);
			}
			Safety.previousSpecial = (vrrig != null);
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00053AFC File Offset: 0x00051CFC
		public static void BypassAutomod()
		{
			GorillaTagger.moderationMutedTime = -1f;
			if (GorillaComputer.instance.autoMuteType != "OFF")
			{
				GorillaComputer.instance.autoMuteType = "OFF";
				PlayerPrefs.SetInt("autoMute", 0);
				PlayerPrefs.Save();
			}
			Recorder primaryRecorder = NetworkSystem.Instance.VoiceConnection.PrimaryRecorder;
			if (primaryRecorder == null)
			{
				return;
			}
			if (primaryRecorder.SourceType == Recorder.InputSourceType.AudioClip)
			{
				return;
			}
			float num = 0f;
			GorillaSpeakerLoudness component = VRRig.LocalRig.GetComponent<GorillaSpeakerLoudness>();
			if (component != null)
			{
				num = component.Loudness;
			}
			if (num == 0f)
			{
				if (Safety.lastVol != 0f)
				{
					Safety.startSilenceTime = Time.time;
					Safety.reloaded = false;
				}
				if (Safety.startSilenceTime > 0f && !Safety.reloaded && Time.time - Safety.startSilenceTime >= 0.25f)
				{
					primaryRecorder.RestartRecording(true);
					Safety.reloaded = true;
				}
			}
			else
			{
				Safety.startSilenceTime = -1f;
				Safety.reloaded = false;
			}
			Safety.lastVol = num;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00053C00 File Offset: 0x00051E00
		public static void BypassModCheckers()
		{
			Player localPlayer = PhotonNetwork.LocalPlayer;
			if (localPlayer == null)
			{
				return;
			}
			if (localPlayer.CustomProperties == null || localPlayer.CustomProperties.Count == 0)
			{
				return;
			}
			Hashtable hashtable = new Hashtable();
			foreach (string key2 in Enumerable.Where<string>(Enumerable.Where<string>(Enumerable.Select<object, string>(Enumerable.ToList<object>(localPlayer.CustomProperties.Keys), delegate(object keyObj)
			{
				if (keyObj == null)
				{
					return null;
				}
				return keyObj.ToString();
			}), (string key) => key != null), (string key) => !key.Equals("didTutorial")))
			{
				hashtable[key2] = null;
			}
			if (hashtable.Count > 0)
			{
				localPlayer.SetCustomProperties(hashtable, null, null);
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00053D00 File Offset: 0x00051F00
		public static void AntiPredictions()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 localPosition = VRRig.LocalRig.leftHand.rigTarget.localPosition;
				Vector3 localPosition2 = VRRig.LocalRig.rightHand.rigTarget.localPosition;
				Safety.smoothedLeftHandPosition = Vector3.Lerp(Safety.smoothedLeftHandPosition, localPosition, 0.75f);
				Safety.smoothedRightHandPosition = Vector3.Lerp(Safety.smoothedRightHandPosition, localPosition2, 0.75f);
				VRRig.LocalRig.leftHand.rigTarget.localPosition = Safety.smoothedLeftHandPosition;
				VRRig.LocalRig.rightHand.rigTarget.localPosition = Safety.smoothedRightHandPosition;
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
				VRRig.LocalRig.leftHand.rigTarget.localPosition = localPosition;
				VRRig.LocalRig.rightHand.rigTarget.localPosition = localPosition2;
				return false;
			};
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00053D28 File Offset: 0x00051F28
		public static void ChangeIdentity()
		{
			string text = "gorilla";
			for (int i = 0; i < 4; i++)
			{
				text += Random.Range(0, 9).ToString();
			}
			Main.ChangeName(text, false);
			byte r = (byte)Random.Range(0, 255);
			byte g = (byte)Random.Range(0, 255);
			byte b = (byte)Random.Range(0, 255);
			Main.ChangeColor(new Color32(r, g, b, byte.MaxValue), null);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00053DA4 File Offset: 0x00051FA4
		public static void ChangeIdentityRegular()
		{
			string str = (Random.Range(0, 3) == 0) ? Safety.namePrefix[Random.Range(0, Safety.namePrefix.Length)] : "";
			string str2 = (Random.Range(0, 3) == 0) ? Safety.nameSuffix[Random.Range(0, Safety.nameSuffix.Length)] : "";
			string text = str + Safety.names[Random.Range(0, Safety.names.Length)] + str2;
			Main.ChangeName((text.Length > 12) ? text.Substring(0, 12) : text, false);
			Color[] array = new Color[]
			{
				Color.cyan,
				Color.yellow,
				Color.blue,
				Color.gray,
				Color.black,
				Color.white,
				Color.magenta,
				Color.yellow,
				Color.green,
				new Color(1f, 0.5f, 1f, 255f),
				new Color(0f, 0.5f, 0f, 255f),
				new Color32(113, 0, 198, byte.MaxValue),
				new Color32(170, 198, 170, byte.MaxValue),
				new Color32(170, 170, 170, byte.MaxValue),
				new Color32(227, 170, 85, byte.MaxValue),
				new Color32(0, 226, byte.MaxValue, byte.MaxValue)
			};
			Main.ChangeColor(array[Random.Range(0, array.Length)], null);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00053FAC File Offset: 0x000521AC
		public static void ChangeIdentityCustom()
		{
			string[] array = new string[]
			{
				"seralythreborn",
				"me"
			};
			Color[] array2 = new Color[]
			{
				new Color32(byte.MaxValue, 128, 0, byte.MaxValue),
				Color.white
			};
			string path = "SeralythReborn/CustomIdentities.txt";
			if (File.Exists(path))
			{
				string[] array3 = File.ReadAllText(path).Split("\n", StringSplitOptions.None);
				array = array3[0].Split(";", StringSplitOptions.None);
				IEnumerable<string> enumerable = array3[1].Split(";", StringSplitOptions.None);
				Func<string, Color> func;
				if ((func = Safety.<>O.<2>__HexToColor) == null)
				{
					func = (Safety.<>O.<2>__HexToColor = new Func<string, Color>(Main.HexToColor));
				}
				array2 = Enumerable.ToArray<Color>(Enumerable.Select<string, Color>(enumerable, func));
			}
			else
			{
				File.WriteAllText(path, "seralythreborn;me\n9b59b6;ffffff");
			}
			string text = array[Random.Range(0, array.Length)];
			Color color = array2[Random.Range(0, array2.Length)];
			Main.ChangeName((text.Length > 12) ? text.Substring(0, 12) : text, false);
			Main.ChangeColor(color, null);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x000540AF File Offset: 0x000522AF
		public static void ChangeIdentityOnDisconnect(Action identityType)
		{
			if (!NetworkSystem.Instance.InRoom && Safety.previouslyInLobby && identityType != null)
			{
				identityType();
			}
			Safety.previouslyInLobby = NetworkSystem.Instance.InRoom;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x000540DC File Offset: 0x000522DC
		public static void NameSpoof()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig item in Safety.nameSpoofRigs)
			{
				if (!VRRigExtensions.ActiveRigs.Contains(item))
				{
					list.Add(item);
				}
			}
			foreach (VRRig item2 in list)
			{
				Safety.nameSpoofRigs.Remove(item2);
			}
			list.Clear();
			string nickName = PhotonNetwork.NickName;
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal && !Safety.nameSpoofRigs.Contains(vrrig))
				{
					string str = (Random.Range(0, 3) == 0) ? Safety.namePrefix[Random.Range(0, Safety.namePrefix.Length)] : "";
					string str2 = (Random.Range(0, 3) == 0) ? Safety.nameSuffix[Random.Range(0, Safety.nameSuffix.Length)] : "";
					Main.ChangeName((str + Safety.names[Random.Range(0, Safety.names.Length)] + str2).EnforceLength(12), true);
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", vrrig.GetPlayer(), new object[]
					{
						Random.Range(0f, 1f),
						Random.Range(0f, 1f),
						Random.Range(0f, 1f)
					});
					Safety.nameSpoofRigs.Add(vrrig);
				}
			}
			if (PhotonNetwork.NickName != nickName)
			{
				PhotonNetwork.NickName = nickName;
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00054308 File Offset: 0x00052508
		public static void ColorSpoof()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig item in Safety.colorSpoofRigs)
			{
				if (!VRRigExtensions.ActiveRigs.Contains(item))
				{
					list.Add(item);
				}
			}
			foreach (VRRig item2 in list)
			{
				Safety.colorSpoofRigs.Remove(item2);
			}
			list.Clear();
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal), (VRRig rig) => !Safety.colorSpoofRigs.Contains(rig)))
			{
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", vrrig.GetPlayer(), new object[]
				{
					Random.Range(0f, 1f),
					Random.Range(0f, 1f),
					Random.Range(0f, 1f)
				});
				Safety.colorSpoofRigs.Add(vrrig);
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000544AC File Offset: 0x000526AC
		public static void FPSSpoof()
		{
			FPSPatch.enabled = true;
			FPSPatch.spoofFPSValue = Random.Range(Safety.fpsSpoofValue - 10, Safety.fpsSpoofValue + 10);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x000544CE File Offset: 0x000526CE
		public static void PingSpoof()
		{
			if (SerializePatch.OverrideSerialization == null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(false, null, Safety.pingSpoofValue, 0f);
					return false;
				};
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x000544FB File Offset: 0x000526FB
		public static void ApplyFPSSpoofValue(int index)
		{
			Safety.fpsSpoofValue = index * 5;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00054505 File Offset: 0x00052705
		public static void ApplyPingSpoofValue(int index)
		{
			Safety.pingSpoofValue = index * 100;
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00054510 File Offset: 0x00052710
		public static void ApplyRankedTier(int index)
		{
			Safety.rankIndex = index;
			RankedProgressionManager.ERankedMatchmakingTier erankedMatchmakingTier = (RankedProgressionManager.ERankedMatchmakingTier)index;
			Safety.targetRank = erankedMatchmakingTier.ToString();
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00054537 File Offset: 0x00052737
		public static void ApplyBadgeTier(int index)
		{
			Safety.targetBadge = index;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0005453F File Offset: 0x0005273F
		public static void SpoofRank(bool enabled, string tier = null)
		{
			RankedPatch.enabled = enabled;
			RankedPatch.targetTier = tier;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0005454D File Offset: 0x0005274D
		public static void SpoofPlatform(bool enabled, string target = null)
		{
			RankedPatch.enabled = enabled;
			RankedPatch.targetPlatform = target;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0005455C File Offset: 0x0005275C
		public static void SpoofPlatform(bool enabled)
		{
			Safety.spoofingPlatform = enabled;
			try
			{
				VRRig.LocalRig.GetNetView().SendRPC("RPC_UpdateRankedInfo", RpcTarget.Others, new object[]
				{
					0,
					(enabled > false) ? 1 : 0,
					(!enabled) ? 1 : 0
				});
			}
			catch
			{
			}
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x000545C0 File Offset: 0x000527C0
		public static void SpoofBadge()
		{
			SetRankedPatch.enabled = true;
			if (!Mathf.Approximately(VRRig.LocalRig.currentRankedELO, (float)Safety.targetElo) || VRRig.LocalRig.currentRankedSubTierQuest != Safety.targetBadge || VRRig.LocalRig.currentRankedSubTierPC != Safety.targetBadge)
			{
				VRRig.LocalRig.SetRankedInfo((float)Safety.targetElo, Safety.targetBadge, Safety.targetBadge, true);
			}
		}

		// Token: 0x040003C8 RID: 968
		private static bool antiOculusReportHooked;

		// Token: 0x040003C9 RID: 969
		public static Vector3 deadPosition = Vector3.zero;

		// Token: 0x040003CA RID: 970
		public static Vector3 lvel = Vector3.zero;

		// Token: 0x040003CB RID: 971
		private static string previousNickName;

		// Token: 0x040003CC RID: 972
		public static float flushCooldown;

		// Token: 0x040003CD RID: 973
		private static float lastCacheClearedTime;

		// Token: 0x040003CE RID: 974
		public static int antiReportRangeIndex;

		// Token: 0x040003CF RID: 975
		public static float threshold = 0.35f;

		// Token: 0x040003D0 RID: 976
		public static readonly string[] AntiReportRangeNames = new string[]
		{
			"Default",
			"Large",
			"Massive"
		};

		// Token: 0x040003D1 RID: 977
		public static readonly float[] AntiReportRangeDistances = new float[]
		{
			0.35f,
			0.7f,
			1.5f
		};

		// Token: 0x040003D2 RID: 978
		public static bool smartAntiReport;

		// Token: 0x040003D3 RID: 979
		public static int buttonClickTime;

		// Token: 0x040003D4 RID: 980
		public static string buttonClickPlayer;

		// Token: 0x040003D5 RID: 981
		public static bool antiMute;

		// Token: 0x040003D6 RID: 982
		public static VRRig reportRig;

		// Token: 0x040003D7 RID: 983
		public static float antiReportDelay;

		// Token: 0x040003D8 RID: 984
		public static float antiReportNotifyDelay;

		// Token: 0x040003D9 RID: 985
		private static bool previousSpecial;

		// Token: 0x040003DA RID: 986
		private static float lastVol;

		// Token: 0x040003DB RID: 987
		private static float startSilenceTime = -1f;

		// Token: 0x040003DC RID: 988
		private static bool reloaded;

		// Token: 0x040003DD RID: 989
		private static Vector3 smoothedLeftHandPosition;

		// Token: 0x040003DE RID: 990
		private static Vector3 smoothedRightHandPosition;

		// Token: 0x040003DF RID: 991
		private static bool previouslyInLobby;

		// Token: 0x040003E0 RID: 992
		private static readonly List<VRRig> nameSpoofRigs = new List<VRRig>();

		// Token: 0x040003E1 RID: 993
		private static readonly List<VRRig> colorSpoofRigs = new List<VRRig>();

		// Token: 0x040003E2 RID: 994
		public static int fpsSpoofValue = 90;

		// Token: 0x040003E3 RID: 995
		public static int pingSpoofValue = 200;

		// Token: 0x040003E4 RID: 996
		public static readonly string[] namePrefix = new string[]
		{
			"EPIC",
			"EPIK",
			"REAL",
			"NOT",
			"SILLY",
			"LITTLE",
			"BIG",
			"MAYBE",
			"MONKE",
			"SUB2",
			"OG",
			"FUN",
			"FR",
			"NOT",
			"NOTA"
		};

		// Token: 0x040003E5 RID: 997
		public static readonly string[] nameSuffix = new string[]
		{
			"GT",
			"VR",
			"LOL",
			"GTVR",
			"FAN",
			"XD",
			"LOL",
			"MONK",
			"YT",
			"NOT",
			"FR"
		};

		// Token: 0x040003E6 RID: 998
		public static readonly string[] names = new string[]
		{
			"0",
			"SHIBA",
			"PBBV",
			"J3VU",
			"BEES",
			"NAMO",
			"MANGO",
			"FROSTY",
			"FRISH",
			"LEMMING",
			"BILLY",
			"TIMMY",
			"MINIGAMES",
			"JMANCURLY",
			"VMT",
			"ELLIOT",
			"POLAR",
			"3CLIPCE",
			"DAISY09",
			"SHARKPUPPET",
			"DUCKY",
			"EDDIE",
			"EDDY",
			"RAKZZ",
			"CASEOH",
			"SKETCH",
			"SKY",
			"RETURN",
			"WATERMELON",
			"CRAZY",
			"MONK",
			"MONKE",
			"MONKI",
			"MONKEY",
			"MONKIY",
			"GORILL",
			"GOORILA",
			"GORILLA",
			"REDBERRY",
			"FOX",
			"RUFUS",
			"TTT",
			"TTTPIG",
			"PPPTIG",
			"K9",
			"BTC",
			"TICKLETIPJR",
			"BANANA",
			"PEANUTBUTTER",
			"GHOSTMONKE",
			"STATUE",
			"TURBOALLEN",
			"NOVA",
			"LUNAR",
			"MOON",
			"SUN",
			"RANDOM",
			"UNKNOWN",
			"GLITCH",
			"BUG",
			"ERROR",
			"CODE",
			"HACKER",
			"MODDER",
			"INVIS",
			"INVISIBLE",
			"TAGGER",
			"UNTAGGED",
			"BLUE",
			"RED",
			"GREEN",
			"PURPLE",
			"YELLOW",
			"BLACK",
			"WHITE",
			"BROWN",
			"CYAN",
			"GRAY",
			"GREY",
			"BANNED",
			"LEMON",
			"PLUSHIE",
			"CHEETO",
			"TIKTOK",
			"YOUTUBE",
			"TWITCH",
			"DISCORD",
			"MODDER",
			"HACKER"
		};

		// Token: 0x040003E7 RID: 999
		public static string targetRank = "High";

		// Token: 0x040003E8 RID: 1000
		public static int rankIndex = 2;

		// Token: 0x040003E9 RID: 1001
		public static readonly string[] BadgeNames = new string[]
		{
			"Wood",
			"Rock",
			"Bronze",
			"Silver",
			"Gold",
			"Platinum",
			"Crystal",
			"Banana"
		};

		// Token: 0x040003EA RID: 1002
		public static bool spoofingPlatform;

		// Token: 0x040003EB RID: 1003
		public static int targetElo = 4000;

		// Token: 0x040003EC RID: 1004
		public static int targetBadge = 7;

		// Token: 0x02000264 RID: 612
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000C5A RID: 3162
			public static Action<EventData> <0>__EventReceived_SmartAntiReport;

			// Token: 0x04000C5B RID: 3163
			public static Action<EventData> <1>__EventReceived_AntiOculusReport;

			// Token: 0x04000C5C RID: 3164
			public static Func<string, Color> <2>__HexToColor;
		}
	}
}
