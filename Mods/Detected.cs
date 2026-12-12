using System;
using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon;
using GorillaGameModes;
using GorillaNetworking;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A1 RID: 161
	public static class Detected
	{
		// Token: 0x060003B6 RID: 950 RVA: 0x0001B494 File Offset: 0x00019694
		public static void EnterDetectedTab()
		{
			if (!Main.allowDetected)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/danger.ogg", "Audio/Menu/danger.ogg", delegate(AudioClip clip)
				{
					Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
				});
				Main.Prompt("The mods in this category are detected. <b>Unless you know what you're doing, you will get banned.</b> Are you sure you would like to continue?", delegate
				{
					Main.allowDetected = true;
					Buttons.CurrentCategoryName = "Detected Mods";
					AchievementManager.UnlockAchievement(new AchievementManager.Achievement
					{
						name = "Sinister",
						description = "Open the \"Detected Mods\" category.",
						icon = "Images/Achievements/sinister.png"
					});
				}, null, "Yes", "No");
				return;
			}
			Buttons.CurrentCategoryName = "Detected Mods";
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0001B518 File Offset: 0x00019718
		public static void Destroy(object target, Hashtable hashtable = null, RaiseEventOptions raiseEventOptions = null, int viewID = -1)
		{
			VRRig vrrig = target as VRRig;
			if (vrrig != null)
			{
				if (hashtable == null)
				{
					PhotonView photonViewFromVRRig = RigUtilities.GetPhotonViewFromVRRig(vrrig);
					hashtable = new Hashtable
					{
						{
							0,
							(viewID == -1) ? photonViewFromVRRig.ViewID : viewID
						}
					};
				}
				if (raiseEventOptions == null)
				{
					raiseEventOptions = new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							vrrig.GetPlayer().ActorNumber
						}
					};
				}
				PhotonNetwork.NetworkingClient.OpRaiseEvent(204, hashtable, raiseEventOptions, SendOptions.SendReliable);
				return;
			}
			Player player = target as Player;
			if (player == null)
			{
				GameObject gameObject = target as GameObject;
				return;
			}
			if (hashtable == null)
			{
				hashtable = new Hashtable
				{
					{
						0,
						player.ActorNumber
					}
				};
			}
			if (raiseEventOptions == null)
			{
				raiseEventOptions = new RaiseEventOptions
				{
					TargetActors = new int[]
					{
						player.ActorNumber
					}
				};
			}
			PhotonNetwork.NetworkingClient.OpRaiseEvent(207, hashtable, raiseEventOptions, SendOptions.SendReliable);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0001B600 File Offset: 0x00019800
		public static void ObliterateGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						foreach (PhotonView photonView in PhotonNetwork.PhotonViewCollection)
						{
							Detected.Destroy(componentInParent, new Hashtable
							{
								{
									0,
									photonView.ViewID
								}
							}, new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									componentInParent.Creator.ActorNumber
								}
							}, -1);
						}
					}
				}
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001B6DC File Offset: 0x000198DC
		public static void ObliterateAll()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				foreach (PhotonView photonView in PhotonNetwork.PhotonViewCollection)
				{
					Detected.Destroy(vrrig, new Hashtable
					{
						{
							0,
							photonView.ViewID
						}
					}, new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							vrrig.Creator.ActorNumber
						}
					}, -1);
				}
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0001B7AC File Offset: 0x000199AC
		public static void GhostGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						PhotonView view = RigUtilities.GetPhotonViewFromVRRig(componentInParent);
						if (view != null)
						{
							Detected.viewIdArchive[componentInParent] = view.ViewID;
							object target = componentInParent;
							Hashtable hashtable = new Hashtable();
							hashtable.Add(0, view.ViewID);
							RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
							raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player p) => p != view.Owner), (Player p) => p.ActorNumber));
							Detected.Destroy(target, hashtable, raiseEventOptions, -1);
						}
					}
				}
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0001B8B0 File Offset: 0x00019AB0
		public static void GhostAll()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.IsLocal(true))
					{
						PhotonView view = RigUtilities.GetPhotonViewFromVRRig(vrrig);
						if (view != null)
						{
							Detected.viewIdArchive[vrrig] = view.ViewID;
							int[] targetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player p) => p != view.Owner), (Player p) => p.ActorNumber));
							Detected.Destroy(vrrig, new Hashtable
							{
								{
									0,
									view.ViewID
								}
							}, new RaiseEventOptions
							{
								TargetActors = targetActors
							}, -1);
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0001B9C8 File Offset: 0x00019BC8
		public static void GhostAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
				foreach (VRRig vrrig2 in Enumerable.ToList<VRRig>(list))
				{
					PhotonView view = RigUtilities.GetPhotonViewFromVRRig(vrrig2);
					if (view != null)
					{
						Detected.viewIdArchive[vrrig2] = view.ViewID;
						int[] targetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player p) => p != view.Owner), (Player p) => p.ActorNumber));
						Detected.Destroy(vrrig2, new Hashtable
						{
							{
								0,
								view.ViewID
							}
						}, new RaiseEventOptions
						{
							TargetActors = targetActors
						}, -1);
						list.Remove(vrrig2);
					}
				}
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0001BB60 File Offset: 0x00019D60
		public static void GhostOnTouch()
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
			foreach (VRRig vrrig2 in list)
			{
				PhotonView view = RigUtilities.GetPhotonViewFromVRRig(vrrig2);
				if (view != null)
				{
					Detected.viewIdArchive[vrrig2] = view.ViewID;
					object target = vrrig2;
					Hashtable hashtable = new Hashtable();
					hashtable.Add(0, view.ViewID);
					RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
					raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player p) => p != view.Owner), (Player p) => p.ActorNumber));
					Detected.Destroy(target, hashtable, raiseEventOptions, -1);
				}
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001BCC4 File Offset: 0x00019EC4
		public static void LeaderboardGhost()
		{
			foreach (GorillaScoreBoard gorillaScoreBoard in Enumerable.Where<GorillaScoreBoard>(GorillaScoreboardTotalUpdater.allScoreboards, (GorillaScoreBoard scoreboard) => scoreboard.buttonText.text.Contains("REPORT")))
			{
				gorillaScoreBoard.buttonText.text = gorillaScoreBoard.buttonText.text.Replace("REPORT", "GHOST");
			}
			foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in Enumerable.Where<GorillaPlayerScoreboardLine>(GorillaScoreboardTotalUpdater.allScoreboardLines, (GorillaPlayerScoreboardLine line) => line.linePlayer != NetworkSystem.Instance.LocalPlayer))
			{
				if (gorillaPlayerScoreboardLine.reportInProgress)
				{
					gorillaPlayerScoreboardLine.SetReportState(false, GorillaPlayerLineButton.ButtonType.Cancel);
					gorillaPlayerScoreboardLine.reportButton.isOn = true;
					gorillaPlayerScoreboardLine.reportButton.UpdateColor();
					PhotonView view = RigUtilities.GetPhotonViewFromVRRig(gorillaPlayerScoreboardLine.linePlayer.VRRig());
					if (view != null)
					{
						Detected.viewIdArchive[gorillaPlayerScoreboardLine.linePlayer.VRRig()] = view.ViewID;
						Detected.linerig.Add(gorillaPlayerScoreboardLine, gorillaPlayerScoreboardLine.linePlayer.VRRig());
						object target = gorillaPlayerScoreboardLine.linePlayer.VRRig();
						Hashtable hashtable = new Hashtable();
						hashtable.Add(0, view.ViewID);
						RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
						raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player p) => p != view.Owner), (Player p) => p.ActorNumber));
						Detected.Destroy(target, hashtable, raiseEventOptions, -1);
					}
				}
				if (gorillaPlayerScoreboardLine.reportButton.isOn && gorillaPlayerScoreboardLine.reportInProgress)
				{
					gorillaPlayerScoreboardLine.SetReportState(false, GorillaPlayerLineButton.ButtonType.Cancel);
					gorillaPlayerScoreboardLine.reportButton.isOn = false;
					gorillaPlayerScoreboardLine.reportButton.UpdateColor();
					int viewID = Detected.viewIdArchive[gorillaPlayerScoreboardLine.linePlayer.VRRig()];
					Detected.Destroy(gorillaPlayerScoreboardLine.linePlayer.VRRig(), null, null, viewID);
				}
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001BF34 File Offset: 0x0001A134
		public static void DisableLeaderboardGhost()
		{
			foreach (GorillaScoreBoard gorillaScoreBoard in Enumerable.Where<GorillaScoreBoard>(GorillaScoreboardTotalUpdater.allScoreboards, (GorillaScoreBoard scoreboard) => scoreboard.buttonText.text.Contains("GHOST")))
			{
				gorillaScoreBoard.buttonText.text = gorillaScoreBoard.buttonText.text.Replace("GHOST", "REPORT");
			}
			foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in GorillaScoreboardTotalUpdater.allScoreboardLines)
			{
				gorillaPlayerScoreboardLine.SetReportState(false, GorillaPlayerLineButton.ButtonType.Cancel);
				gorillaPlayerScoreboardLine.reportButton.isOn = false;
				gorillaPlayerScoreboardLine.reportButton.UpdateColor();
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001C01C File Offset: 0x0001A21C
		public static void LeaderboardMute()
		{
			if (Time.time > Detected.muteDelay)
			{
				Detected.muteDelay = Time.time + 0.15f;
				foreach (VRRig target in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true) && rig.muted))
				{
					try
					{
						Detected.Destroy(target, null, null, -1);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0001C0BC File Offset: 0x0001A2BC
		public static void UnghostGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						int viewID = Detected.viewIdArchive[componentInParent];
						Detected.Destroy(componentInParent, null, null, viewID);
					}
				}
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0001C120 File Offset: 0x0001A320
		public static void UnghostAll()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				int viewID;
				if (Detected.viewIdArchive.TryGetValue(vrrig, out viewID))
				{
					Detected.Destroy(vrrig, null, null, viewID);
				}
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0001C184 File Offset: 0x0001A384
		public static void UnghostAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
				foreach (VRRig vrrig2 in list)
				{
					int viewID = Detected.viewIdArchive[vrrig2];
					Detected.Destroy(vrrig2, null, null, viewID);
				}
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0001C270 File Offset: 0x0001A470
		public static void UnghostOnTouch()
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
			foreach (VRRig vrrig2 in list)
			{
				int viewID = Detected.viewIdArchive[vrrig2];
				Detected.Destroy(vrrig2, null, null, viewID);
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0001C33C File Offset: 0x0001A53C
		public static void IsolateGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
						{
							bool flag = !Buttons.GetIndex("Isolate Others").enabled || !vrrig.IsLocal(true);
							PhotonView photonViewFromVRRig = RigUtilities.GetPhotonViewFromVRRig(vrrig);
							if (flag && vrrig != componentInParent)
							{
								Detected.Destroy(vrrig, new Hashtable
								{
									{
										0,
										photonViewFromVRRig.ViewID
									}
								}, new RaiseEventOptions
								{
									TargetActors = new int[]
									{
										componentInParent.GetPlayer().ActorNumber
									}
								}, -1);
							}
						}
					}
				}
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001C454 File Offset: 0x0001A654
		public static void IsolateAll()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!Buttons.GetIndex("Isolate Others").enabled || !vrrig.IsLocal(true))
				{
					PhotonView view = RigUtilities.GetPhotonViewFromVRRig(vrrig);
					object target = vrrig;
					Hashtable hashtable = new Hashtable();
					hashtable.Add(0, view.ViewID);
					RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
					raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player plr) => plr.ActorNumber != view.Owner.ActorNumber), (Player plr) => plr.ActorNumber));
					Detected.Destroy(target, hashtable, raiseEventOptions, -1);
				}
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0001C544 File Offset: 0x0001A744
		public static void IsolateAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
				foreach (VRRig vrrig2 in list)
				{
					if (!Buttons.GetIndex("Isolate Others").enabled || !vrrig2.IsLocal(true))
					{
						PhotonView photonViewFromVRRig = RigUtilities.GetPhotonViewFromVRRig(vrrig2);
						Detected.Destroy(vrrig2, new Hashtable
						{
							{
								0,
								photonViewFromVRRig.ViewID
							}
						}, new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								photonViewFromVRRig.Owner.ActorNumber
							}
						}, -1);
					}
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001C688 File Offset: 0x0001A888
		public static void IsolateOnTouch()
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
			foreach (VRRig vrrig2 in list)
			{
				foreach (VRRig vrrig3 in VRRigExtensions.ActiveRigs)
				{
					bool flag = !Buttons.GetIndex("Isolate Others").enabled || !vrrig3.IsLocal(true);
					PhotonView photonViewFromVRRig = RigUtilities.GetPhotonViewFromVRRig(vrrig3);
					if (flag && vrrig3 != vrrig2)
					{
						Detected.Destroy(vrrig3, new Hashtable
						{
							{
								0,
								photonViewFromVRRig.ViewID
							}
						}, new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								vrrig2.GetPlayer().ActorNumber
							}
						}, -1);
					}
				}
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		public static void LagGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Detected.Destroy(Main.lockTarget.GetPhotonPlayer(), null, null, -1);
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

		// Token: 0x060003CA RID: 970 RVA: 0x0001C88C File Offset: 0x0001AA8C
		public static void LagAll()
		{
			foreach (VRRig rig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true)))
			{
				Detected.Destroy(rig2.GetPhotonPlayer(), null, null, -1);
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001C904 File Offset: 0x0001AB04
		public static void LagAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
					Detected.Destroy(rig.GetPhotonPlayer(), null, null, -1);
				}
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001C9E4 File Offset: 0x0001ABE4
		public static void LagOnTouch()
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
					Detected.Destroy(rig.GetPhotonPlayer(), null, null, -1);
				}
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0001CAAC File Offset: 0x0001ACAC
		public static void MuteGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Detected.muteDelay)
				{
					Detected.Destroy(Main.lockTarget.GetPhotonPlayer(), null, null, -1);
					Detected.muteDelay = Time.time + 0.15f;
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

		// Token: 0x060003CE RID: 974 RVA: 0x0001CB5C File Offset: 0x0001AD5C
		public static void MuteAll()
		{
			if (Time.time <= Detected.muteDelay)
			{
				return;
			}
			foreach (VRRig rig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true)))
			{
				Detected.Destroy(rig2.GetPhotonPlayer(), null, null, -1);
			}
			Detected.muteDelay = Time.time + 0.15f;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0001CBF0 File Offset: 0x0001ADF0
		public static void MuteAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
				{
					list.Add(vrrig);
				}
				else if (list.Contains(vrrig))
				{
					list.Remove(vrrig);
				}
			}
			if (list.Count > 0 && Time.time > Detected.muteDelay)
			{
				foreach (VRRig rig in list)
				{
					Detected.Destroy(rig.GetPhotonPlayer(), null, null, -1);
					Detected.muteDelay = Time.time + 0.15f;
				}
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0001CCEC File Offset: 0x0001AEEC
		public static void MuteOnTouch()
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
			if (list.Count > 0 && Time.time > Detected.muteDelay)
			{
				foreach (VRRig rig in list)
				{
					Detected.Destroy(rig.GetPhotonPlayer(), null, null, -1);
				}
				Detected.muteDelay = Time.time + 0.15f;
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0001CDD0 File Offset: 0x0001AFD0
		public static void PromptNameChange()
		{
			Main.Prompt("Would you like to set a name?", delegate
			{
				Main.PromptSingleText("Please enter the name you'd like to use:", delegate
				{
					Detected.name = Main.keyboardInput;
				}, "Done");
			}, null, "Yes", "No");
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0001CE08 File Offset: 0x0001B008
		public static void ChangeNameGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Hashtable hashtable = new Hashtable();
					hashtable[byte.MaxValue] = Detected.name;
					Hashtable actorProperties = hashtable;
					PhotonNetwork.CurrentRoom.LoadBalancingClient.OpSetPropertiesOfActor(Main.lockTarget.GetPlayer().ActorNumber, actorProperties, null, null);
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

		// Token: 0x060003D3 RID: 979 RVA: 0x0001CEC0 File Offset: 0x0001B0C0
		public static void ChangeNameAll()
		{
			foreach (Player player in PhotonNetwork.PlayerListOthers)
			{
				Hashtable hashtable = new Hashtable();
				hashtable[byte.MaxValue] = Detected.name;
				Hashtable actorProperties = hashtable;
				PhotonNetwork.CurrentRoom.LoadBalancingClient.OpSetPropertiesOfActor(player.ActorNumber, actorProperties, null, null);
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0001CF14 File Offset: 0x0001B114
		public static void ChangeNameAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
					Hashtable hashtable = new Hashtable();
					hashtable[byte.MaxValue] = Detected.name;
					Hashtable actorProperties = hashtable;
					PhotonNetwork.CurrentRoom.LoadBalancingClient.OpSetPropertiesOfActor(rig.GetPlayer().ActorNumber, actorProperties, null, null);
				}
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001D01C File Offset: 0x0001B21C
		public static void ChangeNameOnTouch()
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
					Hashtable hashtable = new Hashtable();
					hashtable[byte.MaxValue] = Detected.name;
					Hashtable actorProperties = hashtable;
					PhotonNetwork.CurrentRoom.LoadBalancingClient.OpSetPropertiesOfActor(rig.GetPlayer().ActorNumber, actorProperties, null, null);
				}
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0001D110 File Offset: 0x0001B310
		public static void BanGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Hashtable hashtable = new Hashtable();
					hashtable[byte.MaxValue] = GorillaComputer.instance.anywhereTwoWeek[Random.Range(0, GorillaComputer.instance.anywhereTwoWeek.Length)];
					Hashtable actorProperties = hashtable;
					PhotonNetwork.CurrentRoom.LoadBalancingClient.OpSetPropertiesOfActor(Main.lockTarget.GetPlayer().ActorNumber, actorProperties, null, null);
					MonkeAgent.instance.SendReport("evading the name ban", Main.lockTarget.GetPlayer().UserId, Main.lockTarget.GetPlayer().NickName);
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

		// Token: 0x060003D7 RID: 983 RVA: 0x0001D21C File Offset: 0x0001B41C
		public static void BanAll()
		{
			foreach (Player player in PhotonNetwork.PlayerListOthers)
			{
				Hashtable hashtable = new Hashtable();
				hashtable[byte.MaxValue] = GorillaComputer.instance.anywhereTwoWeek[Random.Range(0, GorillaComputer.instance.anywhereTwoWeek.Length)];
				Hashtable actorProperties = hashtable;
				PhotonNetwork.CurrentRoom.LoadBalancingClient.OpSetPropertiesOfActor(player.ActorNumber, actorProperties, null, null);
				MonkeAgent.instance.SendReport("evading the name ban", player.UserId, player.NickName);
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0001D2AC File Offset: 0x0001B4AC
		public static void BanAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
					Hashtable hashtable = new Hashtable();
					hashtable[byte.MaxValue] = GorillaComputer.instance.anywhereTwoWeek[Random.Range(0, GorillaComputer.instance.anywhereTwoWeek.Length)];
					Hashtable actorProperties = hashtable;
					PhotonNetwork.CurrentRoom.LoadBalancingClient.OpSetPropertiesOfActor(rig.GetPlayer().ActorNumber, actorProperties, null, null);
					MonkeAgent.instance.SendReport("evading the name ban", rig.GetPlayer().UserId, rig.GetPlayer().NickName);
				}
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0001D400 File Offset: 0x0001B600
		public static void BanOnTouch()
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
					Hashtable hashtable = new Hashtable();
					hashtable[byte.MaxValue] = GorillaComputer.instance.anywhereTwoWeek[Random.Range(0, GorillaComputer.instance.anywhereTwoWeek.Length)];
					Hashtable actorProperties = hashtable;
					PhotonNetwork.CurrentRoom.LoadBalancingClient.OpSetPropertiesOfActor(rig.GetPlayer().ActorNumber, actorProperties, null, null);
					MonkeAgent.instance.SendReport("evading the name ban", rig.GetPlayer().UserId, rig.GetPlayer().NickName);
				}
			}
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001D540 File Offset: 0x0001B740
		public static void BypassModCheckersGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Detected.customPropertyDelay)
					{
						Detected.customPropertyDelay = Time.time + 0.25f;
						Player photonPlayer = componentInParent.GetPhotonPlayer();
						if (photonPlayer == null)
						{
							return;
						}
						if (photonPlayer.CustomProperties == null || photonPlayer.CustomProperties.Count == 0)
						{
							return;
						}
						Hashtable hashtable = new Hashtable();
						foreach (string key2 in Enumerable.Where<string>(Enumerable.Where<string>(Enumerable.Select<object, string>(Enumerable.ToList<object>(photonPlayer.CustomProperties.Keys), delegate(object keyObj)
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
							photonPlayer.SetCustomProperties(hashtable, null, null);
						}
					}
				}
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0001D6B8 File Offset: 0x0001B8B8
		public static void BypassModCheckersAll()
		{
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				if (player != null)
				{
					if (player.CustomProperties == null || player.CustomProperties.Count == 0)
					{
						return;
					}
					Hashtable hashtable = new Hashtable();
					foreach (string key2 in Enumerable.Where<string>(Enumerable.Where<string>(Enumerable.Select<object, string>(Enumerable.ToList<object>(player.CustomProperties.Keys), delegate(object keyObj)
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
						player.SetCustomProperties(hashtable, null, null);
					}
				}
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0001D7D8 File Offset: 0x0001B9D8
		public static void BypassModCheckersAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
			foreach (Player player2 in Enumerable.Where<Player>(Enumerable.Select<VRRig, Player>(list, (VRRig nearbyPlayer) => nearbyPlayer.GetPhotonPlayer()), (Player player) => player != null))
			{
				if (player2.CustomProperties == null || player2.CustomProperties.Count == 0)
				{
					break;
				}
				Hashtable hashtable = new Hashtable();
				foreach (string key2 in Enumerable.Where<string>(Enumerable.Where<string>(Enumerable.Select<object, string>(Enumerable.ToList<object>(player2.CustomProperties.Keys), delegate(object keyObj)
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
					player2.SetCustomProperties(hashtable, null, null);
				}
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001DA10 File Offset: 0x0001BC10
		public static void BypassModCheckersOnTouch()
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
				foreach (Player player2 in Enumerable.Where<Player>(Enumerable.Select<VRRig, Player>(list, (VRRig rig) => rig.GetPhotonPlayer()), (Player player) => player != null))
				{
					if (player2.CustomProperties == null || player2.CustomProperties.Count == 0)
					{
						break;
					}
					Hashtable hashtable = new Hashtable();
					foreach (string key2 in Enumerable.Where<string>(Enumerable.Where<string>(Enumerable.Select<object, string>(Enumerable.ToList<object>(player2.CustomProperties.Keys), delegate(object keyObj)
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
						player2.SetCustomProperties(hashtable, null, null);
					}
				}
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0001DC30 File Offset: 0x0001BE30
		public static void BreakModCheckersGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Detected.customPropertyDelay)
					{
						Detected.customPropertyDelay = Time.time + 0.25f;
						Hashtable hashtable = new Hashtable();
						foreach (string key in Visuals.modDictionary.Keys)
						{
							hashtable[key] = true;
						}
						componentInParent.GetPhotonPlayer().SetCustomProperties(hashtable, null, null);
					}
				}
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0001DD0C File Offset: 0x0001BF0C
		public static void BreakModCheckersAll()
		{
			Hashtable hashtable = new Hashtable();
			foreach (string key in Visuals.modDictionary.Keys)
			{
				hashtable[key] = true;
			}
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				playerList[i].SetCustomProperties(hashtable, null, null);
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001DD94 File Offset: 0x0001BF94
		public static void BreakModCheckersAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
					Hashtable hashtable = new Hashtable();
					foreach (string key in Visuals.modDictionary.Keys)
					{
						hashtable[key] = true;
					}
					rig.GetPhotonPlayer().SetCustomProperties(hashtable, null, null);
				}
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0001DED0 File Offset: 0x0001C0D0
		public static void BreakModCheckersOnTouch()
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
					Hashtable hashtable = new Hashtable();
					foreach (string key in Visuals.modDictionary.Keys)
					{
						hashtable[key] = true;
					}
					rig.GetPhotonPlayer().SetCustomProperties(hashtable, null, null);
				}
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0001DFF8 File Offset: 0x0001C1F8
		public static void GamemodeIncludeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Detected.customPropertyDelay)
					{
						Detected.customPropertyDelay = Time.time + 0.25f;
						Hashtable propertiesToSet = new Hashtable
						{
							{
								"didTutorial",
								true
							}
						};
						componentInParent.GetPhotonPlayer().SetCustomProperties(propertiesToSet, null, null);
					}
				}
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001E08C File Offset: 0x0001C28C
		public static void GamemodeIncludeAll()
		{
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				Hashtable propertiesToSet = new Hashtable
				{
					{
						"didTutorial",
						true
					}
				};
				player.SetCustomProperties(propertiesToSet, null, null);
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0001E0D0 File Offset: 0x0001C2D0
		public static void GamemodeIncludeAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
					Hashtable propertiesToSet = new Hashtable
					{
						{
							"didTutorial",
							true
						}
					};
					rig.GetPhotonPlayer().SetCustomProperties(propertiesToSet, null, null);
				}
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001E1C8 File Offset: 0x0001C3C8
		public static void GamemodeIncludeOnTouch()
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
					Hashtable propertiesToSet = new Hashtable
					{
						{
							"didTutorial",
							true
						}
					};
					rig.GetPhotonPlayer().SetCustomProperties(propertiesToSet, null, null);
				}
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001E2A8 File Offset: 0x0001C4A8
		public static void GamemodeExcludeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && Time.time > Detected.customPropertyDelay)
					{
						Detected.customPropertyDelay = Time.time + 0.25f;
						Hashtable propertiesToSet = new Hashtable
						{
							{
								"didTutorial",
								false
							}
						};
						componentInParent.GetPhotonPlayer().SetCustomProperties(propertiesToSet, null, null);
					}
				}
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001E33C File Offset: 0x0001C53C
		public static void GamemodeExcludeAll()
		{
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				Hashtable propertiesToSet = new Hashtable
				{
					{
						"didTutorial",
						false
					}
				};
				player.SetCustomProperties(propertiesToSet, null, null);
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0001E380 File Offset: 0x0001C580
		public static void GamemodeExcludeAura()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.Distance(VRRig.LocalRig) < 4f && !vrrig.IsLocal(true))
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
					Hashtable propertiesToSet = new Hashtable
					{
						{
							"didTutorial",
							false
						}
					};
					rig.GetPhotonPlayer().SetCustomProperties(propertiesToSet, null, null);
				}
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0001E478 File Offset: 0x0001C678
		public static void GamemodeExcludeOnTouch()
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
					Hashtable propertiesToSet = new Hashtable
					{
						{
							"didTutorial",
							false
						}
					};
					rig.GetPhotonPlayer().SetCustomProperties(propertiesToSet, null, null);
				}
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0001E558 File Offset: 0x0001C758
		public static void BreakGamemode(bool breaking)
		{
			Hashtable propertiesToSet = new Hashtable
			{
				{
					"didTutorial",
					!breaking
				}
			};
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				playerList[i].SetCustomProperties(propertiesToSet, null, null);
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0001E5A0 File Offset: 0x0001C7A0
		public static void BreakNetworkTriggers()
		{
			string str = Buttons.GetIndex("Switch to Modded Gamemode").enabled ? (GorillaComputer.instance.currentQueue + "MODDED_") : GorillaComputer.instance.currentQueue;
			Hashtable propertiesToSet = new Hashtable
			{
				{
					"gameMode",
					string.Join("", GorillaComputer.instance.allowedMapsToJoin) + str + GorillaComputer.instance.currentGameMode.Value
				}
			};
			PhotonNetwork.CurrentRoom.SetCustomProperties(propertiesToSet, null, null);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0001E630 File Offset: 0x0001C830
		public static void KickNetworkTriggers()
		{
			if (NetworkSystem.Instance.SessionIsPrivate)
			{
				Overpowered.SetRoomStatus(false);
			}
			Hashtable propertiesToSet = new Hashtable
			{
				{
					"gameMode",
					string.Empty
				}
			};
			PhotonNetwork.CurrentRoom.SetCustomProperties(propertiesToSet, null, null);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0001E673 File Offset: 0x0001C873
		public static void SpazGamemode()
		{
			if (Time.time > Detected.spazGamemodeDelay)
			{
				Detected.ChangeGamemode((GameModeType)Random.Range(0, 13));
				Detected.spazGamemodeDelay = Time.time + 0.1f;
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001E6A0 File Offset: 0x0001C8A0
		public static void ChangeGamemode(GameModeType gamemode)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			NetworkSystem.Instance.NetDestroy(GameMode.activeNetworkHandler.NetView.gameObject);
			Hashtable propertiesToSet = new Hashtable
			{
				{
					"gameMode",
					new GameModeString
					{
						zone = PhotonNetworkController.Instance.currentJoinTrigger.networkZone,
						queue = (Detected.moddedGamemode ? (GorillaComputer.instance.currentQueue + "MODDED_") : GorillaComputer.instance.currentQueue),
						gameType = gamemode.ToString()
					}.ToString()
				}
			};
			PhotonNetwork.CurrentRoom.SetCustomProperties(propertiesToSet, null, null);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0001E758 File Offset: 0x0001C958
		public static void BanSelf()
		{
			for (int i = 0; i > 2; i++)
			{
				GorillaServer.Instance.CheckForBadName(new CheckForBadNameRequest
				{
					name = GorillaComputer.instance.anywhereTwoWeek[Random.Range(0, GorillaComputer.instance.anywhereTwoWeek.Length)],
					forRoom = true,
					forTroop = false
				}, null, null);
			}
		}

		// Token: 0x040001CB RID: 459
		public static Dictionary<VRRig, int> viewIdArchive = new Dictionary<VRRig, int>();

		// Token: 0x040001CC RID: 460
		private static readonly Dictionary<GorillaPlayerScoreboardLine, VRRig> linerig = new Dictionary<GorillaPlayerScoreboardLine, VRRig>();

		// Token: 0x040001CD RID: 461
		public static float muteDelay;

		// Token: 0x040001CE RID: 462
		public static string name = "SERALYTHREBORN";

		// Token: 0x040001CF RID: 463
		private static float customPropertyDelay;

		// Token: 0x040001D0 RID: 464
		private static float spazGamemodeDelay;

		// Token: 0x040001D1 RID: 465
		public static bool moddedGamemode;
	}
}
