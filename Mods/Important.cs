using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaGameModes;
using GorillaNetworking;
using GorillaTagScripts;
using HarmonyLib;
using Photon.Pun;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Managers.DiscordRPC;
using SeralythReborn.Managers.DiscordRPC.Logging;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.TextCore;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A3 RID: 163
	public static class Important
	{
		// Token: 0x06000563 RID: 1379 RVA: 0x0002CC94 File Offset: 0x0002AE94
		public static void RoomCreator()
		{
			Important.<>c__DisplayClass1_0 CS$<>8__locals1 = new Important.<>c__DisplayClass1_0();
			CS$<>8__locals1.room = new Important.CustomRoomConfig();
			Main.prompts.Clear();
			Main.Prompt("Would you like to pick your own room name or have a random one?", delegate
			{
				string message = "Do you want to make your room name an emoji?";
				Action accept;
				if ((accept = CS$<>8__locals1.<>9__13) == null)
				{
					accept = (CS$<>8__locals1.<>9__13 = delegate()
					{
						int category = Buttons.CurrentCategoryIndex;
						string[] array = new string[]
						{
							"\ud83d\ude00",
							"\ud83d\ude02",
							"\ud83d\ude0d",
							"\ud83d\ude0e"
						};
						List<ButtonInfo> list = new List<ButtonInfo>
						{
							new ButtonInfo
							{
								label = true,
								buttonText = "Click on an emoji you'd like to use!"
							}
						};
						string[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							string emoji = array2[i];
							list.Add(new ButtonInfo
							{
								buttonText = emoji,
								method = delegate()
								{
									CS$<>8__locals1.room.name = emoji;
									Buttons.CurrentCategoryIndex = category;
									Buttons.buttons[Buttons.GetCategory("Temporary Category")] = Array.Empty<ButtonInfo>();
									CS$<>8__locals1.<RoomCreator>g__AskSize|2();
								},
								isTogglable = false
							});
						}
						Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list.ToArray();
						Buttons.CurrentCategoryName = "Temporary Category";
					});
				}
				Action decline;
				if ((decline = CS$<>8__locals1.<>9__14) == null)
				{
					decline = (CS$<>8__locals1.<>9__14 = delegate()
					{
						string message2 = "What would you like your room name to be?";
						Action accept2;
						if ((accept2 = CS$<>8__locals1.<>9__16) == null)
						{
							accept2 = (CS$<>8__locals1.<>9__16 = delegate()
							{
								if (Main.keyboardInput.IsNullOrEmpty())
								{
									Main.PromptSingle("Room name cannot be empty.", null, "Ok");
									Important.RoomCreator();
									return;
								}
								CS$<>8__locals1.room.name = Main.keyboardInput;
								base.<RoomCreator>g__AskPublic|3();
							});
						}
						Main.PromptSingleText(message2, accept2, "Ok");
					});
				}
				Main.Prompt(message, accept, decline, "Yes", "No");
			}, delegate
			{
				CS$<>8__locals1.room.name = RandomUtilities.RandomString(4);
				base.<RoomCreator>g__AskPublic|3();
			}, "My own", "Random");
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0002CCE8 File Offset: 0x0002AEE8
		public static void CheckNewAcc()
		{
			Important.<CheckNewAcc>d__3 <CheckNewAcc>d__;
			<CheckNewAcc>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<CheckNewAcc>d__.<>1__state = -1;
			<CheckNewAcc>d__.<>t__builder.Start<Important.<CheckNewAcc>d__3>(ref <CheckNewAcc>d__);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0002CD17 File Offset: 0x0002AF17
		public static IEnumerator QueueRoomCoroutine(string roomName)
		{
			Important.<QueueRoomCoroutine>d__6 <QueueRoomCoroutine>d__ = new Important.<QueueRoomCoroutine>d__6(0);
			<QueueRoomCoroutine>d__.roomName = roomName;
			return <QueueRoomCoroutine>d__;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0002CD26 File Offset: 0x0002AF26
		public static void QueueRoom(string roomName)
		{
			if (Important.queueCoroutine != null)
			{
				CoroutineManager.instance.StopCoroutine(Important.queueCoroutine);
			}
			Important.queueCoroutine = CoroutineManager.instance.StartCoroutine(Important.QueueRoomCoroutine(roomName));
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0002CD53 File Offset: 0x0002AF53
		public static void Reconnect()
		{
			string roomName = NetworkSystem.Instance.RoomName;
			NetworkSystem.Instance.ReturnToSinglePlayer();
			Important.QueueRoom(roomName);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0002CD6F File Offset: 0x0002AF6F
		public static void CancelReconnect()
		{
			if (Important.queueCoroutine != null)
			{
				CoroutineManager.instance.StopCoroutine(Important.queueCoroutine);
			}
			NetworkSystem.Instance.netState = (NetworkSystem.Instance.InRoom ? NetSystemState.InGame : NetSystemState.Idle);
			Main.partyLastCode = null;
			Main.partyKickReconnecting = false;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0002CDB0 File Offset: 0x0002AFB0
		public static void JoinRandom()
		{
			if (NetworkSystem.Instance.InRoom)
			{
				NetworkSystem.Instance.ReturnToSinglePlayer();
				CoroutineManager.instance.StartCoroutine(Important.JoinRandomDelay());
				return;
			}
			GorillaNetworkJoinTrigger triggeredTrigger = PhotonNetworkController.Instance.currentJoinTrigger ?? GorillaComputer.instance.GetJoinTriggerForZone("forest");
			PhotonNetworkController.Instance.AttemptToJoinPublicRoom(triggeredTrigger, JoinType.Solo, null, false);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0002CE17 File Offset: 0x0002B017
		public static IEnumerator JoinRandomDelay()
		{
			return new Important.<JoinRandomDelay>d__11(0);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002CE20 File Offset: 0x0002B020
		public static Task ForceCreateRoom(string name, RoomConfig options)
		{
			Important.<ForceCreateRoom>d__12 <ForceCreateRoom>d__;
			<ForceCreateRoom>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ForceCreateRoom>d__.name = name;
			<ForceCreateRoom>d__.options = options;
			<ForceCreateRoom>d__.<>1__state = -1;
			<ForceCreateRoom>d__.<>t__builder.Start<Important.<ForceCreateRoom>d__12>(ref <ForceCreateRoom>d__);
			return <ForceCreateRoom>d__.<>t__builder.Task;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0002CE6C File Offset: 0x0002B06C
		public static void CreateRoom(string roomName, bool isPublic, byte roomSize = 0, JoinType roomJoinType = JoinType.Solo)
		{
			if (roomSize > 10 && !roomName.StartsWith("@"))
			{
				roomName = "@" + roomName;
			}
			GorillaNetworkJoinTrigger gorillaNetworkJoinTrigger = PhotonNetworkController.Instance.currentJoinTrigger ?? GorillaComputer.instance.GetJoinTriggerForZone("forest");
			RoomConfig roomConfig = new RoomConfig
			{
				createIfMissing = true,
				isJoinable = true,
				isPublic = isPublic,
				MaxPlayers = ((roomSize == 0) ? RoomSystem.GetRoomSizeForCreate(gorillaNetworkJoinTrigger.zone, Enum.Parse<GameModeType>(GorillaComputer.instance.currentGameMode.Value, true), !isPublic, SubscriptionManager.IsLocalSubscribed()) : roomSize),
				CustomProps = new Hashtable
				{
					{
						"platform",
						PhotonNetworkController.Instance.platformTag
					},
					{
						"gameMode",
						gorillaNetworkJoinTrigger.GetFullDesiredGameModeString()
					},
					{
						"language",
						LocalisationManager.CurrentLanguage.ToString()
					},
					{
						"fan_club",
						SubscriptionManager.IsLocalSubscribed() ? "true" : "false"
					},
					{
						"queueName",
						GorillaComputer.instance.currentQueue
					}
				}
			};
			PhotonNetworkController.Instance.currentJoinType = roomJoinType;
			if (roomJoinType == JoinType.JoinWithParty || roomJoinType == JoinType.ForceJoinWithParty)
			{
				Task.Run(new Func<Task>(PhotonNetworkController.Instance.SendPartyFollowCommands));
			}
			switch (roomJoinType)
			{
			case JoinType.JoinWithNearby:
			case JoinType.JoinWithElevator:
				roomConfig.SetFriendIDs(PhotonNetworkController.Instance.FriendIDList);
				break;
			case JoinType.JoinWithParty:
			case JoinType.ForceJoinWithParty:
				roomConfig.SetFriendIDs(Enumerable.ToList<string>(FriendshipGroupDetection.Instance.PartyMemberIDs));
				break;
			}
			if (Important.instantCreate)
			{
				(NetworkSystem.Instance as NetworkSystemPUN).internalState = NetworkSystemPUN.InternalState.Searching_Creating;
				Important.ForceCreateRoom(roomName, roomConfig);
				return;
			}
			NetworkSystem.Instance.ConnectToRoom(roomName, roomConfig, -1);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0002D028 File Offset: 0x0002B228
		public static void BroadcastRoom(string roomName, bool create, string key, string shuffler)
		{
			string roomToJoin = NetworkSystem.ShuffleRoomName(roomName, shuffler.Substring(2, 8), true) + "|" + NetworkSystem.ShuffleRoomName("ABCDEFGHIJKLMNPQRSTUVWXYZ123456789".Substring(NetworkSystem.Instance.currentRegionIndex, 1), shuffler.Substring(0, 2), true);
			BroadcastMyRoomRequest request = new BroadcastMyRoomRequest
			{
				KeyToFollow = key,
				RoomToJoin = roomToJoin,
				Set = create
			};
			GorillaServer.Instance.BroadcastMyRoom(request, delegate
			{
			}, delegate
			{
			});
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0002D0D8 File Offset: 0x0002B2D8
		public static void RestartGame()
		{
			Preferences.Save();
			string str = Enumerable.Aggregate<string, string>("\n                                            %%%%%                                                   \n                                           %%% %%%%                                                 \n                                         %%%      %%%%                                              \n                                        %%%         %%%%        %%%  %                              \n                                      %%%%            %%%%%%%% %%%%  %%                             \n                                     %%%        %#####% %%%%%        %%                             \n                                    %%%       ############ %%%                                      \n                                  %%%       ######     %###  %%%%     %%%                           \n                                %%%%       ######        ###   %#%%    %%                           \n                             %%%#%        ######         ###%    %#%%                               \n                       %%%%  %%#%         ######         %###      %##% %%                          \n                 %%%%  %%   %##           ######%         ##%         %###%                         \n                           %#%             ######        ###            ###%                        \n                         %##%              %######%    #####              ###%                      \n#%   %##                  #######%                        ###                    \n                   %% %##                     %#######%                        ###%                 \n###                        %########%                       ###%               \n###                            %#######%                       %##%             \n                  %##                                %#######%                        ###           \n                %##%                                   %#######%                     ###%           \n###                   %##########%        #######%                   ###             \n##%                  %####%    %####        %######%                ###               \n###                  %###%        %##%         %######%              ###                \n###                 ###%          %%%           %######%            ##%                 \n###              %###                          #######          ####                  \n                %###           ####                          #######        %###                    \n####         ####                          #######       ###   ##                 \n                    %###       ####                         %######       ##%    ##%                \n###      ###                         ######      ###                         \n                         %###   ####                       ######      ###        %%%               \n####  %####                   %######     ###           #%               \n                            %%###% ####%              ########      ##%         %%%                 \n###%%######%%    %#########%      ###     %%%% %%%%                 \n                             %#   %### %###############%         ##%%%%% %%%%                       \n                              %%    %##%                       %##  %                               \n                                       %##                    %#%                                   \n                               %%        %#%%               %%%%                                    \n                               %%%         %%#%            %%%                                      \n                                      %%%%%  %%%%        %%%%                                       \n                                 %%%%           %%%     %%%                                         \n                                                  %%%% %%%                                          \n                                                    %%%%                                            ".Split("\n", StringSplitOptions.None), "", (string current, string line) => current + Environment.NewLine + "echo      " + line);
			string contents = "@echo off\ntitle Seralyth Reborn - Restarting Gorilla Tag\ncolor 5\n\ncls\necho." + str + "\necho.\n\necho Your game is restarting, please wait...\necho.\n\n:WAIT_LOOP\ntasklist /FI \"IMAGENAME eq Gorilla Tag.exe\" | find /I \"Gorilla Tag.exe\" >nul\nif %ERRORLEVEL%==0 (\n    timeout /t 1 >nul\n    goto WAIT_LOOP\n)\n\nstart steam://run/1533390\nexit";
			string text = "SeralythReborn/RestartScript.bat";
			File.WriteAllText(text, contents);
			Process.Start(FileUtilities.GetGamePath() + "/" + text);
			Application.Quit();
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0002D15D File Offset: 0x0002B35D
		public static void OpenGorillaTagFolder()
		{
			Process.Start(Assembly.GetExecutingAssembly().Location.Split("BepInEx\\", StringSplitOptions.None)[0]);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0002D17C File Offset: 0x0002B37C
		public static void DiscordRPC()
		{
			if (Important.discord == null)
			{
				Important.discord = new DiscordRpcClient("1576780881681711114")
				{
					Logger = new DiscordLogManager()
				};
				Important.discord.Initialize();
			}
			if (NetworkSystem.Instance.InRoom)
			{
				Important.endTime = null;
				if (Important.startTime == null)
				{
					Important.startTime = new DateTime?(DateTime.UtcNow);
				}
			}
			else
			{
				Important.startTime = null;
				if (Important.endTime == null)
				{
					Important.endTime = new DateTime?(DateTime.UtcNow);
				}
			}
			if (Time.time > Important.updateTime)
			{
				Important.updateTime = Time.time + 1f;
				bool inRoom = NetworkSystem.Instance.InRoom;
				string arg = inRoom ? NetworkSystem.Instance.RoomName : "-";
				DiscordRpcClient discordRpcClient = Important.discord;
				RichPresence richPresence = new RichPresence();
				richPresence.Details = (inRoom ? ("Playing " + GorillaGameManager.instance.GameType().ToString().ToLower()) : "Playing alone");
				richPresence.State = (inRoom ? string.Format("Room: {0} ({1}/{2})", arg, PhotonNetwork.PlayerList.Length, PhotonNetwork.CurrentRoom.MaxPlayers) : "Not in a room");
				richPresence.Assets = new Assets
				{
					LargeImageKey = "cone",
					LargeImageText = "Seralyth Reborn",
					SmallImageKey = (inRoom ? "online" : "offline"),
					SmallImageText = (inRoom ? "Online" : "Offline")
				};
				BaseRichPresence baseRichPresence = richPresence;
				object timestamps;
				if (!inRoom)
				{
					timestamps = null;
				}
				else
				{
					(timestamps = new Timestamps()).Start = new DateTime?(Important.startTime ?? (Important.endTime ?? DateTime.UtcNow));
				}
				baseRichPresence.Timestamps = timestamps;
				richPresence.Buttons = new Button[]
				{
					new Button
					{
						Label = "Join Discord",
						Url = Main.serverLink
					}
				};
				discordRpcClient.SetPresence(richPresence);
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0002D394 File Offset: 0x0002B594
		public static void DisableDiscordRPC()
		{
			if (Important.discord != null)
			{
				Important.discord.ClearPresence();
				Important.discord.Dispose();
				Important.discord = null;
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0002D3B8 File Offset: 0x0002B5B8
		public static void EnsureIntegrationProgram()
		{
			Important.quickSongExists = File.Exists("SeralythReborn/QuickSong.exe");
			if (!Important.quickSongExists)
			{
				Main.Prompt("This mod requires the \"QuickSong\" library. Would you like to automatically download it? (16.3mb)", delegate
				{
					using (UnityWebRequest unityWebRequest = UnityWebRequest.Get("https://github.com/Seralyth/QuickSong/releases/latest/download/QuickSong.exe"))
					{
						UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = unityWebRequest.SendWebRequest();
						while (!unityWebRequestAsyncOperation.isDone)
						{
						}
						if (unityWebRequest.result == UnityWebRequest.Result.Success)
						{
							File.WriteAllBytes("SeralythReborn/QuickSong.exe", unityWebRequest.downloadHandler.data);
							NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully downloaded QuickSong to SeralythReborn/QuickSong.exe.", -1, true);
						}
						else
						{
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Could not download QuickSong: " + (unityWebRequest.error.IsNullOrEmpty() ? "Unknown error" : unityWebRequest.error), -1, true);
						}
						Important.quickSongExists = File.Exists("SeralythReborn/QuickSong.exe");
					}
				}, delegate
				{
					Main.Toggle("Media Integration", false, false);
				}, "Yes", "No");
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0002D42D File Offset: 0x0002B62D
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x0002D434 File Offset: 0x0002B634
		public static string Title { get; private set; } = "Unknown";

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0002D43C File Offset: 0x0002B63C
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x0002D443 File Offset: 0x0002B643
		public static string Artist { get; private set; } = "Unknown";

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0002D44B File Offset: 0x0002B64B
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0002D452 File Offset: 0x0002B652
		public static Texture2D Icon { get; private set; } = new Texture2D(2, 2);

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0002D45A File Offset: 0x0002B65A
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0002D461 File Offset: 0x0002B661
		public static bool Paused { get; private set; } = true;

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0002D469 File Offset: 0x0002B669
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0002D470 File Offset: 0x0002B670
		public static float StartTime { get; private set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0002D478 File Offset: 0x0002B678
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x0002D47F File Offset: 0x0002B67F
		public static float EndTime { get; private set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0002D487 File Offset: 0x0002B687
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0002D48E File Offset: 0x0002B68E
		public static float ElapsedTime { get; private set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0002D496 File Offset: 0x0002B696
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0002D49D File Offset: 0x0002B69D
		public static bool ValidData { get; private set; }

		// Token: 0x06000583 RID: 1411 RVA: 0x0002D4A8 File Offset: 0x0002B6A8
		public static Task UpdateDataAsync()
		{
			Important.<UpdateDataAsync>d__58 <UpdateDataAsync>d__;
			<UpdateDataAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<UpdateDataAsync>d__.<>1__state = -1;
			<UpdateDataAsync>d__.<>t__builder.Start<Important.<UpdateDataAsync>d__58>(ref <UpdateDataAsync>d__);
			return <UpdateDataAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0002D4E3 File Offset: 0x0002B6E3
		private static IEnumerator UpdateDataCoroutine(float delay = 0f)
		{
			Important.<UpdateDataCoroutine>d__59 <UpdateDataCoroutine>d__ = new Important.<UpdateDataCoroutine>d__59(0);
			<UpdateDataCoroutine>d__.delay = delay;
			return <UpdateDataCoroutine>d__;
		}

		// Token: 0x06000585 RID: 1413
		[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
		internal static extern void keybd_event(uint bVk, uint bScan, uint dwFlags, uint dwExtraInfo);

		// Token: 0x06000586 RID: 1414 RVA: 0x0002D4F2 File Offset: 0x0002B6F2
		internal static void SendKey(Important.VirtualKeyCodes virtualKeyCode)
		{
			Important.keybd_event((uint)virtualKeyCode, 0U, 0U, 0U);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0002D4FD File Offset: 0x0002B6FD
		public static void PreviousTrack()
		{
			CoroutineManager.instance.StartCoroutine(Important.UpdateDataCoroutine(0.1f));
			Important.ElapsedTime = 0f;
			Important.SendKey(Important.VirtualKeyCodes.PREVIOUS_TRACK);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0002D528 File Offset: 0x0002B728
		public static void PauseTrack()
		{
			Important.Paused = !Important.Paused;
			Important.SendKey(Important.VirtualKeyCodes.PLAY_PAUSE);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0002D541 File Offset: 0x0002B741
		public static void SkipTrack()
		{
			CoroutineManager.instance.StartCoroutine(Important.UpdateDataCoroutine(0.1f));
			Important.ElapsedTime = 0f;
			Important.SendKey(Important.VirtualKeyCodes.NEXT_TRACK);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0002D56C File Offset: 0x0002B76C
		public static TMP_SpriteAsset MediaSpriteSheet
		{
			get
			{
				if (Important._mediaSpriteSheet == null)
				{
					Important._mediaSpriteSheet = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
					Important._mediaSpriteSheet.name = "SeralythReborn_SpriteSheet";
					Important.<>c__DisplayClass73_0 CS$<>8__locals1;
					CS$<>8__locals1.textureList = new List<Texture2D>();
					CS$<>8__locals1.spriteDataList = new List<ValueTuple<string, int>>();
					Important.<get_MediaSpriteSheet>g__AddSprite|73_0("Pause", AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Important/pause.png", "Images/Mods/Important/pause.png"), ref CS$<>8__locals1);
					int num = 512;
					Texture2D texture2D = new Texture2D(num, num);
					Rect[] array = texture2D.PackTextures(CS$<>8__locals1.textureList.ToArray(), 2, num);
					Important._mediaSpriteSheet.spriteSheet = texture2D;
					Important._mediaSpriteSheet.material = new Material(Shader.Find("TextMeshPro/Sprite"))
					{
						mainTexture = texture2D
					};
					Important._mediaSpriteSheet.spriteInfoList = new List<TMP_Sprite>();
					Traverse.Create(Important._mediaSpriteSheet).Field("m_Version").SetValue("1.1.0");
					Important._mediaSpriteSheet.spriteGlyphTable.Clear();
					for (int i = 0; i < CS$<>8__locals1.spriteDataList.Count; i++)
					{
						Rect rect = array[i];
						TMP_SpriteGlyph item = new TMP_SpriteGlyph
						{
							index = (uint)i,
							metrics = new GlyphMetrics(rect.width * (float)texture2D.width, rect.height * (float)texture2D.height, -(rect.width * (float)texture2D.width) / 2f, rect.height * (float)texture2D.height * 0.8f, rect.width * (float)texture2D.width),
							glyphRect = new GlyphRect((int)(rect.x * (float)texture2D.width), (int)(rect.y * (float)texture2D.height), (int)(rect.width * (float)texture2D.width), (int)(rect.height * (float)texture2D.height)),
							scale = 1f,
							atlasIndex = 0
						};
						Important._mediaSpriteSheet.spriteGlyphTable.Add(item);
					}
					Important._mediaSpriteSheet.spriteCharacterTable.Clear();
					for (int j = 0; j < CS$<>8__locals1.spriteDataList.Count; j++)
					{
						string item2 = CS$<>8__locals1.spriteDataList[j].Item1;
						TMP_SpriteCharacter item3 = new TMP_SpriteCharacter(65534U, Important._mediaSpriteSheet.spriteGlyphTable[j])
						{
							name = item2,
							scale = 1f,
							glyphIndex = (uint)j
						};
						Important._mediaSpriteSheet.spriteCharacterTable.Add(item3);
					}
					Important._mediaSpriteSheet.UpdateLookupTables();
				}
				return Important._mediaSpriteSheet;
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0002D800 File Offset: 0x0002BA00
		public static void MediaIntegration()
		{
			if (Important.quickSongExists)
			{
				if (Important.mediaIcon == null)
				{
					Important.mediaIcon = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Object.Destroy(Important.mediaIcon.GetComponent<Collider>());
					if (Important.mediaIconMaterial == null)
					{
						Important.mediaIconMaterial = new Material(AssetUtilities.LoadAsset<Shader>("Chams"));
					}
					Important.mediaIcon.GetComponent<Renderer>().material = Important.mediaIconMaterial;
				}
				Important.mediaIcon.transform.localScale = new Vector3(0.25f, 0.25f, 0.01f) * VRRig.LocalRig.scaleFactor;
				Important.mediaIcon.transform.position = GorillaTagger.Instance.headCollider.transform.TransformPoint(new Vector3(-0.5f, 0.2f, 1f));
				Important.mediaIcon.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
				if (Important.mediaText == null)
				{
					TextMeshPro orAddComponent = new GameObject("SeralythReborn_MediaText").GetOrAddComponent<TextMeshPro>();
					orAddComponent.color = Color.white;
					orAddComponent.fontSize = 0.75f;
					orAddComponent.fontStyle = Main.activeFontStyle;
					orAddComponent.font = Main.activeFont;
					orAddComponent.alignment = TextAlignmentOptions.Left;
					orAddComponent.spriteAsset = Important.MediaSpriteSheet;
					orAddComponent.margin = new Vector4(0.5f, 0f, 0f, 0f);
					if (orAddComponent != null && orAddComponent.fontMaterial != null)
					{
						orAddComponent.fontMaterial.shader = TextMeshProExtensions.TmpShader;
					}
					Important.mediaText = orAddComponent;
				}
				Important.mediaText.transform.localScale = Vector3.one * VRRig.LocalRig.scaleFactor;
				Important.mediaText.transform.position = GorillaTagger.Instance.headCollider.transform.TransformPoint(new Vector3(-0.35f, 0.2f, 1f));
				Important.mediaText.transform.LookAt(Camera.main.transform.position);
				Important.mediaText.transform.Rotate(0f, 180f, 0f);
				Important.mediaText.transform.position += Important.mediaText.transform.right * Important.mediaText.bounds.size.x;
				Main.FollowMenuSettings(Important.mediaText, null);
				float num = Mathf.Clamp(Important.ElapsedTime, Important.StartTime, Important.EndTime);
				Important.mediaText.text = string.Format("{0} - {1}\n{2}{3}:{4:00} - {5}:{6:00}", new object[]
				{
					Important.Artist,
					Important.Title,
					Important.Paused ? "  <sprite name=\"Pause\"> " : "",
					Mathf.Floor(num / 60f),
					Mathf.Floor(num % 60f),
					Mathf.Floor(Important.EndTime / 60f),
					Mathf.Floor(Important.EndTime % 60f)
				});
				if (Time.time > Important.updateDataDelay)
				{
					Important.updateDataDelay = Time.time + 5f;
					CoroutineManager.instance.StartCoroutine(Important.UpdateDataCoroutine(0f));
				}
				if (!Important.Paused)
				{
					Important.ElapsedTime += Time.deltaTime;
				}
				if (Time.time > Important.inputDelay)
				{
					if (Mathf.Abs(Main.leftJoystick.x) > 0.5f)
					{
						Important.inputDelay = Time.time + 0.5f;
						SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
						if (Main.leftJoystick.x > 0f)
						{
							Important.SkipTrack();
						}
						else
						{
							Important.PreviousTrack();
						}
					}
					if (Main.leftJoystickClick)
					{
						Important.inputDelay = Time.time + 0.5f;
						SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
						Important.PauseTrack();
					}
				}
				Texture2D texture2D = (Important.Icon == null || !Important.ValidData) ? null : Important.Icon;
				Renderer component = Important.mediaIcon.GetComponent<Renderer>();
				if (component.material.GetTexture("_MainTex") != texture2D)
				{
					component.material.SetTexture("_MainTex", texture2D);
				}
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0002DC88 File Offset: 0x0002BE88
		public static void DisableMediaIntegration()
		{
			Important.quickSongExists = false;
			if (Important.mediaIcon != null)
			{
				Object.Destroy(Important.mediaIcon);
			}
			if (Important.mediaText != null)
			{
				Object.Destroy(Important.mediaText.gameObject);
			}
			Important.mediaIcon = null;
			Important.mediaText = null;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0002DCDA File Offset: 0x0002BEDA
		public static void EnableFPC()
		{
			if (Main.TPC != null)
			{
				Important.wasenabled = Main.TPC.gameObject.transform.Find("CM vcam1").GetComponent<CinemachineVirtualCamera>().enabled;
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0002DD14 File Offset: 0x0002BF14
		public static void MoveFPC()
		{
			if (Main.TPC != null)
			{
				if (Main.menu != null && !XRSettings.isDeviceActive)
				{
					return;
				}
				float b = 90f;
				if (Keyboard.current.cKey.isPressed)
				{
					Vector2 vector = Mouse.current.scroll.ReadValue();
					Important.zoomFOV += -vector.y * 5f;
					Important.zoomFOV = Mathf.Clamp(Important.zoomFOV, 10f, 90f);
					Main.TPC.fieldOfView = Mathf.Lerp(Main.TPC.fieldOfView, Important.zoomFOV, 0.1f);
				}
				else
				{
					Important.zoomFOV = 35f;
					Main.TPC.fieldOfView = Mathf.Lerp(Main.TPC.fieldOfView, b, 0.1f);
				}
				Main.TPC.gameObject.transform.Find("CM vcam1").GetComponent<CinemachineVirtualCamera>().enabled = false;
				Main.TPC.gameObject.transform.position = (Keyboard.current.cKey.isPressed ? Vector3.Lerp(Main.TPC.transform.position, GorillaTagger.Instance.headCollider.transform.position, 0.1f) : GorillaTagger.Instance.headCollider.transform.position);
				Main.TPC.gameObject.transform.rotation = Quaternion.Lerp(Main.TPC.transform.rotation, GorillaTagger.Instance.headCollider.transform.rotation, 0.075f);
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0002DEBC File Offset: 0x0002C0BC
		public static void DisableFPC()
		{
			if (Main.TPC != null)
			{
				Main.TPC.GetComponent<Camera>().fieldOfView = 60f;
				Main.TPC.gameObject.transform.Find("CM vcam1").GetComponent<CinemachineVirtualCamera>().enabled = Important.wasenabled;
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0002DF12 File Offset: 0x0002C112
		public static void ForceEnableHands(bool enabled = true)
		{
			if (!XRSettings.isDeviceActive)
			{
				return;
			}
			ConnectedControllerHandler.Instance.overrideLeftEnable = enabled;
			ConnectedControllerHandler.Instance.overrideRightEnable = enabled;
			ConnectedControllerHandler.Instance.UpdateControllerStates();
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0002DF3C File Offset: 0x0002C13C
		public static void OculusReportMenu()
		{
			if (Main.leftPrimary && !Important.reportMenuToggle)
			{
				GorillaMetaReport component = Main.GetObject("Miscellaneous Scripts").transform.Find("MetaReporting").GetComponent<GorillaMetaReport>();
				component.gameObject.SetActive(true);
				component.enabled = true;
				component.StartOverlay(false);
			}
			Important.reportMenuToggle = Main.leftPrimary;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0002DF98 File Offset: 0x0002C198
		public static void AcceptTOS()
		{
			try
			{
				GameObject @object = Main.GetObject("Miscellaneous Scripts/PrivateUIRoom_HandRays");
				if (!(@object == null))
				{
					HandRayController component = @object.GetComponent<HandRayController>();
					PrivateUIRoom component2 = @object.GetComponent<PrivateUIRoom>();
					if (!Important.acceptedTOS && component2.inOverlay)
					{
						component.DisableHandRays();
						PrivateUIRoom.StopOverlay();
						component2.overlayForcedSources = (PrivateUIRoom.OverlaySource)0;
						if (!TOSPatches.enabled)
						{
							GorillaTagger.Instance.tapHapticStrength = 0.5f;
							GorillaSnapTurn.LoadSettingsFromCache();
							TOSPatches.enabled = true;
						}
						Important.acceptedTOS = true;
					}
					if (@object.activeSelf)
					{
						@object.SetActive(false);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0002E038 File Offset: 0x0002C238
		public static IEnumerator RedeemShinyRocks()
		{
			return new Important.<RedeemShinyRocks>d__86(0);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0002E040 File Offset: 0x0002C240
		public static void JoinDiscord()
		{
			Process.Start(Main.serverLink);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0002E050 File Offset: 0x0002C250
		public static void CopyPlayerPosition()
		{
			string str = "Body\n";
			Transform transform = GorillaTagger.Instance.bodyCollider.transform;
			string str2 = str + string.Format("new Vector3({0}f, {1}f, {2}f);", transform.position.x, transform.position.y, transform.position.z) + string.Format("new Quaternion({0}f, {1}f, {2}f, {3}f);\n\n", new object[]
			{
				transform.rotation.x,
				transform.rotation.y,
				transform.rotation.z,
				transform.rotation.w
			}) + "Head\n";
			transform = GorillaTagger.Instance.headCollider.transform;
			string str3 = str2 + string.Format("new Vector3({0}f, {1}f, {2}f);", transform.position.x, transform.position.y, transform.position.z) + string.Format("new Quaternion({0}f, {1}f, {2}f, {3}f);\n\n", new object[]
			{
				transform.rotation.x,
				transform.rotation.y,
				transform.rotation.z,
				transform.rotation.w
			}) + "Left Hand\n";
			transform = VRRig.LocalRig.leftHand.rigTarget.transform;
			string str4 = str3 + string.Format("new Vector3({0}f, {1}f, {2}f);", transform.position.x, transform.position.y, transform.position.z) + string.Format("new Quaternion({0}f, {1}f, {2}f, {3}f);\n\n", new object[]
			{
				transform.rotation.x,
				transform.rotation.y,
				transform.rotation.z,
				transform.rotation.w
			}) + "Right Hand\n";
			transform = VRRig.LocalRig.rightHand.rigTarget.transform;
			GUIUtility.systemCopyBuffer = str4 + string.Format("new Vector3({0}f, {1}f, {2}f);", transform.position.x, transform.position.y, transform.position.z) + string.Format("new Quaternion({0}f, {1}f, {2}f, {3}f);", new object[]
			{
				transform.rotation.x,
				transform.rotation.y,
				transform.rotation.z,
				transform.rotation.w
			});
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0002E350 File Offset: 0x0002C550
		public static void PhysicalQuitbox()
		{
			GameObject @object = Main.GetObject("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/QuitBox");
			Important.physicalQuitBox = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Important.physicalQuitBox.transform.position = @object.transform.position;
			Important.physicalQuitBox.transform.rotation = @object.transform.rotation;
			Important.physicalQuitBox.transform.localScale = @object.transform.localScale;
			Important.physicalQuitBox.GetComponent<Renderer>().material = CustomBoardManager.BoardMaterial;
			@object.SetActive(false);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0002E3DC File Offset: 0x0002C5DC
		public static void DisablePhysicalQuitbox()
		{
			Object.Destroy(Important.physicalQuitBox);
			Main.GetObject("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab/QuitBox").SetActive(true);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0002E3F8 File Offset: 0x0002C5F8
		public static void BlockOnMute()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.IsLocal(true) && vrrig.rigContainer.IsMuted)
				{
					Settings.BlockPlayer(vrrig);
				}
				else if (Settings.Blocked.Contains(vrrig))
				{
					Settings.UnblockPlayer(vrrig);
				}
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0002E474 File Offset: 0x0002C674
		public static void DisablePitchScaling()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				vrrig2.voicePitchForRelativeScale = new AnimationCurve(new Keyframe[]
				{
					new Keyframe(0f, 1f, 0f, 0f),
					new Keyframe(1f, 1f, 0f, 0f)
				});
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0002E52C File Offset: 0x0002C72C
		public static void EnablePitchScaling()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				vrrig2.voicePitchForRelativeScale = VRRig.LocalRig.voicePitchForRelativeScale;
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0002E5A4 File Offset: 0x0002C7A4
		public static void DisableMouthMovement()
		{
			VRRig.LocalRig.shouldSendSpeakingLoudness = false;
			LoudnessPatch.enabled = true;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0002E5B7 File Offset: 0x0002C7B7
		public static void EnableMouthMovement()
		{
			VRRig.LocalRig.shouldSendSpeakingLoudness = true;
			LoudnessPatch.enabled = false;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0002E5CC File Offset: 0x0002C7CC
		public static void CapFPS(int fps)
		{
			float num = 1f / (float)fps;
			float num2 = Time.realtimeSinceStartup - Important.lastTime;
			if (num2 < num)
			{
				int num3 = Mathf.FloorToInt((num - num2) * 1000f);
				if (num3 > 0)
				{
					Thread.Sleep(num3);
				}
			}
			Important.lastTime = Time.realtimeSinceStartup;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0002E615 File Offset: 0x0002C815
		public static void UncapFPS()
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = int.MaxValue;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0002E628 File Offset: 0x0002C828
		public static void PCButtonClick()
		{
			if (Mouse.current.leftButton.isPressed && Main.GunPointer == null)
			{
				RaycastHit raycastHit;
				Physics.Raycast(Main.TPC.ScreenPointToRay(Mouse.current.position.ReadValue()), out raycastHit, 512f, Main.NoInvisLayerMask());
				Vector3 value = Important.oldLocalPosition.GetValueOrDefault();
				if (Important.oldLocalPosition == null)
				{
					value = GorillaTagger.Instance.rightHandTriggerCollider.transform.localPosition;
					Important.oldLocalPosition = new Vector3?(value);
				}
				GorillaTagger.Instance.rightHandTriggerCollider.GetComponent<TransformFollow>().enabled = false;
				GorillaTagger.Instance.rightHandTriggerCollider.transform.position = raycastHit.point;
				return;
			}
			if (Important.oldLocalPosition != null)
			{
				GorillaTagger.Instance.rightHandTriggerCollider.transform.localPosition = Important.oldLocalPosition.Value;
				Important.oldLocalPosition = null;
			}
			GorillaTagger.Instance.rightHandTriggerCollider.GetComponent<TransformFollow>().enabled = true;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0002E73B File Offset: 0x0002C93B
		public static void DisablePCButtonClick()
		{
			if (Important.oldLocalPosition != null)
			{
				GorillaTagger.Instance.rightHandTriggerCollider.transform.localPosition = Important.oldLocalPosition.Value;
				Important.oldLocalPosition = null;
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0002E774 File Offset: 0x0002C974
		public static void PCControllerEmulation()
		{
			ControllerInputPoller.instance.rightControllerPrimaryButton |= UnityInput.GetKey(Key.E);
			ControllerInputPoller.instance.rightControllerSecondaryButton |= UnityInput.GetKey(Key.R);
			ControllerInputPoller.instance.leftControllerPrimaryButton |= UnityInput.GetKey(Key.F);
			ControllerInputPoller.instance.leftControllerSecondaryButton |= UnityInput.GetKey(Key.G);
			ControllerInputPoller.instance.leftGrab |= UnityInput.GetKey(Key.LeftBracket);
			ControllerInputPoller.instance.leftControllerGripFloat += (UnityInput.GetKey(Key.LeftBracket) ? 1f : 0f);
			ControllerInputPoller.instance.rightGrab |= UnityInput.GetKey(Key.RightBracket);
			ControllerInputPoller.instance.rightControllerGripFloat += (UnityInput.GetKey(Key.RightBracket) ? 1f : 0f);
			ControllerInputPoller.instance.rightControllerTriggerButton |= UnityInput.GetKey(Key.Equals);
			ControllerInputPoller.instance.rightControllerIndexFloat += (UnityInput.GetKey(Key.Equals) ? 1f : 0f);
			ControllerInputPoller.instance.leftControllerTriggerButton |= UnityInput.GetKey(Key.Minus);
			ControllerInputPoller.instance.leftControllerIndexFloat += (UnityInput.GetKey(Key.Minus) ? 1f : 0f);
			ControllerInputPoller.instance.rightControllerTriggerButton |= UnityInput.GetKey(Key.Equals);
			ControllerInputPoller.instance.rightControllerIndexFloat += (UnityInput.GetKey(Key.Equals) ? 1f : 0f);
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0002E934 File Offset: 0x0002CB34
		public static void DisableAprilFoolsFX()
		{
			try
			{
				foreach (AprilFoolsGravityFX aprilFoolsGravityFX in Object.FindObjectsByType<AprilFoolsGravityFX>(FindObjectsSortMode.None))
				{
					aprilFoolsGravityFX.BackToNormal();
					aprilFoolsGravityFX.Destroy();
				}
				AprilFoolsGravityFXEnablePatch.enabled = true;
			}
			catch
			{
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0002E980 File Offset: 0x0002CB80
		public static void EnableAprilFoolsFX()
		{
			try
			{
				AprilFoolsGravityFXEnablePatch.enabled = false;
				new GameObject().AddComponent<AprilFoolsGravityFX>().Start();
			}
			catch
			{
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0002E9B8 File Offset: 0x0002CBB8
		public static void ConnectToRegion(string region)
		{
			string text = PhotonNetwork.CloudRegion;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Replace("/*", "");
			}
			if (text != region)
			{
				PhotonNetwork.ConnectToRegion(region);
			}
			NetworkSystem.Instance.currentRegionIndex = Array.IndexOf<string>(NetworkSystem.Instance.regionNames, region);
			NetworkSystemPUN networkSystemPUN = (NetworkSystemPUN)NetworkSystem.Instance;
			for (int i = 0; i < networkSystemPUN.regionData.Length; i++)
			{
				NetworkRegionInfo networkRegionInfo = networkSystemPUN.regionData[i];
				networkRegionInfo.pingToRegion = ((Array.IndexOf(NetworkSystem.Instance.regionNames, networkRegionInfo) == i) ? 0 : 9999);
			}
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0002EA58 File Offset: 0x0002CC58
		public static void TagLagDetector()
		{
			if (NetworkSystem.Instance.InRoom && !NetworkSystem.Instance.IsMasterClient)
			{
				bool flag = PhotonNetwork.MasterClient.VRRig().GetTruePing() > 1000;
				if (flag)
				{
					if (!Important.lastTagLag)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>TAG LAG</color><color=grey>]</color> There is currently tag lag.", -1, true);
					}
				}
				else if (Important.lastTagLag)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=green>TAG LAG</color><color=grey>]</color> There is no longer tag lag.", -1, true);
				}
				Important.lastTagLag = flag;
				return;
			}
			if (Important.lastTagLag)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>TAG LAG</color><color=grey>]</color> There is no longer tag lag.", -1, true);
			}
			Important.lastTagLag = false;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0002EAE0 File Offset: 0x0002CCE0
		public static void SteamDetector()
		{
			bool flag = Enumerable.Any<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.IsLocal(true) && vrrig.IsSteam());
			if (flag && !Important.lastSteam)
			{
				VRRig rig = Enumerable.First<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.IsLocal(true) && vrrig.IsSteam());
				NotificationManager.SendNotification("<color=grey>[</color><color=red>STEAM</color><color=grey>]</color> " + rig.GetName() + " is on Steam.", -1, true);
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Safety/steam.ogg", "Audio/Mods/Safety/steam.ogg", delegate(AudioClip clip)
				{
					Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
				});
			}
			Important.lastSteam = flag;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0002EB9C File Offset: 0x0002CD9C
		public static string RandomRoomName()
		{
			string text;
			do
			{
				text = RandomUtilities.RandomString(4);
			}
			while (!GorillaComputer.instance.CheckAutoBanListForName(text));
			return text;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0002EC13 File Offset: 0x0002CE13
		[CompilerGenerated]
		internal static void <get_MediaSpriteSheet>g__AddSprite|73_0(string name, Texture2D tex, ref Important.<>c__DisplayClass73_0 A_2)
		{
			A_2.spriteDataList.Add(new ValueTuple<string, int>(name, A_2.textureList.Count));
			A_2.textureList.Add(tex);
		}

		// Token: 0x04000246 RID: 582
		public static string oldId = "";

		// Token: 0x04000247 RID: 583
		public static Coroutine queueCoroutine;

		// Token: 0x04000248 RID: 584
		public static int reconnectDelay = 1;

		// Token: 0x04000249 RID: 585
		public static bool instantCreate;

		// Token: 0x0400024A RID: 586
		private static DiscordRpcClient discord;

		// Token: 0x0400024B RID: 587
		private static DateTime? startTime;

		// Token: 0x0400024C RID: 588
		private static DateTime? endTime;

		// Token: 0x0400024D RID: 589
		private static float updateTime;

		// Token: 0x0400024E RID: 590
		private static bool quickSongExists;

		// Token: 0x04000257 RID: 599
		private static float updateDataDelay;

		// Token: 0x04000258 RID: 600
		private static float inputDelay;

		// Token: 0x04000259 RID: 601
		private static GameObject mediaIcon;

		// Token: 0x0400025A RID: 602
		private static Material mediaIconMaterial;

		// Token: 0x0400025B RID: 603
		private static TextMeshPro mediaText;

		// Token: 0x0400025C RID: 604
		private static TMP_SpriteAsset _mediaSpriteSheet;

		// Token: 0x0400025D RID: 605
		private static bool wasenabled = true;

		// Token: 0x0400025E RID: 606
		public static float zoomFOV = 35f;

		// Token: 0x0400025F RID: 607
		private static bool reportMenuToggle;

		// Token: 0x04000260 RID: 608
		private static bool acceptedTOS;

		// Token: 0x04000261 RID: 609
		public static GameObject physicalQuitBox;

		// Token: 0x04000262 RID: 610
		private static float lastTime;

		// Token: 0x04000263 RID: 611
		private static Vector3? oldLocalPosition;

		// Token: 0x04000264 RID: 612
		private static bool lastTagLag;

		// Token: 0x04000265 RID: 613
		private static bool lastSteam;

		// Token: 0x02000211 RID: 529
		public class CustomRoomConfig
		{
			// Token: 0x04000A90 RID: 2704
			public string name;

			// Token: 0x04000A91 RID: 2705
			public bool isPublic;

			// Token: 0x04000A92 RID: 2706
			public byte size;
		}

		// Token: 0x02000212 RID: 530
		internal enum VirtualKeyCodes : uint
		{
			// Token: 0x04000A94 RID: 2708
			NEXT_TRACK = 176U,
			// Token: 0x04000A95 RID: 2709
			PREVIOUS_TRACK,
			// Token: 0x04000A96 RID: 2710
			PLAY_PAUSE = 179U
		}
	}
}
