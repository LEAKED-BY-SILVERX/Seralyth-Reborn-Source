using System;
using System.Collections.Generic;
using Photon.Pun;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C6 RID: 198
	public class SoundManager
	{
		// Token: 0x06000B9B RID: 2971 RVA: 0x000AA330 File Offset: 0x000A8530
		public static void Play(string sound, string outputPath = null, Action<AudioClip> action = null, string buttonText = null, bool overlapHand = false, bool leftOverlap = false, bool global = false, bool vibrate = true)
		{
			if (string.IsNullOrEmpty(sound))
			{
				return;
			}
			try
			{
				bool rightHand = Main.rightHand;
				if (overlapHand)
				{
					Main.rightHand = leftOverlap;
				}
				if (Main.doButtonsVibrate && vibrate)
				{
					GorillaTagger.Instance.StartVibration(Main.rightHand, GorillaTagger.Instance.tagHapticStrength / 2f, GorillaTagger.Instance.tagHapticDuration / 2f);
				}
				object obj = SoundManager.ResolveSoundPath(sound, null);
				if (obj == null)
				{
					Main.rightHand = rightHand;
				}
				else
				{
					if (obj is int)
					{
						int num = (int)obj;
						VRRig.LocalRig.PlayHandTapLocal(num, Main.rightHand, (float)Main.buttonClickVolume / 10f);
						if (NetworkSystem.Instance.InRoom && Main.serversidedButtonSounds)
						{
							GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.Others, new object[]
							{
								num,
								Main.rightHand,
								(float)Main.buttonClickVolume / 10f
							});
						}
						Main.RPCProtection();
					}
					else
					{
						string text = obj as string;
						if (text != null)
						{
							if (string.IsNullOrEmpty(text))
							{
								Main.rightHand = rightHand;
								return;
							}
							AudioSource audioSource = Main.rightHand ? VRRig.LocalRig.leftHandPlayer : VRRig.LocalRig.rightHandPlayer;
							audioSource.volume = (float)Main.buttonClickVolume / 10f;
							AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/" + text, outputPath ?? text, action ?? delegate(AudioClip clip)
							{
								if (Main.shouldBePC | global)
								{
									AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, (float)Main.buttonClickVolume / 10f);
									return;
								}
								audioSource.PlayOneShot(clip, (float)Main.buttonClickVolume / 10f);
							});
						}
					}
					Main.rightHand = rightHand;
				}
			}
			catch (Exception ex)
			{
				LogManager.LogError(ex.Message);
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x000AA4FC File Offset: 0x000A86FC
		private static object ResolveSoundPath(string sound, string buttonText = null)
		{
			if (string.IsNullOrEmpty(sound))
			{
				return null;
			}
			Dictionary<string, object> dictionary = null;
			bool flag = !string.IsNullOrEmpty(SoundManager.DefaultSoundpack) && SoundManager.DefaultSoundpack != "None" && SoundManager.Soundpacks.TryGetValue(SoundManager.DefaultSoundpack, out dictionary) && dictionary != null;
			if (sound == "Return")
			{
				object obj;
				if (flag && dictionary.TryGetValue("Menu", out obj))
				{
					Dictionary<string, object> dictionary2 = obj as Dictionary<string, object>;
					object obj2;
					if (dictionary2 != null && dictionary2.TryGetValue("Return", out obj2))
					{
						string text = obj2 as string;
						if (text != null && !string.IsNullOrEmpty(text))
						{
							return text;
						}
					}
				}
				string text2;
				string key = SoundManager.DefaultSounds.TryGetValue("Button", out text2) ? text2 : "Default";
				Dictionary<string, object> dictionary3;
				object result;
				if (SoundManager.Sounds.TryGetValue("Buttons", out dictionary3) && dictionary3.TryGetValue(key, out result))
				{
					return result;
				}
				Dictionary<string, object> dictionary4;
				object obj3;
				if (SoundManager.Sounds.TryGetValue("Buttons", out dictionary4) && dictionary4.TryGetValue("Default", out obj3))
				{
					string text3 = obj3 as string;
					if (text3 != null && !string.IsNullOrEmpty(text3))
					{
						return text3;
					}
				}
				return null;
			}
			else
			{
				string text4 = null;
				foreach (KeyValuePair<string, Dictionary<string, object>> keyValuePair in SoundManager.Sounds)
				{
					if (keyValuePair.Value != null && keyValuePair.Value.ContainsKey(sound))
					{
						text4 = keyValuePair.Key;
						break;
					}
				}
				object obj4 = null;
				Dictionary<string, object> dictionary5;
				if (text4 != null && SoundManager.Sounds.TryGetValue(text4, out dictionary5))
				{
					dictionary5.TryGetValue(sound, out obj4);
				}
				object obj5;
				object obj6;
				if (flag && text4 != null && dictionary.TryGetValue(text4, out obj5))
				{
					Dictionary<string, object> dictionary6 = obj5 as Dictionary<string, object>;
					if (dictionary6 != null)
					{
						dictionary6.TryGetValue(sound, out obj6);
						if (obj6 == null && !dictionary6.TryGetValue("Default", out obj6))
						{
							dictionary6.TryGetValue("None", out obj6);
						}
						if (obj6 == null)
						{
							obj6 = obj4;
							goto IL_1E6;
						}
						goto IL_1E6;
					}
				}
				obj6 = obj4;
				IL_1E6:
				string text5 = obj6 as string;
				if (text5 != null)
				{
					if (string.IsNullOrEmpty(text5))
					{
						return null;
					}
					if (text5.Contains("lever$1"))
					{
						if (!string.IsNullOrEmpty(buttonText))
						{
							ButtonInfo index = Buttons.GetIndex(buttonText);
							text5 = text5.Replace("$1", (index != null && index.enabled) ? "up" : "down");
						}
						else
						{
							text5 = text5.Replace("lever$1", "leverup");
						}
					}
					return text5;
				}
				else
				{
					if (obj6 is int)
					{
						return obj6;
					}
					return null;
				}
			}
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x000AA78C File Offset: 0x000A898C
		// Note: this type is marked as 'beforefieldinit'.
		static SoundManager()
		{
			Dictionary<string, Dictionary<string, object>> dictionary = new Dictionary<string, Dictionary<string, object>>();
			dictionary["Buttons"] = new Dictionary<string, object>
			{
				{
					"Wood",
					9
				},
				{
					"Keyboard",
					66
				},
				{
					"Default",
					67
				},
				{
					"Bubble",
					84
				},
				{
					"Steal",
					"Audio/Menu/Buttons/steal.ogg"
				},
				{
					"Anthrax",
					"Audio/Menu/Buttons/anthrax.ogg"
				},
				{
					"Lever",
					"Audio/Menu/Buttons/lever.ogg"
				},
				{
					"Minecraft",
					"Audio/Menu/Buttons/minecraft.ogg"
				},
				{
					"Rec Room",
					"Audio/Menu/Buttons/lever$1.ogg"
				},
				{
					"Watch",
					"Audio/Menu/Buttons/watch.ogg"
				},
				{
					"Membrane",
					"Audio/Menu/Buttons/membrane.ogg"
				},
				{
					"Jar",
					106
				},
				{
					"Slider",
					"Audio/Menu/Buttons/slider.ogg"
				},
				{
					"Can",
					"Audio/Menu/Buttons/can.ogg"
				},
				{
					"Cut",
					"Audio/Menu/Buttons/cut.ogg"
				},
				{
					"Creamy",
					"Audio/Menu/Buttons/creamy.ogg"
				},
				{
					"Roblox Button",
					"Audio/Menu/Buttons/robloxbutton.ogg"
				},
				{
					"Roblox Tick",
					"Audio/Menu/Buttons/robloxtick.ogg"
				},
				{
					"Mouse",
					"Audio/Menu/Buttons/mouse.ogg"
				},
				{
					"Valve",
					"Audio/Menu/Buttons/valve.ogg"
				},
				{
					"Nintendo",
					"Audio/Menu/Buttons/nintendo.ogg"
				},
				{
					"Windows",
					"Audio/Menu/Buttons/windows.ogg"
				},
				{
					"Destiny",
					"Audio/Menu/Buttons/destiny.ogg"
				},
				{
					"Untitled",
					"Audio/Menu/Buttons/untitled.ogg"
				},
				{
					"Slap",
					338
				},
				{
					"Dog",
					"Audio/Menu/Buttons/dog.ogg"
				},
				{
					"GMod Spawn",
					"Audio/Menu/Buttons/gmod.ogg"
				},
				{
					"GMod Undo",
					"Audio/Menu/Buttons/undo.ogg"
				},
				{
					"Half Life",
					"Audio/Menu/Buttons/hl1.ogg"
				},
				{
					"Mine",
					"Audio/Menu/Buttons/mine.ogg"
				},
				{
					"Sensation",
					"Audio/Menu/Buttons/sensation.ogg"
				}
			};
			dictionary["Menu"] = new Dictionary<string, object>
			{
				{
					"Next",
					"Audio/Menu/next.ogg"
				},
				{
					"Previous",
					"Audio/Menu/prev.ogg"
				},
				{
					"Up",
					"Audio/Menu/up.ogg"
				},
				{
					"Down",
					"Audio/Menu/down.ogg"
				},
				{
					"Open",
					"Audio/Menu/open.ogg"
				},
				{
					"Close",
					"Audio/Menu/close.ogg"
				},
				{
					"Select",
					"Audio/Menu/select.ogg"
				},
				{
					"Achievement",
					"Audio/Menu/achievement.ogg"
				},
				{
					"Admin",
					"Audio/Menu/admin.ogg"
				},
				{
					"Patreon",
					"Audio/Menu/patreon.ogg"
				}
			};
			dictionary["Notifications"] = new Dictionary<string, object>
			{
				{
					"None",
					""
				},
				{
					"Pop",
					"Audio/Menu/Notifications/pop.ogg"
				},
				{
					"Ding",
					"Audio/Menu/Notifications/ding.ogg"
				},
				{
					"Twitter",
					"Audio/Menu/Notifications/twitter.ogg"
				},
				{
					"Discord",
					"Audio/Menu/Notifications/discord.ogg"
				},
				{
					"Whatsapp",
					"Audio/Menu/Notifications/whatsapp.ogg"
				},
				{
					"Grindr",
					"Audio/Menu/Notifications/grindr.ogg"
				},
				{
					"iOS",
					"Audio/Menu/Notifications/ios.ogg"
				},
				{
					"XP Notify",
					"Audio/Menu/Notifications/xpnotify.ogg"
				},
				{
					"XP Ding",
					"Audio/Menu/Notifications/xptrueding.ogg"
				},
				{
					"XP Question",
					"Audio/Menu/Notifications/xpding.ogg"
				},
				{
					"XP Error",
					"Audio/Menu/Notifications/xperror.ogg"
				},
				{
					"Roblox Bass",
					"Audio/Menu/Notifications/robloxbass.ogg"
				},
				{
					"Oculus",
					"Audio/Menu/Notifications/oculus.ogg"
				},
				{
					"Nintendo",
					"Audio/Menu/Notifications/nintendo.ogg"
				},
				{
					"Telegram",
					"Audio/Menu/Notifications/telegram.ogg"
				},
				{
					"7 Ding",
					"Audio/Menu/Notifications/win7-ding.ogg"
				},
				{
					"7 Error",
					"Audio/Menu/Notifications/win7-error.ogg"
				},
				{
					"7 Exclamation",
					"Audio/Menu/Notifications/win7-exc.ogg"
				},
				{
					"AOL Alert",
					"Audio/Menu/Notifications/aol-alert.ogg"
				},
				{
					"AOL Message",
					"Audio/Menu/Notifications/aol-msg.ogg"
				},
				{
					"Thunderbird",
					"Audio/Menu/Notifications/thunderbird.ogg"
				},
				{
					"Pixie Dust",
					"Audio/Menu/Notifications/pixiedust.ogg"
				},
				{
					"Moon Beam",
					"Audio/Menu/Notifications/moonbeam.ogg"
				},
				{
					"Dog",
					"Audio/Menu/Notifications/dog.ogg"
				},
				{
					"GMod Error",
					"Audio/Menu/Notifications/gmod-error.ogg"
				}
			};
			SoundManager.Sounds = dictionary;
			SoundManager.DefaultSounds = new Dictionary<string, string>
			{
				{
					"Button",
					"Default"
				},
				{
					"Notification",
					"None"
				},
				{
					"Next",
					"Next"
				},
				{
					"Previous",
					"Previous"
				},
				{
					"Up",
					"Up"
				},
				{
					"Down",
					"Down"
				},
				{
					"Open",
					"Open"
				},
				{
					"Close",
					"Close"
				},
				{
					"Select",
					"Select"
				},
				{
					"Return",
					"Default"
				}
			};
			Dictionary<string, Dictionary<string, object>> dictionary2 = new Dictionary<string, Dictionary<string, object>>();
			dictionary2["None"] = null;
			string key = "SteamVR";
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			dictionary3["Buttons"] = new Dictionary<string, object>
			{
				{
					"Default",
					"Audio/Menu/Preset/SteamVR/click.ogg"
				}
			};
			dictionary3["Menu"] = new Dictionary<string, object>
			{
				{
					"Open",
					"Audio/Menu/Preset/SteamVR/open.ogg"
				},
				{
					"Close",
					"Audio/Menu/Preset/SteamVR/close.ogg"
				},
				{
					"Achievement",
					"Audio/Menu/Preset/SteamVR/achievement.ogg"
				},
				{
					"Admin",
					"Audio/Menu/Preset/SteamVR/patreon.ogg"
				},
				{
					"Patreon",
					"Audio/Menu/Preset/SteamVR/patreon.ogg"
				}
			};
			dictionary3["Notifications"] = new Dictionary<string, object>
			{
				{
					"None",
					"Audio/Menu/Preset/SteamVR/notification.ogg"
				}
			};
			dictionary2[key] = dictionary3;
			string key2 = "Minecraft Legacy Edition";
			Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
			dictionary4["Buttons"] = new Dictionary<string, object>
			{
				{
					"Default",
					"Audio/Menu/Preset/MinecraftLegacyEdition/click.ogg"
				}
			};
			dictionary4["Menu"] = new Dictionary<string, object>
			{
				{
					"Admin",
					"Audio/Menu/Preset/MinecraftLegacyEdition/patreon.ogg"
				},
				{
					"Patreon",
					"Audio/Menu/Preset/MinecraftLegacyEdition/patreon.ogg"
				},
				{
					"Return",
					"Audio/Menu/Preset/MinecraftLegacyEdition/back.ogg"
				}
			};
			dictionary4["Notifications"] = new Dictionary<string, object>
			{
				{
					"None",
					"Audio/Menu/Preset/MinecraftLegacyEdition/notification.ogg"
				}
			};
			dictionary2[key2] = dictionary4;
			string key3 = "Playstation 2";
			Dictionary<string, object> dictionary5 = new Dictionary<string, object>();
			dictionary5["Buttons"] = new Dictionary<string, object>
			{
				{
					"Default",
					"Audio/Menu/Preset/Playstation2/click.ogg"
				}
			};
			dictionary5["Notifications"] = new Dictionary<string, object>
			{
				{
					"None",
					"Audio/Menu/Preset/Playstation2/notification.ogg"
				}
			};
			dictionary2[key3] = dictionary5;
			string key4 = "Nintendo Switch";
			Dictionary<string, object> dictionary6 = new Dictionary<string, object>();
			dictionary6["Buttons"] = new Dictionary<string, object>
			{
				{
					"Default",
					"Audio/Menu/Preset/NintendoSwitch/click.ogg"
				}
			};
			dictionary6["Menu"] = new Dictionary<string, object>
			{
				{
					"Achievement",
					"Audio/Menu/Preset/NintendoSwitch/achievement.ogg"
				},
				{
					"Return",
					"Audio/Menu/Preset/NintendoSwitch/back.ogg"
				}
			};
			dictionary6["Notifications"] = new Dictionary<string, object>
			{
				{
					"None",
					"Audio/Menu/Preset/NintendoSwitch/notification.ogg"
				}
			};
			dictionary2[key4] = dictionary6;
			SoundManager.Soundpacks = dictionary2;
			SoundManager.DefaultSoundpack = "None";
		}

		// Token: 0x04000697 RID: 1687
		public static readonly Dictionary<string, Dictionary<string, object>> Sounds;

		// Token: 0x04000698 RID: 1688
		public static Dictionary<string, string> DefaultSounds;

		// Token: 0x04000699 RID: 1689
		public static readonly Dictionary<string, Dictionary<string, object>> Soundpacks;

		// Token: 0x0400069A RID: 1690
		public static string DefaultSoundpack;
	}
}
