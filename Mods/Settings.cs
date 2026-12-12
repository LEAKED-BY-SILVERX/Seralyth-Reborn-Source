using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using GorillaExtensions;
using GorillaLocomotion;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.Windows.Speech;
using UnityEngine.XR;

namespace SeralythReborn.Mods
{
	// Token: 0x020000AC RID: 172
	public static class Settings
	{
		// Token: 0x060008B3 RID: 2227 RVA: 0x00054B3A File Offset: 0x00052D3A
		public static void Search()
		{
			Main.isSearching = !Main.isSearching;
			Main.pageNumber = 0;
			Main.keyboardInput = "";
			if (Main.isSearching)
			{
				Settings.SpawnKeyboard();
				return;
			}
			Settings.DestroyKeyboard();
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00054B6C File Offset: 0x00052D6C
		public static void SpawnKeyboard()
		{
			Main.isKeyboardPc = (Main.isOnPC || (Main.toggleButtonActive && Main.keyboardWithToggleButton));
			Main.inTextInput = true;
			Main.keyboardInput = "";
			Main.shift = false;
			Main.lockShift = false;
			if (Main.isKeyboardPc)
			{
				Main.lastPressedKeys.Add(Key.Q);
			}
			if (!Main.isKeyboardPc && Main.VRKeyboard == null)
			{
				Main.VRKeyboard = AssetUtilities.LoadObject<GameObject>("VRKeyboard");
				Main.VRKeyboard.transform.position = GorillaTagger.Instance.bodyCollider.transform.position;
				Main.VRKeyboard.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
				Main.menuSpawnPosition = Main.VRKeyboard.transform.Find("MenuSpawnPosition").gameObject;
				Main.VRKeyboard.transform.Find("Canvas").AddComponent<ColorChanger>().colors = Main.textColors[1];
				Main.VRKeyboard.transform.localScale *= (Main.scaleWithPlayer ? (GTPlayer.Instance.scale * Main.menuScale) : Main.menuScale);
				Main.menuSpawnPosition.transform.localScale *= (Main.scaleWithPlayer ? (GTPlayer.Instance.scale * Main.menuScale) : Main.menuScale);
				Main.VRKeyboard.transform.Find("Background").gameObject.AddComponent<ColorChanger>().colors = Main.menuBackgroundColor;
				foreach (GameObject gameObject in Enumerable.Concat<GameObject>(Enumerable.Select<GameObject, GameObject>(Main.VRKeyboard.transform.Find("Seperate").Children(), (GameObject t) => t.gameObject), new GameObject[]
				{
					Main.VRKeyboard.transform.Find("Keys/default").gameObject
				}))
				{
					gameObject.AddComponent<ColorChanger>().colors = Main.buttonColors[0];
				}
				if (Main.shouldOutline)
				{
					Main.OutlineObject(Main.VRKeyboard.transform.Find("Background").gameObject, true);
				}
				foreach (GameObject gameObject2 in Enumerable.Select<GameObject, GameObject>(Enumerable.SelectMany<Transform, GameObject>(Enumerable.Where<Transform>(Enumerable.Select<string, Transform>(new string[]
				{
					"Numbers",
					"Letters",
					"Special",
					"Seperate"
				}, (string name) => Main.VRKeyboard.transform.Find(name)), (Transform t) => t != null), (Transform t) => t.Children()), (GameObject t) => t.gameObject))
				{
					gameObject2.AddComponent<KeyboardKey>().key = gameObject2.name;
					gameObject2.layer = 2;
					if (Main.shouldOutline)
					{
						Main.OutlineObject(gameObject2, true);
					}
				}
			}
			if (Main.lKeyReference == null)
			{
				Main.lKeyReference = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				Main.lKeyReference.transform.parent = GorillaTagger.Instance.leftHandTransform;
				Main.lKeyReference.GetComponent<Renderer>().material.color = Main.backgroundColor.GetColor(0);
				Main.lKeyReference.transform.localPosition = Main.pointerOffset;
				Main.lKeyReference.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
				Main.lKeyCollider = Main.lKeyReference.GetComponent<SphereCollider>();
				Main.lKeyReference.AddComponent<ColorChanger>().colors = Main.backgroundColor;
			}
			if (Main.rKeyReference == null)
			{
				Main.rKeyReference = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				Main.rKeyReference.transform.parent = GorillaTagger.Instance.rightHandTransform;
				Main.rKeyReference.GetComponent<Renderer>().material.color = Main.backgroundColor.GetColor(0);
				Main.rKeyReference.transform.localPosition = Main.pointerOffset;
				Main.rKeyReference.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
				Main.rKeyCollider = Main.rKeyReference.GetComponent<SphereCollider>();
				Main.rKeyReference.AddComponent<ColorChanger>().colors = Main.backgroundColor;
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00055044 File Offset: 0x00053244
		public static void DestroyKeyboard()
		{
			Main.inTextInput = false;
			Main.isKeyboardPc = false;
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
			if (Main.VRKeyboard != null)
			{
				Object.Destroy(Main.VRKeyboard);
				Main.VRKeyboard = null;
			}
			if (Main.TPC != null && Main.TPC.transform.parent.gameObject.name.Contains("CameraTablet") && Main.isOnPC)
			{
				Main.isOnPC = false;
				Main.TPC.transform.position = Main.TPC.transform.parent.position;
				Main.TPC.transform.rotation = Main.TPC.transform.parent.rotation;
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0005513C File Offset: 0x0005333C
		public static void GlobalReturn()
		{
			NotificationManager.ClearAllNotifications();
			Main.Toggle(Buttons.buttons[Buttons.CurrentCategoryIndex][Buttons.GetCategory("Main")].buttonText, true, false);
			SoundManager.Play("Return", null, null, null, false, false, false, true);
			if (Main.prompts.Count > 0)
			{
				Settings.StopCurrentPrompt();
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00055193 File Offset: 0x00053393
		public static void StopCurrentPrompt()
		{
			Main.prompts.RemoveAt(0);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x000551A0 File Offset: 0x000533A0
		public static void ShowTutorial()
		{
			if (Settings.TutorialObject != null)
			{
				Object.Destroy(Settings.TutorialObject);
			}
			Settings.TutorialObject = AssetUtilities.LoadObject<GameObject>("Tutorial");
			Settings.TutorialObject.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.forward * 1f + Vector3.up * 0.25f;
			Settings.TutorialObject.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
			string str = "q2";
			switch (ControllerUtilities.GetLeftControllerType())
			{
			case ControllerUtilities.ControllerType.Unknown:
			case ControllerUtilities.ControllerType.Quest2:
				str = "q2";
				break;
			case ControllerUtilities.ControllerType.Quest3:
				str = "q3";
				break;
			case ControllerUtilities.ControllerType.ValveIndex:
				str = "index";
				break;
			case ControllerUtilities.ControllerType.VIVE:
				str = "vive";
				break;
			}
			VideoPlayer component = Settings.TutorialObject.transform.Find("Video").GetComponent<VideoPlayer>();
			component.url = "https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Videos/Tutorial/tutorial-" + str + ".mp4";
			component.isLooping = true;
			component.AddComponent<Settings.TutorialButton>().buttonType = Settings.TutorialButton.ButtonType.Pause;
			Settings.TutorialObject.transform.Find("Close").AddComponent<Settings.TutorialButton>().buttonType = Settings.TutorialButton.ButtonType.Close;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00055310 File Offset: 0x00053510
		public static void UpdateTutorial()
		{
			if (Vector3.Distance(Settings.TutorialObject.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) > 2f)
			{
				Settings.TutorialObject.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.forward * 1f + Vector3.up * 0.25f;
				Settings.TutorialObject.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
			}
			if (Settings.TutorialSelector == null)
			{
				Settings.TutorialSelector = new GameObject("SeralythReborn_TutorialSelector").AddComponent<LineRenderer>();
				Settings.TutorialSelector.material.shader = Shader.Find("Sprites/Default");
				Settings.TutorialSelector.startWidth = 0.01f;
				Settings.TutorialSelector.endWidth = 0.01f;
				Settings.TutorialSelector.positionCount = 2;
				Settings.TutorialSelector.useWorldSpace = true;
			}
			Settings.TutorialSelector.startColor = Main.BrightenColor(new Color32(byte.MaxValue, 128, 0, 128), 0.5f);
			Settings.TutorialSelector.endColor = Main.BrightenColor(new Color32(byte.MaxValue, 102, 0, 128), 0.5f);
			Vector3 item = ControllerUtilities.GetTrueRightHand().Item4;
			RaycastHit raycastHit;
			Physics.Raycast(GorillaTagger.Instance.rightHandTransform.position + item / 4f, item, out raycastHit, 512f, Main.NoInvisLayerMask());
			if (!XRSettings.isDeviceActive)
			{
				Physics.Raycast(Main.TPC.ScreenPointToRay(Mouse.current.position.ReadValue()), out raycastHit, 512f, Main.NoInvisLayerMask());
			}
			Settings.TutorialSelector.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
			Settings.TutorialSelector.SetPosition(1, (raycastHit.point == Vector3.zero) ? GorillaTagger.Instance.rightHandTransform.position : raycastHit.point);
			if ((Main.rightTrigger > 0.5f || Mouse.current.leftButton.isPressed) && !Settings.lastTrigger)
			{
				Settings.TutorialButton componentInParent = raycastHit.collider.GetComponentInParent<Settings.TutorialButton>();
				if (componentInParent)
				{
					componentInParent.ClickButton();
				}
			}
			Settings.lastTrigger = (Main.rightTrigger > 0.5f || Mouse.current.leftButton.isPressed);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x000555D4 File Offset: 0x000537D4
		public static void ShowDebug()
		{
			int category = Buttons.GetCategory("Temporary Category");
			string str = "5.0.1";
			if (PluginInfo.BetaBuild)
			{
				str = "<color=blue>Beta</color> " + str;
			}
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Info Screen";
			buttonInfo.method = delegate()
			{
				Main.Toggle("Info Screen", false, false);
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the main page.";
			Buttons.AddButton(category, buttonInfo, -1);
			Buttons.AddButton(category, new ButtonInfo
			{
				buttonText = "DebugMenuName",
				overlapText = "<color=grey><b>Seralyth Reborn </b></color>" + str,
				label = true
			}, -1);
			Buttons.AddButton(category, new ButtonInfo
			{
				buttonText = "DebugColor",
				overlapText = "Loading...",
				label = true
			}, -1);
			Buttons.AddButton(category, new ButtonInfo
			{
				buttonText = "DebugName",
				overlapText = "Loading...",
				label = true
			}, -1);
			Buttons.AddButton(category, new ButtonInfo
			{
				buttonText = "DebugId",
				overlapText = "Loading...",
				label = true
			}, -1);
			Buttons.AddButton(category, new ButtonInfo
			{
				buttonText = "DebugClip",
				overlapText = "Loading...",
				label = true
			}, -1);
			Buttons.AddButton(category, new ButtonInfo
			{
				buttonText = "DebugFps",
				overlapText = "Loading...",
				label = true
			}, -1);
			Buttons.AddButton(category, new ButtonInfo
			{
				buttonText = "DebugRoomA",
				overlapText = "Loading...",
				label = true
			}, -1);
			Buttons.AddButton(category, new ButtonInfo
			{
				buttonText = "DebugRoomB",
				overlapText = "Loading...",
				label = true
			}, -1);
			Settings.Debug();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x000557B0 File Offset: 0x000539B0
		public static void Debug()
		{
			string str = "<color=red>" + MathF.Floor(PlayerPrefs.GetFloat("redValue") * 255f).ToString() + "</color>";
			string str2 = ", <color=green>" + MathF.Floor(PlayerPrefs.GetFloat("greenValue") * 255f).ToString() + "</color>";
			string str3 = ", <color=blue>" + MathF.Floor(PlayerPrefs.GetFloat("blueValue") * 255f).ToString() + "</color>";
			Buttons.GetIndex("DebugColor").overlapText = "Color: " + str + str2 + str3;
			string str4 = (NetworkSystem.Instance.InRoom && PhotonNetwork.IsMasterClient) ? "<color=red> [Master]</color>" : "";
			Buttons.GetIndex("DebugName").overlapText = PhotonNetwork.LocalPlayer.NickName + str4;
			Buttons.GetIndex("DebugId").overlapText = "<color=green>ID: </color>" + (Settings.hideId ? "Hidden" : PhotonNetwork.LocalPlayer.UserId);
			Buttons.GetIndex("DebugClip").overlapText = "<color=green>Clip: </color>" + ((GUIUtility.systemCopyBuffer.Length > 25) ? GUIUtility.systemCopyBuffer.Substring(0, 25) : GUIUtility.systemCopyBuffer);
			Buttons.GetIndex("DebugFps").overlapText = string.Concat(new string[]
			{
				"<b>",
				Main.lastDeltaTime.ToString(),
				"</b> FPS <b>",
				PhotonNetwork.GetPing().ToString(),
				"</b> Ping"
			});
			Buttons.GetIndex("DebugRoomA").overlapText = string.Concat(new string[]
			{
				"<color=blue>",
				NetworkSystem.Instance.regionNames[NetworkSystem.Instance.currentRegionIndex].ToUpper(),
				"</color> ",
				PhotonNetwork.PlayerList.Length.ToString(),
				" Players"
			});
			string str5 = NetworkSystem.Instance.InRoom ? (NetworkSystem.Instance.SessionIsPrivate ? "Private" : "Public") : "";
			Buttons.GetIndex("DebugRoomB").overlapText = "<color=blue>" + str5 + "</color> " + (NetworkSystem.Instance.InRoom ? PhotonNetwork.CurrentRoom.Name : "Not in room");
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00055A2C File Offset: 0x00053C2C
		public static void HideDebug()
		{
			int category = Buttons.GetCategory("Temporary Category");
			Buttons.RemoveButton(category, "DebugMenuName", -1);
			Buttons.RemoveButton(category, "DebugColor", -1);
			Buttons.RemoveButton(category, "DebugName", -1);
			Buttons.RemoveButton(category, "DebugId", -1);
			Buttons.RemoveButton(category, "DebugClip", -1);
			Buttons.RemoveButton(category, "DebugFps", -1);
			Buttons.RemoveButton(category, "DebugRoomA", -1);
			Buttons.RemoveButton(category, "DebugRoomB", -1);
			Buttons.CurrentCategoryName = "Main";
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00055AAC File Offset: 0x00053CAC
		public static void PlayersTab()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Players";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Main";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the main page.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			if (!NetworkSystem.Instance.InRoom)
			{
				list2.Add(new ButtonInfo
				{
					buttonText = "Not in a Room",
					label = true,
					legal = true
				});
			}
			else
			{
				for (int i = 0; i < NetworkSystem.Instance.PlayerListOthers.Length; i++)
				{
					NetPlayer player = NetworkSystem.Instance.PlayerListOthers[i];
					string text = "#ffffff";
					try
					{
						text = "#" + Main.ColorToHex(RigUtilities.GetVRRigFromPlayer(player).playerColor);
					}
					catch
					{
					}
					list2.Add(new ButtonInfo
					{
						buttonText = string.Format("PlayerButton{0}", i),
						overlapText = string.Concat(new string[]
						{
							"<color=",
							text,
							">",
							player.NickName,
							"</color>"
						}),
						method = delegate()
						{
							Settings.NavigatePlayer(player);
						},
						isTogglable = false,
						toolTip = "See information on the player " + player.NickName + ".",
						legal = true
					});
				}
			}
			Buttons.buttons[Buttons.GetCategory("Players")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Players";
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00055C80 File Offset: 0x00053E80
		public static void NavigatePlayer(NetPlayer player)
		{
			Settings.<>c__DisplayClass16_0 CS$<>8__locals1 = new Settings.<>c__DisplayClass16_0();
			CS$<>8__locals1.player = player;
			string nickName = CS$<>8__locals1.player.NickName;
			CS$<>8__locals1.playerRig = (RigUtilities.GetVRRigFromPlayer(CS$<>8__locals1.player) ?? null);
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit PlayerInspect";
			buttonInfo.overlapText = "Exit " + nickName;
			buttonInfo.method = delegate()
			{
				Settings.PlayersTab();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the players tab.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			list.Add(new ButtonInfo
			{
				buttonText = "Spectate Player",
				overlapText = "Spectate " + nickName,
				method = delegate()
				{
					Settings.SpectatePlayer(CS$<>8__locals1.playerRig);
				},
				isTogglable = false,
				toolTip = "Shows you what " + nickName + " sees.",
				legal = true
			});
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "Block Player";
			buttonInfo2.overlapText = "Block " + nickName;
			buttonInfo2.enableMethod = delegate()
			{
				Settings.BlockPlayer(CS$<>8__locals1.playerRig);
			};
			Action method;
			if ((method = Settings.<>O.<0>__HandleBlockedPlayers) == null)
			{
				method = (Settings.<>O.<0>__HandleBlockedPlayers = new Action(Settings.HandleBlockedPlayers));
			}
			buttonInfo2.method = method;
			buttonInfo2.disableMethod = delegate()
			{
				Settings.UnblockPlayer(CS$<>8__locals1.playerRig);
			};
			buttonInfo2.isTogglable = true;
			buttonInfo2.toolTip = "Blocks " + nickName + ".";
			buttonInfo2.legal = true;
			list.Add(buttonInfo2);
			list.Add(new ButtonInfo
			{
				buttonText = "Teleport to Player",
				overlapText = "Teleport to " + nickName,
				method = delegate()
				{
					Movement.TeleportToPlayer(CS$<>8__locals1.player);
				},
				isTogglable = false,
				toolTip = "Teleports you to " + nickName + "."
			});
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Give Player Guns";
			buttonInfo3.overlapText = "Give " + nickName + " Guns";
			buttonInfo3.method = delegate()
			{
				Main.GiveGunTarget = CS$<>8__locals1.playerRig;
			};
			buttonInfo3.disableMethod = delegate()
			{
				Main.GiveGunTarget = null;
			};
			buttonInfo3.toolTip = "Gives " + nickName + " every gun on the menu.";
			list.Add(buttonInfo3);
			ButtonInfo buttonInfo4 = new ButtonInfo();
			buttonInfo4.buttonText = "Copy Movement";
			buttonInfo4.overlapText = "Copy Movement " + nickName;
			buttonInfo4.method = delegate()
			{
				Movement.CopyMovementPlayer(CS$<>8__locals1.player, true);
			};
			Action disableMethod;
			if ((disableMethod = Settings.<>O.<1>__EnableRig) == null)
			{
				disableMethod = (Settings.<>O.<1>__EnableRig = new Action(Movement.EnableRig));
			}
			buttonInfo4.disableMethod = disableMethod;
			buttonInfo4.toolTip = "Copies the movement of " + nickName + ".";
			list.Add(buttonInfo4);
			ButtonInfo buttonInfo5 = new ButtonInfo();
			buttonInfo5.buttonText = "Follow Player";
			buttonInfo5.overlapText = "Follow " + nickName;
			buttonInfo5.method = delegate()
			{
				Movement.FollowPlayer(CS$<>8__locals1.player, true);
			};
			Action disableMethod2;
			if ((disableMethod2 = Settings.<>O.<1>__EnableRig) == null)
			{
				disableMethod2 = (Settings.<>O.<1>__EnableRig = new Action(Movement.EnableRig));
			}
			buttonInfo5.disableMethod = disableMethod2;
			buttonInfo5.toolTip = "Follows " + nickName + ".";
			list.Add(buttonInfo5);
			ButtonInfo buttonInfo6 = new ButtonInfo();
			buttonInfo6.buttonText = "Tag Player";
			buttonInfo6.overlapText = "Tag " + nickName;
			buttonInfo6.method = delegate()
			{
				Advantages.TagPlayer(CS$<>8__locals1.player);
			};
			Action disableMethod3;
			if ((disableMethod3 = Settings.<>O.<1>__EnableRig) == null)
			{
				disableMethod3 = (Settings.<>O.<1>__EnableRig = new Action(Movement.EnableRig));
			}
			buttonInfo6.disableMethod = disableMethod3;
			buttonInfo6.toolTip = "Tags " + nickName + ".";
			list.Add(buttonInfo6);
			list.Add(new ButtonInfo
			{
				buttonText = "Snowball Fling Player",
				overlapText = "Snowball Fling " + nickName,
				method = delegate()
				{
					Projectiles.FlingPlayer(CS$<>8__locals1.player.VRRig());
				},
				toolTip = "Flings " + nickName + " with snowballs."
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Projectile Blind Player",
				overlapText = "Projectile Blind " + nickName,
				method = delegate()
				{
					Projectiles.ProjectileBlindPlayer(CS$<>8__locals1.player);
				},
				toolTip = "Blinds " + nickName + " using the egg projectiles."
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Lag Player",
				overlapText = "Lag " + nickName,
				method = delegate()
				{
					Overpowered.LagPlayer(CS$<>8__locals1.player);
				},
				toolTip = "Lags " + nickName + "."
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Destroy Player",
				overlapText = "Destroy " + nickName,
				method = delegate()
				{
					Overpowered.DestroyPlayer(CS$<>8__locals1.player);
				},
				toolTip = "Stops all new players from seeing " + nickName + "."
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Guardian Bring Player",
				overlapText = "Guardian Bring " + nickName,
				method = delegate()
				{
					Overpowered.GuardianBringPlayer(CS$<>8__locals1.player);
				},
				toolTip = "Brings " + nickName + " to you."
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Guardian Bring Player Gun",
				overlapText = "Guardian Bring " + nickName + " Gun",
				method = delegate()
				{
					Overpowered.GuardianBringPlayerGun(CS$<>8__locals1.player);
				},
				toolTip = "Brings " + nickName + " to wherever your hand desires."
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Guardian Kick Player",
				overlapText = "Guardian Kick " + nickName,
				method = delegate()
				{
					Overpowered.GuardianKickTarget(CS$<>8__locals1.player);
				},
				toolTip = "Kicks " + nickName + "."
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Guardian Obliterate Player",
				overlapText = "Guardian Obliterate " + nickName,
				method = delegate()
				{
					Overpowered.GuardianObliteratePlayer(CS$<>8__locals1.player);
				},
				toolTip = "Obliterates " + nickName + "."
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Guardian Crash Player",
				overlapText = "Guardian Crash " + nickName,
				method = delegate()
				{
					Overpowered.GuardianCrashPlayer(CS$<>8__locals1.player);
				},
				toolTip = "Crashes " + nickName + "."
			});
			List<ButtonInfo> list2 = list;
			if (PhotonNetwork.IsMasterClient)
			{
				list2.AddRange(new ButtonInfo[]
				{
					new ButtonInfo
					{
						buttonText = "Vibrate Player",
						overlapText = "Vibrate " + nickName,
						method = delegate()
						{
							Overpowered.BetaSetStatus(RoomSystem.StatusEffects.JoinedTaggedTime, new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									CS$<>8__locals1.player.ActorNumber
								}
							});
						},
						toolTip = "Vibrates " + nickName + "'s controllers."
					},
					new ButtonInfo
					{
						buttonText = "Slow Player",
						overlapText = "Slow " + nickName,
						method = delegate()
						{
							Overpowered.BetaSetStatus(RoomSystem.StatusEffects.TaggedTime, new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									CS$<>8__locals1.player.ActorNumber
								}
							});
						},
						toolTip = "Gives " + nickName + " tag freeze."
					}
				});
			}
			if (ServerData.Administrators.ContainsKey(PhotonNetwork.LocalPlayer.UserId))
			{
				list2.AddRange(new ButtonInfo[]
				{
					new ButtonInfo
					{
						buttonText = "Admin Kick Player",
						overlapText = "Admin Kick " + nickName,
						method = delegate()
						{
							Console.ExecuteCommand("kick", ReceiverGroup.All, new object[]
							{
								CS$<>8__locals1.player.UserId
							});
						},
						isTogglable = false,
						toolTip = "Kicks " + nickName + " if they're using the menu.",
						legal = true
					},
					new ButtonInfo
					{
						buttonText = "Admin Bring Player",
						overlapText = "Admin Bring " + nickName,
						method = delegate()
						{
							Console.ExecuteCommand("tp", CS$<>8__locals1.player.ActorNumber, new object[]
							{
								GorillaTagger.Instance.headCollider.transform.position
							});
						},
						isTogglable = false,
						toolTip = "Brings " + nickName + " to you if they're using the menu.",
						legal = true
					},
					new ButtonInfo
					{
						buttonText = "Admin Crash Player",
						overlapText = "Admin Crash " + nickName,
						method = delegate()
						{
							Console.ExecuteCommand("crash", CS$<>8__locals1.player.ActorNumber, Array.Empty<object>());
						},
						isTogglable = false,
						toolTip = "Crashes " + nickName + " if they're using the menu.",
						legal = true
					}
				});
			}
			Settings.<>c__DisplayClass16_0 CS$<>8__locals2 = CS$<>8__locals1;
			VRRig playerRig = CS$<>8__locals1.playerRig;
			CS$<>8__locals2.playerColor = ((playerRig != null) ? playerRig.playerColor : Color.black);
			if (CS$<>8__locals1.playerRig)
			{
				List<ButtonInfo> list3 = list2;
				ButtonInfo[] array = new ButtonInfo[7];
				array[0] = new ButtonInfo
				{
					buttonText = "Check " + CS$<>8__locals1.player.NickName + "'s Mods",
					method = delegate()
					{
						Main.ModChecker(CS$<>8__locals1.player);
					},
					isTogglable = false,
					toolTip = "View all of \"" + CS$<>8__locals1.player.NickName + "\"'s mods."
				};
				array[1] = new ButtonInfo
				{
					buttonText = "Player Name",
					overlapText = "Name: " + CS$<>8__locals1.player.NickName,
					method = delegate()
					{
						Main.ChangeName(CS$<>8__locals1.player.NickName, false);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"" + CS$<>8__locals1.player.NickName + "\".",
					legal = true
				};
				array[2] = new ButtonInfo
				{
					buttonText = "Player Color",
					overlapText = "Color: " + CS$<>8__locals1.playerColor.ToRichRGBString(255),
					method = delegate()
					{
						Main.ChangeColor(CS$<>8__locals1.playerColor, null);
					},
					isTogglable = false,
					toolTip = "Sets your color to the same as " + nickName + ".",
					legal = true
				};
				array[3] = new ButtonInfo
				{
					buttonText = "Player User ID",
					overlapText = "User ID: " + CS$<>8__locals1.player.UserId,
					method = delegate()
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully copied " + CS$<>8__locals1.player.UserId + " to the clipboard!", 5000, true);
						GUIUtility.systemCopyBuffer = CS$<>8__locals1.player.UserId;
					},
					isTogglable = false,
					toolTip = "Copies " + CS$<>8__locals1.player.UserId + " to your clipboard."
				};
				int num = 4;
				ButtonInfo buttonInfo7 = new ButtonInfo();
				buttonInfo7.buttonText = "Player Creation Date";
				buttonInfo7.overlapText = "Creation Date: " + RigUtilities.GetCreationDate(CS$<>8__locals1.player.UserId, delegate(string creationDate)
				{
					Buttons.GetIndex("Player Creation Date").overlapText = "Creation Date: " + creationDate;
					Main.ReloadMenu();
				}, "MMMM dd, yyyy h:mm tt");
				buttonInfo7.label = true;
				array[num] = buttonInfo7;
				int num2 = 5;
				ButtonInfo buttonInfo8 = new ButtonInfo();
				buttonInfo8.buttonText = "Player Platform";
				string str = "Platform: ";
				VRRig playerRig2 = CS$<>8__locals1.playerRig;
				buttonInfo8.overlapText = str + ((playerRig2 != null && playerRig2.IsSteam()) ? "Steam" : "Quest");
				buttonInfo8.label = true;
				array[num2] = buttonInfo8;
				array[6] = new ButtonInfo
				{
					buttonText = "Player FPS",
					overlapText = string.Format("FPS: {0}", CS$<>8__locals1.playerRig.fps),
					label = true,
					legal = true
				};
				list3.AddRange(array);
			}
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x000567C0 File Offset: 0x000549C0
		public static void SpectatePlayer(VRRig rig)
		{
			Settings.CleanupSpectateCamera();
			Settings.spectateCameraObject = new GameObject("SeralythReborn_SpectateCamera");
			Settings.spectateRenderTexture = new RenderTexture(512, 512, 16);
			Settings.spectateCameraObject.AddComponent<Camera>().targetTexture = Settings.spectateRenderTexture;
			Settings.spectateCameraObject.transform.SetParent(rig.headMesh.transform, false);
			Settings.spectateCameraObject.transform.localPosition = new Vector3(0f, 0.25f, 0.25f);
			if (Main.promptMaterial != null)
			{
				Object.Destroy(Main.promptMaterial);
			}
			Main.promptMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"))
			{
				mainTexture = Settings.spectateRenderTexture
			};
			string message = "<https://.mat>";
			Action accept;
			if ((accept = Settings.<>O.<2>__CleanupSpectateCamera) == null)
			{
				accept = (Settings.<>O.<2>__CleanupSpectateCamera = new Action(Settings.CleanupSpectateCamera));
			}
			Main.PromptSingle(message, accept, "Done");
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x000568AC File Offset: 0x00054AAC
		private static void CleanupSpectateCamera()
		{
			if (Settings.spectateCameraObject != null)
			{
				Object.Destroy(Settings.spectateCameraObject);
				Settings.spectateCameraObject = null;
			}
			if (Settings.spectateRenderTexture != null)
			{
				Settings.spectateRenderTexture.Release();
				Object.Destroy(Settings.spectateRenderTexture);
				Settings.spectateRenderTexture = null;
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x000568FD File Offset: 0x00054AFD
		public static void BlockPlayer(VRRig rig)
		{
			Settings.Blocked.Add(rig);
			rig.DeactivateAllRenderers();
			rig.voiceAudio.volume = 0f;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00056921 File Offset: 0x00054B21
		public static void UnblockPlayer(VRRig rig)
		{
			Settings.Blocked.Remove(rig);
			rig.ReactivateAllRenderers();
			rig.voiceAudio.volume = 1f;
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00056948 File Offset: 0x00054B48
		public static void HandleBlockedPlayers()
		{
			foreach (VRRig vrrig in Settings.Blocked)
			{
				vrrig.BreakHandLinks();
			}
			SerializePatch.OverrideSerialization = delegate()
			{
				if (Settings.Blocked.Count == 0)
				{
					return true;
				}
				int[] targetActors = Enumerable.ToArray<int>(Enumerable.Select<VRRig, int>(Settings.Blocked, (VRRig rig) => rig.Creator.ActorNumber));
				int[] targetActors2 = Enumerable.ToArray<int>(Enumerable.Select<VRRig, int>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !Settings.Blocked.Contains(rig)), (VRRig rig) => rig.Creator.ActorNumber));
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
				{
					TargetActors = targetActors2
				}, 0, 0f);
				VRRig.LocalRig.transform.position = new Vector3(Random.Range(-99999f, 99999f), 99999f, Random.Range(-99999f, 99999f));
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
				{
					TargetActors = targetActors
				}, 0, 0f);
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				return false;
			};
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x000569BC File Offset: 0x00054BBC
		public static void CategorySettings()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Menu Settings";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Settings";
				Buttons.buttons[Buttons.GetCategory("Temporary Category")] = Array.Empty<ButtonInfo>();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the settings menu.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			ButtonInfo[] array = Buttons.buttons[Buttons.GetCategory("Main")];
			for (int i = 0; i < array.Length; i++)
			{
				ButtonInfo button = array[i];
				list2.Add(new ButtonInfo
				{
					buttonText = "Category" + button.buttonText.Hash(),
					overlapText = button.buttonText,
					enabled = !Main.skipButtons.Contains(button.buttonText),
					enableMethod = delegate()
					{
						Main.skipButtons.Remove(button.buttonText);
					},
					disableMethod = delegate()
					{
						Main.skipButtons.Add(button.buttonText);
					},
					toolTip = "Toggles the visibility of the category " + button.buttonText + ".",
					hideFromArraylist = true,
					legal = true
				});
			}
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00056B24 File Offset: 0x00054D24
		public static void RightHand()
		{
			Main.rightHand = true;
			if (Main.watchMenu)
			{
				Main.Toggle("Watch Menu", false, false);
				Main.Toggle("Watch Menu", false, false);
				NotificationManager.ClearAllNotifications();
			}
			if (!Buttons.GetIndex("Info Watch").enabled)
			{
				return;
			}
			Main.Toggle("Info Watch", false, false);
			Main.Toggle("Info Watch", false, false);
			NotificationManager.ClearAllNotifications();
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00056B8C File Offset: 0x00054D8C
		public static void LeftHand()
		{
			Main.rightHand = false;
			if (Main.watchMenu)
			{
				Main.Toggle("Watch Menu", false, false);
				Main.Toggle("Watch Menu", false, false);
				NotificationManager.ClearAllNotifications();
			}
			if (!Buttons.GetIndex("Info Watch").enabled)
			{
				return;
			}
			Main.Toggle("Info Watch", false, false);
			Main.Toggle("Info Watch", false, false);
			NotificationManager.ClearAllNotifications();
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00056BF4 File Offset: 0x00054DF4
		public static void ClearAllKeybinds()
		{
			foreach (KeyValuePair<string, List<string>> keyValuePair in Main.ModBindings)
			{
				foreach (string buttonText in keyValuePair.Value)
				{
					Buttons.GetIndex(buttonText).customBind = null;
				}
				keyValuePair.Value.Clear();
			}
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00056C94 File Offset: 0x00054E94
		public static void StartBind(string bind)
		{
			if (Main.IsRebinding)
			{
				return;
			}
			Main.IsBinding = true;
			Main.BindInput = bind;
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00056CAA File Offset: 0x00054EAA
		public static void StartRebind(string bind)
		{
			if (Main.IsBinding)
			{
				return;
			}
			Main.IsRebinding = true;
			Main.BindInput = bind;
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00056CC0 File Offset: 0x00054EC0
		public static void RemoveRebinds()
		{
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				for (int j = 0; j < array.Length; j++)
				{
					array[j].rebindKey = null;
				}
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Removed all rebinds.", -1, true);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00056D08 File Offset: 0x00054F08
		public static void UpdateMenu()
		{
			OperatingSystemFamily operatingSystemFamily = SystemInfo.operatingSystemFamily;
			if (operatingSystemFamily == OperatingSystemFamily.Windows)
			{
				string text = "";
				foreach (string text2 in "\n                                            %%%%%                                                   \n                                           %%% %%%%                                                 \n                                         %%%      %%%%                                              \n                                        %%%         %%%%        %%%  %                              \n                                      %%%%            %%%%%%%% %%%%  %%                             \n                                     %%%        %#####% %%%%%        %%                             \n                                    %%%       ############ %%%                                      \n                                  %%%       ######     %###  %%%%     %%%                           \n                                %%%%       ######        ###   %#%%    %%                           \n                             %%%#%        ######         ###%    %#%%                               \n                       %%%%  %%#%         ######         %###      %##% %%                          \n                 %%%%  %%   %##           ######%         ##%         %###%                         \n                           %#%             ######        ###            ###%                        \n                         %##%              %######%    #####              ###%                      \n#%   %##                  #######%                        ###                    \n                   %% %##                     %#######%                        ###%                 \n###                        %########%                       ###%               \n###                            %#######%                       %##%             \n                  %##                                %#######%                        ###           \n                %##%                                   %#######%                     ###%           \n###                   %##########%        #######%                   ###             \n##%                  %####%    %####        %######%                ###               \n###                  %###%        %##%         %######%              ###                \n###                 ###%          %%%           %######%            ##%                 \n###              %###                          #######          ####                  \n                %###           ####                          #######        %###                    \n####         ####                          #######       ###   ##                 \n                    %###       ####                         %######       ##%    ##%                \n###      ###                         ######      ###                         \n                         %###   ####                       ######      ###        %%%               \n####  %####                   %######     ###           #%               \n                            %%###% ####%              ########      ##%         %%%                 \n###%%######%%    %#########%      ###     %%%% %%%%                 \n                             %#   %### %###############%         ##%%%%% %%%%                       \n                              %%    %##%                       %##  %                               \n                                       %##                    %#%                                   \n                               %%        %#%%               %%%%                                    \n                               %%%         %%#%            %%%                                      \n                                      %%%%%  %%%%        %%%%                                       \n                                 %%%%           %%%     %%%                                         \n                                                  %%%% %%%                                          \n                                                    %%%%                                            ".Split("\n", StringSplitOptions.None))
				{
					text = string.Concat(new string[]
					{
						text,
						Environment.NewLine,
						" \"    ",
						text2,
						" \""
					});
				}
				string contents = "@echo off\ntitle Seralyth Reborn Updater\ncolor 5\nsetlocal\n\ncls\necho." + text + "\necho.\n\necho Your menu is updating, please wait...\necho.\n\nfor %%I in (\"%~dp0..\") do set \"BASE_DIR=%%~fI\\\"\nset \"PLUGIN_PATH=%BASE_DIR%BepInEx\\plugins\"\nset \"MODS_PATH=%BASE_DIR%Mods\"\n\nset \"MENU_FILE=\"\n\nfor %%F in (\"%PLUGIN_PATH%\\*SeralythReborn*Menu*.dll\" \"%MODS_PATH%\\*SeralythReborn*Menu*.dll\") do (\n    if exist \"%%~fF\" (\n        set \"MENU_FILE=%%~fF\"\n        goto update\n    )\n)\n\necho No menu file found, skipping update.\ngoto restart\n\n:update\necho Found menu file: \"%MENU_FILE%\"\n\nset \"DOWNLOAD_NAME=Seralyth-Reborn\"\necho %MENU_FILE% | find /I \"Legal\" >nul\nif %ERRORLEVEL%==0 set \"DOWNLOAD_NAME=Seralyth-Reborn-Legal\"\n\necho Downloading latest release of %DOWNLOAD_NAME%...\n\ncurl -L -o \"%MENU_FILE%\" ^\n\"https://github.com/Seralyth/Seralyth-Menu/releases/latest/download/%DOWNLOAD_NAME%.dll\"\n\n:WAIT_LOOP\ntasklist /FI \"IMAGENAME eq Gorilla Tag.exe\" | find /I \"Gorilla Tag.exe\" >nul\nif %ERRORLEVEL%==0 (\n    timeout /t 1 >nul\n    goto WAIT_LOOP\n)\n\n:restart\necho Launching Gorilla Tag...\nstart steam://run/1533390\npause\nexit";
				string text3 = "SeralythReborn/UpdateScript.bat";
				File.WriteAllText(text3, contents);
				Process.Start(FileUtilities.GetGamePath() + "/" + text3);
				Application.Quit();
				return;
			}
			if (operatingSystemFamily != OperatingSystemFamily.Linux)
			{
				return;
			}
			string text4 = "";
			foreach (string text5 in "\n                                            %%%%%                                                   \n                                           %%% %%%%                                                 \n                                         %%%      %%%%                                              \n                                        %%%         %%%%        %%%  %                              \n                                      %%%%            %%%%%%%% %%%%  %%                             \n                                     %%%        %#####% %%%%%        %%                             \n                                    %%%       ############ %%%                                      \n                                  %%%       ######     %###  %%%%     %%%                           \n                                %%%%       ######        ###   %#%%    %%                           \n                             %%%#%        ######         ###%    %#%%                               \n                       %%%%  %%#%         ######         %###      %##% %%                          \n                 %%%%  %%   %##           ######%         ##%         %###%                         \n                           %#%             ######        ###            ###%                        \n                         %##%              %######%    #####              ###%                      \n#%   %##                  #######%                        ###                    \n                   %% %##                     %#######%                        ###%                 \n###                        %########%                       ###%               \n###                            %#######%                       %##%             \n                  %##                                %#######%                        ###           \n                %##%                                   %#######%                     ###%           \n###                   %##########%        #######%                   ###             \n##%                  %####%    %####        %######%                ###               \n###                  %###%        %##%         %######%              ###                \n###                 ###%          %%%           %######%            ##%                 \n###              %###                          #######          ####                  \n                %###           ####                          #######        %###                    \n####         ####                          #######       ###   ##                 \n                    %###       ####                         %######       ##%    ##%                \n###      ###                         ######      ###                         \n                         %###   ####                       ######      ###        %%%               \n####  %####                   %######     ###           #%               \n                            %%###% ####%              ########      ##%         %%%                 \n###%%######%%    %#########%      ###     %%%% %%%%                 \n                             %#   %### %###############%         ##%%%%% %%%%                       \n                              %%    %##%                       %##  %                               \n                                       %##                    %#%                                   \n                               %%        %#%%               %%%%                                    \n                               %%%         %%#%            %%%                                      \n                                      %%%%%  %%%%        %%%%                                       \n                                 %%%%           %%%     %%%                                         \n                                                  %%%% %%%                                          \n                                                    %%%%                                            ".Split("\n", StringSplitOptions.None))
			{
				text4 = string.Concat(new string[]
				{
					text4,
					Environment.NewLine,
					" \"    ",
					text5,
					" \""
				});
			}
			string contents2 = "#!/bin/bash\nclear\necho " + text4 + "\necho\necho \"Your menu is updating, please wait...\"\necho\n\nBASE_DIR=\"$(cd \"$(dirname \"$0\")/..\" && pwd)/\"\nPLUGIN_PATH=\"$BASE_DIR/BepInEx/plugins\"\nMODS_PATH=\"$BASE_DIR/Mods\"\n\nMENU_FILE=\"\"\n\nfor f in \"$PLUGIN_PATH\"/*SeralythReborn*Menu*.dll \"$MODS_PATH\"/*SeralythReborn*Menu*.dll; do\n    if [ -f \"$f\" ]; then\n        MENU_FILE=\"$f\"\n        break\n    fi\ndone\n\nif [ -z \"$MENU_FILE\" ]; then\n    echo \"No menu file found, skipping update.\"\nelse\n    echo \"Found menu file: $MENU_FILE\"\n\n    DOWNLOAD_NAME=\"Seralyth-Reborn\"\n    if echo \"$MENU_FILE\" | grep -qi \"Legal\"; then\n        DOWNLOAD_NAME=\"Seralyth-Reborn-Legal\"\n    fi\n\n    echo \"Downloading latest release of $DOWNLOAD_NAME...\"\n    curl -L -o \"$MENU_FILE\" \\\n    \"https://github.com/Seralyth/Seralyth-Menu/releases/latest/download/${DOWNLOAD_NAME}.dll\"\nfi\n\nwhile pgrep -f \"GorillaTag.exe\" > /dev/null; do\n    sleep 1\ndone\n\necho \"Launching Gorilla Tag...\"\nxdg-open \"steam://run/1533390\"\nread -n 1 -s -r -p \"Press any key to continue . . .\"\nexit 0";
			string text6 = "SeralythReborn/UpdateScript.sh";
			File.WriteAllText(text6, contents2);
			Process.Start("chmod", "+x \"" + text6 + "\"");
			Process.Start(new ProcessStartInfo
			{
				FileName = "/bin/bash",
				Arguments = "\"" + text6 + "\"",
				UseShellExecute = false
			});
			Application.Quit();
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00056E9A File Offset: 0x0005509A
		public static void JoystickMenuOff()
		{
			Main.joystickMenu = false;
			Main.joystickOpen = false;
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00056EA8 File Offset: 0x000550A8
		public static void PhysicalMenuOn()
		{
			Main.physicalMenu = true;
			Main.physicalOpenPosition = Vector3.zero;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00056EBA File Offset: 0x000550BA
		public static void PhysicalMenuOff()
		{
			Main.physicalMenu = false;
			Main.physicalOpenPosition = Vector3.zero;
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00056ECC File Offset: 0x000550CC
		public static void WatchMenuOn()
		{
			Main.isSearching = false;
			Main.watchMenu = true;
			Main.Watches[0].gameObject.SetActive(true);
			Main.Watches[0].indicator.gameObject.SetActive(true);
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00056F0C File Offset: 0x0005510C
		public static void CheckWatchMenu()
		{
			if (Main.watchTimer == 0f)
			{
				Main.watchTimer = Time.time + 7f;
			}
			if (Main.leftJoystick.sqrMagnitude > 0.010000001f)
			{
				Main.watchTimer = 0f;
				Main.watchUsed = true;
				return;
			}
			if (!Main.watchUsed && Time.time >= Main.watchTimer)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>WATCH</color><color=grey>]</color> Seems that you got stuck using Watch Menu, automatically disabling..", -1, true);
				Main.Toggle("Watch Menu", false, false);
			}
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00056F82 File Offset: 0x00055182
		public static void WatchMenuOff()
		{
			Main.watchMenu = false;
			Main.watchUsed = false;
			Main.watchTimer = 0f;
			Main.Watches[0].gameObject.SetActive(false);
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00056FB0 File Offset: 0x000551B0
		public static void ApplyMenuLanguage(int index)
		{
			Settings.langInd = index;
			TranslationManager.translateCache.Clear();
			TranslationManager.language = Settings.LanguageCodes[index];
			Main.translate = (index != 0);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00056FD7 File Offset: 0x000551D7
		public static void ApplyMenuButton(int index)
		{
			Main.menuButtonIndex = index;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00056FDF File Offset: 0x000551DF
		public static int ThemeCount
		{
			get
			{
				return Settings.Themes.Count;
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00056FEC File Offset: 0x000551EC
		public static void ApplyMenuTheme(int themeType)
		{
			Main.themeType = themeType;
			if (Buttons.GetIndex("Custom Menu Theme").enabled)
			{
				return;
			}
			if (themeType > Settings.Themes.Count)
			{
				return;
			}
			Settings.ThemeDefinition themeDefinition = Settings.Themes[themeType];
			Main.backgroundColor = themeDefinition.Background();
			Main.menuBackgroundColor = ((themeDefinition.MenuBackground != null) ? themeDefinition.MenuBackground() : Main.backgroundColor);
			Main.buttonColors = themeDefinition.ButtonColors();
			Main.textColors = themeDefinition.TextColors();
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0005707A File Offset: 0x0005527A
		public static void ApplyMenuScale(int index)
		{
			Settings.menuScaleIndex = index;
			Main.menuScale = (float)index / 10f;
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0005708F File Offset: 0x0005528F
		public static void ApplyNotificationScale(int index)
		{
			Settings.notificationScaleIndex = index;
			Main.notificationScale = index * 5;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0005709F File Offset: 0x0005529F
		public static void ApplyArraylistScale(int index)
		{
			Settings.arraylistScaleIndex = index;
			Main.arraylistScale = index * 5;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x000570AF File Offset: 0x000552AF
		public static void ApplyOverlayScale(int index)
		{
			Settings.overlayScaleIndex = index;
			Main.overlayScale = index * 5;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x000570BF File Offset: 0x000552BF
		public static void ChangeCustomMenuTheme()
		{
			Settings.previousPage = Main.pageNumber;
			Settings.CustomMenuThemePage();
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x000570D0 File Offset: 0x000552D0
		public static void CustomMenuThemePage()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Custom Menu Theme";
			buttonInfo.method = delegate()
			{
				Settings.ExitCustomMenuTheme();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the settings menu.";
			list.Add(buttonInfo);
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "Background";
			buttonInfo2.method = delegate()
			{
				Settings.CMTBackground();
			};
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Choose what segment of the background you would like to modify.";
			list.Add(buttonInfo2);
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Buttons";
			buttonInfo3.method = delegate()
			{
				Settings.CMTButton();
			};
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Choose what segment of the button you would like to modify.";
			list.Add(buttonInfo3);
			ButtonInfo buttonInfo4 = new ButtonInfo();
			buttonInfo4.buttonText = "Text";
			buttonInfo4.method = delegate()
			{
				Settings.CMTText();
			};
			buttonInfo4.isTogglable = false;
			buttonInfo4.toolTip = "Choose what segment of the text you would like to modify.";
			list.Add(buttonInfo4);
			List<ButtonInfo> list2 = list;
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00057238 File Offset: 0x00055438
		public static void CMTBackground()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Background";
			buttonInfo.method = delegate()
			{
				Settings.CustomMenuThemePage();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the customize menu.";
			list.Add(buttonInfo);
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "First Color";
			buttonInfo2.method = delegate()
			{
				Settings.CMTBackgroundFirst();
			};
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Change the color of the first color of the background.";
			list.Add(buttonInfo2);
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Second Color";
			buttonInfo3.method = delegate()
			{
				Settings.CMTBackgroundSecond();
			};
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Change the color of the second color of the background.";
			list.Add(buttonInfo3);
			List<ButtonInfo> list2 = list;
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00057354 File Offset: 0x00055554
		private static List<ButtonInfo> CreateColorButtons(Func<Color> getColor, Action<Color> setColor, string tooltipTarget)
		{
			ButtonInfo previewButton = new ButtonInfo
			{
				buttonText = "PreviewLabel",
				overlapText = "<color=#" + Main.ColorToHex(getColor()) + ">Preview</color>",
				label = true
			};
			ButtonInfo item = ButtonHelper.CreateNumeric("Red", 0, 10, (int)Math.Round((double)(getColor().r * 10f)), delegate(int v)
			{
				base.<CreateColorButtons>g__ApplyChannel|1(0, v);
			}, (int v) => v.ToString(), "Change the red of " + tooltipTarget + ".", false, null, delegate(bool _)
			{
				base.<CreateColorButtons>g__RefreshPreview|0();
			}, null, true);
			ButtonInfo item2 = ButtonHelper.CreateNumeric("Green", 0, 10, (int)Math.Round((double)(getColor().g * 10f)), delegate(int v)
			{
				base.<CreateColorButtons>g__ApplyChannel|1(1, v);
			}, (int v) => v.ToString(), "Change the green of " + tooltipTarget + ".", false, null, delegate(bool _)
			{
				base.<CreateColorButtons>g__RefreshPreview|0();
			}, null, true);
			ButtonInfo item3 = ButtonHelper.CreateNumeric("Blue", 0, 10, (int)Math.Round((double)(getColor().b * 10f)), delegate(int v)
			{
				base.<CreateColorButtons>g__ApplyChannel|1(2, v);
			}, (int v) => v.ToString(), "Change the blue of " + tooltipTarget + ".", false, null, delegate(bool _)
			{
				base.<CreateColorButtons>g__RefreshPreview|0();
			}, null, true);
			return new List<ButtonInfo>
			{
				item,
				item2,
				item3,
				previewButton
			};
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00057540 File Offset: 0x00055740
		public static void CMTBackgroundFirst()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit First Color";
			buttonInfo.method = delegate()
			{
				Settings.CMTBackground();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the background menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.backgroundColor.GetColor(0), delegate(Color c)
			{
				Main.backgroundColor.SetColor(0, c, true);
			}, "the first color of the background"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00057610 File Offset: 0x00055810
		public static void CMTBackgroundSecond()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Second Color";
			buttonInfo.method = delegate()
			{
				Settings.CMTBackground();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the background menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.backgroundColor.GetColor(1), delegate(Color c)
			{
				Main.backgroundColor.SetColor(1, c, true);
			}, "the second color of the background"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x000576E0 File Offset: 0x000558E0
		public static void CMTButtonEnabledFirst()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit First Color";
			buttonInfo.method = delegate()
			{
				Settings.CMTButtonEnabled();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the enabled button menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.buttonColors[1].GetColor(0), delegate(Color c)
			{
				Main.buttonColors[1].SetColor(0, c, true);
			}, "the first color of the enabled button color"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x000577B0 File Offset: 0x000559B0
		public static void CMTButtonEnabledSecond()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Second Color";
			buttonInfo.method = delegate()
			{
				Settings.CMTButtonEnabled();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the enabled button menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.buttonColors[1].GetColor(1), delegate(Color c)
			{
				Main.buttonColors[1].SetColor(1, c, true);
			}, "the second color of the enabled button color"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00057880 File Offset: 0x00055A80
		public static void CMTButtonDisabledFirst()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit First Color";
			buttonInfo.method = delegate()
			{
				Settings.CMTButtonDisabled();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the disabled button menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.buttonColors[0].GetColor(0), delegate(Color c)
			{
				Main.buttonColors[0].SetColor(0, c, true);
			}, "the first color of the disabled button color"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00057950 File Offset: 0x00055B50
		public static void CMTButtonDisabledSecond()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Second Color";
			Action method;
			if ((method = Settings.<>O.<3>__CMTButtonDisabled) == null)
			{
				method = (Settings.<>O.<3>__CMTButtonDisabled = new Action(Settings.CMTButtonDisabled));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the disabled button menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.buttonColors[0].GetColor(1), delegate(Color c)
			{
				Main.buttonColors[0].SetColor(1, c, true);
			}, "the second color of the disabled button color"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00057A1C File Offset: 0x00055C1C
		public static void CMTTextTitle()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Title";
			Action method;
			if ((method = Settings.<>O.<4>__CMTText) == null)
			{
				method = (Settings.<>O.<4>__CMTText = new Action(Settings.CMTText));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the text menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.textColors[0].GetColor(0), delegate(Color c)
			{
				Main.textColors[0].SetColors(c);
			}, "the title color"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00057AE8 File Offset: 0x00055CE8
		public static void CMTTextEnabled()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Second Color";
			buttonInfo.method = delegate()
			{
				Settings.CMTText();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the text menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.textColors[2].GetColor(0), delegate(Color c)
			{
				Main.textColors[2].SetColors(c);
			}, "the enabled text color"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00057BB8 File Offset: 0x00055DB8
		public static void CMTTextDisabled()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Second Color";
			buttonInfo.method = delegate()
			{
				Settings.CMTText();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the text menu.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Settings.CreateColorButtons(() => Main.textColors[1].GetColor(0), delegate(Color c)
			{
				Main.textColors[1].SetColors(c);
			}, "the disabled text color"));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00057C88 File Offset: 0x00055E88
		public static void CMTButton()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Buttons";
			Action method;
			if ((method = Settings.<>O.<5>__CustomMenuThemePage) == null)
			{
				method = (Settings.<>O.<5>__CustomMenuThemePage = new Action(Settings.CustomMenuThemePage));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the customize menu.";
			list.Add(buttonInfo);
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "Enabled";
			Action method2;
			if ((method2 = Settings.<>O.<6>__CMTButtonEnabled) == null)
			{
				method2 = (Settings.<>O.<6>__CMTButtonEnabled = new Action(Settings.CMTButtonEnabled));
			}
			buttonInfo2.method = method2;
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Choose what type of button color to modify.";
			list.Add(buttonInfo2);
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Disabled";
			Action method3;
			if ((method3 = Settings.<>O.<3>__CMTButtonDisabled) == null)
			{
				method3 = (Settings.<>O.<3>__CMTButtonDisabled = new Action(Settings.CMTButtonDisabled));
			}
			buttonInfo3.method = method3;
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Change the color of the second color of the background.";
			list.Add(buttonInfo3);
			List<ButtonInfo> list2 = list;
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00057D98 File Offset: 0x00055F98
		public static void CMTButtonEnabled()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Enabled";
			Action method;
			if ((method = Settings.<>O.<7>__CMTButton) == null)
			{
				method = (Settings.<>O.<7>__CMTButton = new Action(Settings.CMTButton));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the customize menu.";
			list.Add(buttonInfo);
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "First Color";
			Action method2;
			if ((method2 = Settings.<>O.<8>__CMTButtonEnabledFirst) == null)
			{
				method2 = (Settings.<>O.<8>__CMTButtonEnabledFirst = new Action(Settings.CMTButtonEnabledFirst));
			}
			buttonInfo2.method = method2;
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Change the color of the first color of the enabled button color.";
			list.Add(buttonInfo2);
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Second Color";
			buttonInfo3.method = delegate()
			{
				Settings.CMTButtonEnabledSecond();
			};
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Change the color of the second color of the enabled button color.";
			list.Add(buttonInfo3);
			List<ButtonInfo> list2 = list;
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00057EAC File Offset: 0x000560AC
		public static void CMTButtonDisabled()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Enabled";
			buttonInfo.method = delegate()
			{
				Settings.CMTButton();
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the customize menu.";
			list.Add(buttonInfo);
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "First Color";
			buttonInfo2.method = delegate()
			{
				Settings.CMTButtonDisabledFirst();
			};
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Change the color of the first color of the disabled button color.";
			list.Add(buttonInfo2);
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Second Color";
			buttonInfo3.method = delegate()
			{
				Settings.CMTButtonDisabledSecond();
			};
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Change the color of the second color of the disabled button color.";
			list.Add(buttonInfo3);
			List<ButtonInfo> list2 = list;
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00057FC8 File Offset: 0x000561C8
		public static void CMTText()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Text";
			Action method;
			if ((method = Settings.<>O.<5>__CustomMenuThemePage) == null)
			{
				method = (Settings.<>O.<5>__CustomMenuThemePage = new Action(Settings.CustomMenuThemePage));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the customize menu.";
			list.Add(buttonInfo);
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "Title";
			Action method2;
			if ((method2 = Settings.<>O.<9>__CMTTextTitle) == null)
			{
				method2 = (Settings.<>O.<9>__CMTTextTitle = new Action(Settings.CMTTextTitle));
			}
			buttonInfo2.method = method2;
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Change the color of the title.";
			list.Add(buttonInfo2);
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Enabled";
			Action method3;
			if ((method3 = Settings.<>O.<10>__CMTTextEnabled) == null)
			{
				method3 = (Settings.<>O.<10>__CMTTextEnabled = new Action(Settings.CMTTextEnabled));
			}
			buttonInfo3.method = method3;
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Change the color of the enabled text.";
			list.Add(buttonInfo3);
			ButtonInfo buttonInfo4 = new ButtonInfo();
			buttonInfo4.buttonText = "Disabled";
			Action method4;
			if ((method4 = Settings.<>O.<11>__CMTTextDisabled) == null)
			{
				method4 = (Settings.<>O.<11>__CMTTextDisabled = new Action(Settings.CMTTextDisabled));
			}
			buttonInfo4.method = method4;
			buttonInfo4.isTogglable = false;
			buttonInfo4.toolTip = "Change the color of the disabled text.";
			list.Add(buttonInfo4);
			List<ButtonInfo> list2 = list;
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0005811F File Offset: 0x0005631F
		public static void ExitCustomMenuTheme()
		{
			Main.pageNumber = Settings.previousPage;
			Buttons.CurrentCategoryName = "Menu Settings";
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00058138 File Offset: 0x00056338
		public static void ApplyTheme(Preferences.CustomThemeData theme)
		{
			Main.backgroundColor.SetColor(0, theme.backgroundFirst.ToColor32(), true);
			Main.backgroundColor.SetColor(1, theme.backgroundSecond.ToColor32(), true);
			Main.buttonColors[0].SetColor(0, theme.buttonDisabledFirst.ToColor32(), true);
			Main.buttonColors[0].SetColor(1, theme.buttonDisabledSecond.ToColor32(), true);
			Main.buttonColors[1].SetColor(0, theme.buttonEnabledFirst.ToColor32(), true);
			Main.buttonColors[1].SetColor(1, theme.buttonEnabledSecond.ToColor32(), true);
			Main.textColors[0].SetColors(theme.textTitle.ToColor32());
			Main.textColors[1].SetColors(theme.textDisabled.ToColor32());
			Main.textColors[2].SetColors(theme.textEnabled.ToColor32());
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0005824C File Offset: 0x0005644C
		public static void ReadCustomTheme()
		{
			Preferences.CustomThemeData customTheme = Preferences.GetCustomTheme();
			if (customTheme != null)
			{
				Settings.ApplyTheme(customTheme);
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00058268 File Offset: 0x00056468
		public static void ImportCustomTheme(Preferences.CustomThemeData theme)
		{
			Settings.ApplyTheme(theme);
			Preferences.SaveCustomTheme(theme);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00058278 File Offset: 0x00056478
		public static Preferences.CustomThemeData ExportCustomTheme()
		{
			return new Preferences.CustomThemeData
			{
				backgroundFirst = new Preferences.RgbColor(Main.backgroundColor.GetColor(0)),
				backgroundSecond = new Preferences.RgbColor(Main.backgroundColor.GetColor(1)),
				buttonDisabledFirst = new Preferences.RgbColor(Main.buttonColors[0].GetColor(0)),
				buttonDisabledSecond = new Preferences.RgbColor(Main.buttonColors[0].GetColor(1)),
				buttonEnabledFirst = new Preferences.RgbColor(Main.buttonColors[1].GetColor(0)),
				buttonEnabledSecond = new Preferences.RgbColor(Main.buttonColors[1].GetColor(1)),
				textTitle = new Preferences.RgbColor(Main.textColors[0].GetColor(0)),
				textDisabled = new Preferences.RgbColor(Main.textColors[1].GetColor(0)),
				textEnabled = new Preferences.RgbColor(Main.textColors[2].GetColor(0))
			};
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0005835E File Offset: 0x0005655E
		public static void WriteCustomTheme()
		{
			Preferences.SaveCustomTheme(Settings.ExportCustomTheme());
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0005836A File Offset: 0x0005656A
		public static void CustomMenuTheme()
		{
			if (Preferences.GetCustomTheme() == null)
			{
				Settings.WriteCustomTheme();
			}
			Settings.ReadCustomTheme();
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0005837D File Offset: 0x0005657D
		public static void FixTheme()
		{
			Main.themeType--;
			Buttons.GetIndex("Change Menu Theme").cycleValue(true);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x000583A0 File Offset: 0x000565A0
		public static void CustomMenuBackground()
		{
			if (!File.Exists("SeralythReborn/CustomBackground.png"))
			{
				AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/CustomBackground.png", "CustomBackground.png");
			}
			AssetUtilities.textureFileDirectory.Remove("CustomBackground.png");
			Main.doCustomMenuBackground = true;
			Main.customMenuBackgroundImage = AssetUtilities.LoadTextureFromFile("CustomBackground.png");
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x000583EE File Offset: 0x000565EE
		public static void FixMenuBackground()
		{
			Main.customMenuBackgroundImage = null;
			Main.doCustomMenuBackground = false;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x000583FC File Offset: 0x000565FC
		public static void EnableWatermark()
		{
			if (Buttons.GetIndex("Custom Watermark").enabled)
			{
				if (!File.Exists("SeralythReborn/CustomWatermark.png"))
				{
					AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/CustomWatermark.png", "CustomWatermark.png");
				}
				AssetUtilities.textureFileDirectory.Remove("CustomWatermark.png");
				Main.customWatermark = AssetUtilities.LoadTextureFromFile("CustomWatermark.png");
				return;
			}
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
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x000584D1 File Offset: 0x000566D1
		public static void CustomWatermark()
		{
			if (!File.Exists("SeralythReborn/CustomWatermark.png"))
			{
				AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/CustomWatermark.png", "CustomWatermark.png");
			}
			AssetUtilities.textureFileDirectory.Remove("CustomWatermark.png");
			Main.customWatermark = AssetUtilities.LoadTextureFromFile("CustomWatermark.png");
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00058510 File Offset: 0x00056710
		public static void CustomFontType()
		{
			string text = "SeralythReborn/CustomFont.ttf";
			if (!File.Exists(text))
			{
				LogManager.Log("Downloading CustomFont.ttf");
				new WebClient().DownloadFile("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Fonts/LiberationSans.ttf", text);
			}
			Settings.chosenFont = TMP_FontAsset.CreateFontAsset(new Font(FileUtilities.GetGamePath() + "/" + text));
			Settings.PersistCustomFont();
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00058569 File Offset: 0x00056769
		public static void PersistCustomFont()
		{
			if (Main.activeFont != Settings.chosenFont)
			{
				Main.activeFont = Settings.chosenFont;
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00058586 File Offset: 0x00056786
		public static void DisableCustomFont()
		{
			Main.fontCycle--;
			Buttons.GetIndex("Change Font Type").cycleValue(true);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x000585A9 File Offset: 0x000567A9
		public static void ApplyPageType(int index)
		{
			Main.pageButtonType = index;
			Main.buttonOffset = ((index == 2) ? 2 : 0);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x000585BE File Offset: 0x000567BE
		public static void ApplyPageSize(int index)
		{
			Main._pageSize = index;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000585C6 File Offset: 0x000567C6
		public static void ApplyCharacterDistance(int index)
		{
			Main.characterDistance = index;
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000585CE File Offset: 0x000567CE
		public static void ApplyArrowType(int index)
		{
			Main.arrowType = index;
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x000585D8 File Offset: 0x000567D8
		public static void ApplyFontType(int index)
		{
			Main.fontCycle = index;
			switch (index)
			{
			case 0:
				Main.activeFont = Main.AgencyFB;
				return;
			case 1:
				Main.activeFont = Main.FreeSans;
				return;
			case 2:
				Main.activeFont = Main.DejaVuSans;
				return;
			case 3:
				Main.activeFont = Main.Utopium;
				return;
			case 4:
				Main.activeFont = Main.ComicSans;
				return;
			case 5:
				Main.activeFont = Main.CascadiaMono;
				return;
			case 6:
				Main.activeFont = Main.Candara;
				return;
			case 7:
				Main.activeFont = Main.MSGothic;
				return;
			case 8:
				Main.activeFont = Main.Anton;
				return;
			case 9:
				Main.activeFont = Main.SimSun;
				return;
			case 10:
				Main.activeFont = Main.Minecraft;
				return;
			case 11:
				Main.activeFont = Main.Terminal;
				return;
			case 12:
				Main.activeFont = Main.OpenDyslexic;
				return;
			case 13:
				Main.activeFont = Main.Taiko;
				return;
			case 14:
				Main.activeFont = Main.LiberationSans;
				return;
			default:
				return;
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x000586D2 File Offset: 0x000568D2
		public static void ChangeFontRapid()
		{
			if (Time.time > Settings.fontTime)
			{
				Buttons.GetIndex("Change Font Type").cycleValue(true);
				Settings.fontTime = Time.time + 0.4f;
				Main.ReloadMenu();
			}
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0005870C File Offset: 0x0005690C
		public static void ApplyFontStyleType(int index)
		{
			Settings.fontStyleType = index;
			FontStyles activeFontStyle;
			switch (index)
			{
			case 0:
				activeFontStyle = FontStyles.Normal;
				break;
			case 1:
				activeFontStyle = FontStyles.Bold;
				break;
			case 2:
				activeFontStyle = FontStyles.Italic;
				break;
			case 3:
				activeFontStyle = (FontStyles.Bold | FontStyles.Italic);
				break;
			default:
				activeFontStyle = FontStyles.Normal;
				break;
			}
			Main.activeFontStyle = activeFontStyle;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0005874F File Offset: 0x0005694F
		public static void ApplyInputTextColor(int index)
		{
			Settings.inputTextColorInt = index;
			Main.inputTextColor = Settings.RealInputColors[index];
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00058763 File Offset: 0x00056963
		public static void ApplyPCUI(int index)
		{
			Main.pcbg = index;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0005876B File Offset: 0x0005696B
		public static void ApplyJoystickMenuPosition(int index)
		{
			Main.joystickMenuPosition = index;
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00058773 File Offset: 0x00056973
		public static void ApplyNotificationTime(int index)
		{
			Main.notificationDecayTime = index * 1000;
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00058781 File Offset: 0x00056981
		public static void ApplyNotificationSound(string soundName)
		{
			SoundManager.DefaultSounds["Notification"] = soundName;
			Buttons.GetIndex("Change Notification Sound").overlapText = "Change Notification Sound <color=grey>[</color><color=green>" + soundName + "</color><color=grey>]</color>";
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x000587B4 File Offset: 0x000569B4
		public static void ChangeNotificationSound(bool positive = true, bool fromMenu = false)
		{
			string[] array = Enumerable.ToArray<string>(SoundManager.Sounds["Notifications"].Keys);
			string value = SoundManager.DefaultSounds["Notification"];
			int num = Array.IndexOf<string>(array, value);
			if (num < 0)
			{
				num = 0;
			}
			num = ButtonHelper.Wrap(num, 0, array.Length - 1, positive);
			string text = array[num];
			Settings.ApplyNotificationSound(text);
			Buttons.GetIndex("Change Notification Sound").value = text;
			if (!fromMenu)
			{
				return;
			}
			GameObject audioManager = Main.audioManager;
			AudioSource audioSource = (audioManager != null) ? audioManager.GetComponent<AudioSource>() : null;
			if (audioSource != null)
			{
				audioSource.Stop();
			}
			SoundManager.Play(SoundManager.DefaultSounds["Notification"], null, null, null, false, false, false, true);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0005885C File Offset: 0x00056A5C
		public static void ApplyNarrationVoice(int index)
		{
			Main.narratorIndex = index;
			Main.narratorName = Settings.NarratorNames[index];
			if (Settings.krec != null && Settings.krec.IsRunning && Time.time > Settings.dRestartTime)
			{
				Settings.DictationRestart();
				Settings.dRestartTime = Time.time + 1f;
			}
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x000588B0 File Offset: 0x00056AB0
		public static void KickToSpecificRoom()
		{
			if (Time.time < Main.timeMenuStarted + 5f)
			{
				return;
			}
			Main.PromptText("What would you like the room code to be?", delegate
			{
				Overpowered.specificRoom = Main.keyboardInput.ToUpper();
			}, delegate
			{
				Main.Toggle("Kick to Specific Room", false, false);
			}, "Done", "Cancel");
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00058924 File Offset: 0x00056B24
		public static void ApplyPointerPosition(int index)
		{
			Main.pointerIndex = index;
			Main.pointerOffset = Settings.PointerPositions[index];
			try
			{
				Main.reference.transform.localPosition = Main.pointerOffset;
			}
			catch
			{
			}
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00058970 File Offset: 0x00056B70
		public static void ApplyGunVariation(int index)
		{
			Main.gunVariation = index;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00058978 File Offset: 0x00056B78
		public static void ApplyGunDirection(int index)
		{
			Main.GunDirection = index;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00058980 File Offset: 0x00056B80
		public static void ApplyGunLineQuality(int index)
		{
			Settings.gunLineQualityIndex = index;
			Main.GunLineQuality = Settings.GunQualityValues[index];
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00058994 File Offset: 0x00056B94
		public static void FreezePlayerInMenu()
		{
			if (Main.physicalMenu ? Main.isMenuButtonHeld : (Main.menu != null))
			{
				if (Main.closePosition == Vector3.zero)
				{
					Main.closePosition = GorillaTagger.Instance.rigidbody.transform.position;
				}
				else
				{
					GorillaTagger.Instance.rigidbody.transform.position = Main.closePosition;
				}
				GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(0f, 0f, 0f);
				return;
			}
			Main.closePosition = Vector3.zero;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00058A2F File Offset: 0x00056C2F
		public static void FreezeRigInMenu()
		{
			if (Main.menu != null)
			{
				if (!Settings.currentmentalstate)
				{
					Settings.currentmentalstate = true;
					VRRig.LocalRig.enabled = false;
					return;
				}
			}
			else if (Settings.currentmentalstate)
			{
				Settings.currentmentalstate = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00058A70 File Offset: 0x00056C70
		public static void DisorganizeMenu()
		{
			if (!Main.disorganized)
			{
				Main.disorganized = true;
				foreach (ButtonInfo[] array in Buttons.buttons)
				{
					if (array.Length != 0)
					{
						for (int j = 0; j < array.Length; j++)
						{
							Buttons.buttons[Buttons.GetCategory("Main")] = Enumerable.ToArray<ButtonInfo>(Enumerable.Concat<ButtonInfo>(Buttons.buttons[Buttons.GetCategory("Main")], new ButtonInfo[]
							{
								array[j]
							}));
						}
						Array.Clear(array, 0, array.Length);
					}
				}
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00058AF4 File Offset: 0x00056CF4
		public static void AnnoyingModeOff()
		{
			Main.annoyingMode = false;
			Main.themeType--;
			Buttons.GetIndex("Change Menu Theme").cycleValue(true);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00058B1D File Offset: 0x00056D1D
		public static void DisablePageButtons()
		{
			if (Buttons.GetIndex("Joystick Menu").enabled)
			{
				Main.disablePageButtons = true;
				return;
			}
			Buttons.GetIndex("Disable Page Buttons").SetEnabled(false, true);
			Main.ReloadMenu();
			NotificationManager.SendNotification("<color=grey>[</color><color=red>DISABLE</color><color=grey>]</color> Disable Page Buttons can only be used when using Joystick Menu.", -1, true);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00058B5C File Offset: 0x00056D5C
		public static void CustomMenuName()
		{
			if (Time.time > Main.timeMenuStarted + 10f)
			{
				string message = "Would you like to set a custom menu name right now?";
				Action accept = delegate()
				{
					Main.PromptSingleText("What would you like to set the menu name to?", delegate
					{
						File.WriteAllText("SeralythReborn/SeralythReborn_CustomMenuName.txt", Main.keyboardInput);
						Settings.<CustomMenuName>g__Apply|129_1();
						Main.PromptSingle("You can always change this again by re-enabling the mod or changing it in the SeralythReborn folder! (located in the Gorilla Tag installation folder)", null, "Ok");
					}, "Ok");
				};
				Action decline;
				if ((decline = Settings.<>O.<12>__Apply) == null)
				{
					decline = (Settings.<>O.<12>__Apply = new Action(Settings.<CustomMenuName>g__Apply|129_1));
				}
				Main.Prompt(message, accept, decline, "Yes", "No");
				Settings.<CustomMenuName>g__Apply|129_1();
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00058BD0 File Offset: 0x00056DD0
		public static void CheckFocus()
		{
			if (!Application.isFocused && Settings.lastFocused && Time.time > Main.timeMenuStarted + 5f)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not focused on Gorilla Tag. Voice transcription mods will not function. Please focus/click on the game.", -1, true);
			}
			Settings.lastFocused = Application.isFocused;
			if (Application.isFocused && Settings.lastFocused)
			{
				Settings.DictationRestart();
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00058C28 File Offset: 0x00056E28
		public static void VoiceRecognitionOn()
		{
			if (!File.Exists("SeralythReborn/SeralythReborn_Keywords.txt"))
			{
				File.WriteAllLines("SeralythReborn/SeralythReborn_Keywords.txt", Settings.keyWords);
			}
			Settings.keyWords = File.ReadAllLines("SeralythReborn/SeralythReborn_Keywords.txt");
			Settings.mainPhrases = new KeywordRecognizer(Settings.keyWords);
			PhraseRecognizer phraseRecognizer = Settings.mainPhrases;
			PhraseRecognizer.PhraseRecognizedDelegate value;
			if ((value = Settings.<>O.<13>__ModRecognition) == null)
			{
				value = (Settings.<>O.<13>__ModRecognition = new PhraseRecognizer.PhraseRecognizedDelegate(Settings.ModRecognition));
			}
			phraseRecognizer.OnPhraseRecognized += value;
			Settings.mainPhrases.Start();
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00058CA0 File Offset: 0x00056EA0
		public static void ModRecognition(PhraseRecognizedEventArgs args)
		{
			Settings.mainPhrases.Stop();
			if (!Buttons.GetIndex("Chain Voice Commands").enabled)
			{
				Settings.timeoutCoroutine = CoroutineManager.instance.StartCoroutine(Settings.Timeout(string.Empty));
			}
			List<string> list = Enumerable.ToList<string>(Settings.cancelKeywords);
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				foreach (ButtonInfo buttonInfo in array)
				{
					string text = buttonInfo.overlapText ?? buttonInfo.buttonText;
					if (text.Contains(" <color"))
					{
						text = text.Split(" <color", StringSplitOptions.None)[0];
					}
					list.Add(text);
				}
			}
			Settings.modPhrases = new KeywordRecognizer(list.ToArray());
			PhraseRecognizer phraseRecognizer = Settings.modPhrases;
			PhraseRecognizer.PhraseRecognizedDelegate value;
			if ((value = Settings.<>O.<14>__ExecuteVoiceCommand) == null)
			{
				value = (Settings.<>O.<14>__ExecuteVoiceCommand = new PhraseRecognizer.PhraseRecognizedDelegate(Settings.ExecuteVoiceCommand));
			}
			phraseRecognizer.OnPhraseRecognized += value;
			Settings.modPhrases.Start();
			if (Main.dynamicSounds)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/select.ogg", "Audio/Menu/select.ogg", delegate(AudioClip clip)
				{
					Settings.DictationPlay(clip, (float)Main.buttonClickVolume / 10f);
				});
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=purple>VOICE</color><color=grey>]</color> Listening...", 3000, true);
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00058DDC File Offset: 0x00056FDC
		public static void ExecuteVoiceCommand(PhraseRecognizedEventArgs args)
		{
			if (!Buttons.GetIndex("Chain Voice Commands").enabled)
			{
				Settings.modPhrases.Stop();
				Settings.mainPhrases.Start();
				CoroutineManager.instance.StopCoroutine(Settings.timeoutCoroutine);
			}
			if (Enumerable.Contains<string>(Settings.cancelKeywords, args.text))
			{
				Settings.CancelModRecognition(args.text);
				return;
			}
			string text = null;
			bool flag = false;
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				if (flag)
				{
					break;
				}
				foreach (ButtonInfo buttonInfo in array)
				{
					if (flag)
					{
						break;
					}
					string text2 = buttonInfo.overlapText ?? buttonInfo.buttonText;
					if (text2.Contains(" <color"))
					{
						text2 = text2.Split(" <color", StringSplitOptions.None)[0];
					}
					if (args.text.ToLower() == text2.ToLower())
					{
						text = buttonInfo.buttonText;
						flag = true;
					}
					else if (args.text.Contains(text2.ToLower()))
					{
						text = buttonInfo.buttonText;
					}
				}
			}
			if (text != null)
			{
				ButtonInfo index = Buttons.GetIndex(text);
				NotificationManager.SendNotification(string.Concat(new string[]
				{
					"<color=grey>[</color><color=",
					index.enabled ? "red" : "green",
					">VOICE</color><color=grey>]</color> ",
					index.enabled ? "Disabling " : "Enabling ",
					index.overlapText ?? index.buttonText,
					"..."
				}), 3000, true);
				if (Main.dynamicSounds)
				{
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/confirm.ogg", "Audio/Menu/confirm.ogg", delegate(AudioClip clip)
					{
						Settings.DictationPlay(clip, (float)Main.buttonClickVolume / 10f);
					});
				}
				Main.Toggle(text, true, true);
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>VOICE</color><color=grey>]</color> No command found (" + args.text + ").", 3000, true);
			if (Main.dynamicSounds)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/close.ogg", "Audio/Menu/close.ogg", delegate(AudioClip clip)
				{
					Settings.DictationPlay(clip, (float)Main.buttonClickVolume / 10f);
				});
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00059016 File Offset: 0x00057216
		public static IEnumerator Timeout(string text)
		{
			Settings.<Timeout>d__140 <Timeout>d__ = new Settings.<Timeout>d__140(0);
			<Timeout>d__.text = text;
			return <Timeout>d__;
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00059028 File Offset: 0x00057228
		public static void CancelModRecognition(string text)
		{
			Settings.modPhrases.Stop();
			Settings.mainPhrases.Start();
			try
			{
				CoroutineManager.instance.StopCoroutine(Settings.timeoutCoroutine);
			}
			catch
			{
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=red>VOICE</color><color=grey>]</color> " + ((text == "i hate you") ? "I hate you too." : "Cancelling..."), 3000, true);
			if (Main.dynamicSounds)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/close.ogg", "Audio/Menu/close.ogg", delegate(AudioClip clip)
				{
					Settings.DictationPlay(clip, (float)Main.buttonClickVolume / 10f);
				});
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x000590D0 File Offset: 0x000572D0
		public static void VoiceRecognitionOff()
		{
			KeywordRecognizer keywordRecognizer = Settings.mainPhrases;
			if (keywordRecognizer != null)
			{
				keywordRecognizer.Dispose();
			}
			KeywordRecognizer keywordRecognizer2 = Settings.mainPhrases;
			if (keywordRecognizer2 != null)
			{
				keywordRecognizer2.Stop();
			}
			KeywordRecognizer keywordRecognizer3 = Settings.modPhrases;
			if (keywordRecognizer3 != null)
			{
				keywordRecognizer3.Dispose();
			}
			KeywordRecognizer keywordRecognizer4 = Settings.modPhrases;
			if (keywordRecognizer4 != null)
			{
				keywordRecognizer4.Stop();
			}
			Settings.mainPhrases = null;
			Settings.modPhrases = null;
			PhraseRecognitionSystem.Shutdown();
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0005912E File Offset: 0x0005732E
		public static IEnumerator DictationOn()
		{
			return new Settings.<DictationOn>d__148(0);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00059136 File Offset: 0x00057336
		public static IEnumerator DictationRecognizer()
		{
			return new Settings.<DictationRecognizer>d__149(0);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0005913E File Offset: 0x0005733E
		public static IEnumerator DictationRestart()
		{
			return new Settings.<DictationRestart>d__150(0);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00059146 File Offset: 0x00057346
		public static void DictationOff()
		{
			DictationRecognizer dictationRecognizer = Settings.drec;
			if (dictationRecognizer != null)
			{
				dictationRecognizer.Dispose();
			}
			DictationRecognizer dictationRecognizer2 = Settings.drec;
			if (dictationRecognizer2 != null)
			{
				dictationRecognizer2.Stop();
			}
			Settings.drec = null;
			PhraseRecognitionSystem.Shutdown();
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00059173 File Offset: 0x00057373
		public static void DictationPlay(AudioClip clip, float volume)
		{
			if (Buttons.GetIndex("Global Dynamic Sounds").enabled)
			{
				Sound.PlayAudio(clip, false);
				return;
			}
			Main.Play2DAudio(clip, volume);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00059195 File Offset: 0x00057395
		public static void ReloadOnCategoryChange()
		{
			Main.ReloadMenu();
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0005919C File Offset: 0x0005739C
		public static void EnableClickGUI()
		{
			Main.clickGUI = true;
			Main.ReloadMenu();
			Action value;
			if ((value = Settings.<>O.<15>__ReloadOnCategoryChange) == null)
			{
				value = (Settings.<>O.<15>__ReloadOnCategoryChange = new Action(Settings.ReloadOnCategoryChange));
			}
			Buttons.OnCategoryChanged += value;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x000591CC File Offset: 0x000573CC
		public static void DisableClickGUI()
		{
			Main.clickGUI = false;
			Action value;
			if ((value = Settings.<>O.<15>__ReloadOnCategoryChange) == null)
			{
				value = (Settings.<>O.<15>__ReloadOnCategoryChange = new Action(Settings.ReloadOnCategoryChange));
			}
			Buttons.OnCategoryChanged -= value;
			if (Settings.clickGuiLine != null)
			{
				Object.Destroy(Settings.clickGuiLine.gameObject);
				Settings.clickGuiLine = null;
			}
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00059224 File Offset: 0x00057424
		public static void InitializeClickGUI()
		{
			Settings.canvas = Main.menu.transform.Find("Canvas").GetComponent<Canvas>();
			if (!XRSettings.isDeviceActive)
			{
				Settings.canvas.renderMode = RenderMode.ScreenSpaceOverlay;
				Settings.canvas.sortingOrder = 1;
				Settings.canvas.gameObject.transform.Find("Main").AddComponent<UIDragWindow>();
			}
			Transform transform = Settings.canvas.gameObject.transform;
			transform.Find("Main").AddComponent<UIColorChanger>().colors = Main.backgroundColor;
			ExtGradient extGradient = Main.buttonColors[1].Clone();
			for (int i = 0; i < extGradient.colors.Length; i++)
			{
				GradientColorKey gradientColorKey = extGradient.colors[i];
				extGradient.colors[i] = new GradientColorKey
				{
					time = gradientColorKey.time,
					color = Main.DarkenColor(gradientColorKey.color, 0.35f)
				};
			}
			transform.Find("Main/Sidebar").AddComponent<UIColorChanger>().colors = extGradient;
			transform.Find("Main/Separator").AddComponent<UIColorChanger>().colors = Main.buttonColors[1];
			transform.Find("Main/Sidebar/Watermark").localRotation = Quaternion.Euler(0f, 0f, Main.rockWatermark ? (Mathf.Sin(Time.time * 2f) * 10f) : 0f);
			List<MaskableGraphic> list = new List<MaskableGraphic>();
			foreach (string n in new string[]
			{
				"Main/Sidebar/Title",
				"Main/Sidebar/Watermark",
				"Main/Sidebar/Settings",
				"Main/Sidebar/Players",
				"Main/Sidebar/Friends",
				"Main/Sidebar/Scroll View/Scrollbar Vertical/Sliding Area/Handle"
			})
			{
				list.Add(transform.Find(n).GetComponent<MaskableGraphic>());
			}
			Transform transform2 = transform.Find("Main/Sidebar");
			string[] array = new string[]
			{
				"Settings",
				"Players",
				"Friends"
			};
			for (int j = 0; j < array.Length; j++)
			{
				string buttonName = array[j];
				transform2.Find(buttonName).GetComponent<Button>().onClick.AddListener(delegate()
				{
					Main.Toggle(buttonName, false, false);
					SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
				});
			}
			Transform transform3 = transform.Find("Main/Sidebar/Scroll View/Viewport/Content/Home/Selection");
			transform3.AddComponent<UIColorChanger>().colors = Main.buttonColors[1];
			bool flag = false;
			string[] array2 = new string[]
			{
				"Join Discord",
				"Settings",
				"Friends",
				"Players",
				"Favorite Mods",
				"Enabled Mods",
				"Room Mods",
				"Important Mods",
				"Safety Mods",
				"Movement Mods",
				"Advantage Mods",
				"Visual Mods",
				"Fun Mods",
				"Sound Mods",
				"Projectile Mods",
				"Master Mods",
				"Overpowered Mods",
				"Experimental Mods",
				"Detected Mods",
				"Achievements",
				"Credits"
			};
			GameObject gameObject = transform.Find("Main/Sidebar/Scroll View/Viewport/Content/Other").gameObject;
			foreach (ButtonInfo buttonInfo in Buttons.buttons[Buttons.GetCategory("Main")])
			{
				if (!Enumerable.Contains<string>(array2, buttonInfo.buttonText))
				{
					GameObject gameObject2 = Object.Instantiate<GameObject>(gameObject, transform.Find("Main/Sidebar/Scroll View/Viewport/Content"), false);
					gameObject2.SetActive(true);
					gameObject2.name = buttonInfo.buttonText;
					gameObject2.transform.Find("Title").GetComponent<TextMeshProUGUI>().SafeSetText(buttonInfo.buttonText);
				}
			}
			using (IEnumerator<GameObject> enumerator = transform.Find("Main/Sidebar/Scroll View/Viewport/Content").Children().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject tab = enumerator.Current;
					if (tab.activeSelf)
					{
						list.Add(tab.transform.Find("Title").GetComponent<MaskableGraphic>());
						list.Add(tab.transform.Find("Image").GetComponent<MaskableGraphic>());
						tab.AddComponent<UIColorChanger>().colors = Main.buttonColors[0];
						Func<ButtonInfo, bool> <>9__3;
						tab.GetComponent<Button>().onClick.AddListener(delegate()
						{
							IEnumerable<ButtonInfo> enumerable2 = Buttons.buttons[Buttons.GetCategory("Main")];
							Func<ButtonInfo, bool> func2;
							if ((func2 = <>9__3) == null)
							{
								func2 = (<>9__3 = ((ButtonInfo button) => button.buttonText.StartsWith(tab.name)));
							}
							Main.Toggle(Enumerable.FirstOrDefault<ButtonInfo>(Enumerable.Where<ButtonInfo>(enumerable2, func2)) ?? Buttons.GetIndex("Exit Settings"), false, false);
							SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
						});
						if (Buttons.CurrentCategoryName.StartsWith((tab.name == "Home") ? "Main" : tab.name))
						{
							flag = true;
							transform3.SetParent(tab.transform, false);
						}
						else
						{
							tab.transform.Find("Title").GetComponent<RectTransform>().localPosition += Vector3.left * 10f;
							tab.transform.Find("Image").GetComponent<RectTransform>().localPosition += Vector3.left * 10f;
						}
					}
				}
			}
			if (!flag)
			{
				transform3.gameObject.SetActive(false);
			}
			Settings.<>c__DisplayClass167_0 CS$<>8__locals3;
			CS$<>8__locals3.buttonTemplate = transform.Find("Main/Button").gameObject;
			if (Main.CurrentPrompt != null)
			{
				transform.Find("Main/PromptTab").gameObject.SetActive(true);
				foreach (string n2 in new string[]
				{
					"Main/PromptTab/Title",
					"Main/PromptTab/Accept/Text",
					"Main/PromptTab/Decline/Text"
				})
				{
					list.Add(transform.Find(n2).GetComponent<MaskableGraphic>());
				}
				GameObject gameObject3 = transform.Find("Main/PromptTab/Title").gameObject;
				gameObject3.GetComponent<TextMeshProUGUI>().SafeSetText(Main.CurrentPrompt.Message);
				GameObject gameObject4 = transform.Find("Main/PromptTab/Accept").gameObject;
				gameObject4.transform.Find("Text").GetComponent<TextMeshProUGUI>().SafeSetText(Main.CurrentPrompt.AcceptText);
				gameObject4.transform.Find("Text").GetComponent<TextMeshProUGUI>().Chams();
				gameObject4.GetOrAddComponent<UIColorChanger>().colors = Main.buttonColors[0];
				gameObject4.GetComponent<Button>().onClick.AddListener(delegate()
				{
					Main.Toggle("Accept Prompt", false, false);
					SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
					Main.ReloadMenu();
				});
				if (Main.CurrentPrompt.DeclineText != null)
				{
					GameObject gameObject5 = transform.Find("Main/PromptTab/Decline").gameObject;
					gameObject5.transform.Find("Text").GetComponent<TextMeshProUGUI>().SafeSetText(Main.CurrentPrompt.DeclineText);
					gameObject5.GetOrAddComponent<UIColorChanger>().colors = Main.buttonColors[0];
					gameObject5.GetComponent<Button>().onClick.AddListener(delegate()
					{
						Main.Toggle("Decline Prompt", false, false);
						SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
						Main.ReloadMenu();
					});
				}
				else
				{
					transform.Find("Main/PromptTab/Decline").gameObject.SetActive(false);
					RectTransform component = gameObject4.GetComponent<RectTransform>();
					component.localPosition = new Vector3(gameObject3.GetComponent<RectTransform>().localPosition.x, component.localPosition.y, component.localPosition.z);
					component.localScale = new Vector3(component.localScale.y * 2.05f, component.localScale.y, component.localScale.z);
					gameObject4.transform.Find("Text").GetComponent<RectTransform>().localScale = new Vector3(component.localScale.y / 2.05f, component.localScale.y, component.localScale.z);
				}
			}
			else
			{
				if (Buttons.CurrentCategoryIndex == 0)
				{
					transform.Find("Main/HomeTab").gameObject.SetActive(true);
					transform.Find("Main/HomeTab/Title").GetComponent<TextMeshProUGUI>().SafeSetText("Hey, " + (PhotonNetwork.NickName ?? "null") + "!");
					if (Buttons.CurrentCategoryIndex == 0)
					{
						foreach (string n3 in new string[]
						{
							"Main/HomeTab/Title",
							"Main/HomeTab/EnabledTitle",
							"Main/HomeTab/FavoritesTitle",
							"Main/HomeTab/EnabledIcon",
							"Main/HomeTab/FavoritesIcon",
							"Main/HomeTab/Enabled/Viewport/Content/None",
							"Main/HomeTab/Favorites/Viewport/Content/None",
							"Main/HomeTab/Enabled/Scrollbar Vertical/Sliding Area/Handle",
							"Main/HomeTab/Favorites/Scrollbar Vertical/Sliding Area/Handle"
						})
						{
							list.Add(transform.Find(n3).GetComponent<MaskableGraphic>());
						}
					}
					Transform parent = transform.Find("Main/HomeTab/Enabled/Viewport/Content");
					List<ButtonInfo> list2 = new List<ButtonInfo>();
					int categoryIndex = 0;
					Func<ButtonInfo, bool> <>9__11;
					foreach (ButtonInfo[] array4 in Buttons.buttons)
					{
						List<ButtonInfo> list3 = list2;
						IEnumerable<ButtonInfo> enumerable = array4;
						Func<ButtonInfo, bool> func;
						if ((func = <>9__11) == null)
						{
							func = (<>9__11 = ((ButtonInfo v) => v.enabled && (!Main.hideSettings || !Buttons.categoryNames[categoryIndex].Contains("Settings")) && (!Main.hideMacros || !Buttons.categoryNames[categoryIndex].Contains("Macro"))));
						}
						list3.AddRange(Enumerable.Where<ButtonInfo>(enumerable, func));
						int categoryIndex2 = categoryIndex;
						categoryIndex = categoryIndex2 + 1;
					}
					list2 = Enumerable.ToList<ButtonInfo>(Enumerable.OrderBy<ButtonInfo, string>(list2, (ButtonInfo v) => v.overlapText ?? v.buttonText));
					if (list2.Count > 0)
					{
						transform.Find("Main/HomeTab/Enabled/Viewport/Content/None").gameObject.SetActive(false);
						foreach (ButtonInfo info in list2)
						{
							Settings.<InitializeClickGUI>g__AddButton|167_0(parent, info, ref CS$<>8__locals3);
						}
					}
					Transform parent2 = transform.Find("Main/HomeTab/Favorites/Viewport/Content");
					List<ButtonInfo> list4 = Enumerable.ToList<ButtonInfo>(Main.StringsToInfos(Main.favorites.ToArray()));
					if (list4.Count > 0)
					{
						list4.RemoveAt(0);
					}
					if (list4.Count <= 0)
					{
						goto IL_BDB;
					}
					transform.Find("Main/HomeTab/Favorites/Viewport/Content/None").gameObject.SetActive(false);
					using (List<ButtonInfo>.Enumerator enumerator2 = list4.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							ButtonInfo info2 = enumerator2.Current;
							Settings.<InitializeClickGUI>g__AddButton|167_0(parent2, info2, ref CS$<>8__locals3);
						}
						goto IL_BDB;
					}
				}
				transform.Find("Main/ModuleTab").gameObject.SetActive(true);
				foreach (string n4 in new string[]
				{
					"Main/ModuleTab/Search/SearchIcon",
					"Main/ModuleTab/Search/Text Area/Placeholder",
					"Main/ModuleTab/Search/Text Area/Text",
					"Main/ModuleTab/Modules/Scrollbar Vertical/Sliding Area/Handle"
				})
				{
					list.Add(transform.Find(n4).GetComponent<MaskableGraphic>());
				}
				List<ButtonInfo> list5 = Enumerable.ToList<ButtonInfo>(Buttons.buttons[Buttons.CurrentCategoryIndex]);
				if (list5.Count > 0 && Enumerable.Contains<string>(array2, Buttons.CurrentCategoryName))
				{
					list5.RemoveAt(0);
				}
				if (list5.Count > 0)
				{
					Transform parent3 = transform.Find("Main/ModuleTab/Modules/Viewport/Content");
					foreach (ButtonInfo info3 in list5)
					{
						Settings.<InitializeClickGUI>g__AddButton|167_0(parent3, info3, ref CS$<>8__locals3);
					}
				}
				TMP_InputField component2 = transform.Find("Main/ModuleTab/Search").GetComponent<TMP_InputField>();
				component2.onSelect.AddListener(delegate(string _)
				{
					if (!Main.isSearching)
					{
						Settings.Search();
					}
				});
				component2.onDeselect.AddListener(delegate(string _)
				{
					if (Main.isSearching && Main.keyboardInput.IsNullOrEmpty())
					{
						Settings.Search();
					}
				});
			}
			IL_BDB:
			for (int k = 0; k < list.Count; k++)
			{
				MaskableGraphic maskableGraphic = list[k];
				maskableGraphic.gameObject.AddComponent<UIColorChanger>().colors = Main.textColors[(k > 1) ? 1 : 0];
				TMP_Text tmp_Text = maskableGraphic as TMP_Text;
				if (tmp_Text != null)
				{
					tmp_Text.Chams();
				}
			}
			ExtGradient extGradient2 = Main.backgroundColor.Clone();
			for (int l = 0; l < extGradient2.colors.Length; l++)
			{
				GradientColorKey gradientColorKey2 = extGradient2.colors[l];
				extGradient2.colors[l] = new GradientColorKey
				{
					time = gradientColorKey2.time,
					color = Main.DarkenColor(gradientColorKey2.color, 0.75f)
				};
			}
			transform.Find("Main/ModuleTab/Search").AddComponent<UIColorChanger>().colors = extGradient2;
			Canvas.ForceUpdateCanvases();
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00059F48 File Offset: 0x00058148
		public static void UpdateSearch()
		{
			Settings.canvas.transform.Find("Main/ModuleTab/Search").GetComponent<TMP_InputField>().text = Main.keyboardInput;
			foreach (GameObject gameObject in Settings.canvas.transform.Find("Main/ModuleTab/Modules/Viewport/Content").Children())
			{
				gameObject.SetActive(Main.keyboardInput.IsNullOrEmpty() || gameObject.name.ClearTags().Replace(" ", "").ToLower().Contains(Main.keyboardInput.Replace(" ", "").ToLower()));
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0005A018 File Offset: 0x00058218
		public static void ClickGUI()
		{
			if (Main.menu == null)
			{
				if (Settings.clickGuiLine != null)
				{
					Object.Destroy(Settings.clickGuiLine.gameObject);
					Settings.clickGuiLine = null;
					return;
				}
			}
			else
			{
				Settings.canvas.transform.Find("Main/Sidebar/Watermark").localRotation = Quaternion.Euler(0f, 0f, Main.rockWatermark ? (Mathf.Sin(Time.time * 2f) * 10f) : 0f);
				if (Main.isSearching && Buttons.CurrentCategoryIndex != 0 && Settings.canvas.transform.Find("Main/ModuleTab/Search").GetComponent<TMP_InputField>().text != Main.keyboardInput)
				{
					Settings.UpdateSearch();
				}
				if (!XRSettings.isDeviceActive)
				{
					return;
				}
				if (Settings.clickGuiLine == null)
				{
					Settings.clickGuiLine = new GameObject("SeralythReborn_ClickGUILine").GetOrAddComponent<LineRenderer>();
					Settings.clickGuiLine.material = new Material(Shader.Find("GUI/Text Shader"));
					Settings.clickGuiLine.startWidth = 0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
					Settings.clickGuiLine.endWidth = Settings.clickGuiLine.startWidth;
					Settings.clickGuiLine.useWorldSpace = true;
					Settings.clickGuiLine.positionCount = 2;
					if (Main.smoothLines)
					{
						Settings.clickGuiLine.numCapVertices = 10;
						Settings.clickGuiLine.numCornerVertices = 5;
					}
				}
				Settings.clickGuiLine.startColor = Main.backgroundColor.GetCurrentColor(0f);
				Settings.clickGuiLine.endColor = Main.backgroundColor.GetCurrentColor(0.5f);
				GraphicRaycaster component = Settings.canvas.GetComponent<GraphicRaycaster>();
				if (Settings.eventSystem == null)
				{
					Settings.eventSystem = EventSystem.current;
				}
				if (Settings.pointerData == null)
				{
					Settings.pointerData = new PointerEventData(Settings.eventSystem);
				}
				bool flag = Main.rightHand || (Main.bothHands && ControllerInputPoller.instance.rightControllerSecondaryButton);
				Vector3 item;
				if (!flag)
				{
					ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueRightHand();
					item = valueTuple.Item4;
				}
				else
				{
					ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueLeftHand();
					item = valueTuple.Item4;
				}
				Vector3 vector = flag ? GorillaTagger.Instance.leftHandTransform.position : GorillaTagger.Instance.rightHandTransform.position;
				Vector3 normalized = item.normalized;
				Vector3 v = Camera.main.WorldToScreenPoint(vector + normalized * 5f);
				Settings.pointerData.position = v;
				Settings.uiResults.Clear();
				component.Raycast(Settings.pointerData, Settings.uiResults);
				Settings.currentUI = ((Settings.uiResults.Count > 0) ? Settings.uiResults[0].gameObject : null);
				Vector3 position = (Settings.currentUI != null) ? Settings.uiResults[0].worldPosition : (vector + normalized * 5f);
				Settings.clickGuiLine.SetPosition(0, vector);
				Settings.clickGuiLine.SetPosition(1, position);
				bool flag2 = flag ? (Main.leftTrigger > 0.5f) : (Main.rightTrigger > 0.5f);
				Vector2 position2 = Settings.pointerData.position;
				Settings.pointerData.delta = position2 - Settings.lastPointerPos;
				Settings.lastPointerPos = position2;
				if (flag2 && !Settings.lastTriggerClick && Settings.currentUI != null)
				{
					GameObject gameObject = null;
					foreach (RaycastResult raycastResult in Settings.uiResults)
					{
						Object component2 = raycastResult.gameObject.GetComponent<Button>();
						Toggle component3 = raycastResult.gameObject.GetComponent<Toggle>();
						Slider component4 = raycastResult.gameObject.GetComponent<Slider>();
						TMP_InputField component5 = raycastResult.gameObject.GetComponent<TMP_InputField>();
						if (component2 != null || component3 != null || component4 != null || component5 != null)
						{
							gameObject = raycastResult.gameObject;
							break;
						}
					}
					Settings.pressedUI = (gameObject ?? Settings.currentUI);
					Settings.pointerData.pressPosition = position2;
					Settings.pointerData.pointerPressRaycast = Settings.uiResults[0];
					ExecuteEvents.Execute<IPointerDownHandler>(Settings.pressedUI, Settings.pointerData, ExecuteEvents.pointerDownHandler);
					Settings.pointerData.pointerPress = Settings.pressedUI;
					Settings.isDragging = false;
					Settings.draggedUI = ExecuteEvents.GetEventHandler<IDragHandler>(Settings.currentUI);
					Settings.pointerData.pointerDrag = (Settings.draggedUI ?? null);
				}
				if (flag2)
				{
					if (Settings.draggedUI != null)
					{
						if (!Settings.isDragging && Vector2.Distance(Settings.pointerData.pressPosition, position2) > 15f)
						{
							Settings.isDragging = true;
							ExecuteEvents.Execute<IBeginDragHandler>(Settings.draggedUI, Settings.pointerData, ExecuteEvents.beginDragHandler);
							if (Settings.pressedUI != null && Settings.pressedUI != Settings.draggedUI)
							{
								ExecuteEvents.Execute<IPointerUpHandler>(Settings.pressedUI, Settings.pointerData, ExecuteEvents.pointerUpHandler);
								Settings.pointerData.pointerPress = null;
							}
						}
						if (Settings.isDragging)
						{
							ExecuteEvents.Execute<IDragHandler>(Settings.draggedUI, Settings.pointerData, ExecuteEvents.dragHandler);
						}
					}
				}
				else if (Settings.lastTriggerClick)
				{
					if (Settings.pressedUI != null && !Settings.isDragging)
					{
						ExecuteEvents.Execute<IPointerUpHandler>(Settings.pressedUI, Settings.pointerData, ExecuteEvents.pointerUpHandler);
						ExecuteEvents.Execute<IPointerClickHandler>(Settings.pressedUI, Settings.pointerData, ExecuteEvents.pointerClickHandler);
					}
					else if (Settings.pressedUI != null)
					{
						ExecuteEvents.Execute<IPointerUpHandler>(Settings.pressedUI, Settings.pointerData, ExecuteEvents.pointerUpHandler);
					}
					if (Settings.isDragging && Settings.draggedUI != null)
					{
						ExecuteEvents.Execute<IEndDragHandler>(Settings.draggedUI, Settings.pointerData, ExecuteEvents.endDragHandler);
					}
					Settings.pressedUI = null;
					Settings.draggedUI = null;
					Settings.pointerData.pointerDrag = null;
					Settings.pointerData.pointerPress = null;
					Settings.isDragging = false;
				}
				Settings.lastTriggerClick = flag2;
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0005A62C File Offset: 0x0005882C
		public static void PlayerSelect()
		{
			if (XRSettings.isDeviceActive)
			{
				bool flag = Main.rightHand || (Main.bothHands && ControllerInputPoller.instance.rightControllerSecondaryButton);
				Vector3 item;
				if (!flag)
				{
					ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueRightHand();
					item = valueTuple.Item4;
				}
				else
				{
					ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueLeftHand();
					item = valueTuple.Item4;
				}
				if (NetworkSystem.Instance.InRoom && Main.menu != null && Main.reference != null && Vector3.Distance(Main.menu.transform.position, Main.reference.transform.position) > 0.5f)
				{
					if (Settings.selectObject == null)
					{
						Settings.selectObject = new GameObject("SeralythReborn_PingLine");
					}
					Color color = Buttons.GetIndex("Swap GUI Colors").enabled ? Main.buttonColors[1].GetCurrentColor(0f) : Main.backgroundColor.GetCurrentColor(0f);
					Color color2 = color;
					color2.a = 0.15f;
					LineRenderer orAddComponent = Settings.selectObject.GetOrAddComponent<LineRenderer>();
					orAddComponent.material.shader = Shader.Find("GUI/Text Shader");
					orAddComponent.startColor = color2;
					orAddComponent.endColor = color2;
					orAddComponent.startWidth = 0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
					orAddComponent.endWidth = 0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
					orAddComponent.positionCount = 2;
					orAddComponent.useWorldSpace = true;
					if (Main.smoothLines)
					{
						orAddComponent.numCapVertices = 10;
						orAddComponent.numCornerVertices = 5;
					}
					Vector3 vector = flag ? GorillaTagger.Instance.leftHandTransform.position : GorillaTagger.Instance.rightHandTransform.position;
					Vector3 vector2 = item;
					RaycastHit raycastHit;
					Physics.SphereCast(vector + vector2 / 4f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f), 0.15f, vector2, out raycastHit, 512f, Main.NoInvisLayerMask());
					Vector3 position = (raycastHit.point == Vector3.zero) ? (vector + vector2 * 512f) : raycastHit.point;
					orAddComponent.SetPosition(0, vector);
					orAddComponent.SetPosition(1, position);
					VRRig componentInParent = raycastHit.collider.GetComponentInParent<VRRig>();
					if (raycastHit.collider != null && componentInParent != null && !componentInParent.IsLocal(true))
					{
						if (Settings.lastTarget != null && Settings.lastTarget != componentInParent)
						{
							Settings.lastTarget.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
							if (Settings.lastTarget.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
							{
								Settings.lastTarget.mainSkin.material.color = Settings.lastTarget.playerColor;
							}
							Settings.lastTarget = null;
						}
						if (Settings.lastTarget == null)
						{
							Visuals.FixRigMaterialESPColors(componentInParent);
							componentInParent.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
							componentInParent.mainSkin.material.color = color;
							GorillaTagger.Instance.StartVibration(flag, GorillaTagger.Instance.tagHapticStrength / 2f, 0.05f);
							Settings.lastTarget = componentInParent;
						}
						else
						{
							Settings.lastTarget.mainSkin.material.color = color;
						}
						bool flag2 = flag ? (Main.leftTrigger > 0.5f) : (Main.rightTrigger > 0.5f);
						if (flag2 && !Settings.lastTriggerSelect)
						{
							VRRig.LocalRig.PlayHandTapLocal(50, flag, 0.4f);
							GorillaTagger.Instance.StartVibration(flag, GorillaTagger.Instance.tagHapticStrength / 2f, GorillaTagger.Instance.tagHapticDuration / 2f);
							Settings.NavigatePlayer(RigUtilities.GetPlayerFromVRRig(componentInParent));
							Main.ReloadMenu();
							NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Selected player " + RigUtilities.GetPlayerFromVRRig(componentInParent).NickName + ".", -1, true);
						}
						Settings.lastTriggerSelect = flag2;
						return;
					}
					if (Settings.lastTarget != null)
					{
						Settings.lastTarget.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
						if (Settings.lastTarget.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
						{
							Settings.lastTarget.mainSkin.material.color = Settings.lastTarget.playerColor;
						}
						Settings.lastTarget = null;
						return;
					}
				}
				else
				{
					if (Settings.selectObject != null)
					{
						Object.Destroy(Settings.selectObject);
						Settings.selectObject = null;
					}
					if (Settings.lastTarget != null)
					{
						Settings.lastTarget.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
						if (Settings.lastTarget.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
						{
							Settings.lastTarget.mainSkin.material.color = Settings.lastTarget.playerColor;
						}
						Settings.lastTarget = null;
					}
					Settings.lastTriggerSelect = false;
				}
			}
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0005AB6E File Offset: 0x00058D6E
		public static IEnumerator MenuIntroCoroutine()
		{
			return new Settings.<MenuIntroCoroutine>d__174(0);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0005AB76 File Offset: 0x00058D76
		public static void MenuIntro()
		{
			CoroutineManager.instance.StartCoroutine(Settings.MenuIntroCoroutine());
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0005AB88 File Offset: 0x00058D88
		public static void ResetVoiceCommandsKeywords()
		{
			if (!File.Exists("SeralythReborn/SeralythReborn_Keywords.txt"))
			{
				File.WriteAllLines("SeralythReborn/SeralythReborn_Keywords.txt", Settings.keyWords);
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0005ABA5 File Offset: 0x00058DA5
		public static void ResetSystemPrompt()
		{
			if (!File.Exists("SeralythReborn/SeralythReborn_SystemPrompt.txt"))
			{
				File.WriteAllText("SeralythReborn/SeralythReborn_SystemPrompt.txt", AIManager.SystemPrompt);
			}
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0005ABC4 File Offset: 0x00058DC4
		public static string SavePreferencesToText()
		{
			string text = ";;";
			string text2 = "";
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				foreach (ButtonInfo buttonInfo in array)
				{
					if (!buttonInfo.detected && buttonInfo.enabled && buttonInfo.buttonText != "Save Preferences")
					{
						if (text2 == "")
						{
							text2 += buttonInfo.buttonText;
						}
						else
						{
							text2 = text2 + text + buttonInfo.buttonText;
						}
					}
				}
			}
			string text3 = "";
			foreach (string text4 in Main.favorites)
			{
				if (text3 == "")
				{
					text3 += text4;
				}
				else
				{
					text3 = text3 + text + text4;
				}
			}
			string[] array2 = new string[73];
			array2[0] = Movement.platformMode.ToString();
			array2[1] = Movement.platformShape.ToString();
			array2[2] = Movement.flySpeedCycle.ToString();
			array2[3] = Movement.longarmCycle.ToString();
			array2[4] = Movement.speedboostCycle.ToString();
			array2[5] = Projectiles.ProjectileMode.ToString();
			array2[6] = Movement.timerPowerIndex.ToString();
			array2[7] = Projectiles.shootCycle.ToString();
			array2[8] = Main.pointerIndex.ToString();
			array2[9] = Advantages.tagAuraIndex.ToString();
			array2[10] = Main.notificationDecayTime.ToString();
			array2[11] = Settings.fontStyleType.ToString();
			array2[12] = Main.arrowType.ToString();
			array2[13] = Main.pcbg.ToString();
			array2[14] = Important.reconnectDelay.ToString();
			array2[15] = Safety.fpsSpoofValue.ToString();
			array2[16] = SoundManager.DefaultSounds["Button"];
			array2[17] = Main.buttonClickVolume.ToString();
			array2[18] = Safety.antiReportRangeIndex.ToString();
			array2[19] = Advantages.tagRangeIndex.ToString();
			array2[20] = Sound.BindMode.ToString();
			array2[21] = Movement.driveInt.ToString();
			array2[22] = Settings.langInd.ToString();
			array2[23] = Settings.inputTextColorInt.ToString();
			array2[24] = Movement.pullPowerInt.ToString();
			array2[25] = SoundManager.DefaultSounds["Notification"];
			array2[26] = Visuals.PerformanceModeStepIndex.ToString();
			array2[27] = Main.gunVariation.ToString();
			array2[28] = Main.GunDirection.ToString();
			array2[29] = Main.narratorIndex.ToString();
			array2[30] = Movement.predInt.ToString();
			array2[31] = Settings.gunLineQualityIndex.ToString();
			array2[32] = Projectiles.projDebounceIndex.ToString();
			array2[33] = Projectiles.red.ToString();
			array2[34] = Projectiles.green.ToString();
			array2[35] = Projectiles.blue.ToString();
			array2[36] = Safety.rankIndex.ToString();
			array2[37] = Projectiles.SnowballSize.ToString();
			array2[38] = Overpowered.lagIndex.ToString();
			array2[39] = Fun.blockDebounceIndex.ToString();
			array2[40] = Fun.nameCycleIndex.ToString();
			array2[41] = Settings.menuScaleIndex.ToString();
			array2[42] = Sound.soundId.ToString();
			array2[43] = Fun.targetQuestScore.ToString();
			array2[44] = Settings.notificationScaleIndex.ToString();
			array2[45] = Settings.overlayScaleIndex.ToString();
			array2[46] = Settings.arraylistScaleIndex.ToString();
			array2[47] = ((int)MathF.Ceiling(Main.playTime)).ToString();
			int num = 48;
			Player localPlayer = PhotonNetwork.LocalPlayer;
			array2[num] = (((localPlayer != null) ? localPlayer.UserId : null) ?? "null");
			array2[49] = Main._pageSize.ToString();
			array2[50] = Projectiles.snowballMultiplicationFactor.ToString();
			array2[51] = Main.menuButtonIndex.ToString();
			array2[52] = Safety.targetElo.ToString();
			array2[53] = Safety.targetBadge.ToString();
			array2[54] = Movement.playspaceAbuseIndex.ToString();
			array2[55] = Movement.wallWalkStrengthIndex.ToString();
			array2[56] = Fun.headSpinIndex.ToString();
			array2[57] = Movement.macroPlaybackRangeIndex.ToString();
			array2[58] = Main.joystickMenuPosition.ToString();
			array2[59] = Movement.multiplicationAmount.ToString();
			array2[60] = Fun.targetFOV.ToString();
			array2[61] = Projectiles.targetProjectileIndex.ToString();
			array2[62] = Movement.fakeLagDelayIndex.ToString();
			array2[63] = "0";
			array2[64] = Main.characterDistance.ToString();
			array2[65] = Overpowered.lagTypeIndex.ToString();
			array2[66] = Overpowered.masterVisualizationType.ToString();
			array2[67] = Movement.targetHz.ToString();
			array2[68] = Safety.pingSpoofValue.ToString();
			array2[69] = Fun.soundboardVolumeIndex.ToString();
			array2[70] = Fun.soundboardSpeedIndex.ToString();
			array2[71] = SoundManager.DefaultSoundpack;
			array2[72] = Sound.disableLocalSoundboard.ToString();
			string[] value = array2;
			string text5 = string.Join(text, value);
			string text6 = "";
			foreach (KeyValuePair<string, List<string>> keyValuePair in Main.ModBindings)
			{
				if (text6 != "")
				{
					text6 += "~~";
				}
				string text7 = keyValuePair.Key;
				foreach (string str in keyValuePair.Value)
				{
					text7 = text7 + text + str;
				}
				text6 += text7;
			}
			string text8 = string.Join(text, Main.quickActions);
			string text9 = "";
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				foreach (ButtonInfo buttonInfo2 in array)
				{
					if (buttonInfo2.rebindKey != null)
					{
						if (text9 == "")
						{
							text9 = text9 + buttonInfo2.buttonText + ";" + buttonInfo2.rebindKey;
						}
						else
						{
							text9 = string.Concat(new string[]
							{
								text9,
								text,
								buttonInfo2.buttonText,
								";",
								buttonInfo2.rebindKey
							});
						}
					}
				}
			}
			string text10 = string.Join(text, Main.skipButtons);
			return string.Concat(new string[]
			{
				text2,
				"\n",
				text3,
				"\n",
				text5,
				"\n",
				Main.pageButtonType.ToString(),
				"\n",
				Main.themeType.ToString(),
				"\n",
				Main.fontCycle.ToString(),
				"\n",
				text6,
				"\n",
				text8,
				"\n",
				text9,
				"\n",
				text10
			});
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0005B328 File Offset: 0x00059528
		[Obsolete("Replaced by Preferences.Save()")]
		public static void SavePreferences()
		{
			Preferences.Save();
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0005B330 File Offset: 0x00059530
		private static void Restore(string buttonName, object newValue)
		{
			ButtonInfo index = Buttons.GetIndex(buttonName);
			if (index == null)
			{
				return;
			}
			try
			{
				index.value = newValue;
				Action onValueChanged = index.onValueChanged;
				if (onValueChanged != null)
				{
					onValueChanged();
				}
			}
			catch (Exception ex)
			{
				LogManager.Log(string.Format("Failed to restore button '{0}' to {1}. Just gonna leave it at the default ({2})", buttonName, newValue, ex.Message));
			}
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0005B390 File Offset: 0x00059590
		private static void RestoreCycle(string buttonName, int newValue)
		{
			Settings.Restore(buttonName, newValue);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0005B39E File Offset: 0x0005959E
		private static void RestoreNamedCycle(string buttonName, string newValue)
		{
			Settings.Restore(buttonName, newValue);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0005B3A8 File Offset: 0x000595A8
		public static void LoadPreferencesFromText(string text)
		{
			Settings.loadingPreferencesFrame = Time.frameCount;
			Settings.Panic();
			string[] array = text.Split("\n", StringSplitOptions.None);
			string[] array2 = array[0].Split(";;", StringSplitOptions.None);
			for (int i = 0; i < array2.Length; i++)
			{
				Main.Toggle(array2[i], false, false);
			}
			string[] array3 = array[1].Split(";;", StringSplitOptions.None);
			Main.favorites.Clear();
			foreach (string item in array3)
			{
				Main.favorites.Add(item);
			}
			try
			{
				string[] array5 = array[2].Split(";;", StringSplitOptions.None);
				Movement.platformMode = int.Parse(array5[0]);
				Settings.RestoreCycle("Change Platform Type", Movement.platformMode);
				Movement.platformShape = int.Parse(array5[1]);
				Settings.RestoreCycle("Change Platform Shape", Movement.platformShape);
				Movement.flySpeedCycle = int.Parse(array5[2]);
				Settings.RestoreCycle("Change Fly Speed", Movement.flySpeedCycle);
				Movement.longarmCycle = int.Parse(array5[3]);
				Settings.RestoreCycle("Change Arm Length", Movement.longarmCycle);
				Movement.speedboostCycle = int.Parse(array5[4]);
				Settings.RestoreCycle("Change Speed Boost Amount", Movement.speedboostCycle);
				Projectiles.ProjectileMode = int.Parse(array5[5]);
				Settings.RestoreCycle("Change Projectile", Projectiles.ProjectileMode);
				Movement.timerPowerIndex = int.Parse(array5[6]);
				Settings.RestoreCycle("Change Timer Speed", Movement.timerPowerIndex);
				Projectiles.shootCycle = int.Parse(array5[7]);
				Settings.RestoreCycle("Change Shoot Speed", Projectiles.shootCycle);
				Main.pointerIndex = int.Parse(array5[8]);
				Settings.RestoreCycle("Change Pointer Position", Main.pointerIndex);
				Advantages.tagAuraIndex = int.Parse(array5[9]);
				Settings.RestoreCycle("ctaRange", Advantages.tagAuraIndex);
				Main.notificationDecayTime = int.Parse(array5[10]);
				Settings.RestoreCycle("Change Notification Time", Main.notificationDecayTime / 1000);
				Settings.fontStyleType = int.Parse(array5[11]);
				Settings.RestoreCycle("Change Font Style Type", Settings.fontStyleType);
				Main.arrowType = int.Parse(array5[12]);
				Settings.RestoreCycle("Change Arrow Type", Main.arrowType);
				Main.pcbg = int.Parse(array5[13]);
				Settings.RestoreCycle("Change PC Menu Background", Main.pcbg);
				Important.reconnectDelay = int.Parse(array5[14]);
				Settings.RestoreCycle("Change Reconnect Time", Important.reconnectDelay);
				Safety.fpsSpoofValue = (string.IsNullOrWhiteSpace(array5[15]) ? 85 : int.Parse(array5[15]));
				Settings.RestoreCycle("Change FPS Spoof Value", Safety.fpsSpoofValue);
				SoundManager.DefaultSounds["Button"] = array5[16];
				Settings.RestoreNamedCycle("Change Button Sound", array5[16]);
				Main.buttonClickVolume = int.Parse(array5[17]);
				Settings.RestoreCycle("Change Button Volume", Main.buttonClickVolume);
				Safety.antiReportRangeIndex = int.Parse(array5[18]);
				Settings.RestoreCycle("Change Anti Report Distance", Safety.antiReportRangeIndex);
				Advantages.tagRangeIndex = int.Parse(array5[19]);
				Settings.RestoreCycle("ctrRange", Advantages.tagRangeIndex);
				Sound.BindMode = int.Parse(array5[20]);
				Settings.RestoreCycle("Sound Bindings", Sound.BindMode);
				Movement.driveInt = int.Parse(array5[21]);
				Settings.RestoreCycle("cdSpeed", Movement.driveInt);
				Settings.langInd = int.Parse(array5[22]);
				Settings.RestoreCycle("Change Menu Language", Settings.langInd);
				Settings.inputTextColorInt = int.Parse(array5[23]);
				Settings.RestoreCycle("Change Input Text Color", Settings.inputTextColorInt);
				Movement.pullPowerInt = int.Parse(array5[24]);
				Settings.RestoreCycle("Change Pull Mod Power", Movement.pullPowerInt);
				SoundManager.DefaultSounds["Notification"] = array5[25];
				Settings.RestoreNamedCycle("Change Notification Sound", array5[25]);
				Visuals.PerformanceModeStepIndex = int.Parse(array5[26]);
				Settings.RestoreCycle("Change Performance Visuals Step", Visuals.PerformanceModeStepIndex);
				Main.gunVariation = int.Parse(array5[27]);
				Settings.RestoreCycle("Change Gun Variation", Main.gunVariation);
				Main.GunDirection = int.Parse(array5[28]);
				Settings.RestoreCycle("Change Gun Direction", Main.GunDirection);
				Main.narratorIndex = int.Parse(array5[29]);
				Settings.RestoreCycle("Change Narration Voice", Main.narratorIndex);
				Movement.predInt = int.Parse(array5[30]);
				Settings.RestoreCycle("Change Prediction Amount", Movement.predInt);
				Settings.gunLineQualityIndex = int.Parse(array5[31]);
				Settings.RestoreCycle("Change Gun Line Quality", Settings.gunLineQualityIndex);
				Projectiles.red = int.Parse(array5[33]);
				Settings.RestoreCycle("RedProj", Projectiles.red);
				Projectiles.green = int.Parse(array5[34]);
				Settings.RestoreCycle("GreenProj", Projectiles.green);
				Projectiles.blue = int.Parse(array5[35]);
				Settings.RestoreCycle("BlueProj", Projectiles.blue);
				Safety.rankIndex = int.Parse(array5[36]);
				Settings.RestoreCycle("Change Ranked Tier", Safety.rankIndex);
				Projectiles.SnowballSize = int.Parse(array5[37]);
				Settings.RestoreCycle("Change Snowball Size", Projectiles.SnowballSize);
				Overpowered.lagIndex = int.Parse(array5[38]);
				Settings.RestoreCycle("Change Lag Power", Overpowered.lagIndex);
				Fun.blockDebounceIndex = int.Parse(array5[39]);
				Settings.RestoreCycle("Change Block Delay", Fun.blockDebounceIndex);
				Fun.nameCycleIndex = int.Parse(array5[40]);
				Settings.RestoreCycle("Change Cycle Delay", Fun.nameCycleIndex);
				Settings.menuScaleIndex = int.Parse(array5[41]);
				Settings.RestoreCycle("Change Menu Scale", Settings.menuScaleIndex);
				Sound.soundId = int.Parse(array5[42]);
				Settings.RestoreCycle("Custom Sound ID", Sound.soundId);
				Fun.targetQuestScore = int.Parse(array5[43]);
				Settings.RestoreCycle("Change Custom Quest Score", Fun.targetQuestScore);
				Settings.notificationScaleIndex = int.Parse(array5[44]);
				Settings.RestoreCycle("Change Notification Scale", Settings.notificationScaleIndex);
				Settings.overlayScaleIndex = int.Parse(array5[45]);
				Settings.RestoreCycle("Change Overlay Scale", Settings.overlayScaleIndex);
				Settings.arraylistScaleIndex = int.Parse(array5[46]);
				Settings.RestoreCycle("Change Arraylist Scale", Settings.arraylistScaleIndex);
				Main.playTime = (float)int.Parse(array5[47]);
				Important.oldId = array5[48];
				Main._pageSize = int.Parse(array5[49]);
				Settings.RestoreCycle("Change Page Size", Main._pageSize);
				Projectiles.snowballMultiplicationFactor = int.Parse(array5[50]);
				Settings.RestoreCycle("Change Snowball Multiplication Factor", Projectiles.snowballMultiplicationFactor);
				Main.menuButtonIndex = int.Parse(array5[51]);
				Settings.RestoreCycle("Change Menu Button", Main.menuButtonIndex);
				Safety.targetElo = int.Parse(array5[52]);
				Settings.RestoreCycle("Change ELO Value", Safety.targetElo);
				Safety.targetBadge = int.Parse(array5[53]);
				Settings.RestoreCycle("Change Badge Tier", Safety.targetBadge);
				Movement.playspaceAbuseIndex = int.Parse(array5[54]);
				Settings.RestoreCycle("Change Playspace Abuse Speed", Movement.playspaceAbuseIndex);
				Movement.wallWalkStrengthIndex = int.Parse(array5[55]);
				Settings.RestoreCycle("Change Wall Walk Strength", Movement.wallWalkStrengthIndex);
				Fun.headSpinIndex = int.Parse(array5[56]);
				Settings.RestoreCycle("Change Head Spin Speed", Fun.headSpinIndex);
				Movement.macroPlaybackRangeIndex = int.Parse(array5[57]);
				Settings.RestoreCycle("Change Macro Playback Range", Movement.macroPlaybackRangeIndex);
				Main.joystickMenuPosition = int.Parse(array5[58]);
				Settings.RestoreCycle("Change Joystick Menu Position", Main.joystickMenuPosition);
				Movement.multiplicationAmount = int.Parse(array5[59]);
				Settings.RestoreCycle("Knockback Multiplication Amount", Movement.multiplicationAmount);
				Fun.targetFOV = int.Parse(array5[60]);
				Settings.RestoreCycle("Change Target FOV", Fun.targetFOV);
				Projectiles.targetProjectileIndex = int.Parse(array5[61]);
				Settings.RestoreCycle("Change Projectile Index", Projectiles.targetProjectileIndex);
				Movement.fakeLagDelayIndex = int.Parse(array5[62]);
				Settings.RestoreCycle("Change Fake Lag Strength", Movement.fakeLagDelayIndex);
				Main.characterDistance = int.Parse(array5[64]);
				Settings.RestoreCycle("Change Character Distance", Main.characterDistance);
				Overpowered.lagTypeIndex = int.Parse(array5[65]);
				Settings.RestoreCycle("Change Lag Type", Overpowered.lagTypeIndex);
				Overpowered.masterVisualizationType = int.Parse(array5[66]);
				Settings.RestoreCycle("Master Visualization Type", Overpowered.masterVisualizationType);
				Movement.targetHz = int.Parse(array5[67]);
				Settings.RestoreCycle("Change Tinnitus Hertz", Movement.targetHz);
				Safety.pingSpoofValue = int.Parse(array5[68]);
				Settings.RestoreCycle("Change Ping Spoof Value", Safety.pingSpoofValue);
				Fun.soundboardVolumeIndex = float.Parse(array5[69]);
				Settings.RestoreCycle("Change Soundboard Volume", (int)Fun.soundboardVolumeIndex);
				Fun.soundboardSpeedIndex = float.Parse(array5[70]);
				Settings.RestoreCycle("Change Soundboard Speed", (int)Fun.soundboardSpeedIndex);
				Buttons.GetIndex("Change Menu Soundpack");
				Settings.RestoreNamedCycle("Change Menu Soundpack", array5[71]);
				Sound.disableLocalSoundboard = bool.Parse(array5[72]);
			}
			catch (Exception ex)
			{
				string str = "Save file out of date: ";
				Exception ex2 = ex;
				LogManager.Log(str + ((ex2 != null) ? ex2.ToString() : null));
			}
			Main.pageButtonType = int.Parse(array[3]);
			Settings.RestoreCycle("Change Page Type", Main.pageButtonType);
			Main.themeType = int.Parse(array[4]);
			Settings.RestoreCycle("Change Menu Theme", Main.themeType - 1);
			Main.fontCycle = int.Parse(array[5]);
			Settings.RestoreCycle("Change Font Type", Main.fontCycle);
			try
			{
				foreach (string text2 in array[6].Split("~~", StringSplitOptions.None))
				{
					if (text2.Contains(";;"))
					{
						string[] array6 = text2.Split(";;", StringSplitOptions.None);
						string key = array6[0];
						List<string> list = new List<string>();
						for (int k = 1; k < array6.Length; k++)
						{
							string text3 = array6[k];
							if (Buttons.GetIndex(text3) != null)
							{
								list.Add(text3);
							}
						}
						Main.ModBindings[key] = list;
					}
				}
			}
			catch
			{
			}
			try
			{
				Main.quickActions.Clear();
				foreach (string text4 in array[7].Split(";;", StringSplitOptions.None))
				{
					if (Buttons.GetIndex(text4) != null)
					{
						Main.quickActions.Add(text4);
					}
				}
			}
			catch
			{
			}
			try
			{
				foreach (string text5 in array[8].Split(";;", StringSplitOptions.None))
				{
					string buttonText = text5.Split(";", StringSplitOptions.None)[0];
					string rebindKey = text5.Split(";", StringSplitOptions.None)[1];
					ButtonInfo index = Buttons.GetIndex(buttonText);
					if (index != null)
					{
						index.rebindKey = rebindKey;
					}
				}
			}
			catch
			{
			}
			try
			{
				Main.skipButtons.Clear();
				foreach (string text6 in array[9].Split(";;", StringSplitOptions.None))
				{
					if (Buttons.GetIndex(text6) != null)
					{
						Main.skipButtons.Add(text6);
					}
				}
			}
			catch
			{
			}
			Main.hasLoadedPreferences = true;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0005BF00 File Offset: 0x0005A100
		public static void LoadPreferences()
		{
			Preferences.Load();
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0005BF08 File Offset: 0x0005A108
		public static void Panic()
		{
			Settings.AnnoyingModeOff();
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				foreach (ButtonInfo buttonInfo in array)
				{
					if (buttonInfo.enabled)
					{
						Main.Toggle(buttonInfo.buttonText, false, false);
					}
				}
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0005BF5C File Offset: 0x0005A15C
		public static void LoadPCControls()
		{
			string path = "SeralythReborn/SeralythReborn_PCControls.txt";
			if (File.Exists(path))
			{
				string[] array = File.ReadAllText(path).Split('\n', StringSplitOptions.None);
				Settings.pcBindings.Clear();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					string text = array2[i].Trim();
					if (text.Contains(" - "))
					{
						string[] array3 = text.Split(" - ", StringSplitOptions.None);
						Settings.ControllerBinding key;
						Key value;
						if (Enum.TryParse<Settings.ControllerBinding>(array3[1], out key) && Enum.TryParse<Key>(array3[0], out value))
						{
							Settings.pcBindings[key] = value;
						}
					}
				}
				return;
			}
			List<string> list = new List<string>();
			foreach (KeyValuePair<Settings.ControllerBinding, Key> keyValuePair in Settings.pcBindings)
			{
				list.Add(string.Format("{0} - {1}", keyValuePair.Value, keyValuePair.Key));
			}
			File.WriteAllLines(path, list);
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0005C064 File Offset: 0x0005A264
		public static void ApplyReconnectTime(int index)
		{
			Important.reconnectDelay = index;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0005C06C File Offset: 0x0005A26C
		public static void ApplyButtonSound(string soundName)
		{
			SoundManager.DefaultSounds["Button"] = soundName;
			Buttons.GetIndex("Change Button Sound").overlapText = "Change Button Sound <color=grey>[</color><color=green>" + soundName + "</color><color=grey>]</color>";
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0005C0A0 File Offset: 0x0005A2A0
		public static void ChangeButtonSound(bool positive = true, bool fromMenu = false)
		{
			string[] array = Enumerable.ToArray<string>(SoundManager.Sounds["Buttons"].Keys);
			int num = Array.IndexOf<string>(array, SoundManager.DefaultSounds["Button"]);
			if (num < 0)
			{
				num = 0;
			}
			num = ButtonHelper.Wrap(num, 0, array.Length - 1, positive);
			string text = array[num];
			Settings.ApplyButtonSound(text);
			Buttons.GetIndex("Change Button Sound").value = text;
			if (!fromMenu)
			{
				return;
			}
			if (VRRig.LocalRig == null)
			{
				return;
			}
			if (VRRig.LocalRig.leftHandPlayer != null)
			{
				VRRig.LocalRig.leftHandPlayer.Stop();
			}
			if (VRRig.LocalRig.rightHandPlayer != null)
			{
				VRRig.LocalRig.rightHandPlayer.Stop();
			}
			SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0005C17A File Offset: 0x0005A37A
		public static void ApplyButtonVolume(int index)
		{
			Main.buttonClickVolume = index;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0005C184 File Offset: 0x0005A384
		public static void PreviewButtonVolume(bool positive)
		{
			if (VRRig.LocalRig == null)
			{
				return;
			}
			VRRig.LocalRig.leftHandPlayer.Stop();
			VRRig.LocalRig.rightHandPlayer.Stop();
			SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0005C1D8 File Offset: 0x0005A3D8
		public static void ApplyMenuSoundpack(string packName)
		{
			SoundManager.DefaultSoundpack = packName;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0005DE5D File Offset: 0x0005C05D
		[CompilerGenerated]
		internal static void <CustomMenuName>g__Apply|129_1()
		{
			Main.doCustomName = true;
			if (!File.Exists("SeralythReborn/SeralythReborn_CustomMenuName.txt"))
			{
				File.WriteAllText("SeralythReborn/SeralythReborn_CustomMenuName.txt", "Your Text Here");
			}
			Main.customMenuName = File.ReadAllText("SeralythReborn/SeralythReborn_CustomMenuName.txt");
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0005DE90 File Offset: 0x0005C090
		[CompilerGenerated]
		internal static void <InitializeClickGUI>g__AddButton|167_0(Transform parent, ButtonInfo info, ref Settings.<>c__DisplayClass167_0 A_2)
		{
			GameObject button = Object.Instantiate<GameObject>(A_2.buttonTemplate, parent, false);
			button.SetActive(true);
			ExtGradient extGradient = Main.backgroundColor.Clone();
			for (int i = 0; i < extGradient.colors.Length; i++)
			{
				GradientColorKey gradientColorKey = extGradient.colors[i];
				extGradient.colors[i] = new GradientColorKey
				{
					time = gradientColorKey.time,
					color = Main.DarkenColor(gradientColorKey.color, 0.75f)
				};
			}
			button.AddComponent<UIColorChanger>().colors = extGradient;
			Settings.<InitializeClickGUI>g__UpdateButton|167_4(button, info);
			Transform transform = button.transform;
			if (info.incremental)
			{
				transform.Find("Increment").GetComponent<Button>().onClick.AddListener(delegate()
				{
					Main.ToggleIncremental(info.buttonText, true, true);
					SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
					Settings.<InitializeClickGUI>g__UpdateButton|167_4(button, info);
				});
				transform.Find("Decrement").GetComponent<Button>().onClick.AddListener(delegate()
				{
					Main.ToggleIncremental(info.buttonText, false, true);
					SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
					Settings.<InitializeClickGUI>g__UpdateButton|167_4(button, info);
				});
				return;
			}
			transform.Find("Toggle").GetComponent<Button>().onClick.AddListener(delegate()
			{
				Main.Toggle(info, false, false);
				SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
				Settings.<InitializeClickGUI>g__UpdateButton|167_4(button, info);
			});
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0005DFE0 File Offset: 0x0005C1E0
		[CompilerGenerated]
		internal static void <InitializeClickGUI>g__UpdateButton|167_4(GameObject button, ButtonInfo info)
		{
			Transform transform = button.transform;
			string text = info.overlapText ?? info.buttonText;
			if (Main.inputTextColor != "green")
			{
				text = text.Replace(" <color=grey>[</color><color=green>", " <color=grey>[</color><color=" + Main.inputTextColor + ">");
			}
			text = Main.FixTMProTags(text);
			text = Main.FollowMenuSettings(text, true, false);
			transform.Find("Title").GetComponent<TextMeshProUGUI>().SafeSetText(text);
			transform.Find("Title").GetComponent<TextMeshProUGUI>().spriteAsset = Main.ButtonSpriteSheet;
			string text2 = info.toolTip;
			if (Main.inputTextColor != "green")
			{
				text2 = text2.Replace("<color=green>", "<color=" + Main.inputTextColor + ">");
			}
			text2 = Main.FixTMProTags(text2);
			text2 = Main.FollowMenuSettings(text2, true, false);
			transform.Find("ToolTip").GetComponent<TextMeshProUGUI>().SafeSetText(text2);
			transform.Find("Title").GetComponent<TextMeshProUGUI>().Chams();
			transform.Find("ToolTip").GetComponent<TextMeshProUGUI>().Chams();
			button.name = text;
			if (info.label)
			{
				RectTransform component = transform.Find("Title").gameObject.GetComponent<RectTransform>();
				component.anchorMin = new Vector2(0.5f, 0.5f);
				component.anchorMax = new Vector2(0.5f, 0.5f);
				component.localPosition = new Vector3(0f, 0f, 0f);
				transform.Find("ToolTip").gameObject.SetActive(false);
				transform.Find("Toggle").gameObject.SetActive(false);
				transform.Find("Increment").gameObject.SetActive(false);
				transform.Find("Decrement").gameObject.SetActive(false);
			}
			else if (info.incremental)
			{
				transform.Find("Increment").gameObject.SetActive(true);
				transform.Find("Decrement").gameObject.SetActive(true);
				transform.Find("Increment").gameObject.GetOrAddComponent<UIColorChanger>().colors = Main.buttonColors[0];
				transform.Find("Decrement").gameObject.GetOrAddComponent<UIColorChanger>().colors = Main.buttonColors[0];
				transform.Find("Increment/Image").gameObject.GetOrAddComponent<UIColorChanger>().colors = Main.textColors[1];
				transform.Find("Decrement/Image").gameObject.GetOrAddComponent<UIColorChanger>().colors = Main.textColors[1];
			}
			else
			{
				transform.Find("Toggle").gameObject.SetActive(true);
				transform.Find("Toggle/Image").gameObject.SetActive(info.enabled);
				transform.Find("Toggle").gameObject.GetOrAddComponent<UIColorChanger>().colors = (info.enabled ? Main.buttonColors[1] : Main.buttonColors[0]);
				transform.Find("Toggle/Image").gameObject.GetOrAddComponent<UIColorChanger>().colors = (info.enabled ? Main.textColors[2] : Main.textColors[1]);
			}
			transform.Find("Title").AddComponent<UIColorChanger>().colors = Main.textColors[1];
			transform.Find("ToolTip").AddComponent<UIColorChanger>().colors = Main.textColors[1];
		}

		// Token: 0x040003ED RID: 1005
		public static GameObject TutorialObject;

		// Token: 0x040003EE RID: 1006
		public static LineRenderer TutorialSelector;

		// Token: 0x040003EF RID: 1007
		private static bool lastTrigger;

		// Token: 0x040003F0 RID: 1008
		public static bool hideId;

		// Token: 0x040003F1 RID: 1009
		private static RenderTexture spectateRenderTexture;

		// Token: 0x040003F2 RID: 1010
		private static GameObject spectateCameraObject;

		// Token: 0x040003F3 RID: 1011
		public static HashSet<VRRig> Blocked = new HashSet<VRRig>();

		// Token: 0x040003F4 RID: 1012
		public static int langInd;

		// Token: 0x040003F5 RID: 1013
		public static readonly string[] LanguageNames = new string[]
		{
			"English",
			"Español",
			"Français",
			"Deutsch",
			"日本語",
			"Italiano",
			"Português",
			"Nederlands",
			"Русский",
			"Polski"
		};

		// Token: 0x040003F6 RID: 1014
		public static readonly string[] LanguageCodes = new string[]
		{
			"en",
			"es",
			"fr",
			"de",
			"ja",
			"it",
			"pt",
			"nl",
			"ru",
			"pl"
		};

		// Token: 0x040003F7 RID: 1015
		public static readonly string[] MenuButtonNames = new string[]
		{
			"Primary",
			"Secondary",
			"Grip",
			"Trigger",
			"Joystick"
		};

		// Token: 0x040003F8 RID: 1016
		public static readonly List<Settings.ThemeDefinition> Themes = new List<Settings.ThemeDefinition>
		{
			new Settings.ThemeDefinition
			{
				Name = "SeralythReborn",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(118, 6, 252, 128))
				}),
				MenuBackground = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(22, 22, 22, 128))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(118, 6, 252, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(88, 6, 186, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Blue Magenta",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.blue, Color.magenta)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.blue)
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Dark Mode",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(50, 50, 50, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(20, 20, 20, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Strobe",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.white, Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(Color.black, Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Bloodlust",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, new Color32(110, 0, 0, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(Color.black, new Color32(110, 0, 0, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(110, 0, 0, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Rainbow",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.black),
					rainbow = true
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black),
						rainbow = true
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Player Material",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.black),
					copyRigColor = true
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black),
						copyRigColor = true
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Lava",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, new Color32(byte.MaxValue, 111, 0, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(byte.MaxValue, 111, 0, byte.MaxValue), Color.black)
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Rock",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, Color.red)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(Color.red, Color.black)
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Ice",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, new Color32(0, 174, byte.MaxValue, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(0, 174, byte.MaxValue, byte.MaxValue), Color.black)
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Water",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(0, 136, byte.MaxValue, byte.MaxValue), new Color32(0, 174, byte.MaxValue, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(0, 100, 188, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(0, 174, byte.MaxValue, byte.MaxValue), new Color32(0, 136, byte.MaxValue, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Minty",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(0, byte.MaxValue, 246, byte.MaxValue), new Color32(0, byte.MaxValue, 144, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(0, byte.MaxValue, 144, byte.MaxValue), new Color32(0, byte.MaxValue, 246, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Pink",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(byte.MaxValue, 130, byte.MaxValue, byte.MaxValue), Color.white)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(byte.MaxValue, 130, byte.MaxValue, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Purple",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(122, 35, 159, byte.MaxValue), new Color32(60, 26, 89, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(60, 26, 89, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(122, 35, 159, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Magenta Cyan",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.magenta, Color.cyan)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(Color.magenta, Color.cyan)
					}
				}),
				TextColors = (() => new ExtGradient[]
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
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Red Fade",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.red, Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.red)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.red)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.red)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Orange Fade",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(byte.MaxValue, 128, 0, byte.MaxValue), Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(byte.MaxValue, 128, 0, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(byte.MaxValue, 128, 0, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(byte.MaxValue, 128, 0, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Yellow Fade",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.yellow, Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.yellow)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.yellow)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.yellow)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Green Fade",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.green, Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.green)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.green)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.green)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Blue Fade",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.blue, Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.blue)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.blue)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.blue)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Purple Fade",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(119, 0, byte.MaxValue, byte.MaxValue), Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(119, 0, byte.MaxValue, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(119, 0, byte.MaxValue, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(119, 0, byte.MaxValue, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Magenta Fade",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.magenta, Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.magenta)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.magenta)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.magenta)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Banana",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(byte.MaxValue, byte.MaxValue, 130, byte.MaxValue), Color.white)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(byte.MaxValue, byte.MaxValue, 130, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Pride",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.red, Color.green)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Trans",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(245, 169, 184, byte.MaxValue), new Color32(91, 206, 250, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(245, 169, 184, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(91, 206, 250, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(91, 206, 250, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(91, 206, 250, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(245, 169, 184, byte.MaxValue))
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "MLM Pride",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(7, 141, 112, byte.MaxValue), new Color32(61, 26, 220, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(7, 141, 112, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(61, 26, 220, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(61, 26, 220, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(61, 26, 220, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(7, 141, 112, byte.MaxValue))
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Steel",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(50, 50, 50, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(50, 50, 50, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(75, 75, 75, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Silence",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, new Color32(80, 0, 80, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				}),
				TextColors = (() => new ExtGradient[]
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
						colors = ExtGradient.GetSolidGradient(Color.green)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Transparent",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.black),
					transparent = true
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white),
						transparent = true
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.green),
						transparent = true
					}
				}),
				TextColors = (() => new ExtGradient[]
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
						colors = ExtGradient.GetSolidGradient(Color.green)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "King",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(100, 60, 170, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(150, 100, 240, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(150, 100, 240, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
						colors = ExtGradient.GetSolidGradient(Color.cyan)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Scoreboard",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(0, 59, 4, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(192, 190, 171, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.red)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Red Scoreboard",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(225, 73, 43, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(192, 190, 171, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.red)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Rift",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(25, 25, 25, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(40, 40, 40, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(167, 66, 191, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(144, 144, 144, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(144, 144, 144, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Discord Blurple Dark",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(26, 26, 61, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(26, 26, 61, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(43, 17, 84, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "ShibaGT Gold",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, Color.gray)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.yellow)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.magenta)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "ShibaGT Genesis",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(32, 32, 32, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(32, 32, 32, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "wyvern",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(199, 115, 173, byte.MaxValue), new Color32(165, 233, 185, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(99, 58, 86, byte.MaxValue), new Color32(83, 116, 92, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(99, 58, 86, byte.MaxValue), new Color32(83, 116, 92, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
						colors = ExtGradient.GetSolidGradient(Color.green)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Steal",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(27, 27, 27, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(50, 50, 50, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(66, 66, 66, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "USA Menu",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, new Color32(100, 25, 125, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(25, 25, 25, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.green)
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Watch",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(27, 27, 27, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.red)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.green)
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "AZ Menu",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, new Color32(100, 0, 0, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(100, 0, 0, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "ImGUI",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(21, 22, 23, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(32, 50, 77, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(60, 127, 206, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Dark",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(10, 10, 10, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Light",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.white)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(245, 245, 245, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Blaze",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.black)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(byte.MaxValue, 163, 26, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "EPILEPTIC",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.black),
					epileptic = true
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black),
						epileptic = true
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Discord Blurple",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(111, 143, byte.MaxValue, byte.MaxValue), new Color32(163, 184, byte.MaxValue, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(96, 125, 219, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(147, 167, 226, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(33, 33, 101, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(33, 33, 101, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(33, 33, 101, byte.MaxValue))
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "VS Zero",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(19, 22, 27, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(19, 22, 27, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(16, 18, 22, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(82, 96, 122, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(82, 96, 122, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(82, 96, 122, byte.MaxValue))
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Weed",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(new Color32(0, 136, 16, byte.MaxValue), new Color32(0, 127, 14, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(0, 158, 15, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(0, 112, 11, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Pastel Rainbow",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.white),
					pastelRainbow = true
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white),
						pastelRainbow = true
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Rift Light",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(25, 25, 25, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(40, 40, 40, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(165, 137, byte.MaxValue, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(144, 144, 144, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(144, 144, 144, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Rose",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(176, 12, 64, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(140, 10, 51, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(250, 2, 81, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Ultraviolet",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(124, 25, 194, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(88, 9, 145, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(136, 9, 227, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Cobalt Gold",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(1, 73, 149, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(1, 46, 87, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(0, 37, 74, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(252, 179, 40, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Catppuccin Mocha",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(30, 30, 46, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(88, 91, 112, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(49, 50, 68, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(205, 214, 244, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(186, 194, 222, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(166, 173, 200, byte.MaxValue))
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Rexon",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(45, 25, 75, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(40, 15, 60, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(100, 30, 140, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Tenacity",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(32, 32, 32, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(45, 46, 51, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(231, 133, 209, byte.MaxValue), new Color32(56, 155, 193, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Mint Blue",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(32, 32, 32, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(45, 46, 51, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(40, 94, 93, byte.MaxValue), new Color32(66, 158, 157, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Pink Blood",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(32, 32, 32, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(45, 46, 51, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(byte.MaxValue, 166, 201, byte.MaxValue), new Color32(228, 0, 70, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Purple Fire",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(32, 32, 32, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(45, 46, 51, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(177, 162, 202, byte.MaxValue), new Color32(104, 71, 141, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Deep Ocean",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(new Color32(32, 32, 32, byte.MaxValue))
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(new Color32(45, 46, 51, byte.MaxValue))
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSimpleGradient(new Color32(60, 82, 145, byte.MaxValue), new Color32(0, 20, 64, byte.MaxValue))
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Bad Apple",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSimpleGradient(Color.black, Color.white)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						transparent = true
					},
					new ExtGradient
					{
						transparent = true
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "coolkidd",
				Background = (() => new ExtGradient
				{
					colors = ExtGradient.GetSolidGradient(Color.red)
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.red)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					}
				}),
				TextColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					},
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.white)
					}
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Old ShibaGT RGB",
				Background = (() => new ExtGradient
				{
					colors = new GradientColorKey[]
					{
						new GradientColorKey(Color.red, 0f),
						new GradientColorKey(Color.green, 0.333f),
						new GradientColorKey(Color.blue, 0.666f),
						new GradientColorKey(Color.red, 1f)
					}
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = new GradientColorKey[]
						{
							new GradientColorKey(Color.red, 0f),
							new GradientColorKey(Color.green, 0.333f),
							new GradientColorKey(Color.blue, 0.666f),
							new GradientColorKey(Color.red, 1f)
						}
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			},
			new Settings.ThemeDefinition
			{
				Name = "Old-ish ShibaGT RGB",
				Background = (() => new ExtGradient
				{
					colors = new GradientColorKey[]
					{
						new GradientColorKey(Color.yellow, 0f),
						new GradientColorKey(Color.red, 0.2f),
						new GradientColorKey(Color.magenta, 0.4f),
						new GradientColorKey(Color.blue, 0.6f),
						new GradientColorKey(Color.green, 0.8f),
						new GradientColorKey(Color.yellow, 1f)
					}
				}),
				ButtonColors = (() => new ExtGradient[]
				{
					new ExtGradient
					{
						colors = ExtGradient.GetSolidGradient(Color.black)
					},
					new ExtGradient
					{
						colors = new GradientColorKey[]
						{
							new GradientColorKey(Color.yellow, 0f),
							new GradientColorKey(Color.red, 0.2f),
							new GradientColorKey(Color.magenta, 0.4f),
							new GradientColorKey(Color.blue, 0.6f),
							new GradientColorKey(Color.green, 0.8f),
							new GradientColorKey(Color.yellow, 1f)
						}
					}
				}),
				TextColors = (() => new ExtGradient[]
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
				})
			}
		};

		// Token: 0x040003F9 RID: 1017
		private static int menuScaleIndex = 10;

		// Token: 0x040003FA RID: 1018
		private static int notificationScaleIndex = 6;

		// Token: 0x040003FB RID: 1019
		private static int arraylistScaleIndex = 4;

		// Token: 0x040003FC RID: 1020
		private static int overlayScaleIndex = 6;

		// Token: 0x040003FD RID: 1021
		private static int previousPage;

		// Token: 0x040003FE RID: 1022
		private static TMP_FontAsset chosenFont;

		// Token: 0x040003FF RID: 1023
		public static float fontTime;

		// Token: 0x04000400 RID: 1024
		public static int fontStyleType = 2;

		// Token: 0x04000401 RID: 1025
		public static readonly string[] InputColorNames = new string[]
		{
			"Red",
			"Orange",
			"Yellow",
			"Green",
			"Blue",
			"Cyan",
			"Purple",
			"Pink",
			"White",
			"Grey",
			"Black",
			"Rose"
		};

		// Token: 0x04000402 RID: 1026
		public static readonly string[] RealInputColors = new string[]
		{
			"red",
			"#ff8000",
			"yellow",
			"green",
			"blue",
			"#00FFFF",
			"purple",
			"#FF00FF",
			"white",
			"grey",
			"black",
			"#ff005d"
		};

		// Token: 0x04000403 RID: 1027
		public static int inputTextColorInt = 3;

		// Token: 0x04000404 RID: 1028
		public static readonly string[] NarratorNames = new string[]
		{
			"Default",
			"Kimberly",
			"Brian",
			"Matthew",
			"Joey",
			"Justin",
			"Cristiano",
			"Giorgio",
			"Ewa",
			"TikTok",
			"Grandma",
			"Trickster",
			"Elf",
			"Ghostface",
			"Zombie",
			"Narrator",
			"Pirate",
			"Song",
			"TikTok Joey",
			"Gingerbread Man",
			"Chris",
			"Thanksgiving",
			"Santa",
			"Google US",
			"Google UK",
			"Dog",
			"Jerkface",
			"Robot",
			"Vlad",
			"Obama"
		};

		// Token: 0x04000405 RID: 1029
		public static readonly Vector3[] PointerPositions = new Vector3[]
		{
			new Vector3(0f, -0.1f, 0f),
			new Vector3(0f, -0.1f, -0.15f),
			new Vector3(0f, 0.1f, -0.05f),
			new Vector3(0f, 0.0666f, 0.1f)
		};

		// Token: 0x04000406 RID: 1030
		public static readonly string[] GunVariationNames = new string[]
		{
			"Default",
			"Lightning",
			"Wavy",
			"Blocky",
			"Zigzag",
			"Spring",
			"Bouncy",
			"Audio",
			"Bezier",
			"Rope"
		};

		// Token: 0x04000407 RID: 1031
		public static readonly string[] GunDirectionNames = new string[]
		{
			"Default",
			"Legacy",
			"Laser",
			"Finger",
			"Face"
		};

		// Token: 0x04000408 RID: 1032
		private static int gunLineQualityIndex = 2;

		// Token: 0x04000409 RID: 1033
		public static readonly string[] GunQualityNames = new string[]
		{
			"Potato",
			"Low",
			"Normal",
			"High",
			"Extreme"
		};

		// Token: 0x0400040A RID: 1034
		public static readonly int[] GunQualityValues = new int[]
		{
			10,
			25,
			50,
			100,
			250
		};

		// Token: 0x0400040B RID: 1035
		public static bool currentmentalstate;

		// Token: 0x0400040C RID: 1036
		private static bool lastFocused;

		// Token: 0x0400040D RID: 1037
		private static KeywordRecognizer mainPhrases;

		// Token: 0x0400040E RID: 1038
		private static KeywordRecognizer modPhrases;

		// Token: 0x0400040F RID: 1039
		private static string[] keyWords = new string[]
		{
			"jarvis",
			"seralythreborn",
			"seralith",
			"sarolith",
			"siri",
			"google",
			"alexa",
			"dummy",
			"computer",
			"stinky",
			"silly",
			"stupid",
			"console",
			"go go gadget",
			"monika",
			"wikipedia",
			"gideon",
			"a i",
			"ai",
			"a.i",
			"chat gpt",
			"chatgpt",
			"grok",
			"grock",
			"groq",
			"garmin"
		};

		// Token: 0x04000410 RID: 1040
		private static readonly string[] cancelKeywords = new string[]
		{
			"nevermind",
			"cancel",
			"never mind",
			"stop",
			"i hate you",
			"die"
		};

		// Token: 0x04000411 RID: 1041
		private static Coroutine timeoutCoroutine;

		// Token: 0x04000412 RID: 1042
		public static DictationRecognizer drec;

		// Token: 0x04000413 RID: 1043
		public static KeywordRecognizer krec;

		// Token: 0x04000414 RID: 1044
		public static bool debugDictation;

		// Token: 0x04000415 RID: 1045
		public static bool restartOnFocus;

		// Token: 0x04000416 RID: 1046
		public static float dRestartTime;

		// Token: 0x04000417 RID: 1047
		private static LineRenderer clickGuiLine;

		// Token: 0x04000418 RID: 1048
		private static bool lastTriggerClick;

		// Token: 0x04000419 RID: 1049
		private static EventSystem eventSystem;

		// Token: 0x0400041A RID: 1050
		private static PointerEventData pointerData;

		// Token: 0x0400041B RID: 1051
		private static readonly List<RaycastResult> uiResults = new List<RaycastResult>();

		// Token: 0x0400041C RID: 1052
		private static GameObject currentUI;

		// Token: 0x0400041D RID: 1053
		private static GameObject pressedUI;

		// Token: 0x0400041E RID: 1054
		private static GameObject draggedUI;

		// Token: 0x0400041F RID: 1055
		private static Vector2 lastPointerPos;

		// Token: 0x04000420 RID: 1056
		private static Canvas canvas;

		// Token: 0x04000421 RID: 1057
		private static bool isDragging;

		// Token: 0x04000422 RID: 1058
		public static GameObject selectObject;

		// Token: 0x04000423 RID: 1059
		public static VRRig lastTarget;

		// Token: 0x04000424 RID: 1060
		public static bool lastTriggerSelect;

		// Token: 0x04000425 RID: 1061
		public static int loadingPreferencesFrame;

		// Token: 0x04000426 RID: 1062
		public static readonly Dictionary<Settings.ControllerBinding, Key> pcBindings = new Dictionary<Settings.ControllerBinding, Key>
		{
			{
				Settings.ControllerBinding.RightPrimaryButton,
				Key.E
			},
			{
				Settings.ControllerBinding.RightSecondaryButton,
				Key.R
			},
			{
				Settings.ControllerBinding.LeftPrimaryButton,
				Key.F
			},
			{
				Settings.ControllerBinding.LeftSecondaryButton,
				Key.G
			},
			{
				Settings.ControllerBinding.LeftGrip,
				Key.LeftBracket
			},
			{
				Settings.ControllerBinding.RightGrip,
				Key.RightBracket
			},
			{
				Settings.ControllerBinding.LeftTrigger,
				Key.Minus
			},
			{
				Settings.ControllerBinding.RightTrigger,
				Key.Equals
			},
			{
				Settings.ControllerBinding.JoystickClick,
				Key.Enter
			},
			{
				Settings.ControllerBinding.LeftOverride,
				Key.LeftAlt
			}
		};

		// Token: 0x0200026D RID: 621
		public class TutorialButton : MonoBehaviour
		{
			// Token: 0x060013F1 RID: 5105 RVA: 0x000C75D0 File Offset: 0x000C57D0
			public void ClickButton()
			{
				Settings.TutorialButton.ButtonType buttonType = this.buttonType;
				if (buttonType != Settings.TutorialButton.ButtonType.Pause)
				{
					if (buttonType != Settings.TutorialButton.ButtonType.Close)
					{
						return;
					}
					Object.Destroy(Settings.TutorialObject);
					Object.Destroy(Settings.TutorialSelector.gameObject);
					return;
				}
				else
				{
					VideoPlayer component = Settings.TutorialObject.transform.Find("Video").GetComponent<VideoPlayer>();
					if (component.isPlaying)
					{
						component.Pause();
						return;
					}
					component.Play();
					return;
				}
			}

			// Token: 0x04000C77 RID: 3191
			public Settings.TutorialButton.ButtonType buttonType;

			// Token: 0x02000331 RID: 817
			public enum ButtonType
			{
				// Token: 0x04001009 RID: 4105
				Pause,
				// Token: 0x0400100A RID: 4106
				Close
			}
		}

		// Token: 0x0200026E RID: 622
		public class ThemeDefinition
		{
			// Token: 0x04000C78 RID: 3192
			public string Name;

			// Token: 0x04000C79 RID: 3193
			public Func<ExtGradient> Background;

			// Token: 0x04000C7A RID: 3194
			public Func<ExtGradient> MenuBackground;

			// Token: 0x04000C7B RID: 3195
			public Func<ExtGradient[]> ButtonColors;

			// Token: 0x04000C7C RID: 3196
			public Func<ExtGradient[]> TextColors;
		}

		// Token: 0x0200026F RID: 623
		public enum ControllerBinding
		{
			// Token: 0x04000C7E RID: 3198
			None,
			// Token: 0x04000C7F RID: 3199
			LeftTrigger,
			// Token: 0x04000C80 RID: 3200
			RightTrigger,
			// Token: 0x04000C81 RID: 3201
			LeftGrip,
			// Token: 0x04000C82 RID: 3202
			RightGrip,
			// Token: 0x04000C83 RID: 3203
			LeftPrimaryButton,
			// Token: 0x04000C84 RID: 3204
			RightPrimaryButton,
			// Token: 0x04000C85 RID: 3205
			LeftSecondaryButton,
			// Token: 0x04000C86 RID: 3206
			RightSecondaryButton,
			// Token: 0x04000C87 RID: 3207
			JoystickClick,
			// Token: 0x04000C88 RID: 3208
			LeftOverride
		}

		// Token: 0x02000270 RID: 624
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000C89 RID: 3209
			public static Action <0>__HandleBlockedPlayers;

			// Token: 0x04000C8A RID: 3210
			public static Action <1>__EnableRig;

			// Token: 0x04000C8B RID: 3211
			public static Action <2>__CleanupSpectateCamera;

			// Token: 0x04000C8C RID: 3212
			public static Action <3>__CMTButtonDisabled;

			// Token: 0x04000C8D RID: 3213
			public static Action <4>__CMTText;

			// Token: 0x04000C8E RID: 3214
			public static Action <5>__CustomMenuThemePage;

			// Token: 0x04000C8F RID: 3215
			public static Action <6>__CMTButtonEnabled;

			// Token: 0x04000C90 RID: 3216
			public static Action <7>__CMTButton;

			// Token: 0x04000C91 RID: 3217
			public static Action <8>__CMTButtonEnabledFirst;

			// Token: 0x04000C92 RID: 3218
			public static Action <9>__CMTTextTitle;

			// Token: 0x04000C93 RID: 3219
			public static Action <10>__CMTTextEnabled;

			// Token: 0x04000C94 RID: 3220
			public static Action <11>__CMTTextDisabled;

			// Token: 0x04000C95 RID: 3221
			public static Action <12>__Apply;

			// Token: 0x04000C96 RID: 3222
			public static PhraseRecognizer.PhraseRecognizedDelegate <13>__ModRecognition;

			// Token: 0x04000C97 RID: 3223
			public static PhraseRecognizer.PhraseRecognizedDelegate <14>__ExecuteVoiceCommand;

			// Token: 0x04000C98 RID: 3224
			public static Action <15>__ReloadOnCategoryChange;
		}
	}
}
