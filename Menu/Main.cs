using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaLocomotion;
using GorillaNetworking;
using GorillaTag;
using GorillaTag.CosmeticSystem;
using GorillaTagScripts;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Classes.Mods;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Mods;
using SeralythReborn.Patches;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.XR;
using Valve.VR;

namespace SeralythReborn.Menu
{
	// Token: 0x020000B9 RID: 185
	[HarmonyPatch(typeof(GTPlayer), "LateUpdate")]
	public class Main : MonoBehaviour
	{
		// Token: 0x06000A75 RID: 2677 RVA: 0x00091F90 File Offset: 0x00090190
		public static void OnLaunch()
		{
			NetworkedAssets.EnsureListener();
			if (CoroutineManager.instance == null)
			{
				LogManager.LogError("CoroutineManager instance is null on menu launch. Features may not function properly.");
			}
			if (NotificationManager.Instance == null)
			{
				LogManager.LogError("CoroutineManager instance is null on menu launch. Features may not function properly.");
			}
			Main.timeMenuStarted = Time.time;
			Main.IsSteam = PlayFabAuthenticator.instance.platform;
			Main.InitializeFonts();
			Main.activeFont = Main.AgencyFB;
			if (!Bootstrapper.FirstLaunch)
			{
				Main.acceptedDonations = File.Exists("SeralythReborn/SeralythReborn_HideDonationButton.txt");
			}
			NetworkSystem instance = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onJoinedRoomEvent = instance.OnJoinedRoomEvent;
			Action right;
			if ((right = Main.<>O.<0>__OnJoinRoom) == null)
			{
				right = (Main.<>O.<0>__OnJoinRoom = new Action(Main.OnJoinRoom));
			}
			instance.OnJoinedRoomEvent = onJoinedRoomEvent + right;
			NetworkSystem instance2 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onReturnedToSinglePlayer = instance2.OnReturnedToSinglePlayer;
			Action right2;
			if ((right2 = Main.<>O.<1>__OnLeaveRoom) == null)
			{
				right2 = (Main.<>O.<1>__OnLeaveRoom = new Action(Main.OnLeaveRoom));
			}
			instance2.OnReturnedToSinglePlayer = onReturnedToSinglePlayer + right2;
			NetworkSystem instance3 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor<NetPlayer>, Action<NetPlayer>> onMasterClientSwitchedEvent = instance3.OnMasterClientSwitchedEvent;
			Action<NetPlayer> right3;
			if ((right3 = Main.<>O.<2>__OnMasterClientSwitch) == null)
			{
				right3 = (Main.<>O.<2>__OnMasterClientSwitch = new Action<NetPlayer>(Main.OnMasterClientSwitch));
			}
			instance3.OnMasterClientSwitchedEvent = onMasterClientSwitchedEvent + right3;
			NetworkSystem instance4 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor<NetPlayer>, Action<NetPlayer>> onPlayerJoined = instance4.OnPlayerJoined;
			Action<NetPlayer> right4;
			if ((right4 = Main.<>O.<3>__OnPlayerJoin) == null)
			{
				right4 = (Main.<>O.<3>__OnPlayerJoin = new Action<NetPlayer>(Main.OnPlayerJoin));
			}
			instance4.OnPlayerJoined = onPlayerJoined + right4;
			NetworkSystem instance5 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor<NetPlayer>, Action<NetPlayer>> onPlayerLeft = instance5.OnPlayerLeft;
			Action<NetPlayer> right5;
			if ((right5 = Main.<>O.<4>__OnPlayerLeave) == null)
			{
				right5 = (Main.<>O.<4>__OnPlayerLeave = new Action<NetPlayer>(Main.OnPlayerLeave));
			}
			instance5.OnPlayerLeft = onPlayerLeft + right5;
			Action value;
			if ((value = Main.<>O.<5>__OnSerialize) == null)
			{
				value = (Main.<>O.<5>__OnSerialize = new Action(Main.OnSerialize));
			}
			SerializePatch.OnSerialize += value;
			Action<VRRig> value2;
			if ((value2 = Main.<>O.<6>__OnPlayerSerialize) == null)
			{
				value2 = (Main.<>O.<6>__OnPlayerSerialize = new Action<VRRig>(Main.OnPlayerSerialize));
			}
			PlayerSerializePatch.OnPlayerSerialize += value2;
			for (int i = 0; i < 2; i++)
			{
				Visuals.InstantiateWatch();
			}
			GameObject @object = Main.GetObject("Environment Objects/LocalObjects_Prefab/ForestToCave/C_Crystal_Chunk");
			Material crystalMaterial;
			if (@object == null)
			{
				crystalMaterial = null;
			}
			else
			{
				Renderer component = @object.GetComponent<Renderer>();
				crystalMaterial = ((component != null) ? component.material : null);
			}
			Main.CrystalMaterial = crystalMaterial;
			Main.TryOnRoom = Main.GetObject("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/Cosmetics Room Triggers/TryOnRoom");
			int j = Main.fullModAmount.GetValueOrDefault();
			if (Main.fullModAmount == null)
			{
				j = Enumerable.ToArray<ButtonInfo>(Enumerable.SelectMany<ButtonInfo[], ButtonInfo>(Buttons.buttons, (ButtonInfo[] list) => list)).Length;
				Main.fullModAmount = new int?(j);
			}
			GameObject gameObject = Console.LoadConsoleImmediately();
			if (ServerData.ServerDataEnabled)
			{
				gameObject.AddComponent<FriendManager>();
				gameObject.AddComponent<PatreonManager>();
			}
			gameObject.AddComponent<BadgeManager>();
			try
			{
				string path = "SeralythReborn/AllButtons.txt";
				string[] array = Enumerable.ToArray<string>(Enumerable.Select<ButtonInfo, string>(Enumerable.SelectMany<ButtonInfo[], ButtonInfo>(Buttons.buttons, (ButtonInfo[] list) => list), (ButtonInfo button) => button.buttonText));
				if (File.Exists(path))
				{
					string[] array2 = File.ReadAllText(path).Split("\n", StringSplitOptions.None);
					foreach (string text in array)
					{
						if (!Enumerable.Contains<string>(array2, text))
						{
							ButtonInfo index = Buttons.GetIndex(text);
							string str = index.overlapText ?? index.buttonText;
							ButtonInfo buttonInfo = index;
							if (buttonInfo.overlapText == null)
							{
								buttonInfo.overlapText = str + " <color=grey>[</color><color=green>New</color><color=grey>]</color>";
							}
						}
					}
				}
				File.WriteAllText(path, string.Join("\n", array));
			}
			catch
			{
			}
			try
			{
				PluginManager.LoadPlugins();
			}
			catch (Exception ex)
			{
				LogManager.LogError("Error with PluginManager.LoadPlugins() at " + ex.StackTrace + ": " + ex.Message);
			}
			try
			{
				Sound.LoadSoundboard(false);
			}
			catch (Exception ex2)
			{
				LogManager.LogError("Error with Sound.LoadSoundboard() at " + ex2.StackTrace + ": " + ex2.Message);
			}
			try
			{
				Movement.LoadMacros();
			}
			catch (Exception ex3)
			{
				LogManager.LogError("Error with Movement.LoadMacros() at " + ex3.StackTrace + ": " + ex3.Message);
			}
			Main.loadPreferencesTime = Time.time;
			try
			{
				Settings.LoadPreferences();
			}
			catch (Exception ex4)
			{
				LogManager.LogError("Error with Settings.LoadPreferences() at " + ex4.StackTrace + ": " + ex4.Message);
				CoroutineManager.instance.StartCoroutine(Main.DelayLoadPreferences());
			}
			try
			{
				Settings.LoadPCControls();
			}
			catch (Exception ex5)
			{
				LogManager.LogError("Error with Settings.LoadPCControls() at " + ex5.StackTrace + ": " + ex5.Message);
			}
			if (new DirectoryInfo(Path.Combine(FileUtilities.GetGamePath(), "SeralythReborn.Resources.Client")).CreationTime >= DateTime.Now.AddYears(1))
			{
				AchievementManager.UnlockAchievement(new AchievementManager.Achievement
				{
					name = "Veteran",
					description = "Use the menu for over a year.",
					icon = "Images/Achievements/veteran.png"
				});
			}
			if (PatchHandler.PatchErrors > 0)
			{
				if (PatchHandler.CriticalPatchFailed)
				{
					string text2 = "A critical patch has failed, and you have been blocked from joining rooms for safety reasons. Please report this as an issue to the GitHub repository.";
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> " + text2, 10000, true);
					GorillaComputer.instance.GeneralFailureMessage(text2);
					if (NetworkSystem.Instance.InRoom)
					{
						NetworkSystem.Instance.ReturnToSinglePlayer();
						return;
					}
				}
				else
				{
					NotificationManager.SendNotification(string.Format("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> {0} patch{1} failed to initialize. Please report this as an issue to the GitHub repository.", PatchHandler.PatchErrors, (PatchHandler.PatchErrors > 1) ? "es" : ""), 10000, true);
				}
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00092524 File Offset: 0x00090724
		public static void Prefix()
		{
			if (!Main.isAdmin)
			{
				Player localPlayer = PhotonNetwork.LocalPlayer;
				if (!string.IsNullOrEmpty((localPlayer != null) ? localPlayer.UserId : null) && ServerData.Administrators.ContainsKey(PhotonNetwork.LocalPlayer.UserId))
				{
					Main.SetupAdminPanel(PhotonNetwork.LocalPlayer.NickName);
				}
			}
			StealthManager.Tick();
			try
			{
				Main.rightPrimary = (ControllerInputPoller.instance.rightControllerPrimaryButton || UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.RightPrimaryButton]));
				Main.rightSecondary = (ControllerInputPoller.instance.rightControllerSecondaryButton || UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.RightSecondaryButton]));
				Main.leftPrimary = (ControllerInputPoller.instance.leftControllerPrimaryButton || UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.LeftPrimaryButton]));
				Main.leftSecondary = (ControllerInputPoller.instance.leftControllerSecondaryButton || UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.LeftSecondaryButton]));
				Main.leftGrab = (ControllerInputPoller.instance.leftGrab || UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.LeftGrip]));
				Main.rightGrab = (ControllerInputPoller.instance.rightGrab || UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.RightGrip]));
				Main.leftTrigger = ControllerInputPoller.TriggerFloat(XRNode.LeftHand);
				Main.rightTrigger = ControllerInputPoller.TriggerFloat(XRNode.RightHand);
				Main.leftTriggerPressed = (Main.leftTrigger >= 0.5f);
				Main.rightTriggerPressed = (Main.rightTrigger >= 0.5f);
				if (UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.LeftTrigger]))
				{
					Main.leftTrigger = 1f;
				}
				if (UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.RightTrigger]))
				{
					Main.rightTrigger = 1f;
				}
				if (Main.IsSteam)
				{
					Main.leftJoystick = SteamVR_Actions.gorillaTag_LeftJoystick2DAxis.GetAxis(1);
					Main.rightJoystick = SteamVR_Actions.gorillaTag_RightJoystick2DAxis.GetAxis(2);
					Main.leftJoystickClick = SteamVR_Actions.gorillaTag_LeftJoystickClick.GetState(1);
					Main.rightJoystickClick = SteamVR_Actions.gorillaTag_RightJoystickClick.GetState(2);
				}
				else
				{
					ControllerInputPoller.instance.leftControllerDevice.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out Main.leftJoystick);
					ControllerInputPoller.instance.rightControllerDevice.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out Main.rightJoystick);
					ControllerInputPoller.instance.leftControllerDevice.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxisClick, out Main.leftJoystickClick);
					ControllerInputPoller.instance.rightControllerDevice.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxisClick, out Main.rightJoystickClick);
				}
				bool flag = UnityInput.GetKey(Key.UpArrow) || UnityInput.GetKey(Key.DownArrow) || UnityInput.GetKey(Key.LeftArrow) || UnityInput.GetKey(Key.RightArrow);
				bool key = UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.LeftOverride]);
				if (flag)
				{
					Vector2 vector = new Vector2((UnityInput.GetKey(Key.RightArrow) ? 1f : 0f) + (UnityInput.GetKey(Key.LeftArrow) ? -1f : 0f), (UnityInput.GetKey(Key.UpArrow) ? 1f : 0f) + (UnityInput.GetKey(Key.DownArrow) ? -1f : 0f));
					if (key)
					{
						Main.rightJoystick = vector;
					}
					else
					{
						Main.leftJoystick = vector;
					}
				}
				if (UnityInput.GetKey(Settings.pcBindings[Settings.ControllerBinding.JoystickClick]))
				{
					if (key)
					{
						Main.rightJoystickClick = true;
					}
					else
					{
						Main.leftJoystickClick = true;
					}
				}
				if (Main.adaptiveButtons)
				{
					ControllerUtilities.ControllerType controllerType = ControllerUtilities.GetLeftControllerType();
					if (controllerType != ControllerUtilities.ControllerType.ValveIndex)
					{
						if (controllerType == ControllerUtilities.ControllerType.VIVE)
						{
							Main.leftPrimary = Main.leftJoystickClick;
						}
					}
					else
					{
						Main.leftGrab = (ControllerInputPoller.instance.leftControllerGripFloat > 0.75f);
					}
					controllerType = ControllerUtilities.GetRightControllerType();
					if (controllerType != ControllerUtilities.ControllerType.ValveIndex)
					{
						if (controllerType == ControllerUtilities.ControllerType.VIVE)
						{
							Main.rightPrimary = Main.rightJoystickClick;
						}
					}
					else
					{
						Main.rightGrab = (ControllerInputPoller.instance.rightControllerGripFloat > 0.75f);
					}
				}
				Main.shouldBePC = !XRSettings.isDeviceActive;
			}
			catch
			{
			}
			try
			{
				if (!Main.HasLoaded)
				{
					Main.HasLoaded = true;
					Main.OnLaunch();
				}
				bool flag2 = UnityInput.GetKey(Key.Q) || (Main.inTextInput && Main.isKeyboardPc);
				bool flag3 = Main.rightHand ? Main.<Prefix>g__GetRightInput|1_1(Main.menuButtonIndex) : Main.<Prefix>g__GetLeftInput|1_0(Main.menuButtonIndex);
				if (Main.oneHand)
				{
					flag3 = (Main.rightHand ? Main.<Prefix>g__GetLeftInput|1_0(Main.menuButtonIndex) : Main.<Prefix>g__GetRightInput|1_1(Main.menuButtonIndex));
				}
				if (Main.bothHands)
				{
					flag3 = (Main.<Prefix>g__GetRightInput|1_1(Main.menuButtonIndex) || Main.<Prefix>g__GetLeftInput|1_0(Main.menuButtonIndex));
					if (flag3)
					{
						Main.openedwithright = Main.<Prefix>g__GetRightInput|1_1(Main.menuButtonIndex);
					}
				}
				if (!XRSettings.isDeviceActive)
				{
					flag3 = false;
				}
				if (Main.wristMenu)
				{
					bool flag4 = Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 0.1f, ControllerUtilities.GetTrueRightHand().Item1) < 0.1f;
					if (Main.rightHand)
					{
						flag4 = (Vector3.Distance(ControllerUtilities.GetTrueLeftHand().Item1, GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 0.1f) < 0.1f);
					}
					if (flag4 && !Main.lastChecker)
					{
						Main.wristOpen = !Main.wristOpen;
					}
					Main.lastChecker = flag4;
					flag3 = Main.wristOpen;
				}
				if (Main.joystickMenu)
				{
					bool flag5 = Main.rightJoystickClick;
					if (flag5 && !Main.lastChecker)
					{
						Main.joystickOpen = !Main.joystickOpen;
						Main.joystickDelay = Time.time + 0.2f;
					}
					Main.lastChecker = flag5;
					flag3 = Main.joystickOpen;
				}
				else
				{
					Main.joystickButtonSelected = 0;
				}
				if (Main.physicalMenu)
				{
					if (flag3)
					{
						Main.physicalOpenPosition = Vector3.zero;
					}
					flag3 = true;
				}
				if (Main.toggleButton)
				{
					if ((flag3 || flag2) && !Main.toggleButtonHeld)
					{
						Main.toggleButtonActive = !Main.toggleButtonActive;
						Main.keyboardWithToggleButton = flag2;
					}
					Main.toggleButtonHeld = (flag3 || flag2);
					flag3 = Main.toggleButtonActive;
					flag2 = (Main.toggleButtonActive && Main.keyboardWithToggleButton);
				}
				flag3 = (flag3 || flag2);
				flag3 |= Main.inTextInput;
				flag3 &= !Main.Lockdown;
				if (Main.watchMenu)
				{
					flag3 = flag2;
				}
				if (Main.barkMenu)
				{
					flag3 = (flag2 || Main.barkMenuOpen);
				}
				Main.isMenuButtonHeld = flag3;
				if (flag3)
				{
					if (Main.menu == null)
					{
						Main.OpenMenu();
					}
				}
				else if (Main.menu != null)
				{
					Main.CloseMenu();
				}
				if (flag3 && Main.menu != null)
				{
					Main.RecenterMenu();
				}
				try
				{
					if (Main.TPC == null)
					{
						try
						{
							Main.TPC = Main.GetObject("Player Objects/Third Person Camera/Shoulder Camera").GetComponent<Camera>();
						}
						catch
						{
							Main.TPC = Main.GetObject("Shoulder Camera").GetComponent<Camera>();
						}
					}
				}
				catch
				{
				}
				if (Main.fpsCountAverage)
				{
					Main.fpsAverageNumber *= 99f;
					Main.fpsAverageNumber += 1f / Time.unscaledDeltaTime;
					Main.fpsAverageNumber /= 100f;
				}
				else
				{
					Main.fpsAverageNumber = 1f / Time.unscaledDeltaTime;
				}
				if (Time.time > Main.fpsAvgTime || !Main.fpsCountTimed)
				{
					Main.lastDeltaTime = Mathf.Ceil(Main.fpsAverageNumber);
					Main.fpsAvgTime = Time.time + 1f;
				}
				if (Main.fpsCount != null)
				{
					string text = Main.ftCount ? string.Format("FT: {0} ms", Mathf.Floor(1f / Main.lastDeltaTime * 10000f) / 10f) : string.Format("FPS: {0}", Main.lastDeltaTime);
					if (Main.hidetitle && !Main.noPageNumber)
					{
						text += "      ";
					}
					if (Main.disableFpsCounter)
					{
						text = "";
					}
					if (Main.hidetitle && !Main.noPageNumber)
					{
						string str = text;
						string str2 = "Page ";
						int i = Main.pageNumber + 1;
						text = str + str2 + i.ToString();
					}
					Main.fpsCount.text = Main.FollowMenuSettings(text, false, false);
				}
				if (Main.potatoTime != null)
				{
					if (1f / Time.unscaledDeltaTime < 15f)
					{
						Main.potatoTime += Time.unscaledDeltaTime;
						float? num = Main.potatoTime;
						float num2 = 60f;
						if (num.GetValueOrDefault() > num2 & num != null)
						{
							Main.potatoTime = null;
							AchievementManager.UnlockAchievement(new AchievementManager.Achievement
							{
								name = "Potato",
								description = "Have 15 FPS for over a minute.",
								icon = "Images/Achievements/potato.png"
							});
						}
					}
					else
					{
						Main.potatoTime = new float?(0f);
					}
				}
				if (Main.adminTime != null && NetworkSystem.Instance.InRoom)
				{
					if (Enumerable.Any<Player>(PhotonNetwork.PlayerListOthers, (Player player) => ServerData.Administrators.ContainsKey(player.UserId) && !Console.excludedCones.Contains(player)))
					{
						Main.adminTime += Time.unscaledDeltaTime;
						float? num = Main.adminTime;
						float num2 = 10f;
						if (num.GetValueOrDefault() > num2 & num != null)
						{
							Main.adminTime = null;
							AchievementManager.UnlockAchievement(new AchievementManager.Achievement
							{
								name = "EEEEKK!",
								description = "Be in the same room as a Console administrator.",
								icon = "Images/Achievements/eeeekk.png"
							});
						}
					}
					else
					{
						Main.adminTime = new float?(0f);
					}
				}
				if (Main.watermarkImage != null)
				{
					Main.watermarkImage.GetComponent<RectTransform>().localRotation = Quaternion.Euler(new Vector3(0f, 90f, 90f - (Main.rockWatermark ? (Mathf.Sin(Time.time * 2f) * 10f) : 0f)));
				}
				if (Main.animatedTitle && Main.title != null)
				{
					string text2 = Main.doCustomName ? Main.NoRichtextTags(Main.customMenuName, "") : "Seralyth Reborn";
					int num3 = (int)Mathf.PingPong(Time.time / 0.25f, (float)(text2.Length + 1));
					Main.title.text = ((num3 > 0) ? text2.Substring(0, num3) : "");
				}
				if (Main.gradientTitle && Main.title != null)
				{
					Main.title.text = Main.RichtextGradient(Main.NoRichtextTags(Main.title.text, ""), new GradientColorKey[]
					{
						new GradientColorKey(Main.BrightenColor(Main.buttonColors[0].GetColor(0), 0.5f), 0f),
						new GradientColorKey(Main.BrightenColor(Main.buttonColors[0].GetColor(0), 0.95f), 0.5f),
						new GradientColorKey(Main.BrightenColor(Main.buttonColors[0].GetColor(0), 0.5f), 1f)
					});
				}
				if (Main.keyboardInputObject != null)
				{
					Main.keyboardInputObject.text = Main.FollowMenuSettings(Main.keyboardInput, false, false) + ((Time.frameCount / 45 % 2 == 0) ? "|" : " ");
				}
				Main.Watches.ForEach(delegate(Main.WatchInfo watch)
				{
					watch.Update();
				});
				if (CosmeticsV2Spawner_Dirty.isPrepared && Projectiles._cachedProjectileEntries == null)
				{
					Projectiles.BuildProjectileCache(null);
				}
				if (Main.disorganized && Buttons.CurrentCategoryName != "Main")
				{
					Buttons.CurrentCategoryName = "Main";
					Main.ReloadMenu();
				}
				if (Main.longmenu && Main.pageNumber != 0)
				{
					Main.pageNumber = 0;
					Main.ReloadMenu();
				}
				if (Main.physicalMenu && Main.menu != null)
				{
					try
					{
						if (Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, Main.menu.transform.position) < 1.5f)
						{
							if (Main.reference == null)
							{
								Main.CreateReference(null);
							}
						}
						else if (Main.reference != null)
						{
							Object.Destroy(Main.reference);
							Main.reference = null;
						}
					}
					catch
					{
					}
				}
				if (Main.themeType == 61)
				{
					if (Main.menu != null)
					{
						Main.badAppleTime += Time.deltaTime;
						Main.badAppleTime %= 203f;
					}
					if (Main.videoPlayer != null)
					{
						if (Main.videoPlayer.isPlaying && Main.menu == null)
						{
							Main.videoPlayer.Stop();
						}
						if (!Main.videoPlayer.isPlaying && Main.menu != null)
						{
							Main.videoPlayer.Play();
						}
					}
				}
				else if (Main.videoPlayer != null)
				{
					Object.Destroy(Main.videoPlayer.gameObject);
					Main.videoPlayer = null;
				}
				try
				{
					if (Main.GunSounds)
					{
						if (Main.GunSpawned)
						{
							if (!Main.lastGunSpawned)
							{
								AudioSource audioSource = Main.SwapGunHand ? VRRig.LocalRig.leftHandPlayer : VRRig.LocalRig.rightHandPlayer;
								audioSource.volume = (float)Main.buttonClickVolume / 10f;
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Guns/grip-press.ogg", "Audio/Guns/grip-press.ogg", delegate(AudioClip clip)
								{
									audioSource.PlayOneShot(clip);
								});
							}
							if (Main.GetGunInput(true) && (!Main.lastGunTrigger || (Main.handAudioManager != null && !Main.handAudioManager.GetComponent<AudioSource>().isPlaying)))
							{
								AudioSource audioSource = Main.SwapGunHand ? VRRig.LocalRig.leftHandPlayer : VRRig.LocalRig.rightHandPlayer;
								audioSource.volume = (float)Main.buttonClickVolume / 10f;
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Guns/trigger-press.ogg", "Audio/Guns/trigger-press.ogg", delegate(AudioClip clip)
								{
									audioSource.PlayOneShot(clip);
								});
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Guns/trigger-hold.ogg", "Audio/Guns/trigger-hold.ogg", delegate(AudioClip clip)
								{
									Main.PlayHandAudio(clip, (float)Main.buttonClickVolume / 10f, Main.SwapGunHand);
								});
							}
							if (!Main.GetGunInput(true) && Main.lastGunTrigger)
							{
								AudioSource audioSource = Main.SwapGunHand ? VRRig.LocalRig.leftHandPlayer : VRRig.LocalRig.rightHandPlayer;
								audioSource.volume = (float)Main.buttonClickVolume / 10f;
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Guns/trigger-release.ogg", "Audio/Guns/trigger-release.ogg", delegate(AudioClip clip)
								{
									audioSource.PlayOneShot(clip);
								});
								GameObject gameObject = Main.handAudioManager;
								if (gameObject != null)
								{
									gameObject.GetComponent<AudioSource>().Stop();
								}
							}
						}
						else
						{
							if (Main.lastGunSpawned)
							{
								AudioSource audioSource = Main.SwapGunHand ? VRRig.LocalRig.leftHandPlayer : VRRig.LocalRig.rightHandPlayer;
								audioSource.volume = (float)Main.buttonClickVolume / 10f;
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Guns/grip-release.ogg", "Audio/Guns/grip-release.ogg", delegate(AudioClip clip)
								{
									audioSource.PlayOneShot(clip);
								});
							}
							if (Main.handAudioManager != null && Main.handAudioManager.GetComponent<AudioSource>().isPlaying)
							{
								Main.handAudioManager.GetComponent<AudioSource>().Stop();
								AudioSource audioSource = Main.SwapGunHand ? VRRig.LocalRig.leftHandPlayer : VRRig.LocalRig.rightHandPlayer;
								audioSource.volume = (float)Main.buttonClickVolume / 10f;
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Guns/trigger-release.ogg", "Audio/Guns/trigger-release.ogg", delegate(AudioClip clip)
								{
									audioSource.PlayOneShot(clip);
								});
							}
						}
						Main.lastGunSpawned = Main.GunSpawned;
						Main.lastGunTrigger = Main.GetGunInput(true);
					}
				}
				catch
				{
				}
				try
				{
					if (Main.GunVibrations)
					{
						if (Main.GunSpawned)
						{
							if (!Main.lastGunSpawnedVibration)
							{
								GorillaTagger.Instance.StartVibration(Main.SwapGunHand, GorillaTagger.Instance.tagHapticStrength / 2f, 0.05f);
							}
							if (Main.GetGunInput(true))
							{
								GorillaTagger.Instance.StartVibration(Main.SwapGunHand, GorillaTagger.Instance.tagHapticStrength / 2f, GorillaTagger.Instance.tagHapticDuration / 2f);
							}
						}
						else if (Main.lastGunSpawnedVibration)
						{
							GorillaTagger.Instance.StartVibration(Main.SwapGunHand, GorillaTagger.Instance.tagHapticStrength / 2f, 0.015f);
						}
						Main.lastGunSpawnedVibration = Main.GunSpawned;
					}
				}
				catch
				{
				}
				Main.GunSpawned = false;
				Main.UpdateKeyboard();
				if (Main.annoyingMode && Random.Range(1, 400) == 21)
				{
					VRRig.LocalRig.PlayHandTapLocal(84, true, 0.4f);
					VRRig.LocalRig.PlayHandTapLocal(84, false, 0.4f);
					NotificationManager.SendNotification("<color=grey>[</color><color=#FF00FF>FUN FACT</color><color=grey>]</color> " + Main.facts[Random.Range(0, Main.facts.Length - 1)], -1, true);
				}
				if (NetworkSystem.Instance.InRoom)
				{
					if (Main.partyKickReconnecting)
					{
						Main.partyLastCode = null;
						Main.partyKickReconnecting = false;
						NotificationManager.SendNotification(string.Concat(new string[]
						{
							"<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully ",
							Main.waitForPlayerJoin ? "banned" : "kicked",
							" ",
							Main.amountPartying.ToString(),
							" party member."
						}), -1, true);
						FriendshipGroupDetection.Instance.LeaveParty();
					}
					else if (Main.partyLastCode != null && Time.time > Main.partyTime && (!Main.waitForPlayerJoin || PhotonNetwork.PlayerListOthers.Length != 0))
					{
						if (Buttons.GetIndex("Rejoin on Kick").enabled)
						{
							LogManager.Log("Attempting rejoin");
							NetworkSystem.Instance.ReturnToSinglePlayer();
							Main.partyKickReconnecting = true;
						}
						else
						{
							NotificationManager.SendNotification(string.Concat(new string[]
							{
								"<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully ",
								Main.waitForPlayerJoin ? "banned" : "kicked",
								" ",
								Main.amountPartying.ToString(),
								" party member."
							}), -1, true);
							Main.partyKickReconnecting = false;
							Main.partyLastCode = null;
						}
					}
				}
				else if (Main.partyKickReconnecting && Main.partyLastCode != null && Time.time > Main.partyTime && (!Main.waitForPlayerJoin || PhotonNetwork.PlayerListOthers.Length != 0))
				{
					LogManager.Log("Attempting rejoin");
					PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(Main.partyLastCode, JoinType.Solo);
					Main.partyTime = Time.time + (float)Important.reconnectDelay;
				}
				try
				{
					if (!RecorderPatch.enabled)
					{
						if (Sound.AudioIsPlaying && Time.time > Sound.RecoverTime)
						{
							Sound.StopAllSounds();
						}
					}
					else if (RecorderPatch.enabled)
					{
						bool flag6 = (Enumerable.Any<VoiceManager.Clip>(VoiceManager.Get(1, null).AudioClips) && !Sound.disableLocalSoundboard) || Enumerable.Any<KeyValuePair<string, Action<float[]>>>(VoiceManager.Get(1, null).PostProcessors) || VoiceManager.Get(1, null).Pitch != 1f;
						if (Main.toggleDebugEchoMode != flag6)
						{
							NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = flag6;
							Main.toggleDebugEchoMode = flag6;
						}
					}
				}
				catch
				{
				}
				if (Main.CurrentPrompt != null && Main.CurrentPrompt.IsText && !Main.inTextInput)
				{
					Settings.SpawnKeyboard();
				}
				if (Main.menu != null && (Main.pageButtonType == 3 || Main.pageButtonType == 4))
				{
					bool flag7 = (Main.pageButtonType == 3) ? Main.leftGrab : (Main.leftTrigger > 0.5f);
					bool flag8 = (Main.pageButtonType == 3) ? Main.rightGrab : (Main.rightTrigger > 0.5f);
					if (Time.time > Main.pageButtonChangeDelay)
					{
						if (flag7)
						{
							Main.pageButtonChangeDelay = Time.time + 0.2f;
							if (Main.exclusivePageSounds || (!string.IsNullOrEmpty(SoundManager.DefaultSoundpack) && SoundManager.DefaultSoundpack != "None"))
							{
								SoundManager.Play("Previous", null, null, null, false, false, false, true);
							}
							else
							{
								SoundManager.Play("Button", null, null, null, false, false, false, true);
							}
							Main.Toggle("PreviousPage", false, false);
						}
						if (flag8)
						{
							Main.pageButtonChangeDelay = Time.time + 0.2f;
							if (Main.exclusivePageSounds || (!string.IsNullOrEmpty(SoundManager.DefaultSoundpack) && SoundManager.DefaultSoundpack != "None"))
							{
								SoundManager.Play("Next", null, null, null, false, false, false, true);
							}
							else
							{
								SoundManager.Play("Button", null, null, null, false, false, false, true);
							}
							Main.Toggle("NextPage", false, false);
						}
					}
					if (!flag7 && !flag8)
					{
						Main.pageButtonChangeDelay = -1f;
					}
				}
				if (Main.joystickMenu && Main.joystickOpen)
				{
					Vector2 vector2 = Main.leftJoystick;
					if (Time.time > Main.joystickDelay)
					{
						int num4 = Main.PageSize;
						if (Main.joystickMenuSearching)
						{
							num4++;
						}
						if (vector2.x > 0.5f)
						{
							if (Main.dynamicSounds)
							{
								SoundManager.Play("Next", null, null, null, false, false, false, true);
							}
							Main.Toggle("NextPage", false, false);
							Main.joystickDelay = Time.time + 0.2f;
						}
						if (vector2.x < -0.5f)
						{
							if (Main.dynamicSounds)
							{
								SoundManager.Play("Previous", null, null, null, false, false, false, true);
							}
							Main.Toggle("PreviousPage", false, false);
							Main.joystickDelay = Time.time + 0.2f;
						}
						if (vector2.y > 0.5f)
						{
							if (Main.dynamicSounds)
							{
								SoundManager.Play("Up", null, null, null, false, false, false, true);
							}
							Main.joystickButtonSelected--;
							if (Main.joystickButtonSelected < 0)
							{
								Main.joystickButtonSelected = num4 - 1;
							}
							Main.ReloadMenu();
							Main.joystickDelay = Time.time + 0.2f;
						}
						if (vector2.y < -0.5f)
						{
							if (Main.dynamicSounds)
							{
								SoundManager.Play("Down", null, null, null, false, false, false, true);
							}
							Main.joystickButtonSelected++;
							Main.joystickButtonSelected %= num4;
							Main.ReloadMenu();
							Main.joystickDelay = Time.time + 0.2f;
						}
						if (Main.leftJoystickClick)
						{
							if (Main.dynamicSounds)
							{
								SoundManager.Play("Select", null, null, null, false, false, false, true);
							}
							if (Buttons.GetIndex(Main.joystickSelectedButton).incremental)
							{
								Main.ToggleIncremental(Main.joystickSelectedButton, Main.leftTrigger < 0.5f, true);
							}
							else
							{
								Main.Toggle(Main.joystickSelectedButton, true, false);
							}
							Main.ReloadMenu();
							Main.joystickDelay = Time.time + 0.2f;
						}
					}
				}
				if (Main.barkMenu)
				{
					if (Main.barkMenuOpen)
					{
						if (Main.barkMenuGrabbed == null)
						{
							if (Main.menuBackground != null)
							{
								bool flag9 = Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, Main.menuBackground.transform.position) < 0.4f && Main.leftGrab;
								bool flag10 = Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, Main.menuBackground.transform.position) < 0.4f && Main.rightGrab;
								if (flag9 || flag10)
								{
									Main.barkMenuGrabbed = new bool?(flag9);
									Main.rightHand = flag10;
									if (Main.reference != null)
									{
										Object.Destroy(Main.reference);
										Main.reference = null;
										Main.CreateReference(null);
									}
								}
							}
						}
						else if (!(Main.barkMenuGrabbed.Value ? Main.leftGrab : Main.rightGrab))
						{
							Main.barkMenuGrabbed = null;
							Main.barkMenuOpen = false;
						}
					}
					else
					{
						bool flag11 = Main.<Prefix>g__IsBangingPosition|1_10(ControllerUtilities.GetTrueLeftHand().Item1) || Main.<Prefix>g__IsBangingPosition|1_10(ControllerUtilities.GetTrueRightHand().Item1);
						if (flag11 && !Main.previousBarkBangState)
						{
							if (Time.time > Main.barkBangDelay)
							{
								Main.barkBangCount = 0;
							}
							Main.barkBangDelay = Time.time + 0.5f;
							Main.barkBangCount++;
							if (Main.barkBangCount >= 3)
							{
								Main.barkMenuOpen = true;
							}
						}
						Main.previousBarkBangState = flag11;
					}
				}
				if (Main.pageScrolling)
				{
					bool flag12 = false;
					if (Main.pageNumber != 0)
					{
						Main.pageNumber = 0;
						flag12 = true;
					}
					Vector2 vector3 = Main.rightHand ? Main.leftJoystick : Main.rightJoystick;
					if (Time.time > Main.scrollDelay)
					{
						if (vector3.y > 0.5f)
						{
							Main.pageOffset = Mathf.Clamp(Main.pageOffset - 1, 0, Main.DisplayedItemCount - Main.PageSize);
							flag12 = true;
							Main.scrollDelay = Time.time + 0.1f;
						}
						if (vector3.y < -0.5f)
						{
							Main.pageOffset = Mathf.Clamp(Main.pageOffset + 1, 0, Main.DisplayedItemCount - Main.PageSize);
							flag12 = true;
							Main.scrollDelay = Time.time + 0.1f;
						}
					}
					if (flag12)
					{
						Main.ReloadMenu();
					}
				}
				try
				{
					if (Main.watchMenu)
					{
						ButtonInfo[] array = Buttons.buttons[Buttons.CurrentCategoryIndex];
						if (Buttons.CurrentCategoryName == "Favorite Mods")
						{
							array = Main.StringsToInfos(Main.favorites.ToArray());
						}
						if (Buttons.CurrentCategoryName == "Enabled Mods")
						{
							List<ButtonInfo> list = new List<ButtonInfo>();
							int categoryIndex = 0;
							Func<ButtonInfo, bool> <>9__12;
							foreach (ButtonInfo[] array2 in Buttons.buttons)
							{
								List<ButtonInfo> list2 = list;
								IEnumerable<ButtonInfo> enumerable = array2;
								Func<ButtonInfo, bool> func;
								if ((func = <>9__12) == null)
								{
									func = (<>9__12 = ((ButtonInfo v) => v.enabled && (!Main.hideSettings || !Buttons.categoryNames[categoryIndex].Contains("Settings")) && (!Main.hideMacros || !Buttons.categoryNames[categoryIndex].Contains("Macro"))));
								}
								list2.AddRange(Enumerable.Where<ButtonInfo>(enumerable, func));
								int j = categoryIndex;
								categoryIndex = j + 1;
							}
							list = Enumerable.ToList<ButtonInfo>(Enumerable.OrderBy<ButtonInfo, string>(list, (ButtonInfo v) => v.overlapText ?? v.buttonText));
							list.Insert(0, Buttons.GetIndex("Exit Enabled Mods"));
							array = list.ToArray();
						}
						TMP_Text text3 = Main.Watches[0].text;
						string text4 = array[Main.watchMenuIndex].buttonText;
						if (array[Main.watchMenuIndex].overlapText != null)
						{
							text4 = array[Main.watchMenuIndex].overlapText;
						}
						text4 += string.Format("\n<color=grey>[{0}/{1}]\n{2:hh:mm tt}</color>", Main.watchMenuIndex + 1, array.Length, DateTime.Now);
						text4 = Main.FollowMenuSettings(text4, false, false);
						text3.SafeSetText(text4);
						if (Main.watchIndicatorMat == null)
						{
							Main.watchIndicatorMat = new Material(Shader.Find("GorillaTag/UberShader"));
						}
						Main.watchIndicatorMat.color = (array[Main.watchMenuIndex].enabled ? Main.buttonColors[1].GetCurrentColor(0f) : Main.buttonColors[0].GetCurrentColor(0f));
						Main.Watches[0].indicator.material = Main.watchIndicatorMat;
						Vector2 vector4 = Main.rightHand ? Main.rightJoystick : Main.leftJoystick;
						if (Time.time > Main.wristMenuDelay)
						{
							if (vector4.x > 0.5f || (Main.rightHand ? (vector4.y < -0.5f) : (vector4.y > 0.5f)))
							{
								Main.watchMenuIndex++;
								if (Main.watchMenuIndex > array.Length - 1)
								{
									Main.watchMenuIndex = 0;
								}
								Main.wristMenuDelay = Time.time + 0.2f;
							}
							if (vector4.x < -0.5f || (Main.rightHand ? (vector4.y > 0.5f) : (vector4.y < -0.5f)))
							{
								Main.watchMenuIndex--;
								if (Main.watchMenuIndex < 0)
								{
									Main.watchMenuIndex = array.Length - 1;
								}
								Main.wristMenuDelay = Time.time + 0.2f;
							}
							if (Main.rightHand ? Main.rightJoystickClick : Main.leftJoystickClick)
							{
								int currentCategoryIndex = Buttons.CurrentCategoryIndex;
								Main.Toggle(array[Main.watchMenuIndex].buttonText, true, false);
								if (Buttons.CurrentCategoryIndex != currentCategoryIndex)
								{
									Main.watchMenuIndex = 0;
								}
								Main.wristMenuDelay = Time.time + 0.2f;
							}
						}
					}
				}
				catch
				{
				}
				try
				{
					if (!Main.hasLoadedPreferences && Time.time > Main.loadPreferencesTime + 5f)
					{
						Main.loadPreferencesTime = Time.time;
						try
						{
							LogManager.Log("Loading preferences due to load errors");
							Settings.LoadPreferences();
						}
						catch
						{
							LogManager.Log("Could not load preferences");
						}
					}
				}
				catch
				{
				}
				try
				{
					if (Time.time > Main.autoSaveDelay && !Main.Lockdown)
					{
						Main.autoSaveDelay = Time.time + 60f;
						if (Main.backupPreferences)
						{
							if (Main.preferenceBackupCount >= 5)
							{
								File.WriteAllText("SeralythReborn/Backups/" + Main.CurrentTimestamp().Replace(":", ".") + ".json", Preferences.ExportToText());
								Main.preferenceBackupCount = 0;
							}
							Main.preferenceBackupCount++;
						}
					}
				}
				catch
				{
				}
				try
				{
					if (!Main.legacyGhostview && Main.GhostRig == null)
					{
						GameObject gameObject2 = new GameObject("ghostRigHolder");
						gameObject2.SetActive(false);
						Main.GhostRig = Object.Instantiate<VRRig>(VRRig.LocalRig, GTPlayer.Instance.transform.position, GTPlayer.Instance.transform.rotation, gameObject2.transform);
						Main.GhostRig.headBodyOffset = Vector3.zero;
						Main.GhostRig.gameObject.SetActive(false);
						Main.GhostRig.transform.SetParent(VRRig.LocalRig.transform.parent);
						Object.Destroy(gameObject2);
						Main.GhostRig.transform.Find("VR Constraints/LeftArm/Left Arm IK/SlideAudio").gameObject.SetActive(false);
						Main.GhostRig.transform.Find("VR Constraints/RightArm/Right Arm IK/SlideAudio").gameObject.SetActive(false);
						Main.GhostRig.transform.Find("rig/body_pivot/SlideAudio").gameObject.SetActive(false);
						Main.GhostRig.GetComponent<OwnershipGaurd>().enabled = false;
						Visuals.FixRigMaterialESPColors(Main.GhostRig);
						Main.GhostRig.transform.position = Vector3.one * float.MaxValue;
					}
					if (Main.GhostMaterial == null)
					{
						Main.GhostMaterial = new Material(Shader.Find("GUI/Text Shader"));
					}
					if (Main.legacyGhostViewLeft == null)
					{
						Main.legacyGhostViewLeft = GameObject.CreatePrimitive(PrimitiveType.Sphere);
						Object.Destroy(Main.legacyGhostViewLeft.GetComponent<SphereCollider>());
						Main.legacyGhostViewLeft.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
					}
					if (Main.legacyGhostViewRight == null)
					{
						Main.legacyGhostViewRight = GameObject.CreatePrimitive(PrimitiveType.Sphere);
						Object.Destroy(Main.legacyGhostViewRight.GetComponent<SphereCollider>());
						Main.legacyGhostViewRight.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
					}
					if ((!VRRig.LocalRig.enabled || Main.ghostException) && !Main.disableGhostview)
					{
						Color color = Buttons.GetIndex("Swap Ghostview Colors").enabled ? Main.buttonColors[1].GetCurrentColor(0f) : Main.backgroundColor.GetCurrentColor(0f);
						if (Main.legacyGhostview)
						{
							if (Main.GhostRig != null && Main.GhostRig.gameObject.activeSelf)
							{
								Main.GhostRig.gameObject.SetActive(false);
								Main.GhostRig.transform.position = Vector3.one * float.MaxValue;
							}
							Main.legacyGhostViewLeft.SetActive(true);
							Main.legacyGhostViewLeft.transform.position = ControllerUtilities.GetTrueLeftHand().Item1;
							Main.legacyGhostViewLeft.GetComponent<Renderer>().material.color = color;
							Main.legacyGhostViewRight.SetActive(true);
							Main.legacyGhostViewRight.transform.position = ControllerUtilities.GetTrueRightHand().Item1;
							Main.legacyGhostViewRight.GetComponent<Renderer>().material.color = color;
						}
						else
						{
							if (Main.legacyGhostViewLeft != null && Main.legacyGhostViewLeft.activeSelf)
							{
								Main.legacyGhostViewLeft.SetActive(false);
							}
							if (Main.legacyGhostViewRight != null && Main.legacyGhostViewRight.activeSelf)
							{
								Main.legacyGhostViewRight.SetActive(false);
							}
							Main.GhostRig.gameObject.SetActive(true);
							Color color2 = color;
							color2.a = 0.5f;
							Main.GhostMaterial.color = color2;
							Main.GhostRig.mainSkin.material = Main.GhostMaterial;
						}
					}
					else
					{
						if (Main.GhostRig != null)
						{
							Main.GhostRig.gameObject.SetActive(false);
							Main.GhostRig.transform.position = Vector3.one * float.MaxValue;
						}
						Main.legacyGhostViewLeft.SetActive(false);
						Main.legacyGhostViewRight.SetActive(false);
					}
				}
				catch
				{
				}
				Main.frameCount++;
				Main.playTime += Time.unscaledDeltaTime;
				if (Settings.TutorialObject != null)
				{
					Settings.UpdateTutorial();
				}
				Main.ServerPos = ((Main.ServerPos == Vector3.zero) ? Main.ServerSyncPos : Vector3.Lerp(Main.ServerPos, VRRig.LocalRig.SanitizeVector3(Main.ServerSyncPos), VRRig.LocalRig.lerpValueBody * 0.66f));
				Main.ServerLeftHandPos = ((Main.ServerLeftHandPos == Vector3.zero) ? Main.ServerSyncLeftHandPos : Vector3.Lerp(Main.ServerLeftHandPos, VRRig.LocalRig.SanitizeVector3(Main.ServerSyncLeftHandPos), VRRig.LocalRig.lerpValueBody));
				Main.ServerRightHandPos = ((Main.ServerRightHandPos == Vector3.zero) ? Main.ServerSyncRightHandPos : Vector3.Lerp(Main.ServerRightHandPos, VRRig.LocalRig.SanitizeVector3(Main.ServerSyncRightHandPos), VRRig.LocalRig.lerpValueBody));
				try
				{
					Main.Inputs["A"] = Main.rightPrimary;
					Main.Inputs["B"] = Main.rightSecondary;
					Main.Inputs["X"] = Main.leftPrimary;
					Main.Inputs["Y"] = Main.leftSecondary;
					Main.Inputs["LG"] = Main.leftGrab;
					Main.Inputs["RG"] = Main.rightGrab;
					Main.Inputs["LT"] = (Main.leftTrigger > 0.5f);
					Main.Inputs["RT"] = (Main.rightTrigger > 0.5f);
					Main.Inputs["LJ"] = Main.leftJoystickClick;
					Main.Inputs["RJ"] = Main.rightJoystickClick;
					foreach (KeyValuePair<string, List<string>> keyValuePair in Main.ModBindings)
					{
						string key2 = keyValuePair.Key;
						List<string> value = keyValuePair.Value;
						if (value.Count > 0)
						{
							bool flag13 = Main.Inputs[key2];
							foreach (string buttonText in value)
							{
								ButtonInfo index = Buttons.GetIndex(buttonText);
								if (index != null)
								{
									index.customBind = key2;
									if ((Main.ToggleBindings || !index.isTogglable) && flag13 && !Main.BindStates[key2])
									{
										Main.Toggle(buttonText, true, true);
									}
									if (!Main.ToggleBindings && ((flag13 && !index.enabled) || (!flag13 && index.enabled)))
									{
										Main.Toggle(buttonText, true, true);
									}
								}
							}
							Main.BindStates[key2] = flag13;
						}
					}
				}
				catch
				{
				}
				try
				{
					Visuals.ClearLinePool(false);
					Visuals.ClearNameTagPool(false);
					if (Main.GunPointer != null)
					{
						if (!Main.GunPointer.activeSelf)
						{
							Object.Destroy(Main.GunPointer);
						}
						else
						{
							Main.GunPointer.SetActive(false);
						}
					}
					if (Main.GunLine != null)
					{
						if (!Main.GunLine.gameObject.activeSelf)
						{
							Object.Destroy(Main.GunLine.gameObject);
							Main.GunLine = null;
						}
						else
						{
							Main.GunLine.gameObject.SetActive(false);
						}
					}
					List<ValueTuple<long, float, PrimitiveType>> list3 = new List<ValueTuple<long, float, PrimitiveType>>();
					foreach (KeyValuePair<ValueTuple<long, float, PrimitiveType>, GameObject> keyValuePair2 in Visuals.visualizePool)
					{
						if (!keyValuePair2.Value.activeSelf)
						{
							list3.Add(keyValuePair2.Key);
							Object.Destroy(keyValuePair2.Value);
						}
						else
						{
							keyValuePair2.Value.SetActive(false);
						}
					}
					foreach (ValueTuple<long, float, PrimitiveType> key3 in list3)
					{
						Visuals.visualizePool.Remove(key3);
					}
					List<string> list4 = new List<string>();
					foreach (KeyValuePair<string, GameObject> keyValuePair3 in Visuals.labelDictionary)
					{
						if (!keyValuePair3.Value.activeSelf)
						{
							list4.Add(keyValuePair3.Key);
							Object.Destroy(keyValuePair3.Value);
						}
						else
						{
							keyValuePair3.Value.SetActive(false);
						}
					}
					foreach (string key4 in list4)
					{
						Visuals.labelDictionary.Remove(key4);
					}
				}
				catch
				{
				}
				PluginManager.ExecuteUpdate();
				foreach (ButtonInfo[] array3 in Buttons.buttons)
				{
					foreach (ButtonInfo buttonInfo in array3)
					{
						if ((buttonInfo.enabled || buttonInfo.label) && (buttonInfo.method != null || buttonInfo.postMethod != null))
						{
							try
							{
								bool flag14 = Main.leftPrimary;
								bool flag15 = Main.leftSecondary;
								bool flag16 = Main.rightPrimary;
								bool flag17 = Main.rightSecondary;
								bool flag18 = Main.leftGrab;
								bool flag19 = Main.rightGrab;
								float num5 = Main.leftTrigger;
								float num6 = Main.rightTrigger;
								bool flag20 = Main.leftJoystickClick;
								bool flag21 = Main.rightJoystickClick;
								if (Main.OverwriteKeybinds && buttonInfo.customBind != null)
								{
									Main.leftPrimary = true;
									Main.leftSecondary = true;
									Main.rightPrimary = true;
									Main.rightSecondary = true;
									Main.leftGrab = true;
									Main.rightGrab = true;
									Main.leftTrigger = 1f;
									Main.rightTrigger = 1f;
									Main.leftJoystickClick = true;
									Main.rightJoystickClick = true;
								}
								try
								{
									if (buttonInfo.rebindKey != null)
									{
										float num7 = 0f;
										string rebindKey = buttonInfo.rebindKey;
										if (rebindKey != null)
										{
											int length = rebindKey.Length;
											if (length != 1)
											{
												if (length == 2)
												{
													char c = rebindKey[1];
													if (c != 'G')
													{
														if (c != 'J')
														{
															if (c == 'T')
															{
																if (!(rebindKey == "LT"))
																{
																	if (rebindKey == "RT")
																	{
																		num7 = num6;
																	}
																}
																else
																{
																	num7 = num5;
																}
															}
														}
														else if (!(rebindKey == "LJ"))
														{
															if (rebindKey == "RJ")
															{
																num7 = (flag21 ? 1f : 0f);
															}
														}
														else
														{
															num7 = (flag20 ? 1f : 0f);
														}
													}
													else if (!(rebindKey == "LG"))
													{
														if (rebindKey == "RG")
														{
															num7 = (flag19 ? 1f : 0f);
														}
													}
													else
													{
														num7 = (flag18 ? 1f : 0f);
													}
												}
											}
											else
											{
												char c = rebindKey[0];
												if (c <= 'B')
												{
													if (c != 'A')
													{
														if (c == 'B')
														{
															num7 = (flag17 ? 1f : 0f);
														}
													}
													else
													{
														num7 = (flag16 ? 1f : 0f);
													}
												}
												else if (c != 'X')
												{
													if (c == 'Y')
													{
														num7 = (flag15 ? 1f : 0f);
													}
												}
												else
												{
													num7 = (flag14 ? 1f : 0f);
												}
											}
										}
										Main.leftPrimary = (num7 > 0.5f);
										Main.leftSecondary = (num7 > 0.5f);
										Main.rightPrimary = (num7 > 0.5f);
										Main.rightSecondary = (num7 > 0.5f);
										Main.leftGrab = (num7 > 0.5f);
										Main.rightGrab = (num7 > 0.5f);
										Main.leftTrigger = num7;
										Main.rightTrigger = num7;
										Main.leftJoystickClick = (num7 > 0.5f);
										Main.rightJoystickClick = (num7 > 0.5f);
									}
									if (buttonInfo.postMethod != null)
									{
										Main.postActions.Add(buttonInfo.buttonText);
									}
									if (buttonInfo.firstFrame)
									{
										buttonInfo.firstFrame = false;
									}
									else if (buttonInfo.method != null)
									{
										if (buttonInfo.detected && !Main.allowDetected)
										{
											return;
										}
										buttonInfo.method();
									}
									if (buttonInfo.rebindKey != null)
									{
										Main.leftPrimary = flag14;
										Main.leftSecondary = flag15;
										Main.rightPrimary = flag16;
										Main.rightSecondary = flag17;
										Main.leftGrab = flag18;
										Main.rightGrab = flag19;
										Main.leftTrigger = num5;
										Main.rightTrigger = num6;
										Main.leftJoystickClick = flag20;
										Main.rightJoystickClick = flag21;
									}
								}
								catch (Exception ex)
								{
									LogManager.LogError(string.Concat(new string[]
									{
										"Error with mod method ",
										buttonInfo.buttonText,
										" at ",
										ex.StackTrace,
										": ",
										ex.Message
									}));
								}
								if (Main.OverwriteKeybinds && buttonInfo.customBind != null)
								{
									Main.leftPrimary = flag14;
									Main.leftSecondary = flag15;
									Main.rightPrimary = flag16;
									Main.rightSecondary = flag17;
									Main.leftGrab = flag18;
									Main.rightGrab = flag19;
									Main.leftTrigger = num5;
									Main.rightTrigger = num6;
									Main.leftJoystickClick = flag20;
									Main.rightJoystickClick = flag21;
								}
							}
							catch
							{
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				LogManager.LogError("Error with prefix at " + ex2.StackTrace + ": " + ex2.Message);
			}
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00095184 File Offset: 0x00093384
		public static void Postfix()
		{
			try
			{
				foreach (string buttonText in Main.postActions)
				{
					try
					{
						ButtonInfo index = Buttons.GetIndex(buttonText);
						bool flag = Main.leftPrimary;
						bool flag2 = Main.leftSecondary;
						bool flag3 = Main.rightPrimary;
						bool flag4 = Main.rightSecondary;
						bool flag5 = Main.leftGrab;
						bool flag6 = Main.rightGrab;
						float num = Main.leftTrigger;
						float num2 = Main.rightTrigger;
						bool flag7 = Main.leftJoystickClick;
						bool flag8 = Main.rightJoystickClick;
						if (Main.OverwriteKeybinds && index.customBind != null)
						{
							Main.leftPrimary = true;
							Main.leftSecondary = true;
							Main.rightPrimary = true;
							Main.rightSecondary = true;
							Main.leftGrab = true;
							Main.rightGrab = true;
							Main.leftTrigger = 1f;
							Main.rightTrigger = 1f;
							Main.leftJoystickClick = true;
							Main.rightJoystickClick = true;
						}
						try
						{
							if (index.rebindKey != null)
							{
								float num3 = 0f;
								string rebindKey = index.rebindKey;
								if (rebindKey != null)
								{
									int length = rebindKey.Length;
									if (length != 1)
									{
										if (length == 2)
										{
											char c = rebindKey[1];
											if (c != 'G')
											{
												if (c != 'J')
												{
													if (c == 'T')
													{
														if (!(rebindKey == "LT"))
														{
															if (rebindKey == "RT")
															{
																num3 = num2;
															}
														}
														else
														{
															num3 = num;
														}
													}
												}
												else if (!(rebindKey == "LJ"))
												{
													if (rebindKey == "RJ")
													{
														num3 = (flag8 ? 1f : 0f);
													}
												}
												else
												{
													num3 = (flag7 ? 1f : 0f);
												}
											}
											else if (!(rebindKey == "LG"))
											{
												if (rebindKey == "RG")
												{
													num3 = (flag6 ? 1f : 0f);
												}
											}
											else
											{
												num3 = (flag5 ? 1f : 0f);
											}
										}
									}
									else
									{
										char c = rebindKey[0];
										if (c <= 'B')
										{
											if (c != 'A')
											{
												if (c == 'B')
												{
													num3 = (flag4 ? 1f : 0f);
												}
											}
											else
											{
												num3 = (flag3 ? 1f : 0f);
											}
										}
										else if (c != 'X')
										{
											if (c == 'Y')
											{
												num3 = (flag2 ? 1f : 0f);
											}
										}
										else
										{
											num3 = (flag ? 1f : 0f);
										}
									}
								}
								Main.leftPrimary = (num3 > 0.5f);
								Main.leftSecondary = (num3 > 0.5f);
								Main.rightPrimary = (num3 > 0.5f);
								Main.rightSecondary = (num3 > 0.5f);
								Main.leftGrab = (num3 > 0.5f);
								Main.rightGrab = (num3 > 0.5f);
								Main.leftTrigger = num3;
								Main.rightTrigger = num3;
								Main.leftJoystickClick = (num3 > 0.5f);
								Main.rightJoystickClick = (num3 > 0.5f);
							}
							index.postMethod();
							if (index.rebindKey != null)
							{
								Main.leftPrimary = flag;
								Main.leftSecondary = flag2;
								Main.rightPrimary = flag3;
								Main.rightSecondary = flag4;
								Main.leftGrab = flag5;
								Main.rightGrab = flag6;
								Main.leftTrigger = num;
								Main.rightTrigger = num2;
								Main.leftJoystickClick = flag7;
								Main.rightJoystickClick = flag8;
							}
						}
						catch (Exception ex)
						{
							LogManager.LogError(string.Concat(new string[]
							{
								"Error with mod postMethod ",
								index.buttonText,
								" at ",
								ex.StackTrace,
								": ",
								ex.Message
							}));
						}
						if (Main.OverwriteKeybinds && index.customBind != null)
						{
							Main.leftPrimary = flag;
							Main.leftSecondary = flag2;
							Main.rightPrimary = flag3;
							Main.rightSecondary = flag4;
							Main.leftGrab = flag5;
							Main.rightGrab = flag6;
							Main.leftTrigger = num;
							Main.rightTrigger = num2;
							Main.leftJoystickClick = flag7;
							Main.rightJoystickClick = flag8;
						}
					}
					catch
					{
					}
				}
			}
			catch (Exception ex2)
			{
				LogManager.LogError("Error with postfix at " + ex2.StackTrace + ": " + ex2.Message);
			}
			Main.postActions.Clear();
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00095634 File Offset: 0x00093834
		private static void UpdateKeyboard()
		{
			if (Main.VRKeyboard != null && Vector3.Distance(Main.VRKeyboard.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > Main.menuScale && !Main.leftSecondary)
			{
				Main.VRKeyboard.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
				Main.VRKeyboard.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			}
			if (!Main.inTextInput || !Main.isKeyboardPc)
			{
				Main.lastPressedKeys.Clear();
				foreach (Key key in Main.detectedKeys)
				{
					if (UnityInput.GetKey(key))
					{
						Main.lastPressedKeys.Add(key);
					}
				}
				Main.keyPressedTimes.Clear();
				return;
			}
			List<Key> list = new List<Key>();
			foreach (Key key2 in Main.detectedKeys)
			{
				if (UnityInput.GetKey(key2))
				{
					ValueTuple<float, float> valueTuple;
					if (Main.keyPressedTimes.TryGetValue(key2, out valueTuple))
					{
						float num = Mathf.Max(valueTuple.Item2 * 0.75f, 0.05f);
						if (Time.time <= valueTuple.Item1)
						{
							list.Add(key2);
							goto IL_38B;
						}
						Main.keyPressedTimes[key2] = new ValueTuple<float, float>(Time.time + num, num);
					}
					else
					{
						Main.keyPressedTimes[key2] = new ValueTuple<float, float>(Time.time + 0.5f, 0.5f);
					}
					list.Add(key2);
					if (!Main.lastPressedKeys.Contains(key2))
					{
						if (UnityInput.GetKey(Key.LeftCtrl))
						{
							if (key2 <= Key.C)
							{
								if (key2 != Key.A)
								{
									if (key2 == Key.C)
									{
										GUIUtility.systemCopyBuffer = Main.keyboardInput;
									}
								}
								else
								{
									Main.keyboardInput = "";
								}
							}
							else if (key2 != Key.V)
							{
								if (key2 == Key.Backspace)
								{
									if (!string.IsNullOrEmpty(Main.keyboardInput))
									{
										string text = Main.keyboardInput;
										Main.keyboardInput = text.Substring(0, text.Length - 1);
									}
								}
							}
							else
							{
								Main.keyboardInput += GUIUtility.systemCopyBuffer;
							}
						}
						else
						{
							if (key2 <= Key.Enter)
							{
								if (key2 == Key.Space)
								{
									Main.keyboardInput += " ";
									goto IL_343;
								}
								if (key2 == Key.Enter)
								{
									Main.HandleSearchOrPrompt();
									goto IL_343;
								}
							}
							else
							{
								if (key2 == Key.Escape)
								{
									Main.Toggle(Main.isSearching ? "Search" : "Decline Prompt", false, false);
									goto IL_343;
								}
								if (key2 == Key.Backspace)
								{
									if (!string.IsNullOrEmpty(Main.keyboardInput))
									{
										string text = Main.keyboardInput;
										Main.keyboardInput = text.Substring(0, text.Length - 1);
										goto IL_343;
									}
									goto IL_343;
								}
							}
							string text2 = key2.ToString();
							if (text2.Length == 1)
							{
								bool flag = UnityInput.GetKey(Key.LeftShift) || UnityInput.GetKey(Key.RightShift);
								Main.keyboardInput += (flag ? text2.ToUpper() : text2.ToLower());
							}
							else if (text2.StartsWith("Digit"))
							{
								Main.keyboardInput += text2.Replace("Digit", "");
							}
						}
						IL_343:
						if (Main.pcKeyboardSounds)
						{
							VRRig.LocalRig.PlayHandTapLocal(66, false, (float)Main.buttonClickVolume / 10f);
						}
						Main.pageNumber = 0;
						if (!Main.clickGUI)
						{
							Main.ReloadMenu();
						}
						else
						{
							Settings.UpdateSearch();
						}
					}
				}
				else
				{
					Main.keyPressedTimes.Remove(key2);
				}
				IL_38B:;
			}
			Main.lastPressedKeys = list;
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x000959E0 File Offset: 0x00093BE0
		private static void HandleSearchOrPrompt()
		{
			if (Main.isSearching)
			{
				List<ButtonInfo> list = new List<ButtonInfo>();
				if (Main.nonGlobalSearch && Buttons.CurrentCategoryName != "Main")
				{
					foreach (ButtonInfo buttonInfo in Buttons.buttons[Buttons.CurrentCategoryIndex])
					{
						try
						{
							List<string> list2 = (buttonInfo.aliases == null) ? new List<string>() : Enumerable.ToList<string>(buttonInfo.aliases);
							list2.Add(buttonInfo.overlapText ?? buttonInfo.buttonText);
							if (Enumerable.Any<string>(list2, (string buttonText) => buttonText.ClearTags().Replace(" ", "").ToLower().Contains(Main.keyboardInput.Replace(" ", "").ToLower())))
							{
								list.Add(buttonInfo);
							}
						}
						catch
						{
						}
					}
				}
				else
				{
					int num = 0;
					foreach (ButtonInfo[] array in Buttons.buttons)
					{
						foreach (ButtonInfo buttonInfo2 in array)
						{
							try
							{
								if (((!Buttons.categoryNames[num].Contains("Admin") && !(Buttons.categoryNames[num] == "Mod Givers")) || Main.isAdmin) && (!buttonInfo2.detected || Main.allowDetected))
								{
									List<string> list3 = (buttonInfo2.aliases == null) ? new List<string>() : Enumerable.ToList<string>(buttonInfo2.aliases);
									list3.Add(buttonInfo2.overlapText ?? buttonInfo2.buttonText);
									if (Enumerable.Any<string>(list3, (string buttonText) => buttonText.ClearTags().Replace(" ", "").ToLower().Contains(Main.keyboardInput.Replace(" ", "").ToLower())))
									{
										list.Add(buttonInfo2);
									}
								}
							}
							catch
							{
							}
						}
						num++;
					}
				}
				if (list.Count > 0)
				{
					ButtonInfo[] array2 = Main.StringsToInfos(Main.Alphabetize(Main.InfosToStrings(list.ToArray())));
					ButtonInfo buttonInfo3 = array2[0];
					if (buttonInfo3.incremental)
					{
						Main.ToggleIncremental(buttonInfo3.buttonText, UnityInput.GetKey(Key.LeftShift), true);
						return;
					}
					Main.Toggle(array2[0].buttonText, true, false);
					return;
				}
			}
			else if (Main.CurrentPrompt != null && Main.CurrentPrompt.IsText)
			{
				Main.Toggle("Accept Prompt", false, false);
			}
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00095C20 File Offset: 0x00093E20
		public static void PressKeyboardKey(string key)
		{
			if (key != null)
			{
				switch (key.Length)
				{
				case 4:
					if (key == "Copy")
					{
						GUIUtility.systemCopyBuffer = Main.keyboardInput;
						goto IL_344;
					}
					break;
				case 5:
				{
					char c = key[1];
					if (c <= 'h')
					{
						if (c != 'a')
						{
							if (c == 'h')
							{
								if (key == "Shift")
								{
									Main.shift = !Main.shift;
									goto IL_344;
								}
							}
						}
						else if (key == "Paste")
						{
							Main.keyboardInput += GUIUtility.systemCopyBuffer;
							goto IL_344;
						}
					}
					else if (c != 'l')
					{
						if (c == 'p')
						{
							if (key == "Space")
							{
								Main.keyboardInput += " ";
								goto IL_344;
							}
						}
					}
					else if (key == "Clear")
					{
						Main.keyboardInput = "";
						goto IL_344;
					}
					break;
				}
				case 8:
					if (key == "CapsLock")
					{
						Main.lockShift = !Main.lockShift;
						goto IL_344;
					}
					break;
				case 9:
					if (key == "Backspace")
					{
						if (!string.IsNullOrEmpty(Main.keyboardInput))
						{
							string text = Main.keyboardInput;
							Main.keyboardInput = text.Substring(0, text.Length - 1);
							goto IL_344;
						}
						goto IL_344;
					}
					break;
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"1",
					"!"
				},
				{
					"2",
					"@"
				},
				{
					"3",
					"#"
				},
				{
					"4",
					"$"
				},
				{
					"5",
					"%"
				},
				{
					"6",
					"^"
				},
				{
					"7",
					"&"
				},
				{
					"8",
					"*"
				},
				{
					"9",
					"("
				},
				{
					"0",
					")"
				},
				{
					"-",
					"_"
				},
				{
					"=",
					"+"
				},
				{
					"[",
					"{"
				},
				{
					"]",
					"}"
				},
				{
					"\\",
					"|"
				},
				{
					";",
					":"
				},
				{
					"'",
					"\""
				},
				{
					",",
					"<"
				},
				{
					".",
					">"
				},
				{
					"/",
					"?"
				},
				{
					"`",
					"~"
				}
			};
			bool flag = Main.lockShift ^ Main.shift;
			string text2 = key.ToLower();
			if (flag)
			{
				string str;
				if (dictionary.TryGetValue(text2, out str))
				{
					Main.keyboardInput += str;
				}
				else
				{
					Main.keyboardInput += text2.ToUpper();
				}
			}
			else
			{
				Main.keyboardInput += text2.ToLower();
			}
			Main.shift = false;
			IL_344:
			KeyboardKey.keyLookupDictionary["CapsLock"].gameObject.GetOrAddComponent<ColorChanger>().colors = Main.buttonColors[(Main.lockShift > false) ? 1 : 0];
			KeyboardKey.keyLookupDictionary["Shift"].gameObject.GetOrAddComponent<ColorChanger>().colors = Main.buttonColors[(Main.shift > false) ? 1 : 0];
			Main.pageNumber = 0;
			if (!Main.clickGUI)
			{
				Main.ReloadMenu();
			}
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00095FDC File Offset: 0x000941DC
		private static void AddButton(float offset, int buttonIndex, ButtonInfo method)
		{
			if (!true)
			{
				return;
			}
			if (method != null && !method.label)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				if (!UnityInput.GetKey(Key.Q) && !Main.isKeyboardPc)
				{
					gameObject.layer = 2;
				}
				gameObject.GetComponent<BoxCollider>().isTrigger = true;
				gameObject.transform.parent = Main.menu.transform;
				gameObject.transform.rotation = Quaternion.identity;
				gameObject.transform.localScale = (Main.thinMenu ? new Vector3(0.09f, 0.9f, Main.ButtonDistance * 0.8f) : new Vector3(0.09f, 1.3f, Main.ButtonDistance * 0.8f));
				if (Main.longmenu && buttonIndex >= Main.PageSize)
				{
					Main.menuBackground.transform.localScale += new Vector3(0f, 0f, 0.1f);
					Main.menuBackground.transform.localPosition += new Vector3(0f, 0f, -0.05f);
				}
				gameObject.transform.localPosition = new Vector3(0.56f, 0f, 0.28f - offset);
				if (Main.checkMode && buttonIndex > -1)
				{
					gameObject.transform.localScale = new Vector3(0.09f, 0.102f, 0.08f);
					gameObject.transform.localPosition = (Main.thinMenu ? new Vector3(0.56f, 0.399f, 0.28f - offset) : new Vector3(0.56f, 0.599f, 0.28f - offset));
				}
				ButtonCollider buttonCollider = gameObject.AddComponent<ButtonCollider>();
				buttonCollider.relatedText = method.buttonText;
				if (Main.incrementalButtons && method.incremental)
				{
					if (Main.checkMode && buttonIndex > -1)
					{
						buttonCollider.incremental = true;
						buttonCollider.positive = false;
						Main.RenderIncrementalText(false, offset);
						Main.RenderIncrementalButton(true, offset, buttonIndex, method);
					}
					else
					{
						gameObject.transform.localScale -= new Vector3(0f, 0.254f, 0f);
						Object.Destroy(buttonCollider);
						Main.RenderIncrementalButton(false, offset, buttonIndex, method);
						Main.RenderIncrementalButton(true, offset, buttonIndex, method);
					}
				}
				bool flag = Main.swapButtonColors && buttonIndex < 0;
				if (Main.lastClickedName != method.buttonText)
				{
					ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
					colorChanger.colors = Main.buttonColors[(flag ^ method.enabled) ? 1 : 0];
					if (Main.joystickMenu && buttonIndex == Main.joystickButtonSelected)
					{
						Main.joystickSelectedButton = method.buttonText;
						if (!colorChanger.colors.transparent)
						{
							ExtGradient extGradient = colorChanger.colors.Clone();
							extGradient.SetColor(0, Color.red, true);
							colorChanger.colors = extGradient;
						}
					}
				}
				else
				{
					CoroutineManager.instance.StartCoroutine(Main.ButtonClick(buttonIndex, gameObject.GetComponent<Renderer>()));
				}
				Main.FollowMenuSettings(gameObject, flag ? method.enabled : (!method.enabled));
			}
			UpdateButtonText updateButtonText = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<TextMeshPro>().gameObject.AddComponent<UpdateButtonText>();
			updateButtonText.Init(method, buttonIndex, offset);
			updateButtonText.UpdateText();
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00096310 File Offset: 0x00094510
		private static void AddSearchButton()
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			if (!UnityInput.GetKey(Key.Q) && !Main.isKeyboardPc)
			{
				gameObject.layer = 2;
			}
			gameObject.GetComponent<BoxCollider>().isTrigger = true;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(0.09f, 0.102f, 0.08f);
			gameObject.transform.localPosition = (Main.thinMenu ? new Vector3(0.56f, -0.45f, -0.58f) : new Vector3(0.56f, -0.7f, -0.58f));
			gameObject.AddComponent<ButtonCollider>().relatedText = "Search";
			ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
			colorChanger.colors = Main.buttonColors[(Main.isSearching ^ !Main.swapButtonColors) ? 0 : 1];
			if (Main.joystickMenuSearching && Main.joystickButtonSelected == Main.PageSize)
			{
				Main.joystickSelectedButton = "Search";
				ExtGradient extGradient = colorChanger.colors.Clone();
				extGradient.SetColor(0, Color.red, true);
				colorChanger.colors = extGradient;
			}
			Main.FollowMenuSettings(gameObject, Main.isSearching ^ !Main.swapButtonColors);
			Image image = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<Image>();
			if (Main.searchIcon == null)
			{
				Main.searchIcon = AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.search.png");
			}
			if (Main.searchMat == null)
			{
				Main.searchMat = new Material(image.material);
			}
			image.material = Main.searchMat;
			image.material.SetTexture("_MainTex", Main.searchIcon);
			image.AddComponent<UIColorChanger>().colors = Main.textColors[Main.isSearching ? 2 : 1];
			RectTransform component = image.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.sizeDelta = new Vector2(0.03f, 0.03f);
			component.localPosition = (Main.thinMenu ? new Vector3(0.064f, -0.13461539f, -0.22307692f) : new Vector3(0.064f, -0.20940171f, -0.22307692f));
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(image);
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00096568 File Offset: 0x00094768
		public static TMP_SpriteAsset ButtonSpriteSheet
		{
			get
			{
				if (Main.buttonSpriteSheet != null)
				{
					return Main.buttonSpriteSheet;
				}
				Main.buttonSpriteSheet = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
				Main.buttonSpriteSheet.name = "SeralythReborn_SpriteSheet";
				Main.<>c__DisplayClass14_0 CS$<>8__locals1;
				CS$<>8__locals1.textureList = new List<Texture2D>();
				CS$<>8__locals1.spriteDataList = new List<ValueTuple<string, int>>();
				Main.<get_ButtonSpriteSheet>g__AddSprite|14_0("Favorite", AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.favorite.png"), ref CS$<>8__locals1);
				Main.<get_ButtonSpriteSheet>g__AddSprite|14_0("Folder", AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.folder.png"), ref CS$<>8__locals1);
				for (int i = 1; i <= 3; i++)
				{
					Main.<get_ButtonSpriteSheet>g__AddSprite|14_0("Left" + i.ToString(), AssetUtilities.LoadTextureFromResource(string.Format("{0}.left{1}.png", "SeralythReborn.Resources.Client", i)), ref CS$<>8__locals1);
					Main.<get_ButtonSpriteSheet>g__AddSprite|14_0("Right" + i.ToString(), AssetUtilities.LoadTextureFromResource(string.Format("{0}.right{1}.png", "SeralythReborn.Resources.Client", i)), ref CS$<>8__locals1);
				}
				int num = 512;
				Texture2D texture2D = new Texture2D(num, num);
				Rect[] array = texture2D.PackTextures(CS$<>8__locals1.textureList.ToArray(), 2, num);
				Main.buttonSpriteSheet.spriteSheet = texture2D;
				Main.buttonSpriteSheet.material = new Material(Shader.Find("TextMeshPro/Sprite"))
				{
					mainTexture = texture2D
				};
				Main.buttonSpriteSheet.spriteInfoList = new List<TMP_Sprite>();
				Traverse.Create(Main.buttonSpriteSheet).Field("m_Version").SetValue("1.1.0");
				Main.buttonSpriteSheet.spriteGlyphTable.Clear();
				for (int j = 0; j < CS$<>8__locals1.spriteDataList.Count; j++)
				{
					Rect rect = array[j];
					TMP_SpriteGlyph item = new TMP_SpriteGlyph
					{
						index = (uint)j,
						metrics = new GlyphMetrics(rect.width * (float)texture2D.width, rect.height * (float)texture2D.height, -(rect.width * (float)texture2D.width) / 2f, rect.height * (float)texture2D.height * 0.8f, rect.width * (float)texture2D.width),
						glyphRect = new GlyphRect((int)(rect.x * (float)texture2D.width), (int)(rect.y * (float)texture2D.height), (int)(rect.width * (float)texture2D.width), (int)(rect.height * (float)texture2D.height)),
						scale = 1f,
						atlasIndex = 0
					};
					Main.buttonSpriteSheet.spriteGlyphTable.Add(item);
				}
				Main.buttonSpriteSheet.spriteCharacterTable.Clear();
				for (int k = 0; k < CS$<>8__locals1.spriteDataList.Count; k++)
				{
					string item2 = CS$<>8__locals1.spriteDataList[k].Item1;
					TMP_SpriteCharacter item3 = new TMP_SpriteCharacter(65534U, Main.buttonSpriteSheet.spriteGlyphTable[k])
					{
						name = item2,
						scale = 1f,
						glyphIndex = (uint)k
					};
					Main.buttonSpriteSheet.spriteCharacterTable.Add(item3);
				}
				Main.buttonSpriteSheet.UpdateLookupTables();
				return Main.buttonSpriteSheet;
			}
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00096884 File Offset: 0x00094A84
		private static void AddDebugButton()
		{
			bool enabled = Buttons.GetIndex("Info Screen").enabled;
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			if (!UnityInput.GetKey(Key.Q) && !Main.isKeyboardPc)
			{
				gameObject.layer = 2;
			}
			gameObject.GetComponent<BoxCollider>().isTrigger = true;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(0.09f, 0.102f, 0.08f);
			gameObject.transform.localPosition = (Main.thinMenu ? new Vector3(0.56f, 0.45f, -0.58f) : new Vector3(0.56f, 0.7f, -0.58f));
			gameObject.AddComponent<ButtonCollider>().relatedText = "Info Screen";
			gameObject.AddComponent<ColorChanger>().colors = Main.buttonColors[(enabled ^ Main.swapButtonColors) ? 0 : 1];
			Main.FollowMenuSettings(gameObject, enabled ^ Main.swapButtonColors);
			Image image = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<Image>();
			if (Main.debugIcon == null)
			{
				Main.debugIcon = AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.debug.png");
			}
			if (Main.debugMat == null)
			{
				Main.debugMat = new Material(image.material);
			}
			image.material = Main.debugMat;
			image.material.SetTexture("_MainTex", Main.debugIcon);
			image.AddComponent<UIColorChanger>().colors = Main.textColors[1];
			RectTransform component = image.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.sizeDelta = new Vector2(0.03f, 0.03f);
			component.localPosition = (Main.thinMenu ? new Vector3(0.064f, 0.13461539f, -0.22307692f) : new Vector3(0.064f, 0.20940171f, -0.22307692f));
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(image);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00096A94 File Offset: 0x00094C94
		private static void AddDonateButton()
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			if (!UnityInput.GetKey(Key.Q) && !Main.isKeyboardPc)
			{
				gameObject.layer = 2;
			}
			gameObject.GetComponent<BoxCollider>().isTrigger = true;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(0.09f, 0.102f, 0.08f);
			gameObject.transform.localPosition = (Main.thinMenu ? new Vector3(0.56f, 0.45f, -0.58f) : new Vector3(0.56f, 0.7f, -0.58f));
			gameObject.AddComponent<ButtonCollider>().relatedText = "Donate Button";
			gameObject.AddComponent<ColorChanger>().colors = Main.buttonColors[(Main.swapButtonColors > false) ? 1 : 0];
			Main.FollowMenuSettings(gameObject, !Main.swapButtonColors);
			Image image = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<Image>();
			if (Main.donateIcon == null)
			{
				Main.donateIcon = AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.donate.png");
			}
			if (Main.donateMat == null)
			{
				Main.donateMat = new Material(image.material);
			}
			image.material = Main.donateMat;
			image.material.SetTexture("_MainTex", Main.donateIcon);
			image.AddComponent<UIColorChanger>().colors = Main.textColors[1];
			RectTransform component = image.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.sizeDelta = new Vector2(0.03f, 0.03f);
			component.localPosition = (Main.thinMenu ? new Vector3(0.064f, 0.13461539f, -0.22307692f) : new Vector3(0.064f, 0.20940171f, -0.22307692f));
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(image);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00096C90 File Offset: 0x00094E90
		private static void AddUpdateButton()
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			if (!UnityInput.GetKey(Key.Q) && !Main.isKeyboardPc)
			{
				gameObject.layer = 2;
			}
			gameObject.GetComponent<BoxCollider>().isTrigger = true;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(0.09f, 0.102f, 0.08f);
			gameObject.transform.localPosition = (Main.thinMenu ? new Vector3(0.56f, 0.45f, -0.58f) : new Vector3(0.56f, 0.7f, -0.58f));
			gameObject.AddComponent<ButtonCollider>().relatedText = "Update Button";
			gameObject.AddComponent<ColorChanger>().colors = Main.buttonColors[(Main.swapButtonColors > false) ? 1 : 0];
			Main.FollowMenuSettings(gameObject, !Main.swapButtonColors);
			Image image = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<Image>();
			if (Main.updateIcon == null)
			{
				Main.updateIcon = AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.update.png");
			}
			if (Main.updateMat == null)
			{
				Main.updateMat = new Material(image.material);
			}
			image.material = Main.updateMat;
			image.material.SetTexture("_MainTex", Main.updateIcon);
			image.AddComponent<UIColorChanger>().colors = Main.textColors[1];
			RectTransform component = image.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.sizeDelta = new Vector2(0.03f, 0.03f);
			component.localPosition = (Main.thinMenu ? new Vector3(0.064f, 0.13461539f, -0.22307692f) : new Vector3(0.064f, 0.20940171f, -0.22307692f));
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(image);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00096E8C File Offset: 0x0009508C
		private static void AddReturnButton(bool offcenteredPosition)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			if (!UnityInput.GetKey(Key.Q) && !Main.isKeyboardPc)
			{
				gameObject.layer = 2;
			}
			gameObject.GetComponent<BoxCollider>().isTrigger = true;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(0.09f, 0.102f, 0.08f);
			gameObject.transform.localPosition = (Main.thinMenu ? new Vector3(0.56f, -0.45f, -0.58f) : new Vector3(0.56f, -0.7f, -0.58f));
			if (offcenteredPosition)
			{
				gameObject.transform.localPosition += new Vector3(0f, 0.16f, 0f);
			}
			gameObject.AddComponent<ButtonCollider>().relatedText = "Global Return";
			if (Main.lastClickedName != "Global Return")
			{
				ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
				colorChanger.colors = (colorChanger.colors = Main.buttonColors[(Main.swapButtonColors > false) ? 1 : 0]);
			}
			else
			{
				CoroutineManager.instance.StartCoroutine(Main.ButtonClick(-99, gameObject.GetComponent<Renderer>()));
			}
			Main.FollowMenuSettings(gameObject, !Main.swapButtonColors);
			Image image = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<Image>();
			if (Main.returnIcon == null)
			{
				Main.returnIcon = AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.return.png");
			}
			if (Main.returnMat == null)
			{
				Main.returnMat = new Material(image.material);
			}
			image.material = Main.returnMat;
			image.material.SetTexture("_MainTex", Main.returnIcon);
			image.AddComponent<UIColorChanger>().colors = Main.textColors[1];
			RectTransform component = image.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.sizeDelta = new Vector2(0.03f, 0.03f);
			component.localPosition = (Main.thinMenu ? new Vector3(0.064f, -0.13461539f, -0.22307692f) : new Vector3(0.064f, -0.20940171f, -0.22307692f));
			if (offcenteredPosition)
			{
				component.localPosition += new Vector3(0f, 0.0475f, 0f);
			}
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(image);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00097114 File Offset: 0x00095314
		private static void RenderIncrementalButton(bool increment, float offset, int buttonIndex, ButtonInfo method)
		{
			if (!method.label)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				if (!UnityInput.GetKey(Key.Q) && !Main.isKeyboardPc)
				{
					gameObject.layer = 2;
				}
				gameObject.GetComponent<BoxCollider>().isTrigger = true;
				gameObject.transform.parent = Main.menu.transform;
				gameObject.transform.rotation = Quaternion.identity;
				gameObject.transform.localScale = new Vector3(0.09f, 0.102f, Main.ButtonDistance * 0.8f);
				gameObject.transform.localPosition = (Main.thinMenu ? new Vector3(0.56f, 0.399f, 0.28f - offset) : new Vector3(0.56f, 0.599f, 0.28f - offset));
				ButtonCollider buttonCollider = gameObject.AddComponent<ButtonCollider>();
				buttonCollider.relatedText = method.buttonText;
				buttonCollider.incremental = true;
				buttonCollider.positive = increment;
				if (increment)
				{
					gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, -gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
				}
				if (Main.lastClickedName != method.buttonText + (increment ? "+" : "-"))
				{
					gameObject.AddComponent<ColorChanger>().colors = Main.buttonColors[0];
				}
				else
				{
					CoroutineManager.instance.StartCoroutine(Main.ButtonClick(buttonIndex, gameObject.GetComponent<Renderer>()));
				}
				Main.FollowMenuSettings(gameObject, true);
			}
			Main.RenderIncrementalText(increment, offset);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000972A4 File Offset: 0x000954A4
		public static void RenderIncrementalText(bool increment, float offset)
		{
			TextMeshPro textMeshPro = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<TextMeshPro>();
			textMeshPro.font = Main.activeFont;
			textMeshPro.text = (increment ? "+" : "-");
			textMeshPro.richText = true;
			textMeshPro.fontSize = 1f;
			textMeshPro.AddComponent<UIColorChanger>().colors = Main.textColors[1];
			textMeshPro.alignment = TextAlignmentOptions.Center;
			textMeshPro.fontStyle = Main.activeFontStyle;
			textMeshPro.enableAutoSizing = true;
			textMeshPro.fontSizeMin = 0f;
			RectTransform component = textMeshPro.GetComponent<RectTransform>();
			component.localPosition = Vector3.zero;
			component.sizeDelta = new Vector2(0.2f, 0.03f * (Main.ButtonDistance / 0.1f));
			if (Main.NoAutoSizeText)
			{
				component.sizeDelta = new Vector2(9f, 0.015f);
			}
			if (Main.hideTextOnCamera)
			{
				component.gameObject.layer = 19;
			}
			component.localPosition = (Main.thinMenu ? new Vector3(0.064f, increment ? -0.12f : 0.12f, 0.111f - offset / 2.6f) : new Vector3(0.064f, increment ? -0.18f : 0.18f, 0.111f - offset / 2.6f));
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(textMeshPro, null);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00097428 File Offset: 0x00095628
		public static void CreateReference(bool? rightHandOverride = null)
		{
			Main.reference = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			Main.reference.transform.parent = ((rightHandOverride ?? (Main.rightHand || (Main.bothHands && ControllerInputPoller.instance.rightControllerSecondaryButton))) ? GorillaTagger.Instance.leftHandTransform : GorillaTagger.Instance.rightHandTransform);
			Main.reference.transform.localPosition = Main.pointerOffset;
			Main.reference.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
			Main.buttonCollider = Main.reference.GetComponent<SphereCollider>();
			if (Main.hidePointer)
			{
				Main.reference.GetComponent<Renderer>().enabled = false;
				return;
			}
			Main.reference.AddComponent<ColorChanger>().colors = Main.backgroundColor;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00097510 File Offset: 0x00095710
		public static GameObject CreateMenu()
		{
			if (Main.clickGUI)
			{
				Main.menu = AssetUtilities.LoadObject<GameObject>("ClickGUI");
				Main.menu.transform.localScale *= Main.menuScale * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
				Settings.InitializeClickGUI();
				Main.RecenterMenu();
				return Main.menu;
			}
			Main.menu = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(Main.menu.GetComponent<BoxCollider>());
			Object.Destroy(Main.menu.GetComponent<Renderer>());
			Main.menu.transform.localScale = new Vector3(0.1f, 0.3f, 0.3825f);
			if (Main.annoyingMode)
			{
				Main.menu.transform.localScale = new Vector3(0.1f, Random.Range(10f, 40f) / 100f, 0.3825f);
				Main.backgroundColor = new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue))
				};
				Main.buttonColors[0] = new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue))
				};
				Main.buttonColors[1] = new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue))
				};
				Main.textColors[0] = new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue))
				};
				Main.textColors[1] = new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue))
				};
				Main.textColors[2] = new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue), RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue))
				};
			}
			Main.menuBackground = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(Main.menuBackground.GetComponent<BoxCollider>());
			Main.menuBackground.transform.parent = Main.menu.transform;
			Main.menuBackground.transform.localPosition = new Vector3(0.5f, 0f, 0f);
			Main.menuBackground.transform.rotation = Quaternion.identity;
			Main.menuBackground.transform.localScale = (Main.thinMenu ? new Vector3(0.1f, 1f, 1f) : new Vector3(0.1f, 1.5f, 1f));
			if (Main.innerOutline || Main.themeType == 32)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				Object.Destroy(gameObject.GetComponent<BoxCollider>());
				gameObject.transform.parent = Main.menuBackground.transform;
				gameObject.transform.rotation = Quaternion.identity;
				gameObject.transform.localPosition = new Vector3(0f, -0.4840625f, 0f);
				gameObject.transform.localScale = new Vector3(1.025f, 0.0065f, 0.98f);
				gameObject.AddComponent<ColorChanger>().colors = Main.buttonColors[1];
				GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
				Object.Destroy(gameObject2.GetComponent<BoxCollider>());
				gameObject2.transform.parent = Main.menuBackground.transform;
				gameObject2.transform.rotation = Quaternion.identity;
				gameObject2.transform.localPosition = new Vector3(0f, 0.4840625f, 0f);
				gameObject2.transform.localScale = new Vector3(1.025f, 0.0065f, 0.98f);
				gameObject2.AddComponent<ColorChanger>().colors = Main.buttonColors[1];
				GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Cube);
				Object.Destroy(gameObject3.GetComponent<BoxCollider>());
				gameObject3.transform.parent = Main.menuBackground.transform;
				gameObject3.transform.rotation = Quaternion.identity;
				gameObject3.transform.localPosition = new Vector3(0f, 0f, -0.4875f);
				gameObject3.transform.localScale = new Vector3(1.025f, 0.968125f, 0.005f);
				gameObject3.AddComponent<ColorChanger>().colors = Main.buttonColors[1];
				GameObject gameObject4 = GameObject.CreatePrimitive(PrimitiveType.Cube);
				Object.Destroy(gameObject4.GetComponent<BoxCollider>());
				gameObject4.transform.parent = Main.menuBackground.transform;
				gameObject4.transform.rotation = Quaternion.identity;
				gameObject4.transform.localPosition = new Vector3(0f, 0f, 0.4875f);
				gameObject4.transform.localScale = new Vector3(1.025f, 0.968125f, 0.005f);
				gameObject4.AddComponent<ColorChanger>().colors = Main.buttonColors[1];
			}
			if (Main.themeType == 23 || Main.themeType == 24 || Main.themeType == 25 || Main.themeType == 61)
			{
				Renderer component = Main.menuBackground.GetComponent<Renderer>();
				int i = Main.themeType;
				switch (i)
				{
				case 23:
					if (Main.pride == null)
					{
						Main.pride = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Themes/pride.png", "Images/Themes/pride.png");
						Main.pride.filterMode = FilterMode.Point;
						Main.pride.wrapMode = TextureWrapMode.Clamp;
					}
					component.material.shader = Shader.Find("Universal Render Pipeline/Unlit");
					component.material.color = Color.white;
					component.material.mainTexture = Main.pride;
					break;
				case 24:
					if (Main.trans == null)
					{
						Main.trans = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Themes/trans.png", "Images/Themes/trans.png");
						Main.trans.filterMode = FilterMode.Point;
						Main.trans.wrapMode = TextureWrapMode.Clamp;
					}
					component.material.shader = Shader.Find("Universal Render Pipeline/Unlit");
					component.material.color = Color.white;
					component.material.mainTexture = Main.trans;
					break;
				case 25:
					if (Main.gay == null)
					{
						Main.gay = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Themes/mlm.png", "Images/Themes/mlm.png");
						Main.gay.filterMode = FilterMode.Point;
						Main.gay.wrapMode = TextureWrapMode.Clamp;
					}
					component.material.shader = Shader.Find("Universal Render Pipeline/Unlit");
					component.material.color = Color.white;
					component.material.mainTexture = Main.gay;
					break;
				default:
					if (i == 61)
					{
						if (Main.videoPlayer == null)
						{
							Main.videoPlayer = new GameObject("SeralythReborn_VideoPlayer").AddComponent<VideoPlayer>();
							Main.videoPlayer.playOnAwake = true;
							Main.videoPlayer.isLooping = true;
							Main.videoPlayer.url = "https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Videos/Themes/badapple.mp4";
							RenderTexture renderTexture = new RenderTexture(192, 144, 0);
							renderTexture.Create();
							Main.videoPlayer.targetTexture = renderTexture;
						}
						component.material.shader = Shader.Find("Universal Render Pipeline/Unlit");
						component.material.color = Color.white;
						component.material.SetTexture("_BaseMap", Main.videoPlayer.targetTexture);
						Main.videoPlayer.time = (double)Main.badAppleTime;
					}
					break;
				}
			}
			else if (Main.doCustomMenuBackground)
			{
				Main.menuBackground.GetComponent<Renderer>().material.shader = Shader.Find("Universal Render Pipeline/Unlit");
				Main.menuBackground.GetComponent<Renderer>().material.color = Color.white;
				Main.menuBackground.GetComponent<Renderer>().material.mainTexture = Main.customMenuBackgroundImage;
			}
			else
			{
				Main.menuBackground.AddComponent<ColorChanger>().colors = Main.menuBackgroundColor;
			}
			Main.FollowMenuSettings(Main.menuBackground, false);
			Main.canvasObj = new GameObject();
			Main.canvasObj.transform.parent = Main.menu.transform;
			Canvas canvas = Main.canvasObj.AddComponent<Canvas>();
			if (Main.hideTextOnCamera)
			{
				Main.canvasObj.layer = 19;
			}
			CanvasScaler canvasScaler = Main.canvasObj.AddComponent<CanvasScaler>();
			canvas.renderMode = RenderMode.WorldSpace;
			canvasScaler.dynamicPixelsPerUnit = 2500f;
			Main.canvasObj.AddComponent<GraphicRaycaster>();
			if (!Main.hidetitle)
			{
				Main.title = new GameObject
				{
					transform = 
					{
						parent = Main.canvasObj.transform
					}
				}.AddComponent<TextMeshPro>();
				Main.title.font = Main.activeFont;
				Main.title.text = (Main.translate ? "SeralythReborn" : "<b>SeralythReborn</b>");
				if (Main.doCustomName)
				{
					Main.title.text = Main.customMenuName;
				}
				if (Main.annoyingMode)
				{
					string[] array = new string[]
					{
						"ModderX",
						"ShibaGT Gold",
						"Kman Menu",
						"WM TROLLING MENU",
						"ShibaGT Dark",
						"ShibaGT-X v5.5",
						"ii stupid",
						"ii's <b>Stupid</b> Menu",
						"bvunt menu",
						"GorillaTaggingKid Menu",
						"fart",
						"steal.lol",
						"Unttile menu"
					};
					if (Random.Range(1, 5) == 2)
					{
						TMP_Text tmp_Text = Main.title;
						string str = array[Random.Range(0, array.Length)];
						string str2 = " v";
						int i = Random.Range(8, 159);
						tmp_Text.text = str + str2 + i.ToString();
					}
				}
				Main.title.text = Main.FollowMenuSettings(Main.title.text, !Main.doCustomName, true);
				if (!Main.noPageNumber)
				{
					TextMeshPro textMeshPro = Main.title;
					textMeshPro.text += string.Format(" <color=grey>[</color><color=white>{0}</color><color=grey>]</color>", (Main.pageScrolling ? Main.pageOffset : Main.pageNumber) + 1);
				}
				if (Main.gradientTitle)
				{
					Main.title.text = Main.RichtextGradient(Main.NoRichtextTags(Main.title.text, ""), new GradientColorKey[]
					{
						new GradientColorKey(Main.BrightenColor(Main.buttonColors[0].GetColor(0), 0.5f), 0f),
						new GradientColorKey(Main.BrightenColor(Main.buttonColors[0].GetColor(0), 0.95f), 0.5f),
						new GradientColorKey(Main.BrightenColor(Main.buttonColors[0].GetColor(0), 0.5f), 1f)
					});
				}
				if (Main.animatedTitle)
				{
					string text = Main.doCustomName ? Main.NoRichtextTags(Main.customMenuName, "") : "Seralyth Reborn";
					int num = (int)Mathf.PingPong(Time.time / 0.25f, (float)text.Length);
					Main.title.text = ((num > 0) ? text.Substring(0, num) : "");
				}
				Main.title.fontSize = 1f;
				Main.title.AddComponent<UIColorChanger>().colors = Main.textColors[0];
				Main.title.richText = true;
				Main.title.fontStyle = Main.activeFontStyle;
				Main.title.alignment = TextAlignmentOptions.Center;
				Main.title.enableAutoSizing = true;
				Main.title.fontSizeMin = 0f;
				RectTransform component2 = Main.title.GetComponent<RectTransform>();
				component2.localPosition = Vector3.zero;
				component2.sizeDelta = new Vector2(0.28f, 0.05f);
				if (Main.NoAutoSizeText)
				{
					component2.sizeDelta = new Vector2(0.28f, 0.015f);
				}
				if (Main.hideTextOnCamera)
				{
					component2.gameObject.layer = 19;
				}
				component2.localPosition = new Vector3(0.06f, 0f, 0.165f);
				component2.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
				Main.FollowMenuSettings(Main.title, null);
			}
			if (!Main.backgroundColor.transparent)
			{
				TextMeshPro textMeshPro2 = new GameObject
				{
					transform = 
					{
						parent = Main.canvasObj.transform
					}
				}.AddComponent<TextMeshPro>();
				textMeshPro2.font = Main.activeFont;
				textMeshPro2.text = "Build 5.0.1";
				textMeshPro2.text = Main.FollowMenuSettings(textMeshPro2.text, true, false);
				textMeshPro2.fontSize = 1f;
				textMeshPro2.AddComponent<UIColorChanger>().colors = Main.textColors[0];
				textMeshPro2.richText = true;
				textMeshPro2.fontStyle = Main.activeFontStyle;
				textMeshPro2.alignment = TextAlignmentOptions.Right;
				textMeshPro2.enableAutoSizing = true;
				textMeshPro2.fontSizeMin = 0f;
				RectTransform component3 = textMeshPro2.GetComponent<RectTransform>();
				component3.localPosition = Vector3.zero;
				component3.sizeDelta = new Vector2(0.28f, 0.02f);
				component3.position = (Main.thinMenu ? new Vector3(0.04f, 0f, -0.17f) : new Vector3(0.04f, 0.07f, -0.17f));
				component3.rotation = Quaternion.Euler(new Vector3(0f, 90f, 90f));
				Main.FollowMenuSettings(textMeshPro2, null);
				if (!Main.disableWatermark)
				{
					Main.watermarkImage = new GameObject
					{
						transform = 
						{
							parent = Main.canvasObj.transform
						}
					}.AddComponent<Image>();
					if (Main.watermarkMat == null)
					{
						Main.watermarkMat = new Material(Main.watermarkImage.material);
					}
					Main.watermarkImage.material = Main.watermarkMat;
					Main.watermarkImage.material.SetTexture("_MainTex", Main.customWatermark ?? AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.icon.png"));
					RectTransform component4 = Main.watermarkImage.GetComponent<RectTransform>();
					component4.localPosition = Vector3.zero;
					component4.sizeDelta = new Vector2(0.15f, 0.15f);
					component4.localPosition = new Vector3(0.04f, 0f, 0f);
					Main.FollowMenuSettings(Main.watermarkImage);
					component4.localRotation = Quaternion.Euler(new Vector3(0f, 90f, 90f - (Main.rockWatermark ? (Mathf.Sin(Time.time * 2f) * 10f) : 0f)));
					if (Main.customWatermark == null)
					{
						Main.watermarkImage.AddComponent<UIColorChanger>().colors = Main.textColors[0];
					}
					else
					{
						Main.watermarkImage.material.color = Color.white;
					}
				}
			}
			if (!Main.disableFpsCounter)
			{
				TextMeshPro textMeshPro3 = new GameObject
				{
					transform = 
					{
						parent = Main.canvasObj.transform
					}
				}.AddComponent<TextMeshPro>();
				textMeshPro3.font = Main.activeFont;
				string text2 = Main.ftCount ? string.Format("FT: {0} ms", Mathf.Floor(1f / Main.lastDeltaTime * 10000f) / 10f) : string.Format("FPS: {0}", Main.lastDeltaTime);
				if (Main.hidetitle && !Main.noPageNumber)
				{
					text2 += "      ";
				}
				if (Main.hidetitle && !Main.noPageNumber)
				{
					string str3 = text2;
					string str4 = "Page ";
					int i = Main.pageNumber + 1;
					text2 = str3 + str4 + i.ToString();
				}
				textMeshPro3.text = Main.FollowMenuSettings(text2, false, false);
				textMeshPro3.AddComponent<UIColorChanger>().colors = Main.textColors[0];
				Main.fpsCount = textMeshPro3;
				textMeshPro3.fontSize = 1f;
				textMeshPro3.richText = true;
				textMeshPro3.SafeSetFontStyle(Main.activeFontStyle);
				textMeshPro3.SafeSetAlignment(TextAlignmentOptions.Center);
				textMeshPro3.SafeSetOverflowMode(TextOverflowModes.Overflow);
				textMeshPro3.enableAutoSizing = true;
				textMeshPro3.fontSizeMin = 0f;
				RectTransform component5 = textMeshPro3.GetComponent<RectTransform>();
				component5.sizeDelta = (Main.NoAutoSizeText ? new Vector2(9f, 0.015f) : new Vector2(0.28f, 0.02f));
				component5.localPosition = new Vector3(0.06f, 0f, Main.hidetitle ? 0.175f : 0.135f);
				component5.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
				if (Main.hideTextOnCamera)
				{
					component5.gameObject.layer = 19;
				}
				Main.FollowMenuSettings(textMeshPro3, null);
			}
			float num2 = -0.3f;
			if (!Main.disableDisconnectButton)
			{
				Main.AddButton(-0.3f, -1, Buttons.GetIndex("Disconnect"));
				num2 -= Main.ButtonDistance;
			}
			if (Main.quickActions.Count > 0)
			{
				foreach (string text3 in Enumerable.ToList<string>(Main.quickActions))
				{
					ButtonInfo index = Buttons.GetIndex(text3);
					if (index == null)
					{
						Main.quickActions.Remove(text3);
					}
					else
					{
						Main.AddButton(num2, -1, index);
						num2 -= Main.ButtonDistance;
					}
				}
			}
			if (!Main.disableSearchButton)
			{
				Main.AddSearchButton();
				if (!Main.disableReturnButton && Buttons.CurrentCategoryName != "Main")
				{
					Main.AddReturnButton(true);
				}
			}
			else if (!Main.disableReturnButton && Buttons.CurrentCategoryName != "Main")
			{
				Main.AddReturnButton(false);
			}
			if (Main.enableDebugButton)
			{
				Main.AddDebugButton();
			}
			else if (ServerData.OutdatedVersion)
			{
				Main.AddUpdateButton();
			}
			if (!Main.disablePageButtons && Main.CurrentPrompt == null && !Main.pageScrolling)
			{
				Main.AddPageButtons();
			}
			if (Main.inTextInput)
			{
				GameObject gameObject5 = GameObject.CreatePrimitive(PrimitiveType.Cube);
				if (!UnityInput.GetKey(Key.Q) && !Main.isKeyboardPc)
				{
					gameObject5.layer = 2;
				}
				gameObject5.GetComponent<BoxCollider>().isTrigger = true;
				gameObject5.transform.parent = Main.menu.transform;
				gameObject5.transform.rotation = Quaternion.identity;
				gameObject5.transform.localScale = (Main.thinMenu ? new Vector3(0.09f, 0.9f, Main.ButtonDistance * 0.8f) : new Vector3(0.09f, 1.3f, Main.ButtonDistance * 0.8f));
				gameObject5.transform.localPosition = new Vector3(0.56f, 0f, 0.28f - (float)Main.buttonOffset * Main.ButtonDistance);
				gameObject5.AddComponent<ColorChanger>().colors = Main.buttonColors[0];
				Main.FollowMenuSettings(gameObject5, true);
				Main.keyboardInputObject = new GameObject
				{
					transform = 
					{
						parent = Main.canvasObj.transform
					}
				}.AddComponent<TextMeshPro>();
				Main.keyboardInputObject.font = Main.activeFont;
				Main.keyboardInputObject.text = Main.FollowMenuSettings(Main.keyboardInput, false, false) + ((Time.time % 1f > 0.5f) ? "|" : "");
				Main.keyboardInputObject.richText = true;
				Main.keyboardInputObject.fontSize = 1f;
				if (Main.joystickMenu && Main.joystickButtonSelected == 0 && Main.themeType == 29)
				{
					Main.keyboardInputObject.color = Color.red;
				}
				else
				{
					Main.keyboardInputObject.AddComponent<UIColorChanger>().colors = Main.textColors[1];
				}
				Main.keyboardInputObject.alignment = TextAlignmentOptions.Center;
				Main.keyboardInputObject.fontStyle = Main.activeFontStyle;
				Main.keyboardInputObject.enableAutoSizing = true;
				Main.keyboardInputObject.fontSizeMin = 0f;
				RectTransform component6 = Main.keyboardInputObject.GetComponent<RectTransform>();
				component6.localPosition = Vector3.zero;
				component6.sizeDelta = new Vector2(0.2f, 0.03f * (Main.ButtonDistance / 0.1f));
				if (Main.NoAutoSizeText)
				{
					component6.sizeDelta = new Vector2(9f, 0.015f);
				}
				if (Main.hideTextOnCamera)
				{
					component6.gameObject.layer = 19;
				}
				component6.localPosition = new Vector3(0.064f, 0f, 0.111f - (float)Main.buttonOffset * Main.ButtonDistance / 2.6f);
				component6.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
				Main.FollowMenuSettings(Main.keyboardInputObject, null);
			}
			if (Main.promptVideoPlayer != null)
			{
				Main.promptVideoPlayer.Stop();
				Main.promptVideoPlayer.gameObject.Destroy();
				Main.promptVideoPlayer = null;
			}
			if (Main.CurrentPrompt != null)
			{
				Main.RenderPrompt();
			}
			else
			{
				int num3 = 0;
				try
				{
					ButtonInfo[] array3;
					if (Main.isSearching)
					{
						List<ButtonInfo> list = new List<ButtonInfo>();
						if (Main.nonGlobalSearch && Buttons.CurrentCategoryName != "Main")
						{
							foreach (ButtonInfo buttonInfo in Buttons.buttons[Buttons.CurrentCategoryIndex])
							{
								try
								{
									List<string> list2 = (buttonInfo.aliases == null) ? new List<string>() : Enumerable.ToList<string>(buttonInfo.aliases);
									list2.Add(buttonInfo.overlapText ?? buttonInfo.buttonText);
									if (Enumerable.Any<string>(list2, (string buttonText) => buttonText.ClearTags().Replace(" ", "").ToLower().Contains(Main.keyboardInput.Replace(" ", "").ToLower())))
									{
										list.Add(buttonInfo);
									}
								}
								catch
								{
								}
							}
						}
						else
						{
							int num4 = 0;
							foreach (ButtonInfo[] array2 in Buttons.buttons)
							{
								foreach (ButtonInfo buttonInfo2 in array2)
								{
									try
									{
										if (((!Buttons.categoryNames[num4].Contains("Admin") && !(Buttons.categoryNames[num4] == "Mod Givers")) || Main.isAdmin) && (!buttonInfo2.detected || Main.allowDetected))
										{
											List<string> list3 = (buttonInfo2.aliases == null) ? new List<string>() : Enumerable.ToList<string>(buttonInfo2.aliases);
											list3.Add(buttonInfo2.overlapText ?? buttonInfo2.buttonText);
											if (Enumerable.Any<string>(list3, (string buttonText) => buttonText.ClearTags().Replace(" ", "").ToLower().Contains(Main.keyboardInput.Replace(" ", "").ToLower())))
											{
												list.Add(buttonInfo2);
											}
										}
									}
									catch
									{
									}
								}
								num4++;
							}
						}
						num3++;
						array3 = list.ToArray();
					}
					else if (Main.annoyingMode && Random.Range(1, 5) == 3)
					{
						array3 = Enumerable.ToArray<ButtonInfo>(Enumerable.Repeat<ButtonInfo>(Buttons.GetIndex("Disconnect"), 15));
					}
					else
					{
						string currentCategoryName = Buttons.CurrentCategoryName;
						if (!(currentCategoryName == "Main"))
						{
							if (!(currentCategoryName == "Favorite Mods"))
							{
								if (!(currentCategoryName == "Enabled Mods"))
								{
									array3 = Buttons.buttons[Buttons.CurrentCategoryIndex];
								}
								else
								{
									List<ButtonInfo> list4 = new List<ButtonInfo>();
									int categoryIndex = 0;
									Func<ButtonInfo, bool> <>9__5;
									foreach (ButtonInfo[] array4 in Buttons.buttons)
									{
										List<ButtonInfo> list5 = list4;
										IEnumerable<ButtonInfo> enumerable = array4;
										Func<ButtonInfo, bool> func;
										if ((func = <>9__5) == null)
										{
											func = (<>9__5 = ((ButtonInfo v) => v.enabled && (!Main.hideSettings || !Buttons.categoryNames[categoryIndex].Contains("Settings")) && (!Main.hideMacros || !Buttons.categoryNames[categoryIndex].Contains("Macro"))));
										}
										list5.AddRange(Enumerable.Where<ButtonInfo>(enumerable, func));
										int j = categoryIndex;
										categoryIndex = j + 1;
									}
									list4 = Enumerable.ToList<ButtonInfo>(Enumerable.OrderBy<ButtonInfo, string>(list4, (ButtonInfo v) => v.buttonText));
									list4.Insert(0, Buttons.GetIndex("Exit Enabled Mods"));
									array3 = list4.ToArray();
								}
							}
							else
							{
								foreach (string item in Enumerable.ToList<string>(Enumerable.Where<string>(Main.favorites, (string favoriteMod) => Buttons.GetIndex(favoriteMod) == null)))
								{
									Main.favorites.Remove(item);
								}
								array3 = Main.StringsToInfos(Main.favorites.ToArray());
							}
						}
						else
						{
							List<ButtonInfo> list6 = new List<ButtonInfo>();
							foreach (ButtonInfo buttonInfo3 in Buttons.buttons[Buttons.CurrentCategoryIndex])
							{
								if (!Main.skipButtons.Contains(buttonInfo3.buttonText))
								{
									list6.Add(buttonInfo3);
								}
							}
							array3 = list6.ToArray();
						}
					}
					if (!Main.isAdmin)
					{
						array3 = Enumerable.ToArray<ButtonInfo>(Enumerable.Where<ButtonInfo>(array3, (ButtonInfo b) => !b.adminOnly));
					}
					if (array3.Length == 0 || (array3.Length == 1 && Enumerable.FirstOrDefault<ButtonInfo>(array3).toolTip.Contains("Returns you back to the")))
					{
						array3 = array3.AddToArray(new ButtonInfo
						{
							buttonText = "This category seems to be empty.",
							legal = true,
							label = true
						});
					}
					if (Buttons.GetIndex("Alphabetize Menu").enabled || Main.isSearching)
					{
						array3 = Main.StringsToInfos(Main.Alphabetize(Main.InfosToStrings(array3)));
					}
					if (!Main.longmenu)
					{
						array3 = Enumerable.ToArray<ButtonInfo>(Enumerable.Take<ButtonInfo>(Enumerable.Skip<ButtonInfo>(array3, Main.pageNumber * (Main.PageSize - num3) + Main.pageOffset), Main.PageSize - num3));
					}
					for (int k = 0; k < array3.Length; k++)
					{
						Main.AddButton((float)(k + num3 + Main.buttonOffset) * Main.ButtonDistance, k, array3[k]);
					}
				}
				catch (Exception arg)
				{
					LogManager.Log(string.Format("Menu draw is erroring, returning to home page\nException: {0}", arg));
					Buttons.CurrentCategoryName = "Main";
				}
			}
			Main.RecenterMenu();
			if (Main.themeType == 48)
			{
				for (int l = 0; l < 15; l++)
				{
					GameObject gameObject6 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject6.transform.position = Main.menuBackground.transform.position;
					gameObject6.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
					Object.Destroy(gameObject6.GetComponent<BoxCollider>());
					Object.Destroy(gameObject6, 2f);
					gameObject6.GetComponent<Renderer>().material.shader = Shader.Find("Universal Render Pipeline/Unlit");
					gameObject6.GetComponent<Renderer>().material.color = Color.white;
					if (Main.cannabisMat == null)
					{
						Main.cannabisMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"))
						{
							color = Color.white
						};
						if (Main.cann == null)
						{
							Main.cann = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Themes/cannabis.png", "Images/Themes/cannabis.png");
						}
						Main.cannabisMat.mainTexture = Main.cann;
						Main.cannabisMat.SetFloat("_Surface", 1f);
						Main.cannabisMat.SetFloat("_Blend", 0f);
						Main.cannabisMat.SetFloat("_SrcBlend", 5f);
						Main.cannabisMat.SetFloat("_DstBlend", 10f);
						Main.cannabisMat.SetFloat("_ZWrite", 0f);
						Main.cannabisMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
						Main.cannabisMat.renderQueue = 3000;
					}
					gameObject6.GetComponent<Renderer>().material = Main.cannabisMat;
					Rigidbody rigidbody = gameObject6.AddComponent(typeof(Rigidbody)) as Rigidbody;
					rigidbody.position = Main.menuBackground.transform.position;
					rigidbody.linearVelocity = new Vector3(Random.Range(-3f, 3f), Random.Range(3f, 5f), Random.Range(-3f, 3f));
					rigidbody.angularVelocity = new Vector3(Random.Range(-3f, 3f), Random.Range(-3f, 3f), Random.Range(-3f, 3f));
				}
			}
			Main.menu.transform.localScale *= ((Main.scaleWithPlayer && XRSettings.isDeviceActive) ? (GTPlayer.Instance.scale * Main.menuScale) : Main.menuScale);
			return Main.menu;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0009915C File Offset: 0x0009735C
		public static void RecenterMenu()
		{
			bool flag = UnityInput.GetKey(Key.Q) || (Main.inTextInput && Main.isKeyboardPc);
			if (Main.clickGUI)
			{
				if (Main.recenterPosition == null || Vector3.Distance(Main.recenterPosition.Value, GorillaTagger.Instance.bodyCollider.transform.TransformPoint(new Vector3(0f, 0f, 1.5f))) > 1f)
				{
					Main.menu.transform.position = GorillaTagger.Instance.bodyCollider.transform.TransformPoint(new Vector3(0f, 0f, 1.5f));
					Main.menu.transform.position = new Vector3(Main.menu.transform.position.x, GorillaTagger.Instance.headCollider.transform.position.y + 0.15f, Main.menu.transform.position.z);
					Main.menu.transform.LookAt(GorillaTagger.Instance.bodyCollider.transform);
					Main.menu.transform.rotation = Quaternion.Euler(0f, Main.menu.transform.eulerAngles.y + 180f, 0f);
					Main.recenterPosition = new Vector3?(Main.menu.transform.position);
					Main.recenterRotation = new Quaternion?(Main.menu.transform.rotation);
				}
				Main.menu.transform.position = ((Main.clickGUI && !XRSettings.isDeviceActive) ? Vector3.zero : Main.recenterPosition.Value);
				Main.menu.transform.rotation = ((Main.clickGUI && !XRSettings.isDeviceActive) ? Quaternion.identity : (Main.recenterRotation ?? Main.menu.transform.rotation));
			}
			else if (Main.joystickMenu)
			{
				Main.menu.transform.position = GorillaTagger.Instance.headCollider.transform.TransformPoint(Main.joystickMenuPositions[Main.joystickMenuPosition]);
				Main.menu.transform.LookAt(GorillaTagger.Instance.headCollider.transform);
				Vector3 vector = Main.menu.transform.rotation.eulerAngles;
				vector += new Vector3(-90f, 0f, -90f);
				Main.menu.transform.rotation = Quaternion.Euler(vector);
			}
			else if (!Main.wristMenu)
			{
				if (Main.oneHand)
				{
					Main.menu.transform.position = GorillaTagger.Instance.headCollider.transform.TransformPoint(new Vector3(0f, -0.1f, 0.5f));
					Main.menu.transform.LookAt(GorillaTagger.Instance.headCollider.transform);
					Vector3 vector2 = Main.menu.transform.rotation.eulerAngles;
					vector2 += new Vector3(-90f, 0f, -90f);
					Main.menu.transform.rotation = Quaternion.Euler(vector2);
				}
				else if (Main.barkMenu && Main.barkMenuOpen)
				{
					if (Main.barkMenuGrabbed != null)
					{
						if (Main.barkMenuGrabbed.Value)
						{
							Main.menu.transform.position = GorillaTagger.Instance.leftHandTransform.position;
							Main.menu.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
						}
						else
						{
							Main.menu.transform.position = GorillaTagger.Instance.rightHandTransform.position;
							Vector3 vector3 = GorillaTagger.Instance.rightHandTransform.rotation.eulerAngles;
							vector3 += new Vector3(0f, 0f, 180f);
							Main.menu.transform.rotation = Quaternion.Euler(vector3);
						}
					}
					else
					{
						Main.menu.transform.position = GorillaTagger.Instance.bodyCollider.transform.TransformPoint(new Vector3(0f, 0f, 0.5f));
						Main.menu.transform.position = new Vector3(Main.menu.transform.position.x, GorillaTagger.Instance.headCollider.transform.position.y, Main.menu.transform.position.z);
						Main.menu.transform.LookAt(GorillaTagger.Instance.bodyCollider.transform);
						Main.menu.transform.rotation = Quaternion.Euler(0f, Main.menu.transform.eulerAngles.y, 0f);
						Vector3 vector4 = Main.menu.transform.rotation.eulerAngles;
						vector4 += new Vector3(-90f, 0f, -90f);
						Main.menu.transform.rotation = Quaternion.Euler(vector4);
					}
				}
				else
				{
					if (Main.rightHand || (Main.bothHands && ControllerInputPoller.instance.rightControllerSecondaryButton))
					{
						Main.menu.transform.position = GorillaTagger.Instance.rightHandTransform.position;
						Vector3 vector5 = GorillaTagger.Instance.rightHandTransform.rotation.eulerAngles;
						vector5 += new Vector3(0f, 0f, 180f);
						Main.menu.transform.rotation = Quaternion.Euler(vector5);
					}
					else
					{
						Main.menu.transform.position = GorillaTagger.Instance.leftHandTransform.position;
						Main.menu.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
					}
					if (Main.flipMenu)
					{
						Vector3 vector6 = Main.menu.transform.rotation.eulerAngles;
						vector6 += new Vector3(0f, 0f, 180f);
						Main.menu.transform.rotation = Quaternion.Euler(vector6);
					}
				}
			}
			else
			{
				Main.menu.transform.localPosition = Vector3.zero;
				Main.menu.transform.localRotation = Quaternion.identity;
				Main.menu.transform.position = (Main.rightHand ? (GorillaTagger.Instance.rightHandTransform.position + new Vector3(0f, 0.3f, 0f)) : (GorillaTagger.Instance.leftHandTransform.position + new Vector3(0f, 0.3f, 0f)));
				Main.menu.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
				Vector3 vector7 = Main.menu.transform.rotation.eulerAngles;
				vector7 += new Vector3(-90f, 0f, -90f);
				Main.menu.transform.rotation = Quaternion.Euler(vector7);
			}
			if (Main.inTextInput && !Main.isKeyboardPc && !Main.clickGUI)
			{
				Main.menu.transform.position = Main.menuSpawnPosition.transform.position;
				Main.menu.transform.rotation = Main.menuSpawnPosition.transform.rotation;
				Vector3 vector8 = Main.menu.transform.rotation.eulerAngles;
				vector8 += new Vector3(-90f, 90f, -90f);
				Main.menu.transform.rotation = Quaternion.Euler(vector8);
			}
			if (flag)
			{
				GameObject @object = Main.GetObject("Shoulder Camera");
				if (@object != null)
				{
					@object.transform.Find("CM vcam1").gameObject.SetActive(false);
				}
				if (Main.TPC != null)
				{
					Main.isOnPC = true;
					if (!XRSettings.isDeviceActive)
					{
						PrivateUIRoom.instance.ToggleLevelVisibility(true);
					}
					if (Main.joystickMenu)
					{
						Main.Toggle("Joystick Menu", false, false);
					}
					if (Main.watchMenu)
					{
						Main.Toggle("Watch Menu", false, false);
					}
					if (Main.physicalMenu)
					{
						Main.Toggle("Physical Menu", false, false);
					}
					Vector3[] array = new Vector3[6];
					int num = 0;
					Camera tpc = Main.TPC;
					array[num] = ((tpc != null) ? tpc.transform.position : GorillaTagger.Instance.headCollider.transform.position);
					array[1] = new Vector3(10f, 10f, 10f);
					array[2] = new Vector3(10f, 10f, 10f);
					array[3] = new Vector3(-67.9299f, 11.9144f, -84.2019f);
					array[4] = new Vector3(-63f, 3.634f, -65f);
					array[5] = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.forward * 1.2f;
					Vector3[] array2 = array;
					Main.TPC.transform.position = array2[Main.pcbg];
					if (Main.pcbg != 4 && Main.pcbg != 0)
					{
						Main.TPC.transform.rotation = Quaternion.identity;
					}
					if (Main.pcbg == 5)
					{
						if (Main.pcBackground == null)
						{
							Main.pcBackground = GameObject.CreatePrimitive(PrimitiveType.Cube);
							Main.pcBackground.transform.localScale = new Vector3(10f, 10f, 0.01f);
							Main.pcBackground.transform.transform.position = Main.TPC.transform.position + Main.TPC.transform.forward;
							Main.OnMenuClosed += delegate()
							{
								Object.Destroy(Main.pcBackground);
							};
						}
						Color currentColor = Main.menuBackgroundColor.GetCurrentColor(0f);
						Main.pcBackground.GetComponent<Renderer>().material.color = new Color32((byte)(currentColor.r * 50f), (byte)(currentColor.g * 50f), (byte)(currentColor.b * 50f), byte.MaxValue);
					}
					Main.menu.transform.parent = Main.TPC.transform;
					Main.menu.transform.position = Main.TPC.transform.position + Main.TPC.transform.forward * 0.5f;
					Main.menu.transform.rotation = ((Main.clickGUI && !XRSettings.isDeviceActive) ? Quaternion.identity : (Main.TPC.transform.rotation * Quaternion.Euler(-90f, 90f, 0f)));
					if (Main.reference != null)
					{
						if (Mouse.current.leftButton.isPressed && !Main.isMouseDown)
						{
							RaycastHit raycastHit;
							if (Physics.Raycast(Main.TPC.ScreenPointToRay(Mouse.current.position.ReadValue()), out raycastHit, 512f, Main.NoInvisLayerMask()))
							{
								ButtonCollider component = raycastHit.transform.gameObject.GetComponent<ButtonCollider>();
								if (component != null)
								{
									component.OnTriggerEnter(Main.buttonCollider);
									Main.buttonCooldown = -1f;
								}
							}
						}
						else
						{
							Main.reference.transform.position = new Vector3(999f, -999f, -999f);
						}
						Main.isMouseDown = Mouse.current.leftButton.isPressed;
					}
				}
			}
			else
			{
				Main.isOnPC = false;
			}
			if (Main.physicalMenu)
			{
				if (Main.physicalOpenPosition == Vector3.zero)
				{
					Main.physicalOpenPosition = Main.menu.transform.position;
					Main.physicalOpenRotation = Main.menu.transform.rotation;
				}
				Main.menu.transform.position = Main.physicalOpenPosition;
				Main.menu.transform.rotation = Main.physicalOpenRotation;
			}
			if ((Main.smoothMenuPosition || Main.smoothMenuRotation) && !Main.physicalMenu && (!Main.clickGUI || XRSettings.isDeviceActive))
			{
				if (!Main.smoothMenuInitialized)
				{
					Main.smoothTargetPosition = Main.menu.transform.position;
					Main.smoothTargetRotation = Main.menu.transform.rotation;
					Main.smoothMenuInitialized = true;
				}
				float t = 1f - Mathf.Exp(-Main.smoothMenuSpeed * Time.deltaTime);
				if (Main.smoothMenuPosition)
				{
					if (Vector3.Distance(Main.smoothTargetPosition, Main.menu.transform.position) > 2f)
					{
						Main.smoothTargetPosition = Main.menu.transform.position;
					}
					Main.smoothTargetPosition = Vector3.Lerp(Main.smoothTargetPosition, Main.menu.transform.position, t);
					Main.menu.transform.position = Main.smoothTargetPosition;
				}
				else
				{
					Main.smoothTargetPosition = Main.menu.transform.position;
				}
				if (Main.smoothMenuRotation)
				{
					if (Quaternion.Angle(Main.smoothTargetRotation, Main.menu.transform.rotation) > 60f)
					{
						Main.smoothTargetRotation = Main.menu.transform.rotation;
					}
					Main.smoothTargetRotation = Quaternion.Slerp(Main.smoothTargetRotation, Main.menu.transform.rotation, t);
					Main.menu.transform.rotation = Main.smoothTargetRotation;
					return;
				}
				Main.smoothTargetRotation = Main.menu.transform.rotation;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000A87 RID: 2695 RVA: 0x00099FA4 File Offset: 0x000981A4
		// (remove) Token: 0x06000A88 RID: 2696 RVA: 0x00099FD8 File Offset: 0x000981D8
		public static event Action OnMenuOpened;

		// Token: 0x06000A89 RID: 2697 RVA: 0x0009A00C File Offset: 0x0009820C
		public static void OpenMenu()
		{
			try
			{
				Action onMenuOpened = Main.OnMenuOpened;
				if (onMenuOpened != null)
				{
					onMenuOpened();
				}
			}
			catch
			{
			}
			if (Main.dynamicSounds)
			{
				SoundManager.Play(SoundManager.DefaultSounds["Open"], null, null, null, false, false, true, true);
			}
			Main.CreateMenu();
			if (Main.dynamicAnimations)
			{
				CoroutineManager.instance.StartCoroutine(Main.GrowCoroutine());
			}
			if (Main.particleSpawnEffect)
			{
				for (int i = 0; i < 25; i++)
				{
					GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
					gameObject.transform.position = Main.menu.transform.position;
					gameObject.transform.localScale = Vector3.one * (0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f));
					gameObject.AddComponent<CustomParticle>();
					Object.Destroy(gameObject.GetComponent<Collider>());
				}
			}
			Main.menuOpenCount++;
			if (Main.menuOpenCount == 100)
			{
				AchievementManager.UnlockAchievement(new AchievementManager.Achievement
				{
					name = "Persistent",
					description = "Open the menu 100 times.",
					icon = "Images/Achievements/persistent.png"
				});
			}
			if (Main.joystickMenu)
			{
				return;
			}
			if (Main.reference == null)
			{
				Main.CreateReference(null);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000A8A RID: 2698 RVA: 0x0009A160 File Offset: 0x00098360
		// (remove) Token: 0x06000A8B RID: 2699 RVA: 0x0009A194 File Offset: 0x00098394
		public static event Action OnMenuClosed;

		// Token: 0x06000A8C RID: 2700 RVA: 0x0009A1C8 File Offset: 0x000983C8
		public static void CloseMenu()
		{
			try
			{
				Action onMenuClosed = Main.OnMenuClosed;
				if (onMenuClosed != null)
				{
					onMenuClosed();
				}
			}
			catch
			{
			}
			GameObject @object = Main.GetObject("Shoulder Camera");
			if (@object != null)
			{
				@object.transform.Find("CM vcam1").gameObject.SetActive(true);
			}
			if (Main.dynamicSounds)
			{
				SoundManager.Play(SoundManager.DefaultSounds["Close"], null, null, null, false, false, true, true);
			}
			try
			{
				if ((Main.isOnPC || Main.keyboardWithToggleButton || Main.isKeyboardPc) && Main.TPC != null && Main.TPC.transform.parent.gameObject.name.Contains("CameraTablet"))
				{
					Main.isOnPC = false;
					Main.TPC.transform.position = Main.TPC.transform.parent.position;
					Main.TPC.transform.rotation = Main.TPC.transform.parent.rotation;
				}
			}
			catch
			{
			}
			VideoPlayer videoPlayer = Main.promptVideoPlayer;
			if (videoPlayer != null)
			{
				videoPlayer.Stop();
			}
			Main.smoothTargetPosition = Vector3.zero;
			Main.smoothTargetRotation = Quaternion.identity;
			Main.smoothMenuInitialized = false;
			Main.recenterPosition = null;
			if (Main.dynamicAnimations && !Main.explodeMenu)
			{
				CoroutineManager.instance.StartCoroutine(Main.ShrinkCoroutine());
				Object.Destroy(Main.reference);
				Main.reference = null;
				return;
			}
			if (!Main.dropOnRemove)
			{
				Object.Destroy(Main.menu);
				Main.menu = null;
				Object.Destroy(Main.reference);
				Main.reference = null;
				return;
			}
			if (Main.explodeMenu)
			{
				try
				{
					if (Main.dynamicSounds)
					{
						AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/explosion.ogg", "Audio/Menu/explosion.ogg", delegate(AudioClip clip)
						{
							Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
						});
					}
					foreach (GameObject gameObject in Enumerable.Select<GameObject, GameObject>(Main.menu.transform.Children(), (GameObject transform) => transform.gameObject))
					{
						gameObject.transform.SetParent(null, true);
						Rigidbody orAddComponent = gameObject.GetOrAddComponent<Rigidbody>();
						if (Main.zeroGravityMenu)
						{
							orAddComponent.useGravity = false;
						}
						if (Main.menuCollisions)
						{
							GameObject gameObject2 = new GameObject("Collision");
							gameObject2.transform.SetParent(gameObject.transform, false);
							gameObject2.layer = 3;
							gameObject2.AddComponent<BoxCollider>();
						}
						orAddComponent.linearVelocity = RandomUtilities.RandomVector3(5f);
						orAddComponent.angularVelocity = RandomUtilities.RandomVector3(50f);
						Object.Destroy(gameObject, 5f);
					}
					goto IL_42F;
				}
				catch
				{
					goto IL_42F;
				}
			}
			try
			{
				Rigidbody orAddComponent2 = Main.menu.GetOrAddComponent<Rigidbody>();
				if (Main.zeroGravityMenu)
				{
					orAddComponent2.useGravity = false;
				}
				if (Main.menuCollisions)
				{
					GameObject gameObject3 = new GameObject("Collision");
					gameObject3.transform.SetParent(Main.menuBackground.transform, false);
					gameObject3.layer = 3;
					gameObject3.AddComponent<BoxCollider>();
				}
				if (Main.rightHand || (Main.bothHands && Main.openedwithright))
				{
					orAddComponent2.linearVelocity = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false);
					orAddComponent2.angularVelocity = Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller").GetOrAddComponent<GorillaVelocityEstimator>().angularVelocity;
				}
				else
				{
					orAddComponent2.linearVelocity = GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0f, false);
					orAddComponent2.angularVelocity = Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller").GetOrAddComponent<GorillaVelocityEstimator>().angularVelocity;
				}
				if (Main.annoyingMode)
				{
					orAddComponent2.linearVelocity = RandomUtilities.RandomVector3(5f);
					orAddComponent2.angularVelocity = RandomUtilities.RandomVector3(50f);
				}
			}
			catch
			{
			}
			if (Main.menuTrail)
			{
				try
				{
					TrailRenderer trailRenderer = Main.menu.AddComponent<TrailRenderer>();
					trailRenderer.startColor = Main.backgroundColor.GetColor(0);
					trailRenderer.endColor = Main.backgroundColor.GetColor(1);
					trailRenderer.startWidth = 0.025f;
					trailRenderer.endWidth = 0f;
					trailRenderer.minVertexDistance = 0.05f;
					if (Main.smoothLines)
					{
						trailRenderer.numCapVertices = 10;
						trailRenderer.numCornerVertices = 5;
					}
					trailRenderer.material.shader = Shader.Find("Sprites/Default");
					trailRenderer.time = 2f;
				}
				catch
				{
				}
			}
			IL_42F:
			Object.Destroy(Main.menu, 5f);
			Main.menu = null;
			Object.Destroy(Main.reference);
			Main.reference = null;
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0009A6E0 File Offset: 0x000988E0
		private static void AddPageButtons()
		{
			ExtGradient color = Main.buttonColors[(Main.swapButtonColors > false) ? 1 : 0];
			switch (Main.pageButtonType)
			{
			case 1:
				Main.CreatePageButtonPair("PreviousPage", "NextPage", new Vector3(0.09f, 0.2f, 0.9f), new Vector3(0.56f, Main.thinMenu ? 0.65f : 0.9f, 0f), new Vector3(0.56f, Main.thinMenu ? -0.65f : -0.9f, 0f), new Vector3(0.064f, Main.thinMenu ? 0.195f : 0.267f, 0f), new Vector3(0.064f, Main.thinMenu ? -0.195f : -0.267f, 0f), color, null);
				return;
			case 2:
				Main.CreatePageButtonPair("PreviousPage", "NextPage", new Vector3(0.09f, Main.thinMenu ? 0.9f : 1.3f, Main.ButtonDistance * 0.8f), new Vector3(0.56f, 0f, 0.28f - Main.ButtonDistance * (float)(Main.buttonOffset - 2)), new Vector3(0.56f, 0f, 0.28f - Main.ButtonDistance * (float)(Main.buttonOffset - 1)), new Vector3(0.064f, 0f, 0.109f - Main.ButtonDistance * (float)(Main.buttonOffset - 2) / 2.55f), new Vector3(0.064f, 0f, 0.109f - Main.ButtonDistance * (float)(Main.buttonOffset - 1) / 2.55f), color, null);
				return;
			case 3:
			case 4:
				break;
			case 5:
				Main.CreatePageButtonPair("PreviousPage", "NextPage", new Vector3(0.09f, Main.hidetitle ? 0.1f : 0.3f, 0.05f), new Vector3(0.56f, (Main.thinMenu ? 0.299f : 0.499f) + (Main.hidetitle ? 0.1f : 0f), 0.355f + (Main.hidetitle ? 0.1f : 0f)), new Vector3(0.56f, (Main.thinMenu ? -0.299f : -0.499f) - (Main.hidetitle ? 0.1f : 0f), 0.355f + (Main.hidetitle ? 0.1f : 0f)), new Vector3(0.064f, (Main.thinMenu ? 0.09f : 0.15f) + (Main.hidetitle ? 0.035f : 0f), 0.135f + (Main.hidetitle ? 0.0375f : 0f)), new Vector3(0.064f, (Main.thinMenu ? -0.09f : -0.15f) - (Main.hidetitle ? 0.035f : 0f), 0.135f + (Main.hidetitle ? 0.0375f : 0f)), color, null);
				return;
			case 6:
				Main.CreatePageButtonPair("PreviousPage", "NextPage", new Vector3(0.09f, 0.102f, 0.08f), new Vector3(0.56f, Main.thinMenu ? 0.45f : 0.7f, -0.58f), new Vector3(0.56f, Main.thinMenu ? 0.45f : 0.7f, -0.58f) - new Vector3(0f, 0.16f, 0f), new Vector3(0.064f, Main.thinMenu ? 0.13461539f : 0.20940171f, -0.21481481f), new Vector3(0.064f, Main.thinMenu ? 0.13461539f : 0.20940171f, -0.21481481f) - new Vector3(0f, 0.0475f, 0f), color, new Vector2?(new Vector2(0.03f, 0.03f)));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0009AB0C File Offset: 0x00098D0C
		private static void RenderPrompt()
		{
			TextMeshPro textMeshPro = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<TextMeshPro>();
			textMeshPro.font = Main.activeFont;
			textMeshPro.text = Main.CurrentPrompt.Message;
			string text = Main.ExtractPromptImage(Main.CurrentPrompt.Message);
			if (text != null)
			{
				textMeshPro.text = textMeshPro.text.Replace("<" + text + ">", "");
			}
			textMeshPro.text = Main.FollowMenuSettings(textMeshPro.text, true, false);
			textMeshPro.fontSize = 1f;
			textMeshPro.lineSpacing = 0.8f;
			textMeshPro.AddComponent<UIColorChanger>().colors = Main.textColors[0];
			textMeshPro.richText = true;
			textMeshPro.fontStyle = Main.activeFontStyle;
			textMeshPro.alignment = TextAlignmentOptions.Center;
			textMeshPro.enableAutoSizing = true;
			textMeshPro.fontSizeMin = 0f;
			RectTransform component = textMeshPro.GetComponent<RectTransform>();
			component.sizeDelta = new Vector2(0.28f, Main.CurrentPrompt.IsText ? 0.25f : 0.28f);
			component.localPosition = new Vector3(0.06f, 0f, Main.CurrentPrompt.IsText ? -0.025f : 0f);
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			if (text != null)
			{
				string[] array = text.Split("/", StringSplitOptions.None);
				string fileName = array[array.Length - 1];
				string fileExtension = FileUtilities.GetFileExtension(fileName);
				Image image = new GameObject
				{
					transform = 
					{
						parent = Main.canvasObj.transform
					}
				}.AddComponent<Image>();
				component.sizeDelta = new Vector2(component.sizeDelta.x, 0.03f);
				component.localPosition = new Vector3(0.06f, 0f, 0.1f);
				if (Main.promptMat == null)
				{
					Main.promptMat = new Material(image.material);
				}
				image.material = Main.promptMat;
				RectTransform component2 = image.GetComponent<RectTransform>();
				component2.localPosition = Vector3.zero;
				component2.sizeDelta = new Vector2(0.2f, 0.2f);
				component2.localPosition = new Vector3(0.06f, 0f, textMeshPro.text.IsNullOrEmpty() ? 0f : -0.03f);
				component2.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
				Main.FollowMenuSettings(image);
				if (!(fileExtension == "png") && !(fileExtension == "jpg"))
				{
					if (!(fileExtension == "mp4") && !(fileExtension == "webm") && !(fileExtension == "mov"))
					{
						if (fileExtension == "mat")
						{
							image.material = Main.promptMaterial;
						}
					}
					else
					{
						Main.promptVideoPlayer = new GameObject("SeralythReborn_PromptVideoPlayer").AddComponent<VideoPlayer>();
						Main.promptVideoPlayer.playOnAwake = true;
						Main.promptVideoPlayer.isLooping = true;
						Main.promptVideoPlayer.url = text;
						RenderTexture renderTexture = new RenderTexture(192, 144, 0);
						renderTexture.Create();
						Main.promptVideoPlayer.targetTexture = renderTexture;
						image.material = Main.promptMat;
						image.material.color = Color.white;
						image.material.SetTexture("_MainTex", renderTexture);
					}
				}
				else
				{
					image.material.SetTexture("_MainTex", AssetUtilities.LoadTextureFromURL(text, fileName));
					image.material.color = Color.white;
				}
			}
			Main.FollowMenuSettings(textMeshPro, null);
			Main.joystickButtonSelected %= 2;
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			if (!UnityInput.GetKey(Key.Q) && (!Main.inTextInput || !Main.isKeyboardPc))
			{
				gameObject.layer = 2;
			}
			gameObject.GetComponent<BoxCollider>().isTrigger = true;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(0.09f, (Main.CurrentPrompt.DeclineText == null) ? 0.9f : 0.4375f, 0.08f);
			gameObject.transform.localPosition = new Vector3(0.56f, (Main.CurrentPrompt.DeclineText == null) ? 0f : 0.2375f, -0.43f);
			gameObject.AddComponent<ButtonCollider>().relatedText = "Accept Prompt";
			if (Main.lastClickedName != "Accept Prompt")
			{
				ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
				colorChanger.colors = Main.buttonColors[0];
				if (Main.joystickMenu && Main.joystickButtonSelected == 0)
				{
					Main.joystickSelectedButton = "Accept Prompt";
					ExtGradient extGradient = colorChanger.colors.Clone();
					extGradient.SetColor(0, Color.red, true);
					colorChanger.colors = extGradient;
				}
			}
			else
			{
				CoroutineManager.instance.StartCoroutine(Main.ButtonClick(0, gameObject.GetComponent<Renderer>()));
			}
			TextMeshPro textMeshPro2 = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<TextMeshPro>();
			textMeshPro2.font = Main.activeFont;
			textMeshPro2.fontStyle = Main.activeFontStyle;
			textMeshPro2.text = Main.FollowMenuSettings(Main.CurrentPrompt.AcceptText, true, false);
			textMeshPro2.fontSize = 1f;
			textMeshPro2.alignment = TextAlignmentOptions.Center;
			textMeshPro2.enableAutoSizing = true;
			textMeshPro2.fontSizeMin = 0f;
			textMeshPro2.AddComponent<UIColorChanger>().colors = Main.textColors[1];
			RectTransform component3 = textMeshPro2.GetComponent<RectTransform>();
			component3.sizeDelta = new Vector2(0.2f, 0.03f);
			if (Main.arrowType == 11)
			{
				component3.sizeDelta = new Vector2(component3.sizeDelta.x, component3.sizeDelta.y * 6f);
			}
			if (Main.NoAutoSizeText)
			{
				component3.sizeDelta = new Vector2(9f, 0.015f);
			}
			if (Main.hideTextOnCamera)
			{
				component3.gameObject.layer = 19;
			}
			component3.localPosition = new Vector3(0.064f, (Main.CurrentPrompt.DeclineText != null) ? 0.075f : 0f, -0.16f);
			component3.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(textMeshPro2, null);
			Main.FollowMenuSettings(gameObject, true);
			if (Main.CurrentPrompt.DeclineText == null)
			{
				return;
			}
			GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
			if (!UnityInput.GetKey(Key.Q) && (!Main.inTextInput || !Main.isKeyboardPc))
			{
				gameObject2.layer = 2;
			}
			gameObject2.GetComponent<BoxCollider>().isTrigger = true;
			gameObject2.transform.parent = Main.menu.transform;
			gameObject2.transform.rotation = Quaternion.identity;
			gameObject2.transform.localScale = new Vector3(0.09f, 0.4375f, 0.08f);
			gameObject2.transform.localPosition = new Vector3(0.56f, -0.2375f, -0.43f);
			gameObject2.AddComponent<ButtonCollider>().relatedText = "Decline Prompt";
			if (Main.lastClickedName != "Decline Prompt")
			{
				ColorChanger colorChanger2 = gameObject2.AddComponent<ColorChanger>();
				colorChanger2.colors = Main.buttonColors[0];
				if (Main.joystickMenu && Main.joystickButtonSelected == 1)
				{
					Main.joystickSelectedButton = "Decline Prompt";
					ExtGradient extGradient2 = colorChanger2.colors.Clone();
					extGradient2.SetColor(0, Color.red, true);
					colorChanger2.colors = extGradient2;
				}
			}
			else
			{
				CoroutineManager.instance.StartCoroutine(Main.ButtonClick(1, gameObject2.GetComponent<Renderer>()));
			}
			TextMeshPro textMeshPro3 = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<TextMeshPro>();
			textMeshPro3.font = Main.activeFont;
			textMeshPro3.fontStyle = Main.activeFontStyle;
			textMeshPro3.text = Main.FollowMenuSettings(Main.CurrentPrompt.DeclineText, true, false);
			textMeshPro3.fontSize = 1f;
			textMeshPro3.alignment = TextAlignmentOptions.Center;
			textMeshPro3.enableAutoSizing = true;
			textMeshPro3.fontSizeMin = 0f;
			textMeshPro3.AddComponent<UIColorChanger>().colors = Main.textColors[1];
			RectTransform component4 = textMeshPro3.GetComponent<RectTransform>();
			component4.sizeDelta = new Vector2(0.2f, 0.03f);
			if (Main.arrowType == 11)
			{
				component4.sizeDelta = new Vector2(component4.sizeDelta.x, component4.sizeDelta.y * 6f);
			}
			if (Main.NoAutoSizeText)
			{
				component4.sizeDelta = new Vector2(9f, 0.015f);
			}
			if (Main.hideTextOnCamera)
			{
				component4.gameObject.layer = 19;
			}
			component4.localPosition = new Vector3(0.064f, -0.075f, -0.16f);
			component4.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(textMeshPro3, null);
			Main.FollowMenuSettings(gameObject2, true);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0009B41F File Offset: 0x0009961F
		private static void CreatePageButtonPair(string prevButtonName, string nextButtonName, Vector3 buttonScale, Vector3 prevButtonPos, Vector3 nextButtonPos, Vector3 prevTextPos, Vector3 nextTextPos, ExtGradient color, Vector2? textSize = null)
		{
			Main.AdvancedAddButton(prevButtonName, buttonScale, prevButtonPos, prevTextPos, color, textSize, 0);
			Main.AdvancedAddButton(nextButtonName, buttonScale, nextButtonPos, nextTextPos, color, textSize, 1);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0009B444 File Offset: 0x00099644
		public static string ExtractPromptImage(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return null;
			}
			Match match = Regex.Match(input, "<(?<url>https?://[^>]+)>");
			if (!match.Success)
			{
				return null;
			}
			return match.Groups["url"].Value;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0009B488 File Offset: 0x00099688
		private static GameObject AdvancedAddButton(string buttonName, Vector3 scale, Vector3 position, Vector3 textPosition, ExtGradient color, Vector2? textSize, int arrowIndex)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			if (!UnityInput.GetKey(Key.Q) && (!Main.inTextInput || !Main.isKeyboardPc))
			{
				gameObject.layer = 2;
			}
			gameObject.GetComponent<BoxCollider>().isTrigger = true;
			gameObject.transform.parent = Main.menu.transform;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = scale;
			gameObject.transform.localPosition = position;
			gameObject.AddComponent<ButtonCollider>().relatedText = buttonName;
			if (Main.lastClickedName != buttonName)
			{
				gameObject.AddComponent<ColorChanger>().colors = color;
			}
			else
			{
				CoroutineManager.instance.StartCoroutine(Main.ButtonClick(-99, gameObject.GetComponent<Renderer>()));
			}
			TextMeshPro textMeshPro = new GameObject
			{
				transform = 
				{
					parent = Main.canvasObj.transform
				}
			}.AddComponent<TextMeshPro>();
			textMeshPro.font = Main.activeFont;
			textMeshPro.text = Main.arrowTypes[Main.arrowType][arrowIndex];
			textMeshPro.fontSize = 1f;
			textMeshPro.alignment = TextAlignmentOptions.Center;
			textMeshPro.enableAutoSizing = true;
			textMeshPro.fontSizeMin = 0f;
			textMeshPro.spriteAsset = Main.ButtonSpriteSheet;
			textMeshPro.AddComponent<UIColorChanger>().colors = Main.textColors[1];
			RectTransform component = textMeshPro.GetComponent<RectTransform>();
			component.sizeDelta = (textSize ?? new Vector2(0.2f, 0.03f));
			if (Main.arrowType == 11)
			{
				component.sizeDelta = new Vector2(component.sizeDelta.x, component.sizeDelta.y * 6f);
			}
			if (Main.NoAutoSizeText)
			{
				component.sizeDelta = new Vector2(9f, 0.015f);
			}
			if (Main.hideTextOnCamera)
			{
				component.gameObject.layer = 19;
			}
			component.localPosition = textPosition;
			component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
			Main.FollowMenuSettings(textMeshPro, null);
			Main.FollowMenuSettings(gameObject, !Main.swapButtonColors);
			return gameObject;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0009B69C File Offset: 0x0009989C
		public static void OutlineMenuObject(GameObject toOut, bool shouldBeEnabled)
		{
			Object parent = toOut.transform.parent;
			GameObject gameObject = Main.menu;
			if (parent != ((gameObject != null) ? gameObject.transform : null))
			{
				Main.OutlineObject(toOut, shouldBeEnabled);
				return;
			}
			GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(gameObject2.GetComponent<BoxCollider>());
			gameObject2.transform.parent = Main.menu.transform;
			gameObject2.transform.rotation = Quaternion.identity;
			gameObject2.transform.localPosition = toOut.transform.localPosition;
			gameObject2.transform.localScale = toOut.transform.localScale + new Vector3(-0.01f, 0.01f, 0.0075f);
			gameObject2.AddComponent<ColorChanger>().colors = Main.buttonColors[(shouldBeEnabled > false) ? 1 : 0];
			if (Main.shouldRound)
			{
				Main.RoundMenuObject(gameObject2, 0.024f);
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0009B778 File Offset: 0x00099978
		public static void OutlineObject(GameObject toOut, bool shouldBeEnabled)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(gameObject.GetComponent<BoxCollider>());
			gameObject.transform.parent = toOut.transform.parent;
			gameObject.transform.parent = toOut.transform.parent;
			gameObject.transform.rotation = toOut.transform.rotation;
			gameObject.transform.localPosition = toOut.transform.localPosition;
			gameObject.transform.localScale = toOut.transform.localScale + new Vector3(0.005f, 0.005f, -0.001f);
			gameObject.AddComponent<ColorChanger>().colors = Main.buttonColors[(shouldBeEnabled > false) ? 1 : 0];
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0009B831 File Offset: 0x00099A31
		public static void OutlineCanvasObject(MaskableGraphic canvasObject)
		{
			Outline outline = canvasObject.gameObject.AddComponent<Outline>();
			outline.effectColor = Color.black;
			outline.effectDistance = new Vector2(0.001f, 0.001f);
			outline.useGraphicAlpha = true;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0009B864 File Offset: 0x00099A64
		public static void RoundMenuObject(GameObject toRound, float Bevel = 0.02f)
		{
			Object parent = toRound.transform.parent;
			GameObject gameObject = Main.menu;
			if (parent != ((gameObject != null) ? gameObject.transform : null))
			{
				Main.RoundObject(toRound, Bevel);
				return;
			}
			Renderer component = toRound.GetComponent<Renderer>();
			GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject2.GetComponent<Renderer>().enabled = component.enabled;
			Object.Destroy(gameObject2.GetComponent<Collider>());
			gameObject2.transform.parent = Main.menu.transform;
			gameObject2.transform.rotation = Quaternion.identity;
			gameObject2.transform.localPosition = toRound.transform.localPosition;
			gameObject2.transform.localScale = toRound.transform.localScale + new Vector3(0f, Bevel * -2.55f, 0f);
			GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject3.GetComponent<Renderer>().enabled = component.enabled;
			Object.Destroy(gameObject3.GetComponent<Collider>());
			gameObject3.transform.parent = Main.menu.transform;
			gameObject3.transform.rotation = Quaternion.identity;
			gameObject3.transform.localPosition = toRound.transform.localPosition;
			gameObject3.transform.localScale = toRound.transform.localScale + new Vector3(0f, 0f, -Bevel * 2f);
			GameObject gameObject4 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			gameObject4.GetComponent<Renderer>().enabled = component.enabled;
			Object.Destroy(gameObject4.GetComponent<Collider>());
			gameObject4.transform.parent = Main.menu.transform;
			gameObject4.transform.rotation = Quaternion.identity * Quaternion.Euler(0f, 0f, 90f);
			gameObject4.transform.localPosition = toRound.transform.localPosition + new Vector3(0f, toRound.transform.localScale.y / 2f - Bevel * 1.275f, toRound.transform.localScale.z / 2f - Bevel);
			gameObject4.transform.localScale = new Vector3(Bevel * 2.55f, toRound.transform.localScale.x / 2f, Bevel * 2f);
			GameObject gameObject5 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			gameObject5.GetComponent<Renderer>().enabled = component.enabled;
			Object.Destroy(gameObject5.GetComponent<Collider>());
			gameObject5.transform.parent = Main.menu.transform;
			gameObject5.transform.rotation = Quaternion.identity * Quaternion.Euler(0f, 0f, 90f);
			gameObject5.transform.localPosition = toRound.transform.localPosition + new Vector3(0f, -(toRound.transform.localScale.y / 2f) + Bevel * 1.275f, toRound.transform.localScale.z / 2f - Bevel);
			gameObject5.transform.localScale = new Vector3(Bevel * 2.55f, toRound.transform.localScale.x / 2f, Bevel * 2f);
			GameObject gameObject6 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			gameObject6.GetComponent<Renderer>().enabled = component.enabled;
			Object.Destroy(gameObject6.GetComponent<Collider>());
			gameObject6.transform.parent = Main.menu.transform;
			gameObject6.transform.rotation = Quaternion.identity * Quaternion.Euler(0f, 0f, 90f);
			gameObject6.transform.localPosition = toRound.transform.localPosition + new Vector3(0f, toRound.transform.localScale.y / 2f - Bevel * 1.275f, -(toRound.transform.localScale.z / 2f) + Bevel);
			gameObject6.transform.localScale = new Vector3(Bevel * 2.55f, toRound.transform.localScale.x / 2f, Bevel * 2f);
			GameObject gameObject7 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			gameObject7.GetComponent<Renderer>().enabled = component.enabled;
			Object.Destroy(gameObject7.GetComponent<Collider>());
			gameObject7.transform.parent = Main.menu.transform;
			gameObject7.transform.rotation = Quaternion.identity * Quaternion.Euler(0f, 0f, 90f);
			gameObject7.transform.localPosition = toRound.transform.localPosition + new Vector3(0f, -(toRound.transform.localScale.y / 2f) + Bevel * 1.275f, -(toRound.transform.localScale.z / 2f) + Bevel);
			gameObject7.transform.localScale = new Vector3(Bevel * 2.55f, toRound.transform.localScale.x / 2f, Bevel * 2f);
			GameObject[] array = new GameObject[]
			{
				gameObject2,
				gameObject3,
				gameObject4,
				gameObject5,
				gameObject6,
				gameObject7
			};
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AddComponent<ClampColor>().targetRenderer = component;
			}
			component.enabled = false;
			ColorChanger component2 = component.GetComponent<ColorChanger>();
			if (component2)
			{
				component2.overrideTransparency = new bool?(false);
			}
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0009BE08 File Offset: 0x0009A008
		public static void RoundObject(GameObject toRound, float bevel = 0.02f)
		{
			Renderer component = toRound.GetComponent<Renderer>();
			if (component == null)
			{
				return;
			}
			Transform transform = toRound.transform;
			Vector3 localScale = transform.localScale;
			bool enabled = component.enabled;
			GameObject gameObject = Main.<RoundObject>g__CreatePrimitive|44_0(PrimitiveType.Cube, transform, enabled);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(localScale.x, localScale.y - bevel * 2f, localScale.z);
			GameObject gameObject2 = Main.<RoundObject>g__CreatePrimitive|44_0(PrimitiveType.Cube, transform, enabled);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = new Vector3(localScale.x, localScale.y, localScale.z - bevel * 2f);
			GameObject[] array = new GameObject[4];
			Vector3[] array2 = new Vector3[]
			{
				new Vector3(0f, localScale.y / 2f - bevel, localScale.z / 2f - bevel),
				new Vector3(0f, -localScale.y / 2f + bevel, localScale.z / 2f - bevel),
				new Vector3(0f, localScale.y / 2f - bevel, -localScale.z / 2f + bevel),
				new Vector3(0f, -localScale.y / 2f + bevel, -localScale.z / 2f + bevel)
			};
			for (int i = 0; i < 4; i++)
			{
				array[i] = Main.<RoundObject>g__CreatePrimitive|44_0(PrimitiveType.Cylinder, transform, enabled);
				array[i].transform.localPosition = array2[i];
				array[i].transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
				array[i].transform.localScale = new Vector3(bevel * 2f, localScale.x / 2f, bevel * 2f);
			}
			GameObject[] array3 = new GameObject[]
			{
				gameObject,
				gameObject2,
				array[0],
				array[1],
				array[2],
				array[3]
			};
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j].AddComponent<ClampColor>().targetRenderer = component;
			}
			component.enabled = false;
			ColorChanger component2 = component.GetComponent<ColorChanger>();
			if (component2 != null)
			{
				component2.overrideTransparency = new bool?(false);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0009C0B1 File Offset: 0x0009A2B1
		public static Main.PromptData CurrentPrompt
		{
			get
			{
				if (Main.prompts.Count <= 0)
				{
					return null;
				}
				return Main.prompts[0];
			}
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0009C0D0 File Offset: 0x0009A2D0
		public static void Prompt(string Message, Action Accept = null, Action Decline = null, string AcceptButton = "Yes", string DeclineButton = "No")
		{
			Settings.DestroyKeyboard();
			Main.keyboardInput = "";
			Main.prompts.Add(new Main.PromptData
			{
				Message = Message,
				AcceptAction = Accept,
				DeclineAction = Decline,
				AcceptText = AcceptButton,
				DeclineText = DeclineButton,
				IsText = false
			});
			if (Main.menu != null && Main.prompts.Count <= 1)
			{
				Main.ReloadMenu();
			}
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0009C148 File Offset: 0x0009A348
		public static void PromptSingle(string Message, Action Accept = null, string AcceptButton = "Ok")
		{
			Settings.DestroyKeyboard();
			Main.keyboardInput = "";
			Main.prompts.Add(new Main.PromptData
			{
				Message = Message,
				AcceptAction = Accept,
				DeclineAction = null,
				AcceptText = AcceptButton,
				DeclineText = null,
				IsText = false
			});
			if (Main.menu != null && Main.prompts.Count <= 1)
			{
				Main.ReloadMenu();
			}
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0009C1BC File Offset: 0x0009A3BC
		public static void PromptText(string Message, Action Accept = null, Action Decline = null, string AcceptButton = "Yes", string DeclineButton = "No")
		{
			Settings.DestroyKeyboard();
			Main.keyboardInput = "";
			Main.prompts.Add(new Main.PromptData
			{
				Message = Message,
				AcceptAction = Accept,
				DeclineAction = Decline,
				AcceptText = AcceptButton,
				DeclineText = DeclineButton,
				IsText = true
			});
			if (Main.menu != null && Main.prompts.Count <= 1)
			{
				Main.ReloadMenu();
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0009C234 File Offset: 0x0009A434
		public static void PromptSingleText(string Message, Action Accept = null, string AcceptButton = "Ok")
		{
			Settings.DestroyKeyboard();
			Main.keyboardInput = "";
			Main.prompts.Add(new Main.PromptData
			{
				Message = Message,
				AcceptAction = Accept,
				DeclineAction = null,
				AcceptText = AcceptButton,
				DeclineText = null,
				IsText = true
			});
			if (Main.menu != null && Main.prompts.Count <= 1)
			{
				Main.ReloadMenu();
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0009C2A8 File Offset: 0x0009A4A8
		public static void UpdatePrompt(string newVersion = null)
		{
			AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/Notifications/win7-exc.ogg", "Audio/Menu/Notifications/win7-exc.ogg", delegate(AudioClip clip)
			{
				Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
			});
			if (Main.versionArchive == null)
			{
				Main.versionArchive = newVersion;
			}
			string message = "A new version is available (" + Main.versionArchive + "). Would you like to update?";
			Action accept;
			if ((accept = Main.<>O.<7>__UpdateMenu) == null)
			{
				accept = (Main.<>O.<7>__UpdateMenu = new Action(Settings.UpdateMenu));
			}
			Main.Prompt(message, accept, null, "Yes", "No");
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0009C330 File Offset: 0x0009A530
		private static Color Quantize(Color c, float step = 0.015625f)
		{
			return new Color(Mathf.Round(c.r / step) * step, Mathf.Round(c.g / step) * step, Mathf.Round(c.b / step) * step, Mathf.Round(c.a / step) * step);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0009C380 File Offset: 0x0009A580
		public static Texture2D GetGradientTexture(Color colorA, Color colorB)
		{
			ValueTuple<Color, Color> valueTuple = new ValueTuple<Color, Color>(Main.Quantize(colorA, 0.015625f), Main.Quantize(colorB, 0.015625f));
			Texture2D result;
			if (Main.cacheGradients.TryGetValue(valueTuple, out result))
			{
				Main.gradientUsage.Remove(valueTuple);
				Main.gradientUsage.AddLast(valueTuple);
				return result;
			}
			Texture2D texture2D = new Texture2D(128, 128);
			Color[] array = new Color[16384];
			if (Main.horizontalGradients)
			{
				for (int i = 0; i < 128; i++)
				{
					Color color = Color.Lerp(colorA, colorB, (float)i / 128f);
					for (int j = 0; j < 128; j++)
					{
						array[i * 128 + j] = color;
					}
				}
			}
			else
			{
				for (int k = 0; k < 128; k++)
				{
					Color color2 = Color.Lerp(colorA, colorB, (float)k / 128f);
					for (int l = 0; l < 128; l++)
					{
						array[l * 128 + k] = color2;
					}
				}
			}
			texture2D.SetPixels(array);
			texture2D.wrapMode = TextureWrapMode.Mirror;
			texture2D.Apply();
			Main.cacheGradients.Add(valueTuple, texture2D);
			Main.gradientUsage.AddLast(valueTuple);
			if (Main.cacheGradients.Count > 64)
			{
				ValueTuple<Color, Color> value = Main.gradientUsage.First.Value;
				Main.gradientUsage.RemoveFirst();
				Texture2D obj;
				if (Main.cacheGradients.TryGetValue(value, out obj))
				{
					Object.Destroy(obj);
					Main.cacheGradients.Remove(value);
				}
			}
			return texture2D;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x0009C50C File Offset: 0x0009A70C
		public static void RPCProtection()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			try
			{
				MonkeAgent.instance.rpcErrorMax = int.MaxValue;
				MonkeAgent.instance.rpcCallLimit = int.MaxValue;
				MonkeAgent.instance.logErrorMax = int.MaxValue;
				MonkeAgent.instance.userRPCCalls.Clear();
				PhotonNetwork.MaxResendsBeforeDisconnect = int.MaxValue;
				PhotonNetwork.QuickResends = int.MaxValue;
				PhotonNetwork.SendAllOutgoingCommands();
			}
			catch
			{
				LogManager.Log("RPC protection failed, are you in a lobby?");
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0009C5A4 File Offset: 0x0009A7A4
		public static string GetHttp(string url)
		{
			Stream responseStream = WebRequest.Create(url).GetResponse().GetResponseStream();
			string text = "";
			if (responseStream == null)
			{
				return text;
			}
			string result;
			using (StreamReader streamReader = new StreamReader(responseStream))
			{
				text = streamReader.ReadToEnd();
				result = text;
			}
			return result;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0009C5FC File Offset: 0x0009A7FC
		[return: TupleElementNames(new string[]
		{
			"Ray",
			"NewPointer"
		})]
		public static ValueTuple<RaycastHit, GameObject> RenderGun(int? overrideLayerMask = null)
		{
			Main.GunSpawned = true;
			Transform transform = Main.SwapGunHand ? GorillaTagger.Instance.leftHandTransform : GorillaTagger.Instance.rightHandTransform;
			Vector3 vector = transform.position;
			Vector3 vector2 = transform.forward;
			Vector3 a = -transform.up;
			Vector3 a2 = transform.right;
			switch (Main.GunDirection)
			{
			case 1:
				a = transform.forward;
				vector2 = -transform.up;
				break;
			case 2:
				a = transform.forward;
				a2 = -transform.up;
				vector2 = transform.right * (Main.SwapGunHand ? 1f : -1f);
				break;
			case 3:
			{
				Vector3 item;
				Vector3 item2;
				Vector3 item3;
				if (!Main.SwapGunHand)
				{
					ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueRightHand();
					item = valueTuple.Item3;
					item2 = valueTuple.Item4;
					item3 = valueTuple.Item5;
				}
				else
				{
					ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueLeftHand();
					item = valueTuple.Item3;
					item2 = valueTuple.Item4;
					item3 = valueTuple.Item5;
				}
				a = item;
				a2 = item3;
				vector2 = item2;
				break;
			}
			case 4:
				a = GorillaTagger.Instance.headCollider.transform.up;
				a2 = GorillaTagger.Instance.headCollider.transform.right;
				vector2 = GorillaTagger.Instance.headCollider.transform.forward;
				vector = GorillaTagger.Instance.headCollider.transform.position + a * 0.1f;
				break;
			}
			if (Main.GiveGunTarget != null)
			{
				transform = (Main.SwapGunHand ? Main.GiveGunTarget.leftHandTransform : Main.GiveGunTarget.rightHandTransform);
				vector = transform.position;
				vector2 = transform.up;
				a = transform.forward;
				a2 = transform.right;
			}
			RaycastHit item4;
			Physics.Raycast(vector + vector2 / 4f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f), vector2, out item4, 512f, overrideLayerMask ?? Main.NoInvisLayerMask());
			if (Main.shouldBePC)
			{
				Ray ray = Main.TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
				Physics.Raycast(ray, out item4, 512f, Main.NoInvisLayerMask());
				vector2 = ray.direction;
			}
			Vector3 vector3 = Main.gunLocked ? Main.lockTarget.transform.position : item4.point;
			if (vector3 == Vector3.zero)
			{
				vector3 = vector + vector2 * 512f;
			}
			if (Main.SmoothGunPointer)
			{
				Main.GunPositionSmoothed = Vector3.Lerp(Main.GunPositionSmoothed, vector3, Time.deltaTime * 6f);
				vector3 = Main.GunPositionSmoothed;
			}
			if (Main.GunPointer == null)
			{
				Main.GunPointer = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			}
			Main.GunPointer.SetActive(true);
			Main.GunPointer.transform.localScale = (Main.smallGunPointer ? new Vector3(0.1f, 0.1f, 0.1f) : new Vector3(0.2f, 0.2f, 0.2f)) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			Main.GunPointer.transform.position = vector3;
			Renderer component = Main.GunPointer.GetComponent<Renderer>();
			if (component.sharedMaterial.shader.name != "GUI/Text Shader")
			{
				component.material.shader = Shader.Find("GUI/Text Shader");
			}
			component.material.color = ((Main.gunLocked || Main.GetGunInput(true)) ? Main.buttonColors[1].GetCurrentColor(0f) : Main.buttonColors[0].GetCurrentColor(0f));
			if (Main.disableGunPointer)
			{
				component.enabled = false;
			}
			if (Main.GunParticles && (Main.GetGunInput(true) || Main.gunLocked))
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				gameObject.transform.position = vector3;
				gameObject.transform.localScale = Vector3.one * (0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f));
				gameObject.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
				gameObject.AddComponent<CustomParticle>();
				Object.Destroy(gameObject.GetComponent<Collider>());
			}
			Collider component2 = Main.GunPointer.GetComponent<Collider>();
			if (component2 != null)
			{
				Object.Destroy(component2);
			}
			if (Main.disableGunLine)
			{
				return new ValueTuple<RaycastHit, GameObject>(item4, Main.GunPointer);
			}
			if (Main.GunLine == null)
			{
				Main.GunLine = new GameObject("SeralythReborn_GunLine").AddComponent<LineRenderer>();
			}
			Main.GunLine.gameObject.SetActive(true);
			if (Main.GunLine.material.shader.name != "GUI/Text Shader")
			{
				Main.GunLine.material.shader = Shader.Find("GUI/Text Shader");
			}
			Main.GunLine.startColor = Main.backgroundColor.GetCurrentColor(0f);
			Main.GunLine.endColor = Main.backgroundColor.GetCurrentColor(0.5f);
			Main.GunLine.startWidth = 0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			Main.GunLine.endWidth = 0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			Main.GunLine.useWorldSpace = true;
			if (Main.smoothLines)
			{
				Main.GunLine.numCapVertices = 10;
				Main.GunLine.numCornerVertices = 5;
			}
			if (Main.gunVariation != 9)
			{
				Main.GunLine.positionCount = 2;
				Main.GunLine.SetPosition(0, vector);
				Main.GunLine.SetPosition(1, vector3);
			}
			int num = Main.GunLineQuality;
			switch (Main.gunVariation)
			{
			case 1:
				if (Main.GetGunInput(true) || Main.gunLocked)
				{
					Main.GunLine.positionCount = num;
					Main.GunLine.SetPosition(0, vector);
					for (int i = 1; i < num - 1; i++)
					{
						Vector3 a3 = Vector3.Lerp(vector, vector3, (float)i / ((float)num - 1f));
						Main.GunLine.SetPosition(i, a3 + ((Random.Range(0f, 1f) > 0.75f) ? new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f)) : Vector3.zero));
					}
					Main.GunLine.SetPosition(num - 1, vector3);
				}
				break;
			case 2:
				if (Main.GetGunInput(true) || Main.gunLocked)
				{
					Main.GunLine.positionCount = num;
					Main.GunLine.SetPosition(0, vector);
					for (int j = 1; j < num - 1; j++)
					{
						float num2 = (float)j / (float)num * 50f;
						Vector3 a4 = Vector3.Lerp(vector, vector3, (float)j / ((float)num - 1f));
						Main.GunLine.SetPosition(j, a4 + a * (Mathf.Sin(Time.time * -10f + num2) * 0.1f));
					}
					Main.GunLine.SetPosition(num - 1, vector3);
				}
				break;
			case 3:
				if (Main.GetGunInput(true) || Main.gunLocked)
				{
					Main.GunLine.positionCount = num;
					Main.GunLine.SetPosition(0, vector);
					for (int k = 1; k < num - 1; k++)
					{
						Vector3 vector4 = Vector3.Lerp(vector, vector3, (float)k / ((float)num - 1f));
						Main.GunLine.SetPosition(k, new Vector3(Mathf.Round(vector4.x * 25f) / 25f, Mathf.Round(vector4.y * 25f) / 25f, Mathf.Round(vector4.z * 25f) / 25f));
					}
					Main.GunLine.SetPosition(num - 1, vector3);
				}
				break;
			case 4:
				num = Main.GunLineQuality / 2;
				if (Main.GetGunInput(true) || Main.gunLocked)
				{
					Main.GunLine.positionCount = num;
					Main.GunLine.SetPosition(0, vector);
					for (int l = 1; l < num - 1; l++)
					{
						Vector3 a5 = Vector3.Lerp(vector, vector3, (float)l / ((float)num - 1f));
						Main.GunLine.SetPosition(l, a5 + a * (Mathf.Sin(Time.time * 10f) * ((l % 2 == 0) ? 0.1f : -0.1f)));
					}
					Main.GunLine.SetPosition(num - 1, vector3);
				}
				break;
			case 5:
				if (Main.GetGunInput(true) || Main.gunLocked)
				{
					Main.GunLine.positionCount = num;
					Main.GunLine.SetPosition(0, vector);
					for (int m = 1; m < num - 1; m++)
					{
						float num3 = (float)m / (float)num * 50f;
						Vector3 a6 = Vector3.Lerp(vector, vector3, (float)m / ((float)num - 1f));
						Main.GunLine.SetPosition(m, a6 + a2 * (Mathf.Cos(Time.time * -10f + num3) * 0.1f) + a * (Mathf.Sin(Time.time * -10f + num3) * 0.1f));
					}
					Main.GunLine.SetPosition(num - 1, vector3);
				}
				break;
			case 6:
				if (Main.GetGunInput(true) || Main.gunLocked)
				{
					Main.GunLine.positionCount = num;
					Main.GunLine.SetPosition(0, vector);
					for (int n = 1; n < num - 1; n++)
					{
						float num4 = (float)n / (float)num * 15f;
						Main.GunLine.SetPosition(n, Vector3.Lerp(vector, vector3, (float)n / ((float)num - 1f)) + a * (Mathf.Abs(Mathf.Sin(Time.time * -10f + num4)) * 0.3f));
					}
					Main.GunLine.SetPosition(num - 1, vector3);
				}
				break;
			case 7:
				if (Main.GetGunInput(true) || Main.gunLocked)
				{
					float num5 = 0f;
					if (Main.gunLocked)
					{
						GorillaSpeakerLoudness component3 = Main.lockTarget.GetComponent<GorillaSpeakerLoudness>();
						if (component3 != null)
						{
							num5 += component3.Loudness * 3f;
						}
					}
					GorillaSpeakerLoudness component4 = VRRig.LocalRig.GetComponent<GorillaSpeakerLoudness>();
					if (component4 != null)
					{
						num5 += component4.Loudness * 3f;
					}
					if (Main.volumeArchive.Count > num)
					{
						Main.volumeArchive.RemoveAt(Main.volumeArchive.Count - 1);
					}
					Main.GunLine.positionCount = num;
					Main.GunLine.SetPosition(0, vector);
					for (int num6 = 1; num6 < num - 1; num6++)
					{
						Vector3 a7 = Vector3.Lerp(vector, vector3, (float)num6 / ((float)num - 1f));
						Main.GunLine.SetPosition(num6, a7 + a * (((num6 >= Main.volumeArchive.Count) ? 0f : Main.volumeArchive[num6]) * ((num6 % 2 == 0) ? 1f : -1f)));
					}
					Main.GunLine.SetPosition(num - 1, vector3);
				}
				break;
			case 8:
			{
				Vector3 a8 = Vector3.Lerp(vector, vector3, 0.5f);
				float num7 = Time.time * 3f;
				Vector3 b = a * (Mathf.Sin(num7) * 0.15f) + a2 * (Mathf.Cos(num7 * 1.3f) * 0.15f);
				Vector3 vector5 = a8 + b;
				if (Main.MidPosition == Vector3.zero)
				{
					Main.MidPosition = vector5;
				}
				Vector3 a9 = (vector5 - Main.MidPosition) * 40f;
				Main.MidVelocity += a9 * Time.deltaTime;
				Main.MidVelocity *= Mathf.Exp(-6f * Time.deltaTime);
				Main.MidPosition += Main.MidVelocity * Time.deltaTime;
				Main.GunLine.positionCount = num;
				Main.GunLine.SetPosition(0, vector);
				Vector3[] array = new Vector3[num];
				for (int num8 = 0; num8 < num; num8++)
				{
					float num9 = (float)num8 / (float)(num - 1);
					array[num8] = Mathf.Pow(1f - num9, 2f) * vector + 2f * (1f - num9) * num9 * Main.MidPosition + Mathf.Pow(num9, 2f) * vector3;
				}
				Main.GunLine.positionCount = num;
				Main.GunLine.SetPositions(array);
				break;
			}
			case 9:
			{
				Main.GunLine.positionCount = num;
				RopePhysics ropePhysics = Main.GunLine.gameObject.GetComponent<RopePhysics>();
				if (ropePhysics == null)
				{
					for (int num10 = 0; num10 < num; num10++)
					{
						Vector3 position = Vector3.Lerp(vector, vector3, (float)num10 / ((float)num - 1f));
						Main.GunLine.SetPosition(num10, position);
					}
					ropePhysics = Main.GunLine.gameObject.AddComponent<RopePhysics>();
				}
				ropePhysics.segmentLength = Vector3.Distance(vector, vector3) / (float)(num - 1) * ((Main.GetGunInput(true) || Main.gunLocked) ? 1.1f : 1.2f);
				ropePhysics.SetStartPosition(vector);
				ropePhysics.SetEndPosition(vector3);
				break;
			}
			}
			return new ValueTuple<RaycastHit, GameObject>(item4, Main.GunPointer);
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0009D418 File Offset: 0x0009B618
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x0009D436 File Offset: 0x0009B636
		public static VRRig GiveGunTarget
		{
			get
			{
				if (!VRRigExtensions.ActiveRigs.Contains(Main._giveGunTarget))
				{
					Main._giveGunTarget = null;
				}
				return Main._giveGunTarget;
			}
			set
			{
				Main._giveGunTarget = value;
			}
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0009D440 File Offset: 0x0009B640
		public static bool GetGunInput(bool isShooting)
		{
			if (!(Main.GiveGunTarget != null))
			{
				if (!isShooting)
				{
					return Main.GriplessGuns || (Main.SwapGunHand ? Main.leftGrab : Main.rightGrab) || (Main.HardGunLocks && Main.gunLocked && !Main.rightSecondary) || Mouse.current.rightButton.isPressed;
				}
				return Main.TriggerlessGuns || (Main.SwapGunHand ? (Main.leftTrigger > 0.5f) : (Main.rightTrigger > 0.5f)) || Mouse.current.leftButton.isPressed;
			}
			else if (!isShooting)
			{
				if (Main.GriplessGuns)
				{
					return true;
				}
				if (!Main.SwapGunHand)
				{
					return Main.GiveGunTarget.rightMiddle.calcT > 0.5f;
				}
				return Main.GiveGunTarget.leftMiddle.calcT > 0.5f;
			}
			else
			{
				if (Main.TriggerlessGuns)
				{
					return true;
				}
				if (!Main.SwapGunHand)
				{
					return Main.GiveGunTarget.rightIndex.calcT > 0.5f;
				}
				return Main.GiveGunTarget.leftIndex.calcT > 0.5f;
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0009D560 File Offset: 0x0009B760
		public static Vector3 GetGunDirection(Transform transform)
		{
			Vector3 result;
			switch (Main.GunDirection)
			{
			case 1:
				result = transform.forward;
				break;
			case 2:
				result = -transform.up;
				break;
			case 3:
				result = ((Vector3.Distance(transform.position, ControllerUtilities.GetTrueRightHand().Item1) < Vector3.Distance(transform.position, ControllerUtilities.GetTrueLeftHand().Item1)) ? ControllerUtilities.GetTrueRightHand().Item4 : ControllerUtilities.GetTrueLeftHand().Item4);
				break;
			case 4:
				result = GorillaTagger.Instance.headCollider.transform.forward;
				break;
			default:
				result = transform.forward;
				break;
			}
			return result;
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x0009D608 File Offset: 0x0009B808
		public static IEnumerator TranscribeText(string text, Action<AudioClip> onComplete, string customFileName = null, string customPath = null)
		{
			Main.<TranscribeText>d__74 <TranscribeText>d__ = new Main.<TranscribeText>d__74(0);
			<TranscribeText>d__.text = text;
			<TranscribeText>d__.onComplete = onComplete;
			<TranscribeText>d__.customFileName = customFileName;
			<TranscribeText>d__.customPath = customPath;
			return <TranscribeText>d__;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0009D62C File Offset: 0x0009B82C
		public static void NarrateText(string text)
		{
			CoroutineManager.instance.StartCoroutine(Main.TranscribeText(text, delegate(AudioClip audio)
			{
				Main.Play2DAudio(audio, (float)Main.buttonClickSound / 10f);
			}, null, null));
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0009D660 File Offset: 0x0009B860
		public static void SpeakText(string text)
		{
			Main.SpeakText(text, false);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0009D66C File Offset: 0x0009B86C
		public static void SpeakText(string text, bool disableMicrophone = false)
		{
			CoroutineManager.instance.StartCoroutine(Main.TranscribeText(text, delegate(AudioClip t)
			{
				Sound.PlayAudio(t, disableMicrophone);
			}, null, null));
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0009D6A8 File Offset: 0x0009B8A8
		public static void SetupAdminPanel(string playername)
		{
			if (Main.dynamicSounds)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/admin.ogg", "Audio/Menu/admin.ogg", delegate(AudioClip clip)
				{
					clip.Play((float)Main.buttonClickVolume / 10f);
				});
			}
			List<ButtonInfo> list = Enumerable.ToList<ButtonInfo>(Buttons.buttons[Buttons.GetCategory("Main")]);
			List<ButtonInfo> list2 = list;
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Admin Mods";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Admin Mods";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Opens the admin mods.";
			list2.Add(buttonInfo);
			Buttons.buttons[Buttons.GetCategory("Main")] = list.ToArray();
			NotificationManager.SendNotification(string.Concat(new string[]
			{
				"<color=grey>[</color><color=purple>",
				(playername == "kingofnetflix") ? "OWNER" : "ADMIN",
				"</color><color=grey>]</color> Welcome, ",
				playername,
				"! Admin mods have been enabled."
			}), 10000, true);
			Main.isAdmin = true;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0009D7B7 File Offset: 0x0009B9B7
		public static string[] InfosToStrings(ButtonInfo[] array)
		{
			return Enumerable.ToArray<string>(Enumerable.Select<ButtonInfo, string>(array, (ButtonInfo button) => button.buttonText));
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0009D7E3 File Offset: 0x0009B9E3
		public static ButtonInfo[] StringsToInfos(string[] array)
		{
			Func<string, ButtonInfo> func;
			if ((func = Main.<>O.<8>__GetIndex) == null)
			{
				func = (Main.<>O.<8>__GetIndex = new Func<string, ButtonInfo>(Buttons.GetIndex));
			}
			return Enumerable.ToArray<ButtonInfo>(Enumerable.Select<string, ButtonInfo>(array, func));
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0009D80C File Offset: 0x0009BA0C
		public static string[] Alphabetize(string[] array)
		{
			if (array.Length <= 1)
			{
				return array;
			}
			string text = array[0];
			string[] array2 = Enumerable.ToArray<string>(Enumerable.OrderBy<string, string>(Enumerable.Skip<string>(array, 1), (string s) => s));
			return Enumerable.ToArray<string>(Enumerable.Concat<string>(new string[]
			{
				text
			}, array2));
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0009D86B File Offset: 0x0009BA6B
		public static string[] AlphabetizeNoSkip(string[] array)
		{
			if (array.Length <= 1)
			{
				return array;
			}
			return Enumerable.ToArray<string>(Enumerable.ToArray<string>(Enumerable.OrderBy<string, string>(array, (string s) => s)));
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0009D8A4 File Offset: 0x0009BAA4
		public static IEnumerator GrowCoroutine()
		{
			return new Main.<GrowCoroutine>d__84(0);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0009D8AC File Offset: 0x0009BAAC
		public static IEnumerator ShrinkCoroutine()
		{
			return new Main.<ShrinkCoroutine>d__85(0);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0009D8B4 File Offset: 0x0009BAB4
		public static IEnumerator ButtonClick(int buttonIndex, Renderer render)
		{
			Main.<ButtonClick>d__86 <ButtonClick>d__ = new Main.<ButtonClick>d__86(0);
			<ButtonClick>d__.buttonIndex = buttonIndex;
			<ButtonClick>d__.render = render;
			return <ButtonClick>d__;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0009D8CC File Offset: 0x0009BACC
		public static SnowballThrowable GetProjectile(string projectileName)
		{
			if (!CosmeticsV2Spawner_Dirty.isPrepared)
			{
				return null;
			}
			List<string> list = Enumerable.ToList<string>(Enumerable.Distinct<string>(Enumerable.Select<GTDirectAssetRef<CosmeticSO>, string>(Enumerable.Where<GTDirectAssetRef<CosmeticSO>>(((AllCosmeticsArraySO)CosmeticsController.instance.v2_allCosmeticsInfoAssetRef.Asset).sturdyAssetRefs, (GTDirectAssetRef<CosmeticSO> x) => x.obj != null && x.obj.info.isThrowable), (GTDirectAssetRef<CosmeticSO> x) => x.obj.info.playFabID)));
			if (Main.snowballDict == null || Main.snowballDict.Count != list.Count - 3)
			{
				if (!CosmeticsV2Spawner_Dirty.isPrepared)
				{
					return null;
				}
				if (!GorillaComputer.instance.isConnectedToMaster)
				{
					return null;
				}
				if (!Main.allSnowballsInitialized && CosmeticsV2Spawner_Dirty.materialIndexToSnowballThrowablePlayfabIdStringLeft.Count >= 1 && CosmeticsV2Spawner_Dirty.materialIndexToSnowballThrowablePlayfabIdStringRight.Count >= 1)
				{
					Main.allSnowballsInitialized = true;
					CosmeticsV2Spawner_Dirty.materialIndexToSnowballThrowablePlayfabIdStringLeft.ForEach(delegate(KeyValuePair<int, string> v)
					{
						VRRig.LocalRig.cosmeticsObjectRegistry.Cosmetic(v.Value);
					});
					CosmeticsV2Spawner_Dirty.materialIndexToSnowballThrowablePlayfabIdStringRight.ForEach(delegate(KeyValuePair<int, string> v)
					{
						VRRig.LocalRig.cosmeticsObjectRegistry.Cosmetic(v.Value);
					});
					return null;
				}
				Main.snowballDict = new Dictionary<string, SnowballThrowable>();
				SnowballMaker[] array = new SnowballMaker[]
				{
					SnowballMaker.leftHandInstance,
					SnowballMaker.rightHandInstance
				};
				for (int i = 0; i < array.Length; i++)
				{
					foreach (SnowballThrowable snowballThrowable in array[i].snowballs)
					{
						try
						{
							string name = snowballThrowable.transform.parent.gameObject.name;
							Main.snowballDict.Add(name, snowballThrowable);
						}
						catch (Exception ex)
						{
							LogManager.LogError("Failed to add projectile to snowballDict: " + ex.Message);
						}
					}
				}
			}
			projectileName += "(Clone)";
			SnowballThrowable result;
			if (!Main.snowballDict.TryGetValue(projectileName, out result))
			{
				LogManager.LogWarning("Projectile not found: " + projectileName);
				return null;
			}
			return result;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0009DADC File Offset: 0x0009BCDC
		public static T[] GetAllType<T>(float decayTime = 5f) where T : Object
		{
			Type typeFromHandle = typeof(T);
			float valueOrDefault = Main.receiveTypeDelay.GetValueOrDefault(typeFromHandle, -1f);
			if (Time.time > valueOrDefault)
			{
				Main.typePool.Remove(typeFromHandle);
				Main.receiveTypeDelay[typeFromHandle] = Time.time + decayTime;
			}
			if (!Main.typePool.ContainsKey(typeFromHandle))
			{
				Dictionary<Type, object[]> dictionary = Main.typePool;
				Type key = typeFromHandle;
				object[] value = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
				dictionary.Add(key, value);
			}
			return (T[])Main.typePool[typeFromHandle];
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0009DB5C File Offset: 0x0009BD5C
		public static T GetRandomType<T>(float decayTime = 0f) where T : Object
		{
			T[] allType = Main.GetAllType<T>(5f);
			if (Time.time <= Main.randomDecayTime)
			{
				return allType[(int)(Main.randomIndex * (float)allType.Length)];
			}
			Main.randomIndex = Random.Range(0f, 1f);
			Main.randomDecayTime = Time.time + decayTime;
			return allType[(int)(Main.randomIndex * (float)allType.Length)];
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0009DBC4 File Offset: 0x0009BDC4
		public static void ClearType<T>() where T : Object
		{
			Type typeFromHandle = typeof(T);
			Main.typePool.Remove(typeFromHandle);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0009DBE8 File Offset: 0x0009BDE8
		public static GameObject GetObject(string find)
		{
			GameObject result;
			if (Main.objectPool.TryGetValue(find, out result))
			{
				return result;
			}
			GameObject gameObject = GameObject.Find(find);
			if (!gameObject && find.Contains("/"))
			{
				string text = find.Split('/', StringSplitOptions.None)[0];
				GameObject gameObject2 = GameObject.Find(text);
				if (gameObject2 != null)
				{
					int num = text.Length + 1;
					string n = find.Substring(num, find.Length - num);
					Transform transform = gameObject2.transform.Find(n);
					if (transform != null)
					{
						gameObject = transform.gameObject;
					}
				}
			}
			if (gameObject != null)
			{
				Main.objectPool.Add(find, gameObject);
			}
			return gameObject;
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0009DC97 File Offset: 0x0009BE97
		public static bool ShouldBypassChecks(NetPlayer Player)
		{
			return Player == NetworkSystem.Instance.LocalPlayer || FriendManager.IsPlayerFriend(Player) || ServerData.Administrators.ContainsKey(Player.UserId);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0009DCC0 File Offset: 0x0009BEC0
		[Obsolete("PlayerIsTagged is obsolete. Use VRRigExtensions.IsTagged instead.")]
		public static bool PlayerIsTagged(VRRig Player)
		{
			return Player.IsTagged();
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0009DCC8 File Offset: 0x0009BEC8
		[Obsolete("PlayerIsLocal is obsolete. Use VRRigExtensions.IsLocal instead.")]
		public static bool PlayerIsLocal(VRRig Player)
		{
			return Player.IsLocal(true);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0009DCD1 File Offset: 0x0009BED1
		[Obsolete("PlayerIsSteam is obsolete. Use VRRigExtensions.IsSteam instead.")]
		public static bool PlayerIsSteam(VRRig Player)
		{
			return Player.IsSteam();
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0009DCD9 File Offset: 0x0009BED9
		[Obsolete("GetPlayerColor is obsolete. Use VRRigExtensions.GetColor instead.")]
		public static Color GetPlayerColor(VRRig Player)
		{
			return Player.GetColor();
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0009DCE1 File Offset: 0x0009BEE1
		[Obsolete("TrueLeftHand is obsolete. Use ControllerUtilities.GetTrueLeftHand instead.")]
		[return: TupleElementNames(new string[]
		{
			"position",
			"rotation",
			"up",
			"forward",
			"right"
		})]
		public static ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> TrueLeftHand()
		{
			return ControllerUtilities.GetTrueLeftHand();
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0009DCE8 File Offset: 0x0009BEE8
		[Obsolete("TrueRightHand is obsolete. Use ControllerUtilities.GetTrueRightHand instead.")]
		[return: TupleElementNames(new string[]
		{
			"position",
			"rotation",
			"up",
			"forward",
			"right"
		})]
		public static ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> TrueRightHand()
		{
			return ControllerUtilities.GetTrueRightHand();
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0009DCEF File Offset: 0x0009BEEF
		public static Vector3 World2Player(Vector3 world)
		{
			return world - GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.transform.position;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0009DD20 File Offset: 0x0009BF20
		public static void WorldScale(GameObject obj, Vector3 targetWorldScale)
		{
			Vector3 lossyScale = obj.transform.parent.lossyScale;
			obj.transform.localScale = new Vector3(targetWorldScale.x / lossyScale.x, targetWorldScale.y / lossyScale.y, targetWorldScale.z / lossyScale.z);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0009DD78 File Offset: 0x0009BF78
		public static void FixStickyColliders(GameObject platform)
		{
			Vector3[] array = new Vector3[]
			{
				new Vector3(0f, 1f, 0f),
				new Vector3(0f, -1f, 0f),
				new Vector3(1f, 0f, 0f),
				new Vector3(-1f, 0f, 0f),
				new Vector3(0f, 0f, 1f),
				new Vector3(0f, 0f, -1f)
			};
			Quaternion[] array2 = new Quaternion[]
			{
				Quaternion.Euler(90f, 0f, 0f),
				Quaternion.Euler(-90f, 0f, 0f),
				Quaternion.Euler(0f, -90f, 0f),
				Quaternion.Euler(0f, 90f, 0f),
				Quaternion.identity,
				Quaternion.Euler(0f, 180f, 0f)
			};
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				float num = 0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
				gameObject.transform.SetParent(platform.transform);
				gameObject.transform.position = array[i] * (num / 2f);
				gameObject.transform.rotation = array2[i];
				Main.WorldScale(gameObject, new Vector3(num, num, 0.01f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f)));
				gameObject.GetComponent<Renderer>().enabled = false;
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0009DF78 File Offset: 0x0009C178
		public static void Play2DAudio(AudioClip sound, float volume = 1f)
		{
			if (Main.audioManager == null)
			{
				Main.audioManager = new GameObject("2DAudioMgr");
				Main.audioManager.AddComponent<AudioSource>().spatialBlend = 0f;
			}
			AudioSource component = Main.audioManager.GetComponent<AudioSource>();
			component.volume = volume;
			component.PlayOneShot(sound);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0009DFCC File Offset: 0x0009C1CC
		public static void PlayPositionAudio(AudioClip sound, Vector3 position, float volume = 1f, float spatialBlend = 1f)
		{
			GameObject gameObject = new GameObject("AudioMgr");
			gameObject.transform.position = position;
			gameObject.AddComponent<AudioSource>().spatialBlend = spatialBlend;
			AudioSource component = gameObject.GetComponent<AudioSource>();
			component.volume = volume;
			component.PlayOneShot(sound);
			Object.Destroy(gameObject, sound.length);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0009E01C File Offset: 0x0009C21C
		public static void PlayHandAudio(AudioClip sound, float volume, bool left)
		{
			if (Main.handAudioManager == null)
			{
				Main.handAudioManager = new GameObject("2DAudioMgr-hand");
				AudioSource audioSource = Main.handAudioManager.AddComponent<AudioSource>();
				audioSource.spatialBlend = 1f;
				audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
				audioSource.minDistance = 1f;
				audioSource.maxDistance = 15f;
				audioSource.spatialize = true;
			}
			Main.handAudioManager.transform.SetParent(left ? VRRig.LocalRig.leftHandPlayer.gameObject.transform : VRRig.LocalRig.rightHandPlayer.gameObject.transform, false);
			AudioSource component = Main.handAudioManager.GetComponent<AudioSource>();
			component.volume = volume;
			component.clip = sound;
			component.loop = true;
			component.Play();
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0009E0DE File Offset: 0x0009C2DE
		public static string ToTitleCase(string text)
		{
			return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text.ToLower());
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0009E0F8 File Offset: 0x0009C2F8
		public static string FollowMenuSettings(string input, bool translateText = true, bool reloadOnTranslate = false)
		{
			Action<string> onTranslated = null;
			if (reloadOnTranslate)
			{
				onTranslated = delegate(string _)
				{
					Main.TranslationReloadDelay();
				};
			}
			if (translateText && Main.translate)
			{
				input = TranslationManager.TranslateText(input, onTranslated);
			}
			if (Main.lowercaseMode)
			{
				input = input.ToLower();
			}
			if (Main.uppercaseMode)
			{
				input = input.ToUpper();
			}
			if (!Main.redactText)
			{
				return input;
			}
			char[] array = new char[input.Length];
			for (int i = 0; i < input.Length; i++)
			{
				array[i] = ((input[i] == ' ') ? ' ' : '█');
			}
			input = new string(array);
			return input;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0009E1A1 File Offset: 0x0009C3A1
		public static void TranslationReloadDelay()
		{
			if (Main.translationCoroutine != null)
			{
				CoroutineManager.instance.StopCoroutine(Main.translationCoroutine);
				Main.translationCoroutine = null;
			}
			Main.translationCoroutine = CoroutineManager.instance.StartCoroutine(Main.TranslationReloadCoroutine());
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0009E1D3 File Offset: 0x0009C3D3
		public static IEnumerator TranslationReloadCoroutine()
		{
			return new Main.<TranslationReloadCoroutine>d__118(0);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0009E1DB File Offset: 0x0009C3DB
		public static void FollowMenuSettings(GameObject gameObject, bool shouldBeEnabled = true)
		{
			if (Main.shouldOutline)
			{
				Main.OutlineMenuObject(gameObject, shouldBeEnabled);
			}
			if (Main.shouldRound)
			{
				Main.RoundMenuObject(gameObject, 0.02f);
			}
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0009E200 File Offset: 0x0009C400
		public static void FollowMenuSettings(TMP_Text tmp, float? overlapTargetSpacing = null)
		{
			if (tmp == null)
			{
				return;
			}
			float num = overlapTargetSpacing ?? (-8f + (float)Main.characterDistance);
			if (Main.redactText)
			{
				num -= 3f;
			}
			if (!Mathf.Approximately(tmp.characterSpacing, num))
			{
				tmp.characterSpacing = num;
			}
			if (Main.outlineText)
			{
				if (!Mathf.Approximately(tmp.outlineWidth, 0.2f))
				{
					tmp.outlineWidth = 0.2f;
				}
				if (tmp.outlineColor != Color.black)
				{
					tmp.outlineColor = Color.black;
				}
			}
			else if (!Mathf.Approximately(tmp.outlineWidth, 0f))
			{
				tmp.outlineWidth = 0f;
			}
			FontStyles fontStyles = tmp.fontStyle;
			if (Main.underlineText)
			{
				fontStyles |= FontStyles.Underline;
			}
			if (Main.smallCapsText)
			{
				fontStyles |= FontStyles.SmallCaps;
			}
			if (Main.strikethroughText)
			{
				fontStyles |= FontStyles.Strikethrough;
			}
			if (tmp.fontStyle != fontStyles)
			{
				tmp.fontStyle = fontStyles;
			}
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0009E300 File Offset: 0x0009C500
		public static void FollowMenuSettings(MaskableGraphic canvasObject)
		{
			if (Main.outlineText)
			{
				Main.OutlineCanvasObject(canvasObject);
			}
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0009E310 File Offset: 0x0009C510
		public static string GetSHA256(string input)
		{
			string result;
			using (SHA256 sha = SHA256.Create())
			{
				byte[] array = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
				StringBuilder stringBuilder = new StringBuilder();
				foreach (byte b in array)
				{
					stringBuilder.Append(b.ToString("x2"));
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0009E388 File Offset: 0x0009C588
		public static string CurrentTimestamp()
		{
			return DateTime.UtcNow.ToString("o");
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0009E3A7 File Offset: 0x0009C5A7
		public static string ColorToHex(Color color)
		{
			return ColorUtility.ToHtmlStringRGB(color);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0009E3B0 File Offset: 0x0009C5B0
		public static Color HexToColor(string hex)
		{
			Color result;
			if (ColorUtility.TryParseHtmlString(hex, out result))
			{
				return result;
			}
			return Color.black;
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0009E3CE File Offset: 0x0009C5CE
		public static string NoRichtextTags(string input, string replace = "")
		{
			if (input.IndexOf('<') >= 0)
			{
				return Main.notagsRegex.Replace(input, replace);
			}
			return input;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0009E3E9 File Offset: 0x0009C5E9
		public static string FixTMProTags(string input)
		{
			if (Main.vibrantColors)
			{
				return input;
			}
			input = input.Replace("<color=green>", "<color=#008000>");
			input = input.Replace("<color=purple>", "<color=#800080>");
			return input;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0009E419 File Offset: 0x0009C619
		public static string NoColorTags(string input, string replace = "")
		{
			return new Regex("<color=.*?>|</color>", 1).Replace(input, replace);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0009E430 File Offset: 0x0009C630
		public static string RichtextGradient(string input, GradientColorKey[] Colors)
		{
			if (Main.richtextGradientGradient == null)
			{
				Main.richtextGradientGradient = new Gradient();
			}
			Main.richtextGradientGradient.colorKeys = Colors;
			StringBuilder stringBuilder = new StringBuilder(input.Length * 24);
			for (int i = 0; i < input.Length; i++)
			{
				char value = input[i];
				Color color = Main.richtextGradientGradient.Evaluate((Time.time / 2f + (float)i / 25f) % 1f);
				stringBuilder.Append("<color=#").Append(Main.ColorToHex(color)).Append('>').Append(value).Append("</color>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0009E4DC File Offset: 0x0009C6DC
		public static Color BrightenColor(Color color, float intensity = 0.5f)
		{
			float h;
			float num;
			float num2;
			Color.RGBToHSV(color, out h, out num, out num2);
			num2 = Mathf.Clamp01(num2 + (1f - num2) * intensity * 1.2f);
			num = Mathf.Clamp01(num * (1f - intensity * 0.3f));
			return Color.HSVToRGB(h, num, num2);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0009E529 File Offset: 0x0009C729
		public static Color DarkenColor(Color color, float intensity = 0.5f)
		{
			return new Color(color.r * intensity, color.g * intensity, color.b * intensity, color.a);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0009E54E File Offset: 0x0009C74E
		public static string CleanPlayerName(string input, int length = 12)
		{
			input = Main.NoRichtextTags(input, "");
			if (input.Length > length)
			{
				input = input.Substring(0, length - 1);
			}
			return input;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0009E574 File Offset: 0x0009C774
		public static void CleanVisualsOnLeave(VRRig rig = null)
		{
			if (rig)
			{
				Main.playerPing.Remove(rig);
				Visuals.ntDistanceList.Remove(rig);
				Visuals.convertedRigs.Remove(rig);
				return;
			}
			Main.playerPing.Clear();
			Visuals.ntDistanceList.Clear();
			Visuals.convertedRigs.Clear();
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0009E5CC File Offset: 0x0009C7CC
		private static void OnJoinRoom()
		{
			if (Main.inRoomStatus)
			{
				return;
			}
			Main.inRoomStatus = true;
			Main.lastRoom = PhotonNetwork.CurrentRoom.Name;
			if (!Main.disableRoomNotifications)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=blue>JOIN ROOM</color><color=grey>]</color> Room Code: " + Main.lastRoom, -1, true);
			}
			if (Safety.spoofingPlatform)
			{
				Safety.SpoofPlatform(true);
			}
			if (Buttons.GetIndex("Transparent Rig").enabled)
			{
				Overpowered.SetTransparent(true, null);
			}
			Main.OnMasterClientSwitch(NetworkSystem.Instance.MasterClient);
			Main.RPCProtection();
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0009E64C File Offset: 0x0009C84C
		private static void OnLeaveRoom()
		{
			if (!Main.inRoomStatus)
			{
				return;
			}
			Main.inRoomStatus = false;
			if (Main.clearNotificationsOnDisconnect)
			{
				NotificationManager.ClearAllNotifications();
			}
			if (!Main.disableRoomNotifications)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=blue>LEAVE ROOM</color><color=grey>]</color> Room Code: " + Main.lastRoom, -1, true);
			}
			Main.CleanVisualsOnLeave(null);
			Main.RPCProtection();
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0009E69C File Offset: 0x0009C89C
		private static void OnMasterClientSwitch(NetPlayer masterClient)
		{
			if (Main.disableMasterClientNotifications)
			{
				return;
			}
			if (NetworkSystem.Instance.IsMasterClient)
			{
				Buttons.GetIndex("MasterLabel").overlapText = "You are master client.";
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>MASTER</color><color=grey>]</color> You are now master client.", -1, true);
				return;
			}
			Buttons.GetIndex("MasterLabel").overlapText = "You are not master client.";
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0009E6F4 File Offset: 0x0009C8F4
		private static void OnPlayerJoin(NetPlayer Player)
		{
			if (Player != NetworkSystem.Instance.LocalPlayer && !Main.disablePlayerNotifications)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>JOIN</color><color=grey>]</color> Name: " + Main.CleanPlayerName(Player.NickName, 12), -1, Main.doJoinLeaveVibration);
			}
			if (Safety.spoofingPlatform)
			{
				Safety.SpoofPlatform(true);
			}
			if (Buttons.GetIndex("Transparent Rig").enabled)
			{
				Overpowered.SetTransparent(true, null);
			}
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0009E75C File Offset: 0x0009C95C
		private static void OnPlayerLeave(NetPlayer Player)
		{
			if (Player != NetworkSystem.Instance.LocalPlayer && !Main.disablePlayerNotifications)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>LEAVE</color><color=grey>]</color> Name: " + Main.CleanPlayerName(Player.NickName, 12), -1, Main.doJoinLeaveVibration);
			}
			VRRig vrrig = Player.VRRig();
			if (vrrig != null)
			{
				Main.CleanVisualsOnLeave(vrrig);
			}
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0009E7B8 File Offset: 0x0009C9B8
		private static void OnSerialize()
		{
			VRRig localRig = VRRig.LocalRig;
			Main.ServerSyncPos = ((localRig != null) ? localRig.transform.position : Main.ServerSyncPos);
			VRRig localRig2 = VRRig.LocalRig;
			Vector3? vector;
			if (localRig2 == null)
			{
				vector = null;
			}
			else
			{
				VRMap leftHand = localRig2.leftHand;
				if (leftHand == null)
				{
					vector = null;
				}
				else
				{
					Transform rigTarget = leftHand.rigTarget;
					vector = ((rigTarget != null) ? new Vector3?(rigTarget.transform.position) : null);
				}
			}
			Main.ServerSyncLeftHandPos = (vector ?? Main.ServerSyncLeftHandPos);
			VRRig localRig3 = VRRig.LocalRig;
			Vector3? vector2;
			if (localRig3 == null)
			{
				vector2 = null;
			}
			else
			{
				VRMap vrmap = localRig3.rightHand;
				if (vrmap == null)
				{
					vector2 = null;
				}
				else
				{
					Transform rigTarget2 = vrmap.rigTarget;
					vector2 = ((rigTarget2 != null) ? new Vector3?(rigTarget2.transform.position) : null);
				}
			}
			Main.ServerSyncRightHandPos = (vector2 ?? Main.ServerSyncRightHandPos);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0009E8B4 File Offset: 0x0009CAB4
		private static void OnPlayerSerialize(VRRig rig)
		{
			Main.playerPing[rig] = rig.GetTruePing();
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0009E8C8 File Offset: 0x0009CAC8
		public static void MassSerialize(bool exclude = false, PhotonView[] viewFilter = null, int timeOffset = 0, float delay = 0f)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (viewFilter == null)
			{
				viewFilter = Array.Empty<PhotonView>();
			}
			NonAllocDictionary<int, PhotonView> photonViewList = PhotonNetwork.photonViewList;
			List<PhotonView> list = new List<PhotonView>();
			List<int> list2 = Enumerable.ToList<int>(Enumerable.Select<PhotonView, int>(viewFilter, (PhotonView view) => view.ViewID));
			foreach (PhotonView photonView in photonViewList.Values)
			{
				if (photonView.IsMine && photonView.Synchronization != ViewSynchronization.Off && photonView.isActiveAndEnabled && !PhotonNetwork.blockedSendingGroups.Contains(photonView.Group))
				{
					if (exclude)
					{
						if (!list2.Contains(photonView.ViewID))
						{
							list.Add(photonView);
						}
					}
					else if (list2.Contains(photonView.ViewID))
					{
						list.Add(photonView);
					}
				}
			}
			foreach (PhotonView pv in list)
			{
				Main.SendSerialize(pv, null, timeOffset, delay);
			}
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0009EA04 File Offset: 0x0009CC04
		public static void SendSerialize(PhotonView pv, RaiseEventOptions options = null, int timeOffset = 0, float delay = 0f)
		{
			Main.<>c__DisplayClass154_0 CS$<>8__locals1 = new Main.<>c__DisplayClass154_0();
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (pv == null)
			{
				LogManager.LogError("PhotonView is null. Cannot serialize.");
				return;
			}
			List<object> list = PhotonNetwork.OnSerializeWrite(pv);
			if (list == null || list.Count == 0)
			{
				return;
			}
			PhotonNetwork.RaiseEventBatch raiseEventBatch = default(PhotonNetwork.RaiseEventBatch);
			bool mixedModeIsReliable = pv.mixedModeIsReliable;
			raiseEventBatch.Reliable = (pv.Synchronization == ViewSynchronization.ReliableDeltaCompressed || mixedModeIsReliable);
			raiseEventBatch.Group = pv.Group;
			IDictionary serializeViewBatches = PhotonNetwork.serializeViewBatches;
			PhotonNetwork.SerializeViewBatch serializeViewBatch = new PhotonNetwork.SerializeViewBatch(raiseEventBatch, 2);
			if (!serializeViewBatches.Contains(raiseEventBatch))
			{
				serializeViewBatches[raiseEventBatch] = serializeViewBatch;
			}
			serializeViewBatch.Add(list);
			RaiseEventOptions serializeRaiseEvOptions = PhotonNetwork.serializeRaiseEvOptions;
			Main.<>c__DisplayClass154_0 CS$<>8__locals2 = CS$<>8__locals1;
			RaiseEventOptions finalOptions;
			if (options == null)
			{
				finalOptions = serializeRaiseEvOptions;
			}
			else
			{
				RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
				raiseEventOptions.CachingOption = serializeRaiseEvOptions.CachingOption;
				raiseEventOptions.Flags = serializeRaiseEvOptions.Flags;
				raiseEventOptions.InterestGroup = serializeRaiseEvOptions.InterestGroup;
				raiseEventOptions.TargetActors = options.TargetActors;
				finalOptions = raiseEventOptions;
				raiseEventOptions.Receivers = options.Receivers;
			}
			CS$<>8__locals2.finalOptions = finalOptions;
			CS$<>8__locals1.reliable = serializeViewBatch.Batch.Reliable;
			CS$<>8__locals1.objectUpdate = serializeViewBatch.ObjectUpdates;
			byte currentLevelPrefix = PhotonNetwork.currentLevelPrefix;
			CS$<>8__locals1.objectUpdate[0] = PhotonNetwork.ServerTimestamp + timeOffset;
			CS$<>8__locals1.objectUpdate[1] = ((currentLevelPrefix != 0) ? currentLevelPrefix : null);
			if (delay <= 0f)
			{
				PhotonNetwork.NetworkingClient.OpRaiseEvent(CS$<>8__locals1.reliable ? 206 : 201, CS$<>8__locals1.objectUpdate, CS$<>8__locals1.finalOptions, CS$<>8__locals1.reliable ? SendOptions.SendReliable : SendOptions.SendUnreliable);
			}
			else
			{
				CS$<>8__locals1.objectUpdate = new List<object>(CS$<>8__locals1.objectUpdate);
				CoroutineManager.instance.StartCoroutine(Main.SerializationDelay(delegate
				{
					PhotonNetwork.NetworkingClient.OpRaiseEvent(CS$<>8__locals1.reliable ? 206 : 201, CS$<>8__locals1.objectUpdate, CS$<>8__locals1.finalOptions, CS$<>8__locals1.reliable ? SendOptions.SendReliable : SendOptions.SendUnreliable);
				}, delay));
			}
			serializeViewBatch.Clear();
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0009EBDD File Offset: 0x0009CDDD
		public static IEnumerator SerializationDelay(Action action, float delay)
		{
			Main.<SerializationDelay>d__155 <SerializationDelay>d__ = new Main.<SerializationDelay>d__155(0);
			<SerializationDelay>d__.action = action;
			<SerializationDelay>d__.delay = delay;
			return <SerializationDelay>d__;
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0009EBF4 File Offset: 0x0009CDF4
		public static void TeleportPlayer(Vector3 pos, bool keepVelocity = false)
		{
			GTPlayer.Instance.TeleportTo(Main.World2Player(pos), GTPlayer.Instance.transform.rotation, keepVelocity, false);
			VRRig.LocalRig.transform.position = pos;
			Main.closePosition = Vector3.zero;
			Movement.lastPosition = Vector3.zero;
			if (Main.VRKeyboard == null)
			{
				return;
			}
			Main.VRKeyboard.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
			Main.VRKeyboard.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0009EC9C File Offset: 0x0009CE9C
		public static void TeleportPlayer(Transform transform, bool matchDestinationRotation = true, bool maintainVelocity = true)
		{
			GTPlayer.Instance.TeleportTo(transform, matchDestinationRotation, maintainVelocity);
			Main.closePosition = Vector3.zero;
			Movement.lastPosition = Vector3.zero;
			if (Main.VRKeyboard == null)
			{
				return;
			}
			Main.VRKeyboard.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
			Main.VRKeyboard.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0009ED1E File Offset: 0x0009CF1E
		public static void SetRotation(Quaternion rotation)
		{
			Main.SetRotation(rotation.y);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0009ED2B File Offset: 0x0009CF2B
		public static void SetRotation(float rotation)
		{
			GTPlayer.Instance.Turn(rotation - GTPlayer.Instance.mainCamera.transform.eulerAngles.y);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0009ED52 File Offset: 0x0009CF52
		[Obsolete("GetIndex is obsolete. Use Buttons.GetIndex instead.")]
		public static ButtonInfo GetIndex(string buttonText)
		{
			return Buttons.GetIndex(buttonText);
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0009ED5A File Offset: 0x0009CF5A
		[Obsolete("GetCategory is obsolete. Use Buttons.GetCategory instead.")]
		public static int GetCategory(string categoryName)
		{
			return Buttons.GetCategory(categoryName);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0009ED62 File Offset: 0x0009CF62
		[Obsolete("AddCategory is obsolete. Use Buttons.AddCategory instead.")]
		public static int AddCategory(string categoryName)
		{
			return Buttons.AddCategory(categoryName);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0009ED6A File Offset: 0x0009CF6A
		[Obsolete("RemoveCategory is obsolete. Use Buttons.RemoveCategory instead.")]
		public static void RemoveCategory(string categoryName)
		{
			Buttons.RemoveCategory(categoryName);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0009ED72 File Offset: 0x0009CF72
		[Obsolete("AddButton is obsolete. Use Buttons.AddButton instead.")]
		public static void AddButton(int category, ButtonInfo button, int index = -1)
		{
			Buttons.AddButton(category, button, index);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0009ED7C File Offset: 0x0009CF7C
		[Obsolete("AddButtons is obsolete. Use Buttons.AddButtons instead.")]
		public static void AddButtons(int category, ButtonInfo[] buttons, int index = -1)
		{
			Buttons.AddButtons(category, buttons, index);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0009ED86 File Offset: 0x0009CF86
		[Obsolete("RemoveButton is obsolete. Use Buttons.RemoveButton instead.")]
		public static void RemoveButton(int category, string name, int index = -1)
		{
			Buttons.RemoveButton(category, name, index);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0009ED90 File Offset: 0x0009CF90
		public static void ReloadMenu()
		{
			if (Main.menu != null)
			{
				Object.Destroy(Main.menu);
				Main.menu = null;
				if (Main.CurrentPrompt != null && Main.CurrentPrompt.IsText && !Main.inTextInput)
				{
					Settings.SpawnKeyboard();
				}
				Main.CreateMenu();
			}
			if (Main.reference == null)
			{
				return;
			}
			Object.Destroy(Main.reference);
			Main.reference = null;
			Main.CreateReference(null);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0009EE0C File Offset: 0x0009D00C
		public static void ModChecker(NetPlayer player)
		{
			Dictionary<string, object> customProps = new Dictionary<string, object>();
			foreach (DictionaryEntry dictionaryEntry in player.GetCustomProperties())
			{
				customProps[dictionaryEntry.Key.ToString().ToLower()] = dictionaryEntry.Value;
			}
			List<ButtonInfo> list = new List<ButtonInfo>
			{
				new ButtonInfo
				{
					buttonText = "Exit Mod Checker",
					method = delegate()
					{
						Settings.NavigatePlayer(player);
					},
					isTogglable = false
				}
			};
			IEnumerable<ButtonInfo> enumerable = Enumerable.Select<KeyValuePair<string, string>, ButtonInfo>(Enumerable.Where<KeyValuePair<string, string>>(Visuals.modDictionary, (KeyValuePair<string, string> mod) => customProps.ContainsKey(mod.Key.ToLower())), (KeyValuePair<string, string> mod, int index) => new ButtonInfo
			{
				buttonText = string.Format("Mod{0}", index),
				overlapText = mod.Value,
				label = true
			});
			if (Enumerable.Any<ButtonInfo>(enumerable))
			{
				list.AddRange(enumerable);
			}
			else
			{
				list.Add(new ButtonInfo
				{
					buttonText = "No mods detected",
					label = true
				});
			}
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0009EF58 File Offset: 0x0009D158
		public static void ChangeName(string PlayerName, bool noColor = false)
		{
			if (!noColor)
			{
				try
				{
					if (!GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(PhotonNetwork.LocalPlayer.UserId) && !CosmeticWardrobeProximityDetector.IsUserNearWardrobe(PhotonNetwork.LocalPlayer.ActorNumber))
					{
						return;
					}
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", RpcTarget.All, new object[]
					{
						VRRig.LocalRig.playerColor.r,
						VRRig.LocalRig.playerColor.g,
						VRRig.LocalRig.playerColor.b
					});
				}
				catch
				{
				}
			}
			GorillaComputer.instance.currentName = PlayerName;
			GorillaComputer.instance.SetLocalNameTagText(GorillaComputer.instance.currentName);
			GorillaComputer.instance.savedName = GorillaComputer.instance.currentName;
			PlayerPrefs.SetString("playerName", GorillaComputer.instance.currentName);
			PlayerPrefs.Save();
			PhotonNetwork.LocalPlayer.NickName = PlayerName;
			Main.RPCProtection();
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0009F088 File Offset: 0x0009D288
		public static void ChangeColor(Color color, object target = null)
		{
			PlayerPrefs.SetFloat("redValue", Mathf.Clamp(color.r, 0f, 1f));
			PlayerPrefs.SetFloat("greenValue", Mathf.Clamp(color.g, 0f, 1f));
			PlayerPrefs.SetFloat("blueValue", Mathf.Clamp(color.b, 0f, 1f));
			GorillaTagger.Instance.UpdateColor(color.r, color.g, color.b);
			PlayerPrefs.Save();
			try
			{
				if (target != null)
				{
					NetPlayer netPlayer = target as NetPlayer;
					if (netPlayer == null)
					{
						if (target is RpcTarget)
						{
							RpcTarget target2 = (RpcTarget)target;
							GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", target2, new object[]
							{
								color.r,
								color.g,
								color.b
							});
						}
					}
					else
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", netPlayer, new object[]
						{
							color.r,
							color.g,
							color.b
						});
					}
				}
				else
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", RpcTarget.All, new object[]
					{
						color.r,
						color.g,
						color.b
					});
				}
				Main.RPCProtection();
			}
			catch
			{
			}
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0009F234 File Offset: 0x0009D434
		public static int NoInvisLayerMask()
		{
			int value = Main.noInvisLayerMask.GetValueOrDefault();
			if (Main.noInvisLayerMask == null)
			{
				value = ~(1 << LayerMask.NameToLayer("TransparentFX") | 1 << LayerMask.NameToLayer("Ignore Raycast") | 1 << LayerMask.NameToLayer("Zone") | 1 << LayerMask.NameToLayer("Gorilla Trigger") | 1 << LayerMask.NameToLayer("Gorilla Boundary") | 1 << LayerMask.NameToLayer("GorillaCosmetics") | 1 << LayerMask.NameToLayer("GorillaParticle"));
				Main.noInvisLayerMask = new int?(value);
			}
			int? num = Main.noInvisLayerMask;
			if (num == null)
			{
				return GTPlayer.Instance.locomotionEnabledLayers;
			}
			return num.GetValueOrDefault();
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0009F2FC File Offset: 0x0009D4FC
		public static void Toggle(string buttonText, bool fromMenu = false, bool ignoreForce = false)
		{
			if (!(buttonText == "PreviousPage"))
			{
				if (!(buttonText == "NextPage"))
				{
					ButtonInfo target = Buttons.GetIndex(buttonText);
					if (target != null)
					{
						if (target.adminOnly && !Main.isAdmin)
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> This mod is admin only.", -1, true);
							return;
						}
						string text = " <color=grey>[</color><color=green>New</color><color=grey>]</color>";
						if (target.overlapText != null && target.overlapText.Contains(text))
						{
							target.overlapText = target.overlapText.Replace(text, "");
							if (target.overlapText == target.buttonText)
							{
								target.overlapText = target.buttonText;
							}
						}
						if (target.label)
						{
							return;
						}
						if (fromMenu)
						{
							if (!ignoreForce && Main.menuButtonIndex != 2 && ((Main.leftGrab && !Main.joystickMenu) || (Main.joystickMenu && Main.rightJoystick.y > 0.5f && Main.leftTrigger > 0.5f)))
							{
								if (Main.IsBinding)
								{
									bool flag = false;
									string key = "";
									IEnumerable<KeyValuePair<string, List<string>>> modBindings = Main.ModBindings;
									Func<KeyValuePair<string, List<string>>, bool> func;
									Func<KeyValuePair<string, List<string>>, bool> <>9__0;
									if ((func = <>9__0) == null)
									{
										func = (<>9__0 = ((KeyValuePair<string, List<string>> Bind) => Bind.Value.Contains(target.buttonText)));
									}
									using (IEnumerator<KeyValuePair<string, List<string>>> enumerator = Enumerable.Where<KeyValuePair<string, List<string>>>(modBindings, func).GetEnumerator())
									{
										if (enumerator.MoveNext())
										{
											KeyValuePair<string, List<string>> keyValuePair = enumerator.Current;
											flag = true;
											key = keyValuePair.Key;
										}
									}
									if (flag)
									{
										target.customBind = null;
										Main.ModBindings[key].Remove(target.buttonText);
										VRRig.LocalRig.PlayHandTapLocal(48, Main.rightHand, 0.4f);
										NotificationManager.SendNotification("<color=grey>[</color><color=purple>BINDS</color><color=grey>]</color> Successfully unbinded mod.", -1, true);
										goto IL_84E;
									}
									target.customBind = Main.BindInput;
									Main.ModBindings[Main.BindInput].Add(target.buttonText);
									VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
									NotificationManager.SendNotification("<color=grey>[</color><color=purple>BINDS</color><color=grey>]</color> Successfully binded mod to <color=green>" + Main.BindInput + "</color>.", -1, true);
									goto IL_84E;
								}
								else if (Main.IsRebinding)
								{
									if (target.rebindKey != null)
									{
										target.rebindKey = null;
										VRRig.LocalRig.PlayHandTapLocal(48, Main.rightHand, 0.4f);
										NotificationManager.SendNotification("<color=grey>[</color><color=purple>REBINDS</color><color=grey>]</color> Successfully rebinded mod to deafult.", -1, true);
										goto IL_84E;
									}
									target.rebindKey = Main.BindInput;
									VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
									NotificationManager.SendNotification("<color=grey>[</color><color=purple>BINDS</color><color=grey>]</color> Successfully rebinded mod to {BindInput}.", -1, true);
									goto IL_84E;
								}
								else
								{
									if (!(target.buttonText != "Exit Favorite Mods") || Main.disableFavoritingKeybind)
									{
										goto IL_84E;
									}
									if (Main.favorites.Contains(target.buttonText))
									{
										Main.favorites.Remove(target.buttonText);
										VRRig.LocalRig.PlayHandTapLocal(48, Main.rightHand, 0.4f);
										NotificationManager.SendNotification("<color=grey>[</color><color=yellow>FAVORITES</color><color=grey>]</color> Removed from favorites.", -1, true);
										goto IL_84E;
									}
									Main.favorites.Add(target.buttonText);
									VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
									NotificationManager.SendNotification("<color=grey>[</color><color=yellow>FAVORITES</color><color=grey>]</color> Added to favorites.", -1, true);
									goto IL_84E;
								}
							}
							else if (!ignoreForce && Main.menuButtonIndex != 3 && Main.leftTrigger > 0.5f && !Main.joystickMenu)
							{
								if (!Main.quickActions.Contains(target.buttonText))
								{
									Main.quickActions.Add(target.buttonText);
									VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
									NotificationManager.SendNotification("<color=grey>[</color><color=purple>QUICK ACTIONS</color><color=grey>]</color> Added quick action button.", -1, true);
									goto IL_84E;
								}
								Main.quickActions.Remove(target.buttonText);
								VRRig.LocalRig.PlayHandTapLocal(48, Main.rightHand, 0.4f);
								NotificationManager.SendNotification("<color=grey>[</color><color=purple>QUICK ACTIONS</color><color=grey>]</color> Removed quick action button.", -1, true);
								goto IL_84E;
							}
							else if (target.detected && !Main.allowDetected)
							{
								NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> This mod is detected and requires permission to run.", -1, true);
								goto IL_84E;
							}
						}
						if (target.isTogglable)
						{
							target.enabled = !target.enabled;
							if (target.enabled)
							{
								if (fromMenu)
								{
									NotificationManager.SendNotification("<color=grey>[</color><color=green>ENABLE</color><color=grey>]</color> " + target.toolTip, -1, true);
								}
								if (target.enableMethod == null)
								{
									goto IL_633;
								}
								try
								{
									target.enableMethod();
									goto IL_633;
								}
								catch (Exception ex)
								{
									LogManager.LogError(string.Concat(new string[]
									{
										"Error with mod enableMethod ",
										target.buttonText,
										" at ",
										ex.StackTrace,
										": ",
										ex.Message
									}));
									goto IL_633;
								}
							}
							if (fromMenu)
							{
								NotificationManager.SendNotification("<color=grey>[</color><color=red>DISABLE</color><color=grey>]</color> " + target.toolTip, -1, true);
							}
							if (target.disableMethod != null)
							{
								try
								{
									target.disableMethod();
								}
								catch (Exception ex2)
								{
									LogManager.LogError(string.Concat(new string[]
									{
										"Error with mod disableMethod ",
										target.buttonText,
										" at ",
										ex2.StackTrace,
										": ",
										ex2.Message
									}));
								}
							}
							IL_633:
							if (!target.excludeFromSave)
							{
								Preferences.SaveButton(target);
							}
							int num = Enumerable.Count<ButtonInfo>(Enumerable.SelectMany<ButtonInfo[], ButtonInfo>(Buttons.buttons, (ButtonInfo[] list) => list), (ButtonInfo button) => button.enabled);
							if (num >= 50)
							{
								AchievementManager.UnlockAchievement(new AchievementManager.Achievement
								{
									name = "Dedicated",
									description = "Enable 50 mods at the same time.",
									icon = "Images/Achievements/award.png"
								});
							}
							if (num >= 100)
							{
								AchievementManager.UnlockAchievement(new AchievementManager.Achievement
								{
									name = "Too Dedicated",
									description = "Enable 100 mods at the same time.",
									icon = "Images/Achievements/red-award.png"
								});
							}
						}
						else
						{
							if (Main.dynamicAnimations)
							{
								Main.lastClickedName = target.buttonText;
							}
							if (fromMenu)
							{
								NotificationManager.SendNotification("<color=grey>[</color><color=green>ENABLE</color><color=grey>]</color> " + target.toolTip, -1, true);
							}
							if (target.method != null)
							{
								try
								{
									target.method();
								}
								catch (Exception ex3)
								{
									LogManager.LogError(string.Concat(new string[]
									{
										"Error with mod ",
										target.buttonText,
										" at ",
										ex3.StackTrace,
										": ",
										ex3.Message
									}));
								}
							}
						}
						try
						{
							if (fromMenu && !ignoreForce && ServerData.Administrators.ContainsKey(PhotonNetwork.LocalPlayer.UserId) && Main.rightJoystickClick && NetworkSystem.Instance.InRoom)
							{
								Console.ExecuteCommand("forceenable", ReceiverGroup.Others, new object[]
								{
									target.buttonText,
									target.enabled
								});
								NotificationManager.SendNotification("<color=grey>[</color><color=purple>ADMIN</color><color=grey>]</color> Force enabled mod for other menu users.", -1, true);
								VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
							}
							goto IL_84E;
						}
						catch
						{
							goto IL_84E;
						}
					}
					LogManager.LogError(buttonText + " does not exist");
				}
				else
				{
					if (Main.dynamicAnimations)
					{
						Main.lastClickedName = "NextPage";
					}
					Main.pageNumber++;
					Main.pageNumber %= Main.LastPage + 1;
				}
			}
			else
			{
				if (Main.dynamicAnimations)
				{
					Main.lastClickedName = "PreviousPage";
				}
				Main.pageNumber--;
				if (Main.pageNumber < 0)
				{
					Main.pageNumber = Main.LastPage;
				}
			}
			IL_84E:
			if (!Main.clickGUI)
			{
				Main.ReloadMenu();
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0009FBA4 File Offset: 0x0009DDA4
		public static void Toggle(ButtonInfo buttonInfo, bool fromMenu = false, bool ignoreForce = false)
		{
			Main.Toggle(buttonInfo.buttonText, fromMenu, ignoreForce);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0009FBB4 File Offset: 0x0009DDB4
		public static void ToggleIncremental(string buttonText, bool increment, bool reload = true)
		{
			ButtonInfo target = Buttons.GetIndex(buttonText);
			if (target != null)
			{
				if (target.adminOnly && !Main.isAdmin)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> This mod is admin only.", -1, true);
					return;
				}
				string text = " <color=grey>[</color><color=green>New</color><color=grey>]</color>";
				if (target.overlapText != null && target.overlapText.Contains(text))
				{
					target.overlapText = target.overlapText.Replace(text, "");
					if (target.overlapText == target.buttonText)
					{
						target.overlapText = target.buttonText;
					}
				}
				if (target.label)
				{
					return;
				}
				if (Main.menuButtonIndex != 2 && ((Main.leftGrab && !Main.joystickMenu) || (Main.joystickMenu && Main.rightJoystick.y > 0.5f && Main.leftTrigger > 0.5f)))
				{
					if (Main.IsBinding)
					{
						bool flag = false;
						string key = "";
						IEnumerable<KeyValuePair<string, List<string>>> modBindings = Main.ModBindings;
						Func<KeyValuePair<string, List<string>>, bool> <>9__0;
						Func<KeyValuePair<string, List<string>>, bool> func;
						if ((func = <>9__0) == null)
						{
							func = (<>9__0 = ((KeyValuePair<string, List<string>> Bind) => Bind.Value.Contains(target.buttonText)));
						}
						using (IEnumerator<KeyValuePair<string, List<string>>> enumerator = Enumerable.Where<KeyValuePair<string, List<string>>>(modBindings, func).GetEnumerator())
						{
							if (enumerator.MoveNext())
							{
								KeyValuePair<string, List<string>> keyValuePair = enumerator.Current;
								flag = true;
								key = keyValuePair.Key;
							}
						}
						if (flag)
						{
							target.customBind = null;
							Main.ModBindings[key].Remove(target.buttonText);
							VRRig.LocalRig.PlayHandTapLocal(48, Main.rightHand, 0.4f);
							NotificationManager.SendNotification("<color=grey>[</color><color=purple>BINDS</color><color=grey>]</color> Successfully unbinded mod.", -1, true);
						}
						else
						{
							target.customBind = Main.BindInput;
							Main.ModBindings[Main.BindInput].Add(target.buttonText);
							VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
							NotificationManager.SendNotification("<color=grey>[</color><color=purple>BINDS</color><color=grey>]</color> Successfully binded mod to <color=green>" + Main.BindInput + "</color>.", -1, true);
						}
					}
					else if (Main.IsRebinding)
					{
						if (target.rebindKey != null)
						{
							target.rebindKey = null;
							VRRig.LocalRig.PlayHandTapLocal(48, Main.rightHand, 0.4f);
							NotificationManager.SendNotification("<color=grey>[</color><color=purple>REBINDS</color><color=grey>]</color> Successfully rebinded mod to deafult.", -1, true);
						}
						else
						{
							target.rebindKey = Main.BindInput;
							VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
							NotificationManager.SendNotification("<color=grey>[</color><color=purple>BINDS</color><color=grey>]</color> Successfully rebinded mod to {BindInput}.", -1, true);
						}
					}
					else if (target.buttonText != "Exit Favorite Mods")
					{
						if (Main.favorites.Contains(target.buttonText))
						{
							Main.favorites.Remove(target.buttonText);
							VRRig.LocalRig.PlayHandTapLocal(48, Main.rightHand, 0.4f);
							NotificationManager.SendNotification("<color=grey>[</color><color=yellow>FAVORITES</color><color=grey>]</color> Removed from favorites.", -1, true);
						}
						else
						{
							Main.favorites.Add(target.buttonText);
							VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
							NotificationManager.SendNotification("<color=grey>[</color><color=yellow>FAVORITES</color><color=grey>]</color> Added to favorites.", -1, true);
						}
					}
				}
				else if (Main.menuButtonIndex != 3 && Main.leftTrigger > 0.5f && !Main.joystickMenu)
				{
					if (!Main.quickActions.Contains(target.buttonText))
					{
						Main.quickActions.Add(target.buttonText);
						VRRig.LocalRig.PlayHandTapLocal(50, Main.rightHand, 0.4f);
						NotificationManager.SendNotification("<color=grey>[</color><color=purple>QUICK ACTIONS</color><color=grey>]</color> Added quick action button.", -1, true);
					}
					else
					{
						Main.quickActions.Remove(target.buttonText);
						VRRig.LocalRig.PlayHandTapLocal(48, Main.rightHand, 0.4f);
						NotificationManager.SendNotification("<color=grey>[</color><color=purple>QUICK ACTIONS</color><color=grey>]</color> Removed quick action button.", -1, true);
					}
				}
				else if (target.detected && !Main.allowDetected)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> This mod is detected and requires permission to run.", -1, true);
				}
				else
				{
					if (Main.dynamicAnimations)
					{
						Main.lastClickedName = buttonText + (increment ? "+" : "-");
					}
					bool flag2 = Main.incrementalBoost && Main.rightGrab;
					if (increment)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=green>INCREMENT</color><color=grey>]</color> " + target.toolTip, -1, true);
						if (target.enableMethod != null)
						{
							if (flag2)
							{
								for (int i = 0; i < 5; i++)
								{
									try
									{
										target.enableMethod();
									}
									catch (Exception ex)
									{
										LogManager.LogError(string.Concat(new string[]
										{
											"Error with mod enableMethod ",
											target.buttonText,
											" at ",
											ex.StackTrace,
											": ",
											ex.Message
										}));
									}
								}
								goto IL_7B9;
							}
							try
							{
								target.enableMethod();
								goto IL_7B9;
							}
							catch (Exception ex2)
							{
								LogManager.LogError(string.Concat(new string[]
								{
									"Error with mod enableMethod ",
									target.buttonText,
									" at ",
									ex2.StackTrace,
									": ",
									ex2.Message
								}));
								goto IL_7B9;
							}
						}
						if (target.cycleValue != null)
						{
							int num = flag2 ? 5 : 1;
							for (int j = 0; j < num; j++)
							{
								try
								{
									target.cycleValue(true);
								}
								catch (Exception ex3)
								{
									LogManager.LogError(string.Concat(new string[]
									{
										"Error with mod cycleValue ",
										target.buttonText,
										" at ",
										ex3.StackTrace,
										": ",
										ex3.Message
									}));
								}
							}
						}
					}
					else
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>DECREMENT</color><color=grey>]</color> " + target.toolTip, -1, true);
						if (target.disableMethod != null)
						{
							if (flag2)
							{
								for (int k = 0; k < 5; k++)
								{
									try
									{
										target.disableMethod();
									}
									catch (Exception ex4)
									{
										LogManager.LogError(string.Concat(new string[]
										{
											"Error with mod disableMethod ",
											target.buttonText,
											" at ",
											ex4.StackTrace,
											": ",
											ex4.Message
										}));
									}
								}
								goto IL_7B9;
							}
							try
							{
								target.disableMethod();
								goto IL_7B9;
							}
							catch (Exception ex5)
							{
								LogManager.LogError(string.Concat(new string[]
								{
									"Error with mod disableMethod ",
									target.buttonText,
									" at ",
									ex5.StackTrace,
									": ",
									ex5.Message
								}));
								goto IL_7B9;
							}
						}
						if (target.cycleValue != null)
						{
							int num2 = flag2 ? 5 : 1;
							for (int l = 0; l < num2; l++)
							{
								try
								{
									target.cycleValue(false);
								}
								catch (Exception ex6)
								{
									LogManager.LogError(string.Concat(new string[]
									{
										"Error with mod cycleValue ",
										target.buttonText,
										" at ",
										ex6.StackTrace,
										": ",
										ex6.Message
									}));
								}
							}
						}
					}
				}
			}
			else
			{
				LogManager.LogError(buttonText + " does not exist");
			}
			IL_7B9:
			if (!Main.clickGUI && reload)
			{
				Main.ReloadMenu();
			}
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x000A03E4 File Offset: 0x0009E5E4
		public static IEnumerator DelayLoadPreferences()
		{
			return new Main.<DelayLoadPreferences>d__176(0);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x000A03EC File Offset: 0x0009E5EC
		public static void UnloadMenu()
		{
			Action action;
			if ((action = Main.<>O.<9>__Panic) == null)
			{
				action = (Main.<>O.<9>__Panic = new Action(Settings.Panic));
			}
			Preferences.RunWithoutSaving(action);
			CustomBoardManager.CustomBoardsEnabled = false;
			CustomBoardManager.CustomBoardFonts = false;
			NetworkSystem instance = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onJoinedRoomEvent = instance.OnJoinedRoomEvent;
			Action right;
			if ((right = Main.<>O.<0>__OnJoinRoom) == null)
			{
				right = (Main.<>O.<0>__OnJoinRoom = new Action(Main.OnJoinRoom));
			}
			instance.OnJoinedRoomEvent = onJoinedRoomEvent - right;
			NetworkSystem instance2 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onReturnedToSinglePlayer = instance2.OnReturnedToSinglePlayer;
			Action right2;
			if ((right2 = Main.<>O.<1>__OnLeaveRoom) == null)
			{
				right2 = (Main.<>O.<1>__OnLeaveRoom = new Action(Main.OnLeaveRoom));
			}
			instance2.OnReturnedToSinglePlayer = onReturnedToSinglePlayer - right2;
			NetworkSystem instance3 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor<NetPlayer>, Action<NetPlayer>> onPlayerJoined = instance3.OnPlayerJoined;
			Action<NetPlayer> right3;
			if ((right3 = Main.<>O.<3>__OnPlayerJoin) == null)
			{
				right3 = (Main.<>O.<3>__OnPlayerJoin = new Action<NetPlayer>(Main.OnPlayerJoin));
			}
			instance3.OnPlayerJoined = onPlayerJoined - right3;
			NetworkSystem instance4 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor<NetPlayer>, Action<NetPlayer>> onPlayerLeft = instance4.OnPlayerLeft;
			Action<NetPlayer> right4;
			if ((right4 = Main.<>O.<4>__OnPlayerLeave) == null)
			{
				right4 = (Main.<>O.<4>__OnPlayerLeave = new Action<NetPlayer>(Main.OnPlayerLeave));
			}
			instance4.OnPlayerLeft = onPlayerLeft - right4;
			if (Console.instance != null)
			{
				Object.Destroy(Console.instance.gameObject);
			}
			if (NotificationManager.Instance != null)
			{
				Object.Destroy(NotificationManager.Instance.canvas);
				Object.Destroy(NotificationManager.arraylistText);
				Object.Destroy(NotificationManager.notificationText);
				Object.Destroy(NotificationManager.Instance.gameObject);
			}
			if (Main.VRKeyboard != null)
			{
				Object.Destroy(Main.VRKeyboard);
				Main.VRKeyboard = null;
			}
			if (CustomBoardManager.instance.motdTitle != null)
			{
				Object.Destroy(CustomBoardManager.instance.motdTitle);
				CustomBoardManager.instance.motdTitle = null;
			}
			if (CustomBoardManager.instance.motdText != null)
			{
				Object.Destroy(CustomBoardManager.instance.motdText);
				CustomBoardManager.instance.motdText = null;
			}
			if (Main.menuBackground != null)
			{
				Object.Destroy(Main.menuBackground);
				Main.menuBackground = null;
			}
			if (Main.menu != null)
			{
				Object.Destroy(Main.menu);
				Main.menu = null;
			}
			if (Main.reference != null)
			{
				Object.Destroy(Main.reference);
				Main.reference = null;
			}
			if (Main.lKeyReference != null)
			{
				Object.Destroy(Main.lKeyReference);
				Main.lKeyReference = null;
			}
			if (Main.rKeyReference != null)
			{
				Object.Destroy(Main.rKeyReference);
				Main.rKeyReference = null;
			}
			try
			{
				Visuals.ClearLinePool(false);
				Visuals.ClearNameTagPool(false);
			}
			catch
			{
			}
			Main.HasLoaded = false;
			Main.hasLoadedPreferences = false;
			Main.loadPreferencesTime = -1f;
			Main.Lockdown = true;
			PatchHandler.UnpatchAll();
			if (Bootstrapper.Loader)
			{
				Object.Destroy(Bootstrapper.Loader);
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x000A06A0 File Offset: 0x0009E8A0
		public static void InitializeFonts()
		{
			if (Main.AgencyFB == null)
			{
				Main.AgencyFB = AssetUtilities.LoadAsset<TMP_FontAsset>("Agency");
			}
			if (Main.FreeSans == null)
			{
				Main.FreeSans = AssetUtilities.LoadAsset<TMP_FontAsset>("FreeSans");
			}
			if (Main.Candara == null)
			{
				Main.Candara = AssetUtilities.LoadAsset<TMP_FontAsset>("Candara");
			}
			if (Main.ComicSans == null)
			{
				Main.ComicSans = AssetUtilities.LoadAsset<TMP_FontAsset>("ComicSans");
			}
			if (Main.CascadiaMono == null)
			{
				Main.CascadiaMono = AssetUtilities.LoadAsset<TMP_FontAsset>("CascadiaMono");
			}
			if (Main.Anton == null)
			{
				Main.Anton = AssetUtilities.LoadAsset<TMP_FontAsset>("Anton");
			}
			if (Main.Minecraft == null)
			{
				Main.Minecraft = AssetUtilities.LoadAsset<TMP_FontAsset>("Minecraft");
			}
			if (Main.MSGothic == null)
			{
				Main.MSGothic = AssetUtilities.LoadAsset<TMP_FontAsset>("MSGothic");
			}
			if (Main.OpenDyslexic == null)
			{
				Main.OpenDyslexic = AssetUtilities.LoadAsset<TMP_FontAsset>("OpenDyslexic");
			}
			if (Main.SimSun == null)
			{
				Main.SimSun = AssetUtilities.LoadAsset<TMP_FontAsset>("SimSun");
			}
			if (Main.Taiko == null)
			{
				Main.Taiko = AssetUtilities.LoadAsset<TMP_FontAsset>("Taiko");
			}
			if (Main.Terminal == null)
			{
				Main.Terminal = AssetUtilities.LoadAsset<TMP_FontAsset>("Terminal");
			}
			if (Main.Utopium == null)
			{
				Main.Utopium = AssetUtilities.LoadAsset<TMP_FontAsset>("Utopium");
			}
			if (Main.DejaVuSans == null)
			{
				Main.DejaVuSans = AssetUtilities.LoadAsset<TMP_FontAsset>("DejaVuSans");
			}
			TMP_FontAsset[] array = new TMP_FontAsset[]
			{
				Main.AgencyFB,
				Main.FreeSans,
				Main.Candara,
				Main.ComicSans,
				Main.CascadiaMono,
				Main.Anton,
				Main.Minecraft,
				Main.MSGothic,
				Main.OpenDyslexic,
				Main.SimSun,
				Main.Taiko,
				Main.Terminal,
				Main.Utopium,
				Main.DejaVuSans
			};
			for (int i = 0; i < array.Length; i++)
			{
				array[i].fallbackFontAssetTable.Add(Main.LiberationSans);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x000A087E File Offset: 0x0009EA7E
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x000A088B File Offset: 0x0009EA8B
		public static int PageSize
		{
			get
			{
				return Main._pageSize - Main.buttonOffset;
			}
			set
			{
				Main._pageSize = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x000A0894 File Offset: 0x0009EA94
		public static int DisplayedItemCount
		{
			get
			{
				int num = Buttons.buttons[Buttons.CurrentCategoryIndex].Length;
				if (Buttons.CurrentCategoryName == "Favorite Mods")
				{
					num = Main.favorites.Count;
				}
				if (Buttons.CurrentCategoryName == "Enabled Mods")
				{
					List<string> list = new List<string>
					{
						"Exit Enabled Mods"
					};
					for (int i = 0; i < Buttons.buttons.Length; i++)
					{
						ButtonInfo[] array = Buttons.buttons[i];
						string text = Buttons.categoryNames[i];
						bool flag = Main.hideSettings && text.Contains("Settings");
						bool flag2 = Main.hideMacros && text.Contains("Macro");
						if (!flag && !flag2)
						{
							list.AddRange(Enumerable.Select<ButtonInfo, string>(Enumerable.Where<ButtonInfo>(array, (ButtonInfo v) => v.enabled), (ButtonInfo v) => v.buttonText));
						}
					}
					num = list.Count - 1;
				}
				if (Buttons.CurrentCategoryName == "Main")
				{
					foreach (ButtonInfo buttonInfo in Buttons.buttons[Buttons.CurrentCategoryIndex])
					{
						if (Main.skipButtons.Contains(buttonInfo.buttonText))
						{
							num--;
						}
					}
				}
				if (!Main.isSearching)
				{
					return num;
				}
				List<ButtonInfo> list2 = new List<ButtonInfo>();
				if (Main.nonGlobalSearch && Buttons.CurrentCategoryName != "Main")
				{
					foreach (ButtonInfo buttonInfo2 in Buttons.buttons[Buttons.CurrentCategoryIndex])
					{
						try
						{
							List<string> list3 = (buttonInfo2.aliases == null) ? new List<string>() : Enumerable.ToList<string>(buttonInfo2.aliases);
							list3.Add(buttonInfo2.overlapText ?? buttonInfo2.buttonText);
							if (Enumerable.Any<string>(list3, (string buttonText) => buttonText.ClearTags().Replace(" ", "").ToLower().Contains(Main.keyboardInput.Replace(" ", "").ToLower())))
							{
								list2.Add(buttonInfo2);
							}
						}
						catch
						{
						}
					}
				}
				else
				{
					int num2 = 0;
					foreach (ButtonInfo[] array2 in Buttons.buttons)
					{
						foreach (ButtonInfo buttonInfo3 in array2)
						{
							try
							{
								if (((!Buttons.categoryNames[num2].Contains("Admin") && !(Buttons.categoryNames[num2] == "Mod Givers")) || Main.isAdmin) && (!buttonInfo3.detected || Main.allowDetected) && (!(Buttons.CurrentCategoryName == "Main") || !Main.skipButtons.Contains(buttonInfo3.buttonText)))
								{
									if ((buttonInfo3.overlapText ?? buttonInfo3.buttonText).Replace(" ", "").ToLower().Contains(Main.keyboardInput.Replace(" ", "").ToLower()))
									{
										list2.Add(buttonInfo3);
									}
								}
							}
							catch
							{
							}
						}
						num2++;
					}
				}
				return list2.Count;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x000A0BE4 File Offset: 0x0009EDE4
		public static float ButtonDistance
		{
			get
			{
				return 0.8f / (float)(Main.PageSize + Main.buttonOffset);
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x000A0BF8 File Offset: 0x0009EDF8
		public static int LastPage
		{
			get
			{
				return (Main.DisplayedItemCount + Main.PageSize - 1) / Main.PageSize - 1;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x000A0C0F File Offset: 0x0009EE0F
		// (set) Token: 0x06000AFD RID: 2813 RVA: 0x000A0C16 File Offset: 0x0009EE16
		[Obsolete("currentCategoryIndex is obsolete. Use Buttons.CurrentCategoryIndex instead.")]
		public static int currentCategoryIndex
		{
			get
			{
				return Buttons.CurrentCategoryIndex;
			}
			set
			{
				Buttons.CurrentCategoryIndex = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x000A0C1E File Offset: 0x0009EE1E
		// (set) Token: 0x06000AFF RID: 2815 RVA: 0x000A0C25 File Offset: 0x0009EE25
		[Obsolete("currentCategoryName is obsolete. Use Buttons.CurrentCategoryName instead.")]
		public static string currentCategoryName
		{
			get
			{
				return Buttons.CurrentCategoryName;
			}
			set
			{
				Buttons.CurrentCategoryName = value;
			}
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x000A0C38 File Offset: 0x0009EE38
		// Note: this type is marked as 'beforefieldinit'.
		static Main()
		{
			Key[] array = new Key[50];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.F065647C03BC856ECAC162B40D4E6760B4FCED7CE47018ED68AF058FCFE15983).FieldHandle);
			Main.detectedKeys = array;
			Main.prompts = new List<Main.PromptData>();
			Main.gradientUsage = new LinkedList<ValueTuple<Color, Color>>();
			Main.cacheGradients = new Dictionary<ValueTuple<Color, Color>, Texture2D>();
			Main.volumeArchive = new List<float>();
			Main.GunPositionSmoothed = Vector3.zero;
			Main.typePool = new Dictionary<Type, object[]>();
			Main.receiveTypeDelay = new Dictionary<Type, float>();
			Main.objectPool = new Dictionary<string, GameObject>();
			Main.notagsRegex = new Regex("<.*?>", 9);
			Main.richtextGradientGradient = new Gradient();
			Main.playerPing = new Dictionary<VRRig, int>();
			Main.activeFont = Main.LiberationSans;
			Main.activeFontStyle = FontStyles.Normal;
			Main.LiberationSans = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
			Main.rat = "\n     _   _\n    (q\\_/p)\n.-.  |. .|\n   \\ =\\,/=\n    )/ _ \\  |\\\n   (/\\):(/\\  )\\\njgs \\_   _/ |Oo\\\n    `\\\"^\"` `\"`\n";
			Main.IsSteam = true;
			Main.thinMenu = true;
			Main.dropOnRemove = true;
			Main._pageSize = 8;
			Main.pageButtonType = 1;
			Main.pcKeyboardSounds = true;
			Main.buttonClickSound = 8;
			Main.buttonClickVolume = 4;
			Main.buttonOffset = 0;
			Main.menuButtonIndex = 1;
			Main.doButtonsVibrate = true;
			Main.doJoinLeaveVibration = true;
			Main.physicalOpenPosition = Vector3.zero;
			Main.physicalOpenRotation = Quaternion.identity;
			Main.smoothTargetPosition = Vector3.zero;
			Main.smoothTargetRotation = Quaternion.identity;
			Main.smoothMenuPosition = true;
			Main.smoothMenuRotation = true;
			Main.smoothMenuSpeed = 18f;
			Main.joystickSelectedButton = "";
			Main.joystickMenuPositions = new Vector3[]
			{
				new Vector3(0.3f, 0.2f, 1f),
				new Vector3(-0.3f, 0.2f, 1f),
				new Vector3(0.3f, -0.2f, 1f),
				new Vector3(-0.3f, -0.2f, 1f),
				new Vector3(0f, -0.1f, 0.5f),
				new Vector3(0.3f, -0.1f, 1f),
				new Vector3(-0.3f, -0.1f, 1f),
				new Vector3(0f, 0.2f, 1f),
				new Vector3(0f, -0.2f, 1f)
			};
			Main.narratorName = "Default";
			Main.showEnabledModsVR = true;
			Main.incrementalButtons = true;
			Main.rockWatermark = false;
			Main.GunLineQuality = 50;
			Main.customMenuName = "Your Text Here";
			Main.menuName = "<b>SeralythReborn</b> Menu";
			Main.adaptiveButtons = true;
			Main.keyboardInput = "";
			Main.menuScale = 1f;
			Main.notificationScale = 30;
			Main.overlayScale = 30;
			Main.arraylistScale = 20;
			Main.lastClickedName = "";
			Main.Inputs = new Dictionary<string, bool>
			{
				{
					"A",
					false
				},
				{
					"B",
					false
				},
				{
					"X",
					false
				},
				{
					"Y",
					false
				},
				{
					"LG",
					false
				},
				{
					"RG",
					false
				},
				{
					"LT",
					false
				},
				{
					"RT",
					false
				},
				{
					"LJ",
					false
				},
				{
					"RJ",
					false
				}
			};
			Main.leftJoystick = Vector2.zero;
			Main.rightJoystick = Vector2.zero;
			Main.ToggleBindings = true;
			Main.BindInput = "";
			Main.ModBindings = new Dictionary<string, List<string>>
			{
				{
					"A",
					new List<string>()
				},
				{
					"B",
					new List<string>()
				},
				{
					"X",
					new List<string>()
				},
				{
					"Y",
					new List<string>()
				},
				{
					"LG",
					new List<string>()
				},
				{
					"RG",
					new List<string>()
				},
				{
					"LT",
					new List<string>()
				},
				{
					"RT",
					new List<string>()
				},
				{
					"LJ",
					new List<string>()
				},
				{
					"RJ",
					new List<string>()
				}
			};
			Main.BindStates = new Dictionary<string, bool>
			{
				{
					"A",
					false
				},
				{
					"B",
					false
				},
				{
					"X",
					false
				},
				{
					"Y",
					false
				},
				{
					"LG",
					false
				},
				{
					"RG",
					false
				},
				{
					"LT",
					false
				},
				{
					"RT",
					false
				},
				{
					"LJ",
					false
				},
				{
					"RJ",
					false
				}
			};
			Main.quickActions = new List<string>();
			Main.potatoTime = new float?(0f);
			Main.adminTime = new float?(0f);
			Main.lastDeltaTime = 1f;
			Main.Watches = new List<Main.WatchInfo>();
			Main.favorites = new List<string>
			{
				"Exit Favorite Mods"
			};
			Main.skipButtons = new List<string>();
			Main.serverLink = "https://discord.gg/zCxYxYV4rT";
			Main.arrowTypes = new string[][]
			{
				new string[]
				{
					"<",
					">"
				},
				new string[]
				{
					"←",
					"→"
				},
				new string[]
				{
					"    <sprite name=\"Left1\">",
					"    <sprite name=\"Right1\">"
				},
				new string[]
				{
					"◄",
					"►"
				},
				new string[]
				{
					"    <sprite name=\"Left2\">",
					"    <sprite name=\"Right2\">"
				},
				new string[]
				{
					"‹",
					"›"
				},
				new string[]
				{
					"«",
					"»"
				},
				new string[]
				{
					"    <sprite name=\"Left3\">",
					"    <sprite name=\"Right3\">"
				},
				new string[]
				{
					"-",
					"+"
				},
				new string[]
				{
					"",
					""
				},
				new string[]
				{
					"v",
					"ʌ"
				},
				new string[]
				{
					"v\nv\nv\nv\nv\nv",
					"ʌ\nʌ\nʌ\nʌ\nʌ\nʌ"
				}
			};
			Main.themeType = 0;
			Main.backgroundColor = new ExtGradient
			{
				colors = ExtGradient.GetSolidGradient(new Color32(118, 6, 252, 128))
			};
			Main.menuBackgroundColor = new ExtGradient
			{
				colors = ExtGradient.GetSolidGradient(new Color32(22, 22, 22, 128))
			};
			Main.buttonColors = new ExtGradient[]
			{
				new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(118, 6, 252, byte.MaxValue))
				},
				new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(88, 6, 186, byte.MaxValue))
				}
			};
			Main.textColors = new ExtGradient[]
			{
				new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.white)
				},
				new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.white)
				},
				new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.white)
				}
			};
			Main.pointerOffset = new Vector3(0f, -0.1f, 0f);
			Main.timeMenuStarted = -1f;
			Main.autoSaveDelay = Time.time + 60f;
			Main.notificationDecayTime = 1000;
			Main.ShootStrength = 19.44f;
			Main.inputTextColor = "green";
			Main.facts = new string[]
			{
				"The honeybee is the only insect that produces food eaten by humans.",
				"Bananas are berries, but strawberries aren't.",
				"The Eiffel Tower can be 15 cm taller during the summer due to thermal expansion.",
				"A group of flamingos is called a 'flamboyance.'",
				"The shortest war in history was between Britain and Zanzibar on August 27, 1896 – Zanzibar surrendered after 38 minutes.",
				"Cows have best friends and can become stressed when they are separated.",
				"The first computer programmer was a woman named Ada Lovelace.",
				"A 'jiffy' is an actual unit of time, equivalent to 1/100th of a second.",
				"Octopuses have three hearts and blue blood.",
				"The world's largest desert is Antarctica.",
				"Honey never spoils. Archaeologists have found pots of honey in ancient Egyptian tombs that are over 3,000 years old and still perfectly edible.",
				"The smell of freshly-cut grass is actually a plant distress call.",
				"The average person spends six months of their life waiting for red lights to turn green.",
				"A group of owls is called a parliament.",
				"The longest word in the English language without a vowel is 'rhythms.'",
				"The Great Wall of China is not visible from the moon without aid.",
				"Venus rotates so slowly on its axis that a day on Venus (one full rotation) is longer than a year on Venus (orbit around the sun).",
				"The world's largest recorded snowflake was 15 inches wide.",
				"There are more possible iterations of a game of chess than there are atoms in the known universe.",
				"A newborn kangaroo is the size of a lima bean and is unable to hop until it's about 8 months old.",
				"The longest hiccuping spree lasted for 68 years!",
				"A single cloud can weigh more than 1 million pounds.",
				"Honeybees can recognize human faces.",
				"Cats have five toes on their front paws but only four on their back paws.",
				"The inventor of the frisbee was turned into a frisbee. Walter Morrison, the inventor, was cremated, and his ashes were turned into a frisbee after he passed away.",
				"Penguins give each other pebbles as a way of proposing.",
				"You need oxygen to live.",
				"You need to be nourished to live.",
				"The letter \"A\" is at the beginning of the alphabet. The letter \"T\" is at the beginning of both of these sentences. Why are you looking there? You're wasting your time. You're wasting even MORE time reading this. Ok bye. STOP READING!!!"
			};
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x000A14F0 File Offset: 0x0009F6F0
		[CompilerGenerated]
		internal static bool <Prefix>g__GetLeftInput|1_0(int i)
		{
			bool result;
			switch (i)
			{
			case 0:
				result = Main.leftPrimary;
				break;
			case 1:
				result = Main.leftSecondary;
				break;
			case 2:
				result = Main.leftGrab;
				break;
			case 3:
				result = (Main.leftTrigger > 0.5f);
				break;
			case 4:
				result = Main.leftJoystickClick;
				break;
			default:
				result = false;
				break;
			}
			return result;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x000A154C File Offset: 0x0009F74C
		[CompilerGenerated]
		internal static bool <Prefix>g__GetRightInput|1_1(int i)
		{
			bool result;
			switch (i)
			{
			case 0:
				result = Main.rightPrimary;
				break;
			case 1:
				result = Main.rightSecondary;
				break;
			case 2:
				result = Main.rightGrab;
				break;
			case 3:
				result = (Main.rightTrigger > 0.5f);
				break;
			case 4:
				result = Main.rightJoystickClick;
				break;
			default:
				result = false;
				break;
			}
			return result;
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x000A15A7 File Offset: 0x0009F7A7
		[CompilerGenerated]
		internal static bool <Prefix>g__IsBangingPosition|1_10(Vector3 position)
		{
			return GorillaTagger.Instance.bodyCollider.ClosestPoint(position).Distance(position) <= 0.1f;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x000A15C9 File Offset: 0x0009F7C9
		[CompilerGenerated]
		internal static void <get_ButtonSpriteSheet>g__AddSprite|14_0(string name, Texture2D tex, ref Main.<>c__DisplayClass14_0 A_2)
		{
			A_2.spriteDataList.Add(new ValueTuple<string, int>(name, A_2.textureList.Count));
			A_2.textureList.Add(tex);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x000A15F4 File Offset: 0x0009F7F4
		[CompilerGenerated]
		internal static GameObject <RoundObject>g__CreatePrimitive|44_0(PrimitiveType type, Transform parent, bool rendererEnabled)
		{
			GameObject gameObject = GameObject.CreatePrimitive(type);
			gameObject.GetComponent<Renderer>().enabled = rendererEnabled;
			Collider component = gameObject.GetComponent<Collider>();
			if (component != null)
			{
				Object.Destroy(component);
			}
			gameObject.transform.SetParent(parent, false);
			return gameObject;
		}

		// Token: 0x040004B2 RID: 1202
		private static readonly List<string> postActions = new List<string>();

		// Token: 0x040004B3 RID: 1203
		public static List<Key> lastPressedKeys = new List<Key>();

		// Token: 0x040004B4 RID: 1204
		public static readonly Dictionary<Key, ValueTuple<float, float>> keyPressedTimes = new Dictionary<Key, ValueTuple<float, float>>();

		// Token: 0x040004B5 RID: 1205
		public static readonly Key[] detectedKeys;

		// Token: 0x040004B6 RID: 1206
		private static TMP_SpriteAsset buttonSpriteSheet;

		// Token: 0x040004B7 RID: 1207
		private static Vector3? recenterPosition;

		// Token: 0x040004B8 RID: 1208
		private static Quaternion? recenterRotation;

		// Token: 0x040004B9 RID: 1209
		private static int menuOpenCount;

		// Token: 0x040004BC RID: 1212
		public static List<Main.PromptData> prompts;

		// Token: 0x040004BD RID: 1213
		public static Material promptMaterial;

		// Token: 0x040004BE RID: 1214
		private static string versionArchive;

		// Token: 0x040004BF RID: 1215
		private const int MaxGradientCacheSize = 64;

		// Token: 0x040004C0 RID: 1216
		private static readonly LinkedList<ValueTuple<Color, Color>> gradientUsage;

		// Token: 0x040004C1 RID: 1217
		public static readonly Dictionary<ValueTuple<Color, Color>, Texture2D> cacheGradients;

		// Token: 0x040004C2 RID: 1218
		private static readonly List<float> volumeArchive;

		// Token: 0x040004C3 RID: 1219
		private static Vector3 GunPositionSmoothed;

		// Token: 0x040004C4 RID: 1220
		public static GameObject GunPointer;

		// Token: 0x040004C5 RID: 1221
		private static LineRenderer GunLine;

		// Token: 0x040004C6 RID: 1222
		private static VRRig _giveGunTarget;

		// Token: 0x040004C7 RID: 1223
		public static bool isAdmin;

		// Token: 0x040004C8 RID: 1224
		public static Dictionary<string, SnowballThrowable> snowballDict;

		// Token: 0x040004C9 RID: 1225
		private static bool allSnowballsInitialized;

		// Token: 0x040004CA RID: 1226
		public static readonly Dictionary<Type, object[]> typePool;

		// Token: 0x040004CB RID: 1227
		private static readonly Dictionary<Type, float> receiveTypeDelay;

		// Token: 0x040004CC RID: 1228
		private static float randomIndex;

		// Token: 0x040004CD RID: 1229
		private static float randomDecayTime;

		// Token: 0x040004CE RID: 1230
		private static readonly Dictionary<string, GameObject> objectPool;

		// Token: 0x040004CF RID: 1231
		public static GameObject audioManager;

		// Token: 0x040004D0 RID: 1232
		public static GameObject handAudioManager;

		// Token: 0x040004D1 RID: 1233
		private static Coroutine translationCoroutine;

		// Token: 0x040004D2 RID: 1234
		private static readonly Regex notagsRegex;

		// Token: 0x040004D3 RID: 1235
		public static bool vibrantColors;

		// Token: 0x040004D4 RID: 1236
		private static Gradient richtextGradientGradient;

		// Token: 0x040004D5 RID: 1237
		public static bool inRoomStatus;

		// Token: 0x040004D6 RID: 1238
		public static string lastRoom;

		// Token: 0x040004D7 RID: 1239
		public static Vector3 ServerSyncPos;

		// Token: 0x040004D8 RID: 1240
		public static Vector3 ServerSyncLeftHandPos;

		// Token: 0x040004D9 RID: 1241
		public static Vector3 ServerSyncRightHandPos;

		// Token: 0x040004DA RID: 1242
		public static Vector3 ServerPos;

		// Token: 0x040004DB RID: 1243
		public static Vector3 ServerLeftHandPos;

		// Token: 0x040004DC RID: 1244
		public static Vector3 ServerRightHandPos;

		// Token: 0x040004DD RID: 1245
		public static readonly Dictionary<VRRig, int> playerPing;

		// Token: 0x040004DE RID: 1246
		private static int? noInvisLayerMask;

		// Token: 0x040004DF RID: 1247
		public static TMP_FontAsset activeFont;

		// Token: 0x040004E0 RID: 1248
		public static FontStyles activeFontStyle;

		// Token: 0x040004E1 RID: 1249
		public static TMP_FontAsset AgencyFB;

		// Token: 0x040004E2 RID: 1250
		public static TMP_FontAsset FreeSans;

		// Token: 0x040004E3 RID: 1251
		public static TMP_FontAsset Candara;

		// Token: 0x040004E4 RID: 1252
		public static TMP_FontAsset ComicSans;

		// Token: 0x040004E5 RID: 1253
		public static TMP_FontAsset CascadiaMono;

		// Token: 0x040004E6 RID: 1254
		public static TMP_FontAsset Anton;

		// Token: 0x040004E7 RID: 1255
		public static TMP_FontAsset Minecraft;

		// Token: 0x040004E8 RID: 1256
		public static TMP_FontAsset MSGothic;

		// Token: 0x040004E9 RID: 1257
		public static TMP_FontAsset OpenDyslexic;

		// Token: 0x040004EA RID: 1258
		public static TMP_FontAsset SimSun;

		// Token: 0x040004EB RID: 1259
		public static TMP_FontAsset Taiko;

		// Token: 0x040004EC RID: 1260
		public static TMP_FontAsset Terminal;

		// Token: 0x040004ED RID: 1261
		public static TMP_FontAsset Utopium;

		// Token: 0x040004EE RID: 1262
		public static TMP_FontAsset DejaVuSans;

		// Token: 0x040004EF RID: 1263
		public static TMP_FontAsset LiberationSans;

		// Token: 0x040004F0 RID: 1264
		public static string rat;

		// Token: 0x040004F1 RID: 1265
		public static bool isOnPC;

		// Token: 0x040004F2 RID: 1266
		public static bool IsSteam;

		// Token: 0x040004F3 RID: 1267
		public static bool Lockdown;

		// Token: 0x040004F4 RID: 1268
		public static bool HasLoaded;

		// Token: 0x040004F5 RID: 1269
		public static bool hasLoadedPreferences;

		// Token: 0x040004F6 RID: 1270
		public static bool allowDetected;

		// Token: 0x040004F7 RID: 1271
		public static float loadPreferencesTime;

		// Token: 0x040004F8 RID: 1272
		public static float playTime;

		// Token: 0x040004F9 RID: 1273
		public static int frameCount;

		// Token: 0x040004FA RID: 1274
		public static float badAppleTime;

		// Token: 0x040004FB RID: 1275
		public static bool thinMenu;

		// Token: 0x040004FC RID: 1276
		public static bool longmenu;

		// Token: 0x040004FD RID: 1277
		public static bool hidetitle;

		// Token: 0x040004FE RID: 1278
		public static bool disorganized;

		// Token: 0x040004FF RID: 1279
		public static bool flipMenu;

		// Token: 0x04000500 RID: 1280
		public static bool shinyMenu;

		// Token: 0x04000501 RID: 1281
		public static bool transparentMenu;

		// Token: 0x04000502 RID: 1282
		public static bool crystallizeMenu;

		// Token: 0x04000503 RID: 1283
		public static bool zeroGravityMenu;

		// Token: 0x04000504 RID: 1284
		public static bool menuCollisions;

		// Token: 0x04000505 RID: 1285
		public static bool dropOnRemove;

		// Token: 0x04000506 RID: 1286
		public static bool shouldOutline;

		// Token: 0x04000507 RID: 1287
		public static bool outlineText;

		// Token: 0x04000508 RID: 1288
		public static bool underlineText;

		// Token: 0x04000509 RID: 1289
		public static bool strikethroughText;

		// Token: 0x0400050A RID: 1290
		public static bool smallCapsText;

		// Token: 0x0400050B RID: 1291
		public static bool innerOutline;

		// Token: 0x0400050C RID: 1292
		public static bool smoothLines;

		// Token: 0x0400050D RID: 1293
		public static bool shouldRound;

		// Token: 0x0400050E RID: 1294
		public static bool isMouseDown;

		// Token: 0x0400050F RID: 1295
		public static bool openedwithright;

		// Token: 0x04000510 RID: 1296
		public static bool oneHand;

		// Token: 0x04000511 RID: 1297
		public static bool clickGUI;

		// Token: 0x04000512 RID: 1298
		public static int _pageSize;

		// Token: 0x04000513 RID: 1299
		public static int pageOffset;

		// Token: 0x04000514 RID: 1300
		public static int pageNumber;

		// Token: 0x04000515 RID: 1301
		public static bool pageScrolling;

		// Token: 0x04000516 RID: 1302
		public static bool noPageNumber;

		// Token: 0x04000517 RID: 1303
		public static bool disablePageButtons;

		// Token: 0x04000518 RID: 1304
		public static bool swapButtonColors;

		// Token: 0x04000519 RID: 1305
		public static int pageButtonType;

		// Token: 0x0400051A RID: 1306
		public static float pageButtonChangeDelay;

		// Token: 0x0400051B RID: 1307
		public static bool pcKeyboardSounds;

		// Token: 0x0400051C RID: 1308
		public static int buttonClickSound;

		// Token: 0x0400051D RID: 1309
		public static int buttonClickVolume;

		// Token: 0x0400051E RID: 1310
		public static int buttonOffset;

		// Token: 0x0400051F RID: 1311
		public static int menuButtonIndex;

		// Token: 0x04000520 RID: 1312
		public static bool toggleButton;

		// Token: 0x04000521 RID: 1313
		public static bool toggleButtonHeld;

		// Token: 0x04000522 RID: 1314
		public static bool toggleButtonActive;

		// Token: 0x04000523 RID: 1315
		public static bool keyboardWithToggleButton;

		// Token: 0x04000524 RID: 1316
		public static int characterDistance;

		// Token: 0x04000525 RID: 1317
		public static bool doButtonsVibrate;

		// Token: 0x04000526 RID: 1318
		public static bool doJoinLeaveVibration;

		// Token: 0x04000527 RID: 1319
		public static bool serversidedButtonSounds;

		// Token: 0x04000528 RID: 1320
		public static bool joystickMenu;

		// Token: 0x04000529 RID: 1321
		public static bool joystickMenuSearching;

		// Token: 0x0400052A RID: 1322
		public static bool physicalMenu;

		// Token: 0x0400052B RID: 1323
		public static bool barkMenu;

		// Token: 0x0400052C RID: 1324
		private static bool barkMenuOpen;

		// Token: 0x0400052D RID: 1325
		private static bool? barkMenuGrabbed;

		// Token: 0x0400052E RID: 1326
		private static float barkBangDelay;

		// Token: 0x0400052F RID: 1327
		private static int barkBangCount;

		// Token: 0x04000530 RID: 1328
		private static bool previousBarkBangState;

		// Token: 0x04000531 RID: 1329
		public static Vector3 physicalOpenPosition;

		// Token: 0x04000532 RID: 1330
		public static Quaternion physicalOpenRotation;

		// Token: 0x04000533 RID: 1331
		public static Vector3 smoothTargetPosition;

		// Token: 0x04000534 RID: 1332
		public static Quaternion smoothTargetRotation;

		// Token: 0x04000535 RID: 1333
		public static bool joystickOpen;

		// Token: 0x04000536 RID: 1334
		public static bool smoothMenuPosition;

		// Token: 0x04000537 RID: 1335
		public static bool smoothMenuRotation;

		// Token: 0x04000538 RID: 1336
		public static float smoothMenuSpeed;

		// Token: 0x04000539 RID: 1337
		private static bool smoothMenuInitialized;

		// Token: 0x0400053A RID: 1338
		public static int joystickButtonSelected;

		// Token: 0x0400053B RID: 1339
		public static string joystickSelectedButton;

		// Token: 0x0400053C RID: 1340
		public static float joystickDelay;

		// Token: 0x0400053D RID: 1341
		public static float scrollDelay;

		// Token: 0x0400053E RID: 1342
		public static int joystickMenuPosition;

		// Token: 0x0400053F RID: 1343
		public static Vector3[] joystickMenuPositions;

		// Token: 0x04000540 RID: 1344
		public static bool rightHand;

		// Token: 0x04000541 RID: 1345
		public static bool isRightHand;

		// Token: 0x04000542 RID: 1346
		public static bool bothHands;

		// Token: 0x04000543 RID: 1347
		public static bool wristMenu;

		// Token: 0x04000544 RID: 1348
		public static bool explodeMenu;

		// Token: 0x04000545 RID: 1349
		public static bool watchMenu;

		// Token: 0x04000546 RID: 1350
		public static bool watchUsed;

		// Token: 0x04000547 RID: 1351
		public static float watchTimer;

		// Token: 0x04000548 RID: 1352
		public static bool wristOpen;

		// Token: 0x04000549 RID: 1353
		public static float wristMenuDelay;

		// Token: 0x0400054A RID: 1354
		public static bool stackNotifications;

		// Token: 0x0400054B RID: 1355
		public static bool hideBrackets;

		// Token: 0x0400054C RID: 1356
		public static bool disableNotifications;

		// Token: 0x0400054D RID: 1357
		public static bool disableMasterClientNotifications;

		// Token: 0x0400054E RID: 1358
		public static bool disableRoomNotifications;

		// Token: 0x0400054F RID: 1359
		public static bool disablePlayerNotifications;

		// Token: 0x04000550 RID: 1360
		public static bool clearNotificationsOnDisconnect;

		// Token: 0x04000551 RID: 1361
		public static string narratorName;

		// Token: 0x04000552 RID: 1362
		public static int narratorIndex;

		// Token: 0x04000553 RID: 1363
		public static bool showEnabledModsVR;

		// Token: 0x04000554 RID: 1364
		public static bool advancedArraylist;

		// Token: 0x04000555 RID: 1365
		public static bool flipArraylist;

		// Token: 0x04000556 RID: 1366
		public static bool hideSettings;

		// Token: 0x04000557 RID: 1367
		public static bool hideMacros;

		// Token: 0x04000558 RID: 1368
		public static bool hideTextOnCamera;

		// Token: 0x04000559 RID: 1369
		public static bool hidePointer;

		// Token: 0x0400055A RID: 1370
		public static bool incrementalButtons;

		// Token: 0x0400055B RID: 1371
		public static bool incrementalBoost;

		// Token: 0x0400055C RID: 1372
		public static bool disableDisconnectButton;

		// Token: 0x0400055D RID: 1373
		public static bool disableFpsCounter;

		// Token: 0x0400055E RID: 1374
		public static bool disableSearchButton;

		// Token: 0x0400055F RID: 1375
		public static bool disableReturnButton;

		// Token: 0x04000560 RID: 1376
		public static bool enableDebugButton;

		// Token: 0x04000561 RID: 1377
		public static bool ghostException;

		// Token: 0x04000562 RID: 1378
		public static bool disableGhostview;

		// Token: 0x04000563 RID: 1379
		public static bool legacyGhostview;

		// Token: 0x04000564 RID: 1380
		public static bool checkMode;

		// Token: 0x04000565 RID: 1381
		public static bool lastChecker;

		// Token: 0x04000566 RID: 1382
		public static bool rockWatermark;

		// Token: 0x04000567 RID: 1383
		public static bool disableWatermark;

		// Token: 0x04000568 RID: 1384
		public static string CosmeticsOwned;

		// Token: 0x04000569 RID: 1385
		public static Vector3 MidPosition;

		// Token: 0x0400056A RID: 1386
		public static Vector3 MidVelocity;

		// Token: 0x0400056B RID: 1387
		public static bool SmoothGunPointer;

		// Token: 0x0400056C RID: 1388
		public static bool smallGunPointer;

		// Token: 0x0400056D RID: 1389
		public static bool disableGunPointer;

		// Token: 0x0400056E RID: 1390
		public static bool disableGunLine;

		// Token: 0x0400056F RID: 1391
		public static bool SwapGunHand;

		// Token: 0x04000570 RID: 1392
		public static bool GriplessGuns;

		// Token: 0x04000571 RID: 1393
		public static bool TriggerlessGuns;

		// Token: 0x04000572 RID: 1394
		public static bool HardGunLocks;

		// Token: 0x04000573 RID: 1395
		public static bool GunSounds;

		// Token: 0x04000574 RID: 1396
		public static bool GunVibrations;

		// Token: 0x04000575 RID: 1397
		public static bool GunParticles;

		// Token: 0x04000576 RID: 1398
		public static int gunVariation;

		// Token: 0x04000577 RID: 1399
		public static int GunDirection;

		// Token: 0x04000578 RID: 1400
		public static int GunLineQuality;

		// Token: 0x04000579 RID: 1401
		public static bool GunSpawned;

		// Token: 0x0400057A RID: 1402
		public static bool gunLocked;

		// Token: 0x0400057B RID: 1403
		public static VRRig lockTarget;

		// Token: 0x0400057C RID: 1404
		public static bool lastGunSpawned;

		// Token: 0x0400057D RID: 1405
		public static bool lastGunTrigger;

		// Token: 0x0400057E RID: 1406
		public static bool lastGunSpawnedVibration;

		// Token: 0x0400057F RID: 1407
		public static int fontCycle;

		// Token: 0x04000580 RID: 1408
		public static bool NoAutoSizeText;

		// Token: 0x04000581 RID: 1409
		public static bool doCustomName;

		// Token: 0x04000582 RID: 1410
		public static string customMenuName;

		// Token: 0x04000583 RID: 1411
		public static readonly string menuName;

		// Token: 0x04000584 RID: 1412
		public static bool doCustomMenuBackground;

		// Token: 0x04000585 RID: 1413
		public static bool menuTrail;

		// Token: 0x04000586 RID: 1414
		public static bool adaptiveButtons;

		// Token: 0x04000587 RID: 1415
		public static int pcbg;

		// Token: 0x04000588 RID: 1416
		public static bool isSearching;

		// Token: 0x04000589 RID: 1417
		public static bool nonGlobalSearch;

		// Token: 0x0400058A RID: 1418
		public static bool isKeyboardPc;

		// Token: 0x0400058B RID: 1419
		public static bool inTextInput;

		// Token: 0x0400058C RID: 1420
		public static string keyboardInput;

		// Token: 0x0400058D RID: 1421
		public static int? fullModAmount;

		// Token: 0x0400058E RID: 1422
		public static int amountPartying;

		// Token: 0x0400058F RID: 1423
		public static bool waitForPlayerJoin;

		// Token: 0x04000590 RID: 1424
		public static bool scaleWithPlayer;

		// Token: 0x04000591 RID: 1425
		public static float menuScale;

		// Token: 0x04000592 RID: 1426
		public static int notificationScale;

		// Token: 0x04000593 RID: 1427
		public static int overlayScale;

		// Token: 0x04000594 RID: 1428
		public static int arraylistScale;

		// Token: 0x04000595 RID: 1429
		public static bool dynamicSounds;

		// Token: 0x04000596 RID: 1430
		public static bool exclusivePageSounds;

		// Token: 0x04000597 RID: 1431
		public static bool dynamicAnimations;

		// Token: 0x04000598 RID: 1432
		public static bool slowDynamicAnimations;

		// Token: 0x04000599 RID: 1433
		public static bool dynamicGradients;

		// Token: 0x0400059A RID: 1434
		public static bool horizontalGradients;

		// Token: 0x0400059B RID: 1435
		public static bool scrollingGradients;

		// Token: 0x0400059C RID: 1436
		public static bool particleSpawnEffect;

		// Token: 0x0400059D RID: 1437
		public static bool animatedTitle;

		// Token: 0x0400059E RID: 1438
		public static bool gradientTitle;

		// Token: 0x0400059F RID: 1439
		public static string lastClickedName;

		// Token: 0x040005A0 RID: 1440
		public static bool isMenuButtonHeld;

		// Token: 0x040005A1 RID: 1441
		public static bool shouldBePC;

		// Token: 0x040005A2 RID: 1442
		public static bool leftPrimary;

		// Token: 0x040005A3 RID: 1443
		public static bool leftSecondary;

		// Token: 0x040005A4 RID: 1444
		public static bool rightPrimary;

		// Token: 0x040005A5 RID: 1445
		public static bool rightSecondary;

		// Token: 0x040005A6 RID: 1446
		public static bool leftGrab;

		// Token: 0x040005A7 RID: 1447
		public static bool rightGrab;

		// Token: 0x040005A8 RID: 1448
		public static float leftTrigger;

		// Token: 0x040005A9 RID: 1449
		public static float rightTrigger;

		// Token: 0x040005AA RID: 1450
		public static bool leftTriggerPressed;

		// Token: 0x040005AB RID: 1451
		public static bool rightTriggerPressed;

		// Token: 0x040005AC RID: 1452
		private static readonly Dictionary<string, bool> Inputs;

		// Token: 0x040005AD RID: 1453
		public static Vector2 leftJoystick;

		// Token: 0x040005AE RID: 1454
		public static Vector2 rightJoystick;

		// Token: 0x040005AF RID: 1455
		public static bool leftJoystickClick;

		// Token: 0x040005B0 RID: 1456
		public static bool rightJoystickClick;

		// Token: 0x040005B1 RID: 1457
		public static bool ToggleBindings;

		// Token: 0x040005B2 RID: 1458
		public static bool OverwriteKeybinds;

		// Token: 0x040005B3 RID: 1459
		public static bool IsBinding;

		// Token: 0x040005B4 RID: 1460
		public static string BindInput;

		// Token: 0x040005B5 RID: 1461
		public static bool IsRebinding;

		// Token: 0x040005B6 RID: 1462
		public static readonly Dictionary<string, List<string>> ModBindings;

		// Token: 0x040005B7 RID: 1463
		public static readonly Dictionary<string, bool> BindStates;

		// Token: 0x040005B8 RID: 1464
		public static readonly List<string> quickActions;

		// Token: 0x040005B9 RID: 1465
		public static Camera TPC;

		// Token: 0x040005BA RID: 1466
		public static GameObject menu;

		// Token: 0x040005BB RID: 1467
		public static GameObject menuBackground;

		// Token: 0x040005BC RID: 1468
		public static GameObject pcBackground;

		// Token: 0x040005BD RID: 1469
		public static GameObject reference;

		// Token: 0x040005BE RID: 1470
		public static VideoPlayer videoPlayer;

		// Token: 0x040005BF RID: 1471
		public static VideoPlayer promptVideoPlayer;

		// Token: 0x040005C0 RID: 1472
		public static SphereCollider buttonCollider;

		// Token: 0x040005C1 RID: 1473
		public static GameObject canvasObj;

		// Token: 0x040005C2 RID: 1474
		public static TextMeshPro fpsCount;

		// Token: 0x040005C3 RID: 1475
		public static Image watermarkImage;

		// Token: 0x040005C4 RID: 1476
		private static float fpsAvgTime;

		// Token: 0x040005C5 RID: 1477
		private static float fpsAverageNumber;

		// Token: 0x040005C6 RID: 1478
		private static float? potatoTime;

		// Token: 0x040005C7 RID: 1479
		private static float? adminTime;

		// Token: 0x040005C8 RID: 1480
		public static bool fpsCountTimed;

		// Token: 0x040005C9 RID: 1481
		public static bool fpsCountAverage;

		// Token: 0x040005CA RID: 1482
		public static bool ftCount;

		// Token: 0x040005CB RID: 1483
		public static bool acceptedDonations;

		// Token: 0x040005CC RID: 1484
		public static float lastDeltaTime;

		// Token: 0x040005CD RID: 1485
		public static TextMeshPro keyboardInputObject;

		// Token: 0x040005CE RID: 1486
		public static TextMeshPro title;

		// Token: 0x040005CF RID: 1487
		public static VRRig GhostRig;

		// Token: 0x040005D0 RID: 1488
		public static GameObject legacyGhostViewLeft;

		// Token: 0x040005D1 RID: 1489
		public static GameObject legacyGhostViewRight;

		// Token: 0x040005D2 RID: 1490
		public static Material GhostMaterial;

		// Token: 0x040005D3 RID: 1491
		public static Material CrystalMaterial;

		// Token: 0x040005D4 RID: 1492
		public static Material searchMat;

		// Token: 0x040005D5 RID: 1493
		public static Material updateMat;

		// Token: 0x040005D6 RID: 1494
		public static Material promptMat;

		// Token: 0x040005D7 RID: 1495
		public static Material watermarkMat;

		// Token: 0x040005D8 RID: 1496
		public static Material returnMat;

		// Token: 0x040005D9 RID: 1497
		public static Material debugMat;

		// Token: 0x040005DA RID: 1498
		public static Material donateMat;

		// Token: 0x040005DB RID: 1499
		public static GameObject lKeyReference;

		// Token: 0x040005DC RID: 1500
		public static SphereCollider lKeyCollider;

		// Token: 0x040005DD RID: 1501
		public static GameObject rKeyReference;

		// Token: 0x040005DE RID: 1502
		public static SphereCollider rKeyCollider;

		// Token: 0x040005DF RID: 1503
		public static GameObject VRKeyboard;

		// Token: 0x040005E0 RID: 1504
		public static GameObject menuSpawnPosition;

		// Token: 0x040005E1 RID: 1505
		public static GameObject TryOnRoom;

		// Token: 0x040005E2 RID: 1506
		public static List<Main.WatchInfo> Watches;

		// Token: 0x040005E3 RID: 1507
		public static Material watchIndicatorMat;

		// Token: 0x040005E4 RID: 1508
		public static int watchMenuIndex;

		// Token: 0x040005E5 RID: 1509
		public static Material glass;

		// Token: 0x040005E6 RID: 1510
		public static Material cannabisMat;

		// Token: 0x040005E7 RID: 1511
		public static Texture2D cann;

		// Token: 0x040005E8 RID: 1512
		public static Texture2D pride;

		// Token: 0x040005E9 RID: 1513
		public static Texture2D trans;

		// Token: 0x040005EA RID: 1514
		public static Texture2D gay;

		// Token: 0x040005EB RID: 1515
		public static Texture2D searchIcon;

		// Token: 0x040005EC RID: 1516
		public static Texture2D returnIcon;

		// Token: 0x040005ED RID: 1517
		public static Texture2D debugIcon;

		// Token: 0x040005EE RID: 1518
		public static Texture2D donateIcon;

		// Token: 0x040005EF RID: 1519
		public static Texture2D updateIcon;

		// Token: 0x040005F0 RID: 1520
		public static Texture2D fixTexture;

		// Token: 0x040005F1 RID: 1521
		public static Texture2D customMenuBackgroundImage;

		// Token: 0x040005F2 RID: 1522
		public static Texture2D customWatermark;

		// Token: 0x040005F3 RID: 1523
		public static readonly List<string> favorites;

		// Token: 0x040005F4 RID: 1524
		public static readonly List<string> skipButtons;

		// Token: 0x040005F5 RID: 1525
		public static bool translate;

		// Token: 0x040005F6 RID: 1526
		public static string serverLink;

		// Token: 0x040005F7 RID: 1527
		public static int arrowType;

		// Token: 0x040005F8 RID: 1528
		public static readonly string[][] arrowTypes;

		// Token: 0x040005F9 RID: 1529
		public static int themeType;

		// Token: 0x040005FA RID: 1530
		public static bool slowFadeColors;

		// Token: 0x040005FB RID: 1531
		public static ExtGradient backgroundColor;

		// Token: 0x040005FC RID: 1532
		public static ExtGradient menuBackgroundColor;

		// Token: 0x040005FD RID: 1533
		public static ExtGradient[] buttonColors;

		// Token: 0x040005FE RID: 1534
		public static ExtGradient[] textColors;

		// Token: 0x040005FF RID: 1535
		public static Vector3 closePosition;

		// Token: 0x04000600 RID: 1536
		public static Vector3 pointerOffset;

		// Token: 0x04000601 RID: 1537
		public static int pointerIndex;

		// Token: 0x04000602 RID: 1538
		public static string partyLastCode;

		// Token: 0x04000603 RID: 1539
		public static float partyTime;

		// Token: 0x04000604 RID: 1540
		public static bool partyKickReconnecting;

		// Token: 0x04000605 RID: 1541
		public static float timeMenuStarted;

		// Token: 0x04000606 RID: 1542
		public static float buttonCooldown;

		// Token: 0x04000607 RID: 1543
		public static float autoSaveDelay;

		// Token: 0x04000608 RID: 1544
		public static bool backupPreferences;

		// Token: 0x04000609 RID: 1545
		public static int preferenceBackupCount;

		// Token: 0x0400060A RID: 1546
		public static int notificationDecayTime;

		// Token: 0x0400060B RID: 1547
		public static float ShootStrength;

		// Token: 0x0400060C RID: 1548
		public static bool shift;

		// Token: 0x0400060D RID: 1549
		public static bool lockShift;

		// Token: 0x0400060E RID: 1550
		public static bool lowercaseMode;

		// Token: 0x0400060F RID: 1551
		public static bool uppercaseMode;

		// Token: 0x04000610 RID: 1552
		public static bool redactText;

		// Token: 0x04000611 RID: 1553
		public static string inputTextColor;

		// Token: 0x04000612 RID: 1554
		public static bool toggleDebugEchoMode;

		// Token: 0x04000613 RID: 1555
		public static bool disableFavoritingKeybind;

		// Token: 0x04000614 RID: 1556
		public static bool annoyingMode;

		// Token: 0x04000615 RID: 1557
		public static readonly string[] facts;

		// Token: 0x020002A5 RID: 677
		public class PromptData
		{
			// Token: 0x04000E01 RID: 3585
			public bool IsText;

			// Token: 0x04000E02 RID: 3586
			public string Message;

			// Token: 0x04000E03 RID: 3587
			public string AcceptText;

			// Token: 0x04000E04 RID: 3588
			public string DeclineText;

			// Token: 0x04000E05 RID: 3589
			public Action AcceptAction;

			// Token: 0x04000E06 RID: 3590
			public Action DeclineAction;
		}

		// Token: 0x020002A6 RID: 678
		public class WatchInfo
		{
			// Token: 0x06001B38 RID: 6968 RVA: 0x000D243C File Offset: 0x000D063C
			public void Update()
			{
				Renderer component = this.shell.GetComponent<Renderer>();
				if (this.text.font != Main.activeFont)
				{
					this.text.SafeSetFont(Main.activeFont);
				}
				if (this.text.fontStyle != Main.activeFontStyle)
				{
					this.text.SafeSetFontStyle(Main.activeFontStyle);
				}
				if (component.sharedMaterial != CustomBoardManager.BoardMaterial)
				{
					component.sharedMaterial = CustomBoardManager.BoardMaterial;
				}
			}

			// Token: 0x04000E07 RID: 3591
			public GameObject gameObject;

			// Token: 0x04000E08 RID: 3592
			public TextMeshProUGUI text;

			// Token: 0x04000E09 RID: 3593
			public GameObject shell;

			// Token: 0x04000E0A RID: 3594
			public Image indicator;
		}

		// Token: 0x020002A7 RID: 679
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000E0B RID: 3595
			public static Action <0>__OnJoinRoom;

			// Token: 0x04000E0C RID: 3596
			public static Action <1>__OnLeaveRoom;

			// Token: 0x04000E0D RID: 3597
			public static Action<NetPlayer> <2>__OnMasterClientSwitch;

			// Token: 0x04000E0E RID: 3598
			public static Action<NetPlayer> <3>__OnPlayerJoin;

			// Token: 0x04000E0F RID: 3599
			public static Action<NetPlayer> <4>__OnPlayerLeave;

			// Token: 0x04000E10 RID: 3600
			public static Action <5>__OnSerialize;

			// Token: 0x04000E11 RID: 3601
			public static Action<VRRig> <6>__OnPlayerSerialize;

			// Token: 0x04000E12 RID: 3602
			public static Action <7>__UpdateMenu;

			// Token: 0x04000E13 RID: 3603
			public static Func<string, ButtonInfo> <8>__GetIndex;

			// Token: 0x04000E14 RID: 3604
			public static Action <9>__Panic;
		}
	}
}
