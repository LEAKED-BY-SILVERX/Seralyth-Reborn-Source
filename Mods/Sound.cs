using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using GorillaLocomotion;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice.Unity;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x020000AD RID: 173
	public static class Sound
	{
		// Token: 0x0600093D RID: 2365 RVA: 0x0005E354 File Offset: 0x0005C554
		public static void LoadSoundboard(bool openCategory = true)
		{
			string key = Sound.Subdirectory ?? "";
			ButtonInfo[] array;
			if (Sound.CachedButtons.TryGetValue(key, out array))
			{
				Buttons.buttons[Buttons.GetCategory("Soundboard")] = array;
				if (openCategory)
				{
					Buttons.CurrentCategoryName = "Soundboard";
				}
				return;
			}
			string path = Path.Combine("SeralythReborn", "Sounds", Sound.Subdirectory.TrimStart('/'));
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			List<ButtonInfo> list = new List<ButtonInfo>();
			if (Sound.Subdirectory != "")
			{
				List<ButtonInfo> list2 = list;
				ButtonInfo buttonInfo = new ButtonInfo();
				buttonInfo.buttonText = "Exit Subdirectory";
				string str = "Exit ";
				string[] array2 = Sound.Subdirectory.Split("/", StringSplitOptions.None);
				buttonInfo.overlapText = str + array2[array2.Length - 1];
				buttonInfo.method = delegate()
				{
					Sound.Subdirectory = FileUtilities.RemoveLastDirectory(Sound.Subdirectory);
					Sound.LoadSoundboard(true);
				};
				buttonInfo.isTogglable = false;
				buttonInfo.toolTip = "Returns you back to the last folder.";
				list2.Add(buttonInfo);
			}
			else
			{
				List<ButtonInfo> list3 = list;
				ButtonInfo buttonInfo2 = new ButtonInfo();
				buttonInfo2.buttonText = "Exit Soundboard";
				buttonInfo2.method = delegate()
				{
					Buttons.CurrentCategoryName = "Sound Mods";
				};
				buttonInfo2.isTogglable = false;
				buttonInfo2.toolTip = "Returns you back to the sound mods.";
				list3.Add(buttonInfo2);
			}
			string[] directories = Directory.GetDirectories(path);
			string[] files = Directory.GetFiles(path);
			list.AddRange(Enumerable.Select(Enumerable.Select(directories, (string folder) => new
			{
				folder = folder,
				relativePath = Path.GetRelativePath(path, folder)
			}), <>h__TransparentIdentifier0 => new ButtonInfo
			{
				buttonText = "SoundboardFolder" + <>h__TransparentIdentifier0.relativePath.Hash(),
				overlapText = "<sprite name=\"Folder\">  " + <>h__TransparentIdentifier0.relativePath + "  ",
				method = delegate()
				{
					Sound.OpenFolder(<>h__TransparentIdentifier0.relativePath);
				},
				isTogglable = false,
				toolTip = "Opens the " + <>h__TransparentIdentifier0.relativePath + " folder."
			}));
			if (!RecorderPatch.enabled)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>WARNING</color><color=grey>]</color> You are using the legacy microphone system. Modern soundboard features will not be implemented.", -1, true);
			}
			string[] array3 = files;
			for (int i = 0; i < array3.Length; i++)
			{
				string path2 = array3[i];
				string relativePath = Path.GetRelativePath(path, path2);
				string soundName = FileUtilities.RemoveFileExtension(relativePath).Replace("_", " ");
				string soundPath = Path.GetRelativePath("SeralythReborn", path2).Replace("\\", "/");
				string buttonText = "SoundboardSound" + soundName.Hash();
				if (!RecorderPatch.enabled || Sound.LegacySoundboard)
				{
					if (Sound.BindMode > 0)
					{
						List<ButtonInfo> list4 = list;
						ButtonInfo buttonInfo3 = new ButtonInfo();
						buttonInfo3.buttonText = buttonText;
						buttonInfo3.overlapText = soundName;
						buttonInfo3.method = delegate()
						{
							Sound.PrepareBindAudio(soundPath);
						};
						Action disableMethod;
						if ((disableMethod = Sound.<>O.<0>__StopAllSounds) == null)
						{
							disableMethod = (Sound.<>O.<0>__StopAllSounds = new Action(Sound.StopAllSounds));
						}
						buttonInfo3.disableMethod = disableMethod;
						buttonInfo3.toolTip = "Plays " + soundName + " through your microphone.";
						list4.Add(buttonInfo3);
					}
					else if (Sound.LoopAudio)
					{
						List<ButtonInfo> list5 = list;
						ButtonInfo buttonInfo4 = new ButtonInfo();
						buttonInfo4.buttonText = buttonText;
						buttonInfo4.overlapText = soundName;
						buttonInfo4.enableMethod = delegate()
						{
							Sound.PlayAudio(soundPath);
						};
						Action disableMethod2;
						if ((disableMethod2 = Sound.<>O.<0>__StopAllSounds) == null)
						{
							disableMethod2 = (Sound.<>O.<0>__StopAllSounds = new Action(Sound.StopAllSounds));
						}
						buttonInfo4.disableMethod = disableMethod2;
						buttonInfo4.toolTip = "Plays " + soundName + " through your microphone.";
						list5.Add(buttonInfo4);
					}
					else
					{
						list.Add(new ButtonInfo
						{
							buttonText = buttonText,
							overlapText = soundName,
							method = delegate()
							{
								Sound.PlayAudio(soundPath);
							},
							isTogglable = false,
							toolTip = "Plays " + soundName + " through your microphone."
						});
					}
				}
				else if (RecorderPatch.enabled)
				{
					ButtonInfo item = new ButtonInfo
					{
						buttonText = buttonText,
						overlapText = soundName,
						toolTip = "Allows you to view " + soundName + "'s properties.",
						method = delegate()
						{
							Sound.LoadSoundProperties(soundName, soundPath, soundName.Hash());
						},
						isTogglable = false
					};
					list.Add(item);
				}
			}
			List<ButtonInfo> list6 = list;
			ButtonInfo buttonInfo5 = new ButtonInfo();
			buttonInfo5.buttonText = "Stop All Sounds";
			Action method;
			if ((method = Sound.<>O.<0>__StopAllSounds) == null)
			{
				method = (Sound.<>O.<0>__StopAllSounds = new Action(Sound.StopAllSounds));
			}
			buttonInfo5.method = method;
			buttonInfo5.isTogglable = false;
			buttonInfo5.toolTip = "Stops all currently playing sounds.";
			list6.Add(buttonInfo5);
			List<ButtonInfo> list7 = list;
			ButtonInfo buttonInfo6 = new ButtonInfo();
			buttonInfo6.buttonText = "Open Sound Folder";
			buttonInfo6.aliases = new string[]
			{
				"Open Soundboard Folder"
			};
			ButtonInfo buttonInfo7 = buttonInfo6;
			Action method2;
			if ((method2 = Sound.<>O.<1>__OpenSoundFolder) == null)
			{
				method2 = (Sound.<>O.<1>__OpenSoundFolder = new Action(Sound.OpenSoundFolder));
			}
			buttonInfo7.method = method2;
			buttonInfo6.isTogglable = false;
			buttonInfo6.toolTip = "Opens a folder containing all of your sounds.";
			list7.Add(buttonInfo6);
			List<ButtonInfo> list8 = list;
			ButtonInfo buttonInfo8 = new ButtonInfo();
			buttonInfo8.buttonText = "Reload Sounds";
			buttonInfo8.method = delegate()
			{
				Sound.CachedButtons.Clear();
				Sound.LoadSoundboard(true);
			};
			buttonInfo8.isTogglable = false;
			buttonInfo8.toolTip = "Reloads all of your sounds.";
			list8.Add(buttonInfo8);
			List<ButtonInfo> list9 = list;
			ButtonInfo buttonInfo9 = new ButtonInfo();
			buttonInfo9.buttonText = "Get More Sounds";
			Action method3;
			if ((method3 = Sound.<>O.<2>__LoadSoundLibrary) == null)
			{
				method3 = (Sound.<>O.<2>__LoadSoundLibrary = new Action(Sound.LoadSoundLibrary));
			}
			buttonInfo9.method = method3;
			buttonInfo9.isTogglable = false;
			buttonInfo9.toolTip = "Opens a public audio library, where you can download your own sounds.";
			list9.Add(buttonInfo9);
			Sound.CachedButtons[key] = list.ToArray();
			Buttons.buttons[Buttons.GetCategory("Soundboard")] = Sound.CachedButtons[key];
			if (openCategory)
			{
				Buttons.CurrentCategoryName = "Soundboard";
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0005E8F4 File Offset: 0x0005CAF4
		public static void OpenFolder(string folder)
		{
			if (string.IsNullOrEmpty(Sound.Subdirectory))
			{
				Sound.Subdirectory = "/" + folder;
			}
			else
			{
				Sound.Subdirectory = Sound.Subdirectory.TrimEnd('/') + "/" + folder;
			}
			Sound.LoadSoundboard(true);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0005E944 File Offset: 0x0005CB44
		public static void LoadSoundLibrary()
		{
			string[] array = Main.AlphabetizeNoSkip(Main.GetHttp("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/Soundboard/SoundLibrary.txt").Split("\n", StringSplitOptions.None));
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Sound Library";
			buttonInfo.method = delegate()
			{
				Sound.LoadSoundboard(true);
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the soundboard.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			int num = 0;
			foreach (string text in array)
			{
				if (text.Length > 2)
				{
					num++;
					string[] Data = text.Split(";", StringSplitOptions.None);
					list2.Add(new ButtonInfo
					{
						buttonText = "SoundboardDownload" + num.ToString(),
						overlapText = Data[0],
						method = delegate()
						{
							Sound.DownloadSound(Data[0], "https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/Soundboard/Sounds/" + Data[1]);
						},
						isTogglable = false,
						toolTip = "Downloads " + Data[0] + " to your sound library."
					});
				}
			}
			Buttons.buttons[Buttons.GetCategory("Sound Library")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Sound Library";
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0005EA90 File Offset: 0x0005CC90
		public static void LoadSoundProperties(string soundName, string soundPath, string hash)
		{
			Sound.<>c__DisplayClass9_0 CS$<>8__locals1 = new Sound.<>c__DisplayClass9_0();
			CS$<>8__locals1.soundPath = soundPath;
			CS$<>8__locals1.hash = hash;
			CS$<>8__locals1.soundName = soundName;
			CS$<>8__locals1.playButton = null;
			CS$<>8__locals1.pauseButton = null;
			CS$<>8__locals1.durationButton = null;
			CS$<>8__locals1.skipAmount = 1f;
			CS$<>8__locals1.skipButton = null;
			bool flag = Sound.activeSounds.ContainsKey(CS$<>8__locals1.hash);
			string str = CS$<>8__locals1.soundName.Hash();
			CS$<>8__locals1.playButton = new ButtonInfo
			{
				buttonText = "Play or Pause SoundboardSound " + str,
				toolTip = "Plays or pauses the sound " + CS$<>8__locals1.soundName + ".",
				overlapText = (flag ? "Stop" : "Play"),
				enableMethod = new Action(CS$<>8__locals1.<LoadSoundProperties>g__Play|0),
				disableMethod = new Action(CS$<>8__locals1.<LoadSoundProperties>g__Stop|1),
				enabled = flag
			};
			CS$<>8__locals1.durationButton = new ButtonInfo
			{
				label = true,
				buttonText = "SoundboardSound " + str + "'s Duration",
				overlapText = "Duration: Loading..",
				method = delegate()
				{
					try
					{
						Sound.SoundData soundData;
						if (Sound.activeSounds.TryGetValue(CS$<>8__locals1.hash, out soundData) && soundData.Clip != null)
						{
							CS$<>8__locals1.durationButton.overlapText = "Duration: " + Sound.<LoadSoundProperties>g__FormatDuration|9_2((double)soundData.Clip.CurrentTime);
						}
						else
						{
							CS$<>8__locals1.durationButton.overlapText = "Duration: N/A";
						}
					}
					catch
					{
					}
				}
			};
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit " + CS$<>8__locals1.soundName + "'s Properties";
			buttonInfo.method = delegate()
			{
				Sound.LoadSoundboard(true);
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the soundboard.";
			list.Add(buttonInfo);
			list.Add(CS$<>8__locals1.playButton);
			List<ButtonInfo> list2 = list;
			if (Sound.activeSounds.TryGetValue(CS$<>8__locals1.hash, out CS$<>8__locals1.sound) && CS$<>8__locals1.sound.Clip != null)
			{
				CS$<>8__locals1.pauseButton = new ButtonInfo
				{
					buttonText = "Pause SoundboardSound " + str,
					overlapText = "Pause",
					enableMethod = delegate()
					{
						CS$<>8__locals1.sound.Clip.Pause();
						CS$<>8__locals1.pauseButton.overlapText = "Resume";
					},
					disableMethod = delegate()
					{
						CS$<>8__locals1.sound.Clip.Resume();
						CS$<>8__locals1.pauseButton.overlapText = "Pause";
					},
					toolTip = "Pauses or resumes the sound."
				};
				list2.Add(CS$<>8__locals1.pauseButton);
				list2.Add(new ButtonInfo
				{
					buttonText = "Loop SoundboardSound " + str,
					overlapText = "Loop",
					enableMethod = delegate()
					{
						CS$<>8__locals1.sound.Clip.Looping = true;
					},
					disableMethod = delegate()
					{
						CS$<>8__locals1.sound.Clip.Looping = false;
					},
					toolTip = "Makes the song loop when it ends."
				});
				CS$<>8__locals1.skipButton = new ButtonInfo
				{
					buttonText = "Skip SoundboardSound " + str,
					overlapText = string.Format("Skip <color=grey>[</color><color=green>{0:0.0}s</color><color=grey>]</color>", CS$<>8__locals1.skipAmount),
					enableMethod = delegate()
					{
						CS$<>8__locals1.sound.Clip.CurrentTime = Mathf.Clamp(CS$<>8__locals1.sound.Clip.CurrentTime + CS$<>8__locals1.skipAmount, 0f, CS$<>8__locals1.sound.Clip.Length);
					},
					disableMethod = delegate()
					{
						CS$<>8__locals1.sound.Clip.CurrentTime = Mathf.Clamp(CS$<>8__locals1.sound.Clip.CurrentTime - CS$<>8__locals1.skipAmount, 0f, CS$<>8__locals1.sound.Clip.Length);
					},
					incremental = true,
					isTogglable = false,
					toolTip = "Skips forward or backward in the sound by the skip amount."
				};
				list2.Add(CS$<>8__locals1.skipButton);
				list2.Add(CS$<>8__locals1.durationButton);
				list2.Add(new ButtonInfo
				{
					label = true,
					buttonText = "SoundboardSound " + str + "'s Length",
					overlapText = "Length: " + Sound.<LoadSoundProperties>g__FormatDuration|9_2((double)CS$<>8__locals1.sound.Clip.Length)
				});
				ButtonInfo item = ButtonHelper.CreateNumeric("Change SoundboardSound " + str + "'s Volume", 0, 200, Mathf.RoundToInt(Mathf.Clamp(CS$<>8__locals1.sound.Clip.Volume, 0f, 10f) / 0.05f), delegate(int v)
				{
					CS$<>8__locals1.sound.Clip.Volume = (float)v * 0.05f;
				}, (int v) => ((float)v * 0.05f).ToString("F2"), "Changes the volume of the sound. Higher volumes will make the sound louder, while lower volumes will make it quieter.", false, "Change Volume", null, null, true);
				ButtonInfo item2 = ButtonHelper.CreateNumeric("Change SoundboardSound " + str + "'s Speed", 0, 100, Mathf.RoundToInt(Mathf.Clamp(CS$<>8__locals1.sound.Clip.Speed, 0f, 5f) / 0.05f), delegate(int v)
				{
					CS$<>8__locals1.sound.Clip.Speed = (float)v * 0.05f;
				}, (int v) => ((float)v * 0.05f).ToString("F2"), "Changes the speed of the sound. Higher speeds will make the pitch higher, while lower speeds will make it lower.", false, "Change Speed", null, null, true);
				ButtonInfo item3 = ButtonHelper.CreateNumeric("Change Skip Amount SoundboardSound " + str, 0, 60, Mathf.RoundToInt(CS$<>8__locals1.skipAmount / 0.5f), delegate(int v)
				{
					CS$<>8__locals1.skipAmount = (float)v * 0.5f;
					CS$<>8__locals1.skipButton.overlapText = string.Format("Skip Amount <color=grey>[</color><color=green>{0:0.0}s</color><color=grey>]</color>", CS$<>8__locals1.skipAmount);
				}, (int v) => string.Format("{0:0.0}s", (float)v * 0.5f), "Changes how much time is skipped when you press the skip button.", false, "Skip Amount", null, null, false);
				list2.Add(item3);
				list2.Add(item);
				list2.Add(item2);
			}
			Buttons.buttons[Buttons.GetCategory("Sound Properties")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Sound Properties";
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0005EF90 File Offset: 0x0005D190
		public static void DownloadSound(string name, string url)
		{
			if (name.Contains(".."))
			{
				name = name.Replace("..", "");
			}
			if (name.Contains(":"))
			{
				return;
			}
			string text = Path.Combine("Sounds", Sound.Subdirectory.TrimStart('/'), name + "." + FileUtilities.GetFileExtension(url));
			if (File.Exists("SeralythReborn/" + text))
			{
				File.Delete("SeralythReborn/" + text);
			}
			AssetUtilities.audioFilePool.Remove(name);
			AssetUtilities.LoadSoundFromURL(url, text, delegate(AudioClip clip)
			{
				if (clip.length < 20f)
				{
					Main.Play2DAudio(clip, 1f);
				}
			});
			Sound.CachedButtons.Remove(Sound.Subdirectory ?? "");
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully downloaded " + name + " to the soundboard.", -1, true);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0005F078 File Offset: 0x0005D278
		public static void PlayAudio(AudioClip sound, bool disableMicrophone = false)
		{
			if (sound == null)
			{
				LogManager.LogError("AudioClip is null");
				return;
			}
			if (!NetworkSystem.Instance.InRoom)
			{
				if (Sound.soundboardAudioManager == null)
				{
					Sound.soundboardAudioManager = new GameObject("2DAudioMgr");
					Sound.soundboardAudioManager.AddComponent<AudioSource>().spatialBlend = 0f;
				}
				AudioSource component = Sound.soundboardAudioManager.GetComponent<AudioSource>();
				component.volume = 1f;
				component.clip = sound;
				component.loop = false;
				component.Play();
				Sound.AudioIsPlaying = true;
				Sound.RecoverTime = Time.time + sound.length;
				return;
			}
			if (!RecorderPatch.enabled)
			{
				NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.SourceType = Recorder.InputSourceType.AudioClip;
				NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.AudioClip = sound;
				NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.RestartRecording(true);
			}
			else if (RecorderPatch.enabled)
			{
				if (Sound.LegacySoundboard && VoiceManager.Get(1, null).AudioClips.Count == 1)
				{
					VoiceManager.Get(1, null).StopAudioClips();
				}
				VoiceManager.Get(1, null).AudioClip(sound, disableMicrophone);
			}
			if (!Sound.LoopAudio)
			{
				Sound.AudioIsPlaying = true;
				Sound.RecoverTime = Time.time + sound.length + 0.4f;
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0005F1C0 File Offset: 0x0005D3C0
		public static void PlaySoundboardSound(object file, string hash, bool loopAudio, bool bind)
		{
			Sound.<>c__DisplayClass18_0 CS$<>8__locals1 = new Sound.<>c__DisplayClass18_0();
			CS$<>8__locals1.hash = hash;
			bool[] array = new bool[]
			{
				Main.rightPrimary,
				Main.rightSecondary,
				Main.leftPrimary,
				Main.leftSecondary,
				Main.leftGrab,
				Main.rightGrab,
				Main.leftTrigger > 0.5f,
				Main.rightTrigger > 0.5f,
				Main.leftJoystickClick,
				Main.rightJoystickClick
			};
			bool flag = true;
			if (bind && Sound.BindMode > 0)
			{
				bool flag2 = array[Sound.BindMode - 1];
				flag = (flag2 && !Sound.lastBindPressed);
				Sound.lastBindPressed = flag2;
			}
			if (!flag)
			{
				return;
			}
			string text = file as string;
			if (text != null)
			{
				AssetUtilities.LoadSoundFromFile(text, new Action<AudioClip>(CS$<>8__locals1.<PlaySoundboardSound>g__Play|0));
				return;
			}
			AudioClip audioClip = file as AudioClip;
			if (audioClip != null)
			{
				CS$<>8__locals1.<PlaySoundboardSound>g__Play|0(audioClip);
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0005F2A0 File Offset: 0x0005D4A0
		public static void StopSoundboardSound(string hash)
		{
			if (Enumerable.Any<KeyValuePair<string, Sound.SoundData>>(Sound.activeSounds) && Sound.activeSounds.ContainsKey(hash))
			{
				if (RecorderPatch.enabled)
				{
					VoiceManager.Get(1, null).StopAudioClip(Sound.activeSounds[hash].Clip);
				}
				Sound.activeSounds.Remove(hash);
			}
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0005F2F6 File Offset: 0x0005D4F6
		public static void PlayAudio(string file)
		{
			if (NetworkSystem.Instance.InRoom)
			{
				AssetUtilities.LoadSoundFromFile(file, delegate(AudioClip clip)
				{
					Sound.PlayAudio(clip, false);
				});
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0005F32C File Offset: 0x0005D52C
		public static void StopAllSounds()
		{
			if (Sound.soundboardAudioManager != null)
			{
				Sound.soundboardAudioManager.GetComponent<AudioSource>().Stop();
				Sound.AudioIsPlaying = false;
				Sound.RecoverTime = -1f;
			}
			foreach (ButtonInfo[] array in Sound.CachedButtons.Values)
			{
				foreach (ButtonInfo buttonInfo in array)
				{
					if (buttonInfo != null && buttonInfo.enabled)
					{
						buttonInfo.SetEnabled(false, true);
					}
				}
			}
			if (NetworkSystem.Instance.InRoom)
			{
				if (RecorderPatch.enabled)
				{
					if (Sound.activeSounds != null)
					{
						HashSet<string> hashSet = new HashSet<string>(Sound.activeSounds.Keys);
						foreach (ButtonInfo[] array in Buttons.buttons)
						{
							foreach (ButtonInfo buttonInfo2 in array)
							{
								if (hashSet.Contains(buttonInfo2.buttonText))
								{
									buttonInfo2.SetEnabled(false, true);
								}
							}
						}
						Sound.activeSounds.Clear();
					}
					VoiceManager.Get(1, null).StopAudioClips();
					NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = false;
				}
				else
				{
					NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.SourceType = Recorder.InputSourceType.Microphone;
					NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.AudioClip = null;
					NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.RestartRecording(true);
					NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = false;
				}
			}
			Sound.AudioIsPlaying = false;
			Sound.RecoverTime = -1f;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0005F4DC File Offset: 0x0005D6DC
		public static void FixMicrophone()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (RecorderPatch.enabled)
			{
				if (Sound.activeSounds != null)
				{
					HashSet<string> hashSet = new HashSet<string>(Sound.activeSounds.Keys);
					foreach (ButtonInfo[] array in Buttons.buttons)
					{
						foreach (ButtonInfo buttonInfo in array)
						{
							if (hashSet.Contains(buttonInfo.buttonText))
							{
								buttonInfo.SetEnabled(false, true);
							}
						}
					}
					Sound.activeSounds.Clear();
				}
				VoiceManager.Get(1, null).StopAudioClips();
			}
			NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.SourceType = Recorder.InputSourceType.Microphone;
			NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.AudioClip = null;
			NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.RestartRecording(true);
			NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = false;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0005F5C8 File Offset: 0x0005D7C8
		public static void PrepareBindAudio(string file)
		{
			object obj = (new bool[]
			{
				Main.rightPrimary,
				Main.rightSecondary,
				Main.leftPrimary,
				Main.leftSecondary,
				Main.leftGrab,
				Main.rightGrab,
				Main.leftTrigger > 0.5f,
				Main.rightTrigger > 0.5f,
				Main.leftJoystickClick,
				Main.rightJoystickClick
			})[Sound.BindMode - 1];
			if (obj != null && !Sound.lastBindPressed)
			{
				if (NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.SourceType == Recorder.InputSourceType.AudioClip)
				{
					Sound.FixMicrophone();
				}
				else
				{
					Sound.PlayAudio(file);
				}
			}
			Sound.lastBindPressed = (obj != null);
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0005F676 File Offset: 0x0005D876
		public static void OpenSoundFolder()
		{
			Process.Start(FileUtilities.GetGamePath() + "/SeralythReborn/Sounds");
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0005F68D File Offset: 0x0005D88D
		public static void ApplySoundBindings(int index)
		{
			Sound.BindMode = index;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0005F698 File Offset: 0x0005D898
		public static void BetaPlayTag(int id, float volume)
		{
			if (!NetworkSystem.Instance.IsMasterClient)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not master client.", -1, true);
				return;
			}
			if (Time.time > Sound.sendEffectDelay)
			{
				object[] array = new object[]
				{
					id,
					volume,
					false
				};
				object[] eventContent = new object[]
				{
					PhotonNetwork.ServerTimestamp,
					3,
					array
				};
				try
				{
					PhotonNetwork.RaiseEvent(3, eventContent, new RaiseEventOptions
					{
						Receivers = ReceiverGroup.All
					}, SendOptions.SendUnreliable);
				}
				catch
				{
				}
				Main.RPCProtection();
				Sound.sendEffectDelay = Time.time + 0.2f;
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0005F750 File Offset: 0x0005D950
		public static void SoundSpam(int soundId, bool constant = false)
		{
			if (Main.rightGrab || constant)
			{
				if (Time.time <= Sound.soundSpamDelay)
				{
					return;
				}
				Sound.soundSpamDelay = Time.time + 0.1f;
				if (NetworkSystem.Instance.InRoom)
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
					{
						soundId,
						false,
						999999f
					});
					Main.RPCProtection();
					return;
				}
				VRRig.LocalRig.PlayHandTapLocal(soundId, false, 999999f);
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0005F7E2 File Offset: 0x0005D9E2
		public static void JmancurlySoundSpam()
		{
			Sound.SoundSpam(Random.Range(336, 338), false);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0005F7F9 File Offset: 0x0005D9F9
		public static void RandomSoundSpam()
		{
			Sound.SoundSpam(Random.Range(0, GTPlayer.Instance.materialData.Count), false);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0005F816 File Offset: 0x0005DA16
		public static void CrystalSoundSpam()
		{
			Sound.SoundSpam((new int[]
			{
				Random.Range(40, 54),
				Random.Range(214, 221)
			})[Random.Range(0, 1)], false);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0005F84A File Offset: 0x0005DA4A
		public static void SqueakSoundSpam()
		{
			if (Time.time > Sound.soundSpamDelay)
			{
				Sound.squeakToggle = !Sound.squeakToggle;
			}
			Sound.SoundSpam(Sound.squeakToggle ? 75 : 76, false);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0005F878 File Offset: 0x0005DA78
		public static void SirenSoundSpam()
		{
			if (Time.time > Sound.soundSpamDelay)
			{
				Sound.sirenToggle = !Sound.sirenToggle;
			}
			Sound.SoundSpam(Sound.sirenToggle ? 48 : 50, false);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0005F8A6 File Offset: 0x0005DAA6
		public static void CustomSoundSpam()
		{
			Sound.SoundSpam(Sound.soundId, false);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0005F8B3 File Offset: 0x0005DAB3
		public static void BetaSoundSpam(int id)
		{
			if (Main.rightGrab)
			{
				Sound.BetaPlayTag(id, 999999f);
			}
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0005F978 File Offset: 0x0005DB78
		[CompilerGenerated]
		internal static string <LoadSoundProperties>g__FormatDuration|9_2(double totalSeconds)
		{
			if (totalSeconds < 0.0)
			{
				totalSeconds = 0.0;
			}
			int num = (int)(totalSeconds / 86400.0);
			int num2 = (int)(totalSeconds % 86400.0 / 3600.0);
			int num3 = (int)(totalSeconds % 3600.0 / 60.0);
			int num4 = (int)(totalSeconds % 60.0);
			List<string> list = new List<string>();
			if (num > 0)
			{
				list.Add(string.Format("{0} day{1}", num, (num == 1) ? "" : "s"));
			}
			if (num2 > 0)
			{
				list.Add(string.Format("{0} hour{1}", num2, (num2 == 1) ? "" : "s"));
			}
			if (num3 > 0)
			{
				list.Add(string.Format("{0} minute{1}", num3, (num3 == 1) ? "" : "s"));
			}
			if (num4 > 0 || list.Count == 0)
			{
				list.Add(string.Format("{0} second{1}", num4, (num4 == 1) ? "" : "s"));
			}
			return string.Join(" ", list);
		}

		// Token: 0x04000427 RID: 1063
		public static bool LegacySoundboard = false;

		// Token: 0x04000428 RID: 1064
		public static bool LoopAudio = false;

		// Token: 0x04000429 RID: 1065
		public static bool OverlapAudio = false;

		// Token: 0x0400042A RID: 1066
		public static int BindMode;

		// Token: 0x0400042B RID: 1067
		public static string Subdirectory = "";

		// Token: 0x0400042C RID: 1068
		public static readonly Dictionary<string, ButtonInfo[]> CachedButtons = new Dictionary<string, ButtonInfo[]>();

		// Token: 0x0400042D RID: 1069
		public static bool AudioIsPlaying;

		// Token: 0x0400042E RID: 1070
		public static float RecoverTime = -1f;

		// Token: 0x0400042F RID: 1071
		private static GameObject soundboardAudioManager;

		// Token: 0x04000430 RID: 1072
		public static bool disableLocalSoundboard;

		// Token: 0x04000431 RID: 1073
		private static readonly Dictionary<string, Sound.SoundData> activeSounds = new Dictionary<string, Sound.SoundData>();

		// Token: 0x04000432 RID: 1074
		private static bool lastBindPressed;

		// Token: 0x04000433 RID: 1075
		public static readonly string[] BindModeNames = new string[]
		{
			"None",
			"A",
			"B",
			"X",
			"Y",
			"Left Grip",
			"Right Grip",
			"Left Trigger",
			"Right Trigger",
			"Left Joystick",
			"Right Joystick"
		};

		// Token: 0x04000434 RID: 1076
		public static float sendEffectDelay;

		// Token: 0x04000435 RID: 1077
		private static float soundSpamDelay;

		// Token: 0x04000436 RID: 1078
		private static bool squeakToggle;

		// Token: 0x04000437 RID: 1079
		private static bool sirenToggle;

		// Token: 0x04000438 RID: 1080
		public static int soundId;

		// Token: 0x02000283 RID: 643
		private class SoundData
		{
			// Token: 0x04000D12 RID: 3346
			public VoiceManager.Clip Clip;

			// Token: 0x04000D13 RID: 3347
			public AudioClip AudioClip;
		}

		// Token: 0x02000284 RID: 644
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000D14 RID: 3348
			public static Action <0>__StopAllSounds;

			// Token: 0x04000D15 RID: 3349
			public static Action <1>__OpenSoundFolder;

			// Token: 0x04000D16 RID: 3350
			public static Action <2>__LoadSoundLibrary;
		}
	}
}
