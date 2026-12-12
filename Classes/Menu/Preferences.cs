using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Mods;
using UnityEngine;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x0200012E RID: 302
	public static class Preferences
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x000B4818 File Offset: 0x000B2A18
		public static string JsonPath
		{
			get
			{
				return Path.Combine("SeralythReborn", "SeralythReborn_Preferences.json");
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x000B4829 File Offset: 0x000B2A29
		public static string LegacyPath
		{
			get
			{
				return Path.Combine("SeralythReborn", "SeralythReborn_Preferences.txt");
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x000B483A File Offset: 0x000B2A3A
		// (set) Token: 0x06000ECA RID: 3786 RVA: 0x000B4841 File Offset: 0x000B2A41
		public static bool IsApplyingPreferences { get; private set; }

		// Token: 0x06000ECB RID: 3787 RVA: 0x000B484C File Offset: 0x000B2A4C
		public static void RunWithoutSaving(Action action)
		{
			if (action == null)
			{
				return;
			}
			bool isApplyingPreferences = Preferences.IsApplyingPreferences;
			Preferences.IsApplyingPreferences = true;
			try
			{
				action();
			}
			finally
			{
				Preferences.IsApplyingPreferences = isApplyingPreferences;
			}
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x000B4888 File Offset: 0x000B2A88
		private static Preferences.PreferencesData BuildFullSnapshot()
		{
			Preferences.PreferencesData preferencesData = new Preferences.PreferencesData();
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				foreach (ButtonInfo buttonInfo in array)
				{
					if (!buttonInfo.detected && !buttonInfo.excludeFromSave && !buttonInfo.label)
					{
						Preferences.SavedButtonState savedButtonState = Preferences.ToSavedState(buttonInfo);
						if (savedButtonState != null)
						{
							preferencesData.buttons[buttonInfo.buttonText] = savedButtonState;
						}
					}
				}
			}
			preferencesData.favorites = Enumerable.ToList<string>(Main.favorites);
			preferencesData.quickActions = Enumerable.ToList<string>(Main.quickActions);
			preferencesData.skipButtons = Enumerable.ToList<string>(Main.skipButtons);
			preferencesData.modBindings = Enumerable.ToDictionary<KeyValuePair<string, List<string>>, string, List<string>>(Main.ModBindings, (KeyValuePair<string, List<string>> kv) => kv.Key, (KeyValuePair<string, List<string>> kv) => kv.Value);
			string text;
			preferencesData.sounds["Button"] = (SoundManager.DefaultSounds.TryGetValue("Button", out text) ? text : "Default");
			string text2;
			preferencesData.sounds["Notification"] = (SoundManager.DefaultSounds.TryGetValue("Notification", out text2) ? text2 : "None");
			preferencesData.disableLocalSoundboard = new bool?(Sound.disableLocalSoundboard);
			preferencesData.customTheme = Settings.ExportCustomTheme();
			preferencesData.oldId = (Important.oldId ?? "");
			preferencesData.misc["pageButtonType"] = Main.pageButtonType;
			preferencesData.misc["themeType"] = Main.themeType;
			preferencesData.misc["fontCycle"] = Main.fontCycle;
			preferencesData.misc["pageSize"] = Main._pageSize;
			preferencesData.misc["playTime"] = (int)MathF.Ceiling(Main.playTime);
			Dictionary<string, object> misc = preferencesData.misc;
			string key = "userId";
			Player localPlayer = PhotonNetwork.LocalPlayer;
			misc[key] = (((localPlayer != null) ? localPlayer.UserId : null) ?? "null");
			return preferencesData;
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x000B4AC8 File Offset: 0x000B2CC8
		private static Preferences.SavedButtonState ToSavedState(ButtonInfo b)
		{
			bool flag = b.isSetting && b.value != null;
			bool flag2 = !string.IsNullOrEmpty(b.rebindKey);
			if (!b.isTogglable && !flag && !flag2)
			{
				return null;
			}
			return new Preferences.SavedButtonState
			{
				enabled = new bool?(b.enabled),
				value = b.value,
				rebindKey = b.rebindKey
			};
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x000B4B38 File Offset: 0x000B2D38
		private static void WriteToDisk(Preferences.PreferencesData data)
		{
			string contents = JsonConvert.SerializeObject(data, 1);
			File.WriteAllText(Preferences.JsonPath, contents);
			Preferences._lastWriteMs = Preferences._writeClock.ElapsedMilliseconds;
			Preferences._writePending = false;
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x000B4B70 File Offset: 0x000B2D70
		private static void FlushNow()
		{
			if (Preferences._cache == null)
			{
				return;
			}
			try
			{
				Preferences.WriteToDisk(Preferences._cache);
			}
			catch (Exception ex)
			{
				LogManager.Log("Error writing preferences: " + ex.Message);
			}
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x000B4BBC File Offset: 0x000B2DBC
		private static void RequestWrite()
		{
			if (Preferences._cache == null)
			{
				return;
			}
			if (Preferences._writeClock.ElapsedMilliseconds - Preferences._lastWriteMs >= 250L)
			{
				Preferences.FlushNow();
				return;
			}
			Preferences._writePending = true;
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x000B4BEA File Offset: 0x000B2DEA
		public static void FlushPendingWrites()
		{
			if (Preferences._writePending)
			{
				Preferences.FlushNow();
			}
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x000B4BF8 File Offset: 0x000B2DF8
		public static void Save()
		{
			if (Preferences.IsApplyingPreferences)
			{
				return;
			}
			try
			{
				Preferences._cache = Preferences.BuildFullSnapshot();
				Preferences.FlushNow();
			}
			catch (Exception ex)
			{
				LogManager.Log("Error saving preferences: " + ex.Message);
			}
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x000B4C48 File Offset: 0x000B2E48
		public static void SaveButton(ButtonInfo b)
		{
			if (Preferences.IsApplyingPreferences)
			{
				return;
			}
			if (b == null || b.detected || b.excludeFromSave)
			{
				return;
			}
			try
			{
				if (Preferences._cache == null)
				{
					Preferences._cache = Preferences.BuildFullSnapshot();
				}
				Preferences.SavedButtonState savedButtonState = Preferences.ToSavedState(b);
				if (savedButtonState != null)
				{
					Preferences._cache.buttons[b.buttonText] = savedButtonState;
				}
				else
				{
					Preferences._cache.buttons.Remove(b.buttonText);
				}
				Preferences.RequestWrite();
			}
			catch (Exception ex)
			{
				LogManager.Log("Error saving button '" + b.buttonText + "': " + ex.Message);
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x000B4CF8 File Offset: 0x000B2EF8
		public static void SaveCustomTheme(Preferences.CustomThemeData theme)
		{
			if (Preferences.IsApplyingPreferences)
			{
				return;
			}
			try
			{
				if (Preferences._cache == null)
				{
					Preferences._cache = Preferences.BuildFullSnapshot();
				}
				Preferences._cache.customTheme = theme;
				Preferences.FlushNow();
			}
			catch (Exception ex)
			{
				LogManager.Log("Error saving custom theme: " + ex.Message);
			}
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x000B4D5C File Offset: 0x000B2F5C
		public static Preferences.CustomThemeData GetCustomTheme()
		{
			Preferences.PreferencesData cache = Preferences._cache;
			if (cache == null)
			{
				return null;
			}
			return cache.customTheme;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x000B4D6E File Offset: 0x000B2F6E
		public static string ExportToText()
		{
			return JsonConvert.SerializeObject(Preferences.BuildFullSnapshot(), 0);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x000B4D7C File Offset: 0x000B2F7C
		public static void ImportFromText(string json)
		{
			try
			{
				Preferences.Apply(JsonConvert.DeserializeObject<Preferences.PreferencesData>(json));
				Preferences.Save();
			}
			catch (Exception ex)
			{
				LogManager.Log("Error importing preferences from text: " + ex.Message);
			}
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x000B4DC4 File Offset: 0x000B2FC4
		public static void Load()
		{
			try
			{
				if (!File.Exists(Preferences.JsonPath))
				{
					if (File.Exists(Preferences.LegacyPath))
					{
						Preferences.MigrateLegacy();
						Main.hasLoadedPreferences = true;
						return;
					}
					Main.hasLoadedPreferences = true;
					return;
				}
				else
				{
					Preferences.Apply(JsonConvert.DeserializeObject<Preferences.PreferencesData>(File.ReadAllText(Preferences.JsonPath)));
				}
			}
			catch (Exception ex)
			{
				LogManager.Log("Error loading preferences: " + ex.Message);
			}
			Main.hasLoadedPreferences = true;
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x000B4E44 File Offset: 0x000B3044
		private static void Apply(Preferences.PreferencesData data)
		{
			if (data == null)
			{
				LogManager.Log("preferences not found!");
				return;
			}
			List<string> stale = new List<string>();
			Preferences.RunWithoutSaving(delegate
			{
				try
				{
					Settings.Panic();
				}
				catch (Exception ex2)
				{
					LogManager.Log("error resetting menu: " + ex2.Message);
				}
				foreach (KeyValuePair<string, Preferences.SavedButtonState> keyValuePair2 in (data.buttons ?? new Dictionary<string, Preferences.SavedButtonState>()))
				{
					ButtonInfo index = Buttons.GetIndex(keyValuePair2.Key);
					if (index == null)
					{
						LogManager.LogError("could not find button '" + keyValuePair2.Key + "', so we just gonna remove it from preferences.");
						stale.Add(keyValuePair2.Key);
					}
					else
					{
						try
						{
							if (!string.IsNullOrEmpty(keyValuePair2.Value.rebindKey))
							{
								index.rebindKey = keyValuePair2.Value.rebindKey;
							}
							if (keyValuePair2.Value.enabled.GetValueOrDefault() && index.isTogglable && !index.enabled && !index.label)
							{
								Main.Toggle(index.buttonText, false, false);
							}
							if (index.isSetting && keyValuePair2.Value.value != null)
							{
								index.value = keyValuePair2.Value.value;
								Action onValueChanged = index.onValueChanged;
								if (onValueChanged != null)
								{
									onValueChanged();
								}
							}
						}
						catch (Exception ex3)
						{
							string format = "Failed to restore button '{0}' (value type: {1}, value: {2}): {3}";
							object[] array = new object[4];
							array[0] = keyValuePair2.Key;
							int num = 1;
							object value = keyValuePair2.Value.value;
							array[num] = ((value != null) ? value.GetType().Name : null);
							array[2] = keyValuePair2.Value.value;
							array[3] = ex3.Message;
							LogManager.Log(string.Format(format, array));
						}
					}
				}
				foreach (string key in stale)
				{
					data.buttons.Remove(key);
				}
				try
				{
					Main.favorites.Clear();
					Main.favorites.AddRange(data.favorites ?? new List<string>());
					Main.quickActions.Clear();
					Main.quickActions.AddRange(data.quickActions ?? new List<string>());
					Main.skipButtons.Clear();
					Main.skipButtons.AddRange(data.skipButtons ?? new List<string>());
				}
				catch (Exception ex4)
				{
					LogManager.Log("Error restoring favorites/quickActions/skipButtons: " + ex4.Message);
				}
				try
				{
					Main.ModBindings.Clear();
					foreach (KeyValuePair<string, List<string>> keyValuePair3 in (data.modBindings ?? new Dictionary<string, List<string>>()))
					{
						Main.ModBindings[keyValuePair3.Key] = keyValuePair3.Value;
					}
				}
				catch (Exception ex5)
				{
					LogManager.Log("Error restoring mod bindings: " + ex5.Message);
				}
				try
				{
					Preferences.RestoreSound("Change Button Sound", "Button", data.sounds);
					Preferences.RestoreSound("Change Notification Sound", "Notification", data.sounds);
					if (data.disableLocalSoundboard != null)
					{
						Sound.disableLocalSoundboard = data.disableLocalSoundboard.Value;
					}
					ButtonInfo index2 = Buttons.GetIndex("Disable Local Soundboard");
					if (index2 != null)
					{
						index2.enabled = Sound.disableLocalSoundboard;
					}
				}
				catch (Exception ex6)
				{
					LogManager.Log("Error restoring sound settings: " + ex6.Message);
				}
				try
				{
					if (!string.IsNullOrEmpty(data.oldId))
					{
						Important.oldId = data.oldId;
					}
				}
				catch (Exception ex7)
				{
					LogManager.Log("Error restoring oldId: " + ex7.Message);
				}
				try
				{
					if (data.misc != null)
					{
						object value2;
						if (data.misc.TryGetValue("pageButtonType", out value2))
						{
							Main.pageButtonType = Preferences.SafeInt(value2, Main.pageButtonType);
						}
						object value3;
						if (data.misc.TryGetValue("themeType", out value3))
						{
							Main.themeType = Preferences.SafeInt(value3, Main.themeType);
						}
						object value4;
						if (data.misc.TryGetValue("fontCycle", out value4))
						{
							Main.fontCycle = Preferences.SafeInt(value4, Main.fontCycle);
						}
						object value5;
						if (data.misc.TryGetValue("pageSize", out value5))
						{
							Main._pageSize = Preferences.SafeInt(value5, Main._pageSize);
						}
						object value6;
						if (data.misc.TryGetValue("playTime", out value6))
						{
							Main.playTime = (float)Preferences.SafeInt(value6, (int)Main.playTime);
						}
						object obj;
						if (data.misc.TryGetValue("userId", out obj))
						{
							string text = obj as string;
							if (text != null && !string.IsNullOrEmpty(text) && text != "null")
							{
								Important.oldId = text;
							}
						}
					}
				}
				catch (Exception ex8)
				{
					LogManager.Log("Error restoring misc settings: " + ex8.Message);
				}
				try
				{
					if (data.customTheme != null)
					{
						Settings.ApplyTheme(data.customTheme);
					}
				}
				catch (Exception ex9)
				{
					LogManager.Log("Error applying custom theme: " + ex9.Message);
				}
			});
			try
			{
				Preferences.PreferencesData preferencesData = Preferences.BuildFullSnapshot();
				Preferences.PreferencesData preferencesData2 = new Preferences.PreferencesData
				{
					buttons = new Dictionary<string, Preferences.SavedButtonState>(preferencesData.buttons)
				};
				if (data.buttons != null)
				{
					foreach (KeyValuePair<string, Preferences.SavedButtonState> keyValuePair in data.buttons)
					{
						if (Buttons.GetIndex(keyValuePair.Key) != null && !preferencesData2.buttons.ContainsKey(keyValuePair.Key))
						{
							preferencesData2.buttons[keyValuePair.Key] = keyValuePair.Value;
						}
					}
				}
				preferencesData2.favorites = preferencesData.favorites;
				preferencesData2.quickActions = preferencesData.quickActions;
				preferencesData2.skipButtons = preferencesData.skipButtons;
				preferencesData2.modBindings = preferencesData.modBindings;
				preferencesData2.sounds = preferencesData.sounds;
				preferencesData2.disableLocalSoundboard = preferencesData.disableLocalSoundboard;
				preferencesData2.customTheme = preferencesData.customTheme;
				preferencesData2.oldId = preferencesData.oldId;
				preferencesData2.misc = preferencesData.misc;
				Preferences._cache = preferencesData2;
			}
			catch (Exception ex)
			{
				LogManager.Log("Error applying preferences: " + ex.Message);
			}
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x000B4FEC File Offset: 0x000B31EC
		private static int SafeInt(object value, int fallback)
		{
			int result;
			try
			{
				result = Convert.ToInt32(value);
			}
			catch
			{
				result = fallback;
			}
			return result;
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x000B5018 File Offset: 0x000B3218
		private static void RestoreSound(string buttonName, string soundKey, Dictionary<string, string> sounds)
		{
			string text;
			if (sounds == null || !sounds.TryGetValue(soundKey, out text) || string.IsNullOrEmpty(text))
			{
				return;
			}
			SoundManager.DefaultSounds[soundKey] = text;
			ButtonInfo index = Buttons.GetIndex(buttonName);
			if (index != null)
			{
				index.overlapText = buttonName + " <color=grey>[</color><color=green>" + text + "</color><color=grey>]</color>";
			}
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x000B506C File Offset: 0x000B326C
		private static void MigrateLegacy()
		{
			try
			{
				LogManager.Log("Migrating legacy preferences");
				string text = File.ReadAllText(Preferences.LegacyPath);
				Preferences.RunWithoutSaving(delegate
				{
					Settings.LoadPreferencesFromText(text);
				});
				Preferences._cache = Preferences.BuildFullSnapshot();
				Preferences.FlushNow();
				File.Move(Preferences.LegacyPath, Preferences.LegacyPath + ".migrated");
			}
			catch (Exception ex)
			{
				LogManager.Log("Error migrating legacy preferences: " + ex.Message);
			}
		}

		// Token: 0x04000810 RID: 2064
		private const string FileName = "SeralythReborn_Preferences.json";

		// Token: 0x04000811 RID: 2065
		private const string LegacyFileName = "SeralythReborn_Preferences.txt";

		// Token: 0x04000812 RID: 2066
		private const int MinWriteIntervalMs = 250;

		// Token: 0x04000813 RID: 2067
		private static Preferences.PreferencesData _cache;

		// Token: 0x04000814 RID: 2068
		private static readonly Stopwatch _writeClock = Stopwatch.StartNew();

		// Token: 0x04000815 RID: 2069
		private static long _lastWriteMs = -4611686018427387904L;

		// Token: 0x04000816 RID: 2070
		private static bool _writePending;

		// Token: 0x02000315 RID: 789
		public class SavedButtonState
		{
			// Token: 0x04000FC2 RID: 4034
			public bool? enabled;

			// Token: 0x04000FC3 RID: 4035
			public object value;

			// Token: 0x04000FC4 RID: 4036
			public string rebindKey;
		}

		// Token: 0x02000316 RID: 790
		public class RgbColor
		{
			// Token: 0x06001D15 RID: 7445 RVA: 0x000D7466 File Offset: 0x000D5666
			public RgbColor()
			{
			}

			// Token: 0x06001D16 RID: 7446 RVA: 0x000D746E File Offset: 0x000D566E
			public RgbColor(Color c)
			{
				this.r = Preferences.RgbColor.ToByte(c.r);
				this.g = Preferences.RgbColor.ToByte(c.g);
				this.b = Preferences.RgbColor.ToByte(c.b);
			}

			// Token: 0x06001D17 RID: 7447 RVA: 0x000D74A9 File Offset: 0x000D56A9
			private static byte ToByte(float channel)
			{
				return (byte)Mathf.Clamp(Mathf.Round(channel * 255f), 0f, 255f);
			}

			// Token: 0x06001D18 RID: 7448 RVA: 0x000D74C7 File Offset: 0x000D56C7
			public Color32 ToColor32()
			{
				return new Color32(this.r, this.g, this.b, byte.MaxValue);
			}

			// Token: 0x04000FC5 RID: 4037
			public byte r;

			// Token: 0x04000FC6 RID: 4038
			public byte g;

			// Token: 0x04000FC7 RID: 4039
			public byte b;
		}

		// Token: 0x02000317 RID: 791
		public class CustomThemeData
		{
			// Token: 0x04000FC8 RID: 4040
			public Preferences.RgbColor backgroundFirst;

			// Token: 0x04000FC9 RID: 4041
			public Preferences.RgbColor backgroundSecond;

			// Token: 0x04000FCA RID: 4042
			public Preferences.RgbColor buttonDisabledFirst;

			// Token: 0x04000FCB RID: 4043
			public Preferences.RgbColor buttonDisabledSecond;

			// Token: 0x04000FCC RID: 4044
			public Preferences.RgbColor buttonEnabledFirst;

			// Token: 0x04000FCD RID: 4045
			public Preferences.RgbColor buttonEnabledSecond;

			// Token: 0x04000FCE RID: 4046
			public Preferences.RgbColor textTitle;

			// Token: 0x04000FCF RID: 4047
			public Preferences.RgbColor textDisabled;

			// Token: 0x04000FD0 RID: 4048
			public Preferences.RgbColor textEnabled;
		}

		// Token: 0x02000318 RID: 792
		public class PreferencesData
		{
			// Token: 0x04000FD1 RID: 4049
			public Dictionary<string, Preferences.SavedButtonState> buttons = new Dictionary<string, Preferences.SavedButtonState>();

			// Token: 0x04000FD2 RID: 4050
			public List<string> favorites = new List<string>();

			// Token: 0x04000FD3 RID: 4051
			public List<string> quickActions = new List<string>();

			// Token: 0x04000FD4 RID: 4052
			public List<string> skipButtons = new List<string>();

			// Token: 0x04000FD5 RID: 4053
			public Dictionary<string, List<string>> modBindings = new Dictionary<string, List<string>>();

			// Token: 0x04000FD6 RID: 4054
			public Dictionary<string, string> sounds = new Dictionary<string, string>();

			// Token: 0x04000FD7 RID: 4055
			public bool? disableLocalSoundboard;

			// Token: 0x04000FD8 RID: 4056
			public string oldId;

			// Token: 0x04000FD9 RID: 4057
			public Preferences.CustomThemeData customTheme;

			// Token: 0x04000FDA RID: 4058
			public Dictionary<string, object> misc = new Dictionary<string, object>();
		}
	}
}
