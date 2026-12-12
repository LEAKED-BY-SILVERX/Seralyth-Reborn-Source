using System;
using System.IO;
using SeralythReborn.Managers;
using SeralythReborn.Menu;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A9 RID: 169
	public static class Presets
	{
		// Token: 0x0600080A RID: 2058 RVA: 0x0004D86C File Offset: 0x0004BA6C
		public static void LegitimatePreset()
		{
			string[] array = new string[]
			{
				"Joystick Menu",
				"Thin Menu",
				"Disable Enabled GUI",
				"Disable Disconnect Button",
				"Disable Page Buttons",
				"Disable Search Button",
				"Disable Return Button",
				"Hidden on Camera",
				"Hide Notifications on Camera",
				"Hide Text on Camera",
				"Disable FPS Counter",
				"Fix Rig Colors"
			};
			Main.themeType = 28;
			Main.pageButtonType = 1;
			Main.fontCycle = -1;
			Buttons.GetIndex("Change Menu Theme").cycleValue(true);
			Buttons.GetIndex("Change Page Type").cycleValue(true);
			Buttons.GetIndex("Change Font Type").cycleValue(true);
			Settings.Panic();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Main.Toggle(array2[i], false, false);
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=purple>PRESET</color><color=grey>]</color> Legitimate preset enabled successfully.", -1, true);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0004D960 File Offset: 0x0004BB60
		public static void GhostPreset()
		{
			string[] array = new string[]
			{
				"Ghost <color=grey>[</color><color=green>A</color><color=grey>]</color>",
				"Invisible <color=grey>[</color><color=green>B</color><color=grey>]</color>",
				"Noclip <color=grey>[</color><color=green>T</color><color=grey>]</color>",
				"Steam Long Arms",
				"Break Audio Gun",
				"No Finger Movement",
				"Platforms",
				"Change Arm Length"
			};
			Movement.longarmCycle = 2;
			Settings.Panic();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Main.Toggle(array2[i], false, false);
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=purple>PRESET</color><color=grey>]</color> Ghost preset enabled successfully.", -1, true);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0004D9E4 File Offset: 0x0004BBE4
		public static void SaveCustomPreset(int id)
		{
			try
			{
				string text = Path.Combine("SeralythReborn", "SavedPresets");
				Directory.CreateDirectory(text);
				File.WriteAllText(Path.Combine(text, string.Format("Preset_{0}.txt", id)), Settings.SavePreferencesToText());
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>PRESET</color><color=grey>]</color> Custom preset saved successfully.", -1, true);
			}
			catch (Exception arg)
			{
				LogManager.LogError(string.Format("Failed to save custom preset {0}: {1}", id, arg));
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Failed to save custom preset.", -1, true);
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0004DA6C File Offset: 0x0004BC6C
		public static void LoadCustomPreset(int id)
		{
			try
			{
				string path = Path.Combine(Path.Combine("SeralythReborn", "SavedPresets"), string.Format("Preset_{0}.txt", id));
				if (!File.Exists(path))
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Custom preset not found.", -1, true);
				}
				else
				{
					string text = File.ReadAllText(path);
					LogManager.Log(text);
					Settings.LoadPreferencesFromText(text);
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>PRESET</color><color=grey>]</color> Custom preset loaded successfully.", -1, true);
				}
			}
			catch (Exception arg)
			{
				LogManager.LogError(string.Format("Failed to load custom preset {0}: {1}", id, arg));
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Failed to load custom preset.", -1, true);
			}
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0004DB08 File Offset: 0x0004BD08
		public static void PerformancePreset()
		{
			string[] array = new string[]
			{
				"Disable Enabled GUI",
				"Disable FPS Counter",
				"FPS Boost",
				"Disable Ghostview"
			};
			Main.themeType = 30;
			Main.pageButtonType = 1;
			Main.fontCycle = 0;
			Buttons.GetIndex("Change Menu Theme").cycleValue(true);
			Buttons.GetIndex("Change Page Type").cycleValue(true);
			Buttons.GetIndex("Change Font Type").cycleValue(true);
			Settings.Panic();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Main.Toggle(array2[i], false, false);
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=purple>PRESET</color><color=grey>]</color> Performance preset enabled successfully.", -1, true);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0004DBB8 File Offset: 0x0004BDB8
		public static void SafetyPreset()
		{
			string[] array = new string[]
			{
				"No Finger Movement",
				"Fake Oculus Menu <color=grey>[</color><color=green>X</color><color=grey>]</color>",
				"Disable Gamemode Buttons",
				"Anti Crash",
				"Anti Moderator",
				"Anti Report <color=grey>[</color><color=green>Disconnect</color><color=grey>]</color>",
				"Show Anti Cheat Reports <color=grey>[</color><color=green>Self</color><color=grey>]</color>"
			};
			Main.themeType = 33;
			Main.pageButtonType = 1;
			Main.fontCycle = 0;
			Buttons.GetIndex("Change Menu Theme").cycleValue(true);
			Buttons.GetIndex("Change Page Type").cycleValue(true);
			Buttons.GetIndex("Change Font Type").cycleValue(true);
			Settings.Panic();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Main.Toggle(array2[i], false, false);
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=purple>PRESET</color><color=grey>]</color> Safety preset enabled successfully.", -1, true);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0004DC80 File Offset: 0x0004BE80
		public static void SimplePreset()
		{
			string[] array = new string[]
			{
				"Disable Enabled GUI",
				"Accept TOS",
				"Player Scale Menu",
				"PC Button Click"
			};
			Main.pageButtonType = 2;
			Buttons.GetIndex("Change Page Type").cycleValue(true);
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Main.Toggle(array2[i], false, false);
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=purple>PRESET</color><color=grey>]</color> Simple preset enabled successfully.", -1, true);
		}
	}
}
