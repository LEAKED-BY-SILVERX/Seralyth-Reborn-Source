using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using SeralythReborn.Mods;
using SeralythReborn.Utilities;
using TMPro;
using UnityEngine;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C4 RID: 196
	public class PatreonManager : MonoBehaviour
	{
		// Token: 0x06000B7C RID: 2940 RVA: 0x000A890E File Offset: 0x000A6B0E
		public void Awake()
		{
			PatreonManager.instance = this;
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			Action<EventData> value;
			if ((value = PatreonManager.<>O.<0>__EventReceived) == null)
			{
				value = (PatreonManager.<>O.<0>__EventReceived = new Action<EventData>(PatreonManager.EventReceived));
			}
			networkingClient.EventReceived += value;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x000A893C File Offset: 0x000A6B3C
		public static KeyValuePair<NetPlayer, PatreonManager.PatreonMembership>[] GetAllMembersInRoom()
		{
			if (NetworkSystem.Instance.InRoom)
			{
				return Enumerable.ToArray<KeyValuePair<NetPlayer, PatreonManager.PatreonMembership>>(Enumerable.Select<NetPlayer, KeyValuePair<NetPlayer, PatreonManager.PatreonMembership>>(Enumerable.Where<NetPlayer>(NetworkSystem.Instance.PlayerListOthers, (NetPlayer player) => PatreonManager.instance.PatreonMembers.ContainsKey(player.UserId)), (NetPlayer player) => new KeyValuePair<NetPlayer, PatreonManager.PatreonMembership>(player, PatreonManager.instance.PatreonMembers[player.UserId])));
			}
			return Array.Empty<KeyValuePair<NetPlayer, PatreonManager.PatreonMembership>>();
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x000A89B2 File Offset: 0x000A6BB2
		public static bool IsPlayerPatreonMember(NetPlayer player)
		{
			return PatreonManager.instance.PatreonMembers.ContainsKey(player.UserId);
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x000A89CC File Offset: 0x000A6BCC
		public static Color GetTierColor(string color)
		{
			if (color != null)
			{
				int length = color.Length;
				switch (length)
				{
				case 5:
				{
					char c = color[0];
					if (c != 'A')
					{
						if (c != 'D')
						{
							if (c == 'O')
							{
								if (color == "Owner")
								{
									return new Color32(108, 190, 127, byte.MaxValue);
								}
							}
						}
						else if (color == "Donor")
						{
							return new Color32(196, 201, 200, byte.MaxValue);
						}
					}
					else if (color == "Admin")
					{
						return new Color32(byte.MaxValue, 110, 118, byte.MaxValue);
					}
					break;
				}
				case 6:
				case 7:
					break;
				case 8:
					if (color == "Co-Owner")
					{
						return new Color32(73, 143, 214, byte.MaxValue);
					}
					break;
				case 9:
				{
					char c = color[0];
					if (c != 'B')
					{
						if (c != 'M')
						{
							if (c == 'S')
							{
								if (color == "Supporter")
								{
									return new Color32(241, 196, 15, byte.MaxValue);
								}
							}
						}
						else if (color == "Moderator")
						{
							return new Color32(88, 101, 242, byte.MaxValue);
						}
					}
					else if (color == "Boyfriend")
					{
						return new Color32(244, 171, 186, byte.MaxValue);
					}
					break;
				}
				default:
					switch (length)
					{
					case 13:
					{
						char c = color[0];
						if (c != 'B')
						{
							if (c != 'C')
							{
								if (c == 'S')
								{
									if (color == "Staff Manager")
									{
										return new Color32(102, 241, 180, byte.MaxValue);
									}
								}
							}
							else if (color == "Console Owner")
							{
								return new Color32(189, 96, 231, byte.MaxValue);
							}
						}
						else if (color == "Basic Tracker")
						{
							return new Color32(189, 221, 244, byte.MaxValue);
						}
						break;
					}
					case 14:
						if (color == "Menu Developer")
						{
							return new Color32(212, 132, 61, byte.MaxValue);
						}
						break;
					case 16:
					{
						char c = color[0];
						if (c != 'C')
						{
							if (c == 'U')
							{
								if (color == "Ultimate Tracker")
								{
									return new Color32(170, 184, 194, byte.MaxValue);
								}
							}
						}
						else if (color == "Community Helper")
						{
							return new Color32(253, 215, 101, byte.MaxValue);
						}
						break;
					}
					}
					break;
				}
			}
			return Color.white;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x000A8D64 File Offset: 0x000A6F64
		public void Update()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(this.iconPool, (KeyValuePair<VRRig, GameObject> indicator) => !PatreonManager.IndicatorsEnabled || !indicator.Key.Active() || !PatreonManager.IsPlayerPatreonMember(RigUtilities.GetPlayerFromVRRig(indicator.Key)) || PatreonManager.excludedIndicators.Contains(indicator.Key.GetPhotonPlayer())))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				this.iconPool.Remove(key);
			}
			if (!PatreonManager.IndicatorsEnabled)
			{
				return;
			}
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			foreach (KeyValuePair<NetPlayer, PatreonManager.PatreonMembership> keyValuePair2 in PatreonManager.GetAllMembersInRoom())
			{
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(keyValuePair2.Key);
				if (!(vrrigFromPlayer == null) && !PatreonManager.excludedIndicators.Contains(keyValuePair2.Key.GetPlayer()))
				{
					GameObject gameObject;
					if (!this.iconPool.TryGetValue(vrrigFromPlayer, out gameObject))
					{
						gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
						Object.Destroy(gameObject.GetComponent<Collider>());
						if (this.iconMaterial == null)
						{
							this.iconMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
							this.iconMaterial.SetFloat("_Surface", 1f);
							this.iconMaterial.SetFloat("_Blend", 0f);
							this.iconMaterial.SetFloat("_SrcBlend", 5f);
							this.iconMaterial.SetFloat("_DstBlend", 10f);
							this.iconMaterial.SetFloat("_ZWrite", 0f);
							this.iconMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
							this.iconMaterial.renderQueue = 3000;
						}
						gameObject.GetComponent<Renderer>().material = this.iconMaterial;
						gameObject.GetComponent<Renderer>().material.mainTexture = AssetUtilities.LoadTextureFromURL(keyValuePair2.Value.IconURL, "Images/Patreon/" + keyValuePair2.Key.UserId + "." + FileUtilities.GetFileExtension(keyValuePair2.Value.IconURL));
						gameObject.GetComponent<Renderer>().material.color = Color.white;
						TextMeshPro textMeshPro = new GameObject("SeralythReborn_Nametag")
						{
							transform = 
							{
								localScale = new Vector3(0.25f, 0.25f, 0.25f)
							}
						}.AddComponent<TextMeshPro>();
						textMeshPro.fontSize = 4.8f;
						textMeshPro.alignment = TextAlignmentOptions.Center;
						textMeshPro.SafeSetText(keyValuePair2.Value.TierName);
						textMeshPro.SafeSetFontStyle(Main.activeFontStyle);
						textMeshPro.SafeSetFont(Main.activeFont);
						textMeshPro.color = PatreonManager.GetTierColor(keyValuePair2.Value.TierName);
						textMeshPro.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
						textMeshPro.transform.SetParent(gameObject.transform, false);
						this.iconPool.Add(vrrigFromPlayer, gameObject);
					}
					float indicatorDistance = Console.GetIndicatorDistance(vrrigFromPlayer);
					gameObject.transform.localScale = new Vector3(0.4f, 0.4f, 0.01f) * vrrigFromPlayer.scaleFactor;
					gameObject.transform.position = Visuals.GetNameTagTransform(vrrigFromPlayer).position + Visuals.GetNameTagTransform(vrrigFromPlayer).up * (indicatorDistance * vrrigFromPlayer.scaleFactor);
					gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
					GameObject gameObject2 = gameObject.transform.Find("SeralythReborn_Nametag").gameObject;
					gameObject2.transform.position = Visuals.GetNameTagTransform(vrrigFromPlayer).position + Visuals.GetNameTagTransform(vrrigFromPlayer).up * ((indicatorDistance + 0.25f) * vrrigFromPlayer.scaleFactor);
					gameObject2.transform.LookAt(Camera.main.transform.position);
					gameObject2.transform.Rotate(0f, 180f, 0f);
				}
			}
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x000A91CC File Offset: 0x000A73CC
		public static void EventReceived(EventData data)
		{
			try
			{
				NetPlayer netPlayer = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender, false);
				if (data.Code == 63 && PatreonManager.IsPlayerPatreonMember(netPlayer))
				{
					RigUtilities.GetVRRigFromPlayer(netPlayer);
					object[] array = (data.CustomData == null) ? new object[0] : ((object[])data.CustomData);
					if (((array.Length != 0) ? ((string)array[0]) : "") == "indicator" && array.Length > 1)
					{
						object obj = array[1];
						if (obj is bool)
						{
							bool flag = (bool)obj;
							if (flag)
							{
								if (!PatreonManager.excludedIndicators.Contains(netPlayer.GetPlayer()))
								{
									PatreonManager.excludedIndicators.Add(netPlayer.GetPlayer());
								}
								else if (PatreonManager.excludedIndicators.Contains(netPlayer.GetPlayer()))
								{
									PatreonManager.excludedIndicators.Remove(netPlayer.GetPlayer());
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x000A92C8 File Offset: 0x000A74C8
		public static void ExecuteCommand(string command, RaiseEventOptions options, params object[] parameters)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			PhotonNetwork.RaiseEvent(63, Enumerable.ToArray<object>(Enumerable.Concat<object>(new object[]
			{
				command
			}, parameters)), options, SendOptions.SendReliable);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x000A92FA File Offset: 0x000A74FA
		public static void ExecuteCommand(string command, int[] targets, params object[] parameters)
		{
			PatreonManager.ExecuteCommand(command, new RaiseEventOptions
			{
				TargetActors = targets
			}, parameters);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x000A9310 File Offset: 0x000A7510
		public static void ExecuteCommand(string command, int target, params object[] parameters)
		{
			PatreonManager.ExecuteCommand(command, new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					target
				}
			}, parameters);
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x000A933B File Offset: 0x000A753B
		public static void ExecuteCommand(string command, ReceiverGroup target, params object[] parameters)
		{
			PatreonManager.ExecuteCommand(command, new RaiseEventOptions
			{
				Receivers = target
			}, parameters);
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x000A9350 File Offset: 0x000A7550
		public static void SetupPatreonMods(string patreonName)
		{
			NotificationManager.SendNotification("<color=grey>[</color><color=purple>PATREON</color><color=grey>]</color> Welcome, " + patreonName + "! Patreon mods have been enabled.", 10000, true);
			List<ButtonInfo> list = Enumerable.ToList<ButtonInfo>(Buttons.buttons[Buttons.GetCategory("Main")]);
			List<ButtonInfo> list2 = list;
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Patreon Mods";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Patreon Mods";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Opens the patreon mods.";
			list2.Add(buttonInfo);
			Buttons.buttons[Buttons.GetCategory("Main")] = list.ToArray();
			if (Main.dynamicSounds)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/patreon.ogg", "Audio/Menu/patreon.ogg", delegate(AudioClip clip)
				{
					if (clip != null)
					{
						clip.Play((float)Main.buttonClickVolume / 10f);
					}
				});
			}
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x000A9426 File Offset: 0x000A7626
		public static void ShowIndicator(bool enabled)
		{
			PatreonManager.ExecuteCommand("indicator", ReceiverGroup.All, new object[]
			{
				enabled
			});
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x000A9442 File Offset: 0x000A7642
		public static void ConstantHideIndicator()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				PatreonManager.lastPlayerCount = -1;
			}
			if (PhotonNetwork.PlayerList.Length != PatreonManager.lastPlayerCount && NetworkSystem.Instance.InRoom)
			{
				PatreonManager.ShowIndicator(false);
				PatreonManager.lastPlayerCount = PhotonNetwork.PlayerList.Length;
			}
		}

		// Token: 0x0400068B RID: 1675
		public static PatreonManager instance = null;

		// Token: 0x0400068C RID: 1676
		public readonly Dictionary<string, PatreonManager.PatreonMembership> PatreonMembers = new Dictionary<string, PatreonManager.PatreonMembership>();

		// Token: 0x0400068D RID: 1677
		private Material iconMaterial;

		// Token: 0x0400068E RID: 1678
		private readonly Dictionary<VRRig, GameObject> iconPool = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400068F RID: 1679
		private static readonly List<Player> excludedIndicators = new List<Player>();

		// Token: 0x04000690 RID: 1680
		public static bool IndicatorsEnabled = true;

		// Token: 0x04000691 RID: 1681
		public const byte PatreonByte = 63;

		// Token: 0x04000692 RID: 1682
		private static int lastPlayerCount;

		// Token: 0x020002E2 RID: 738
		public readonly struct PatreonMembership
		{
			// Token: 0x06001C6C RID: 7276 RVA: 0x000D6148 File Offset: 0x000D4348
			public PatreonMembership(string tierName, string iconURL)
			{
				this.TierName = tierName;
				this.IconURL = iconURL;
			}

			// Token: 0x04000F10 RID: 3856
			public readonly string TierName;

			// Token: 0x04000F11 RID: 3857
			public readonly string IconURL;
		}

		// Token: 0x020002E3 RID: 739
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000F12 RID: 3858
			public static Action<EventData> <0>__EventReceived;
		}
	}
}
