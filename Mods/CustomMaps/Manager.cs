using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using GorillaTagScripts.VirtualStumpCustomMaps;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;

namespace SeralythReborn.Mods.CustomMaps
{
	// Token: 0x020000B0 RID: 176
	public static class Manager
	{
		// Token: 0x06000A16 RID: 2582 RVA: 0x00071418 File Offset: 0x0006F618
		public static void UpdateCustomMapsTab(long? overwriteId = null)
		{
			Manager.currentMapId = overwriteId;
			int category = Buttons.GetCategory("Custom Map Mods");
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Custom Map Mods";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Main";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the main page.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			if (overwriteId != null)
			{
				long value = overwriteId.Value;
				if (!Manager.mapScriptArchives.ContainsKey(value))
				{
					Manager.mapScriptArchives.Add(value, CustomGameMode.LuaScript);
				}
				CustomMap mapByID = Manager.GetMapByID(value);
				if (mapByID == null)
				{
					list2.Add(new ButtonInfo
					{
						buttonText = "This map is not supported yet.",
						label = true
					});
				}
				else
				{
					list2.AddRange(mapByID.Buttons);
				}
				List<ButtonInfo> list3 = list2;
				ButtonInfo[] array = new ButtonInfo[4];
				array[0] = new ButtonInfo
				{
					buttonText = " ",
					label = true
				};
				int num = 1;
				ButtonInfo buttonInfo2 = new ButtonInfo();
				buttonInfo2.buttonText = "Edit Custom Script";
				Action method;
				if ((method = Manager.<>O.<0>__EditUserScript) == null)
				{
					method = (Manager.<>O.<0>__EditUserScript = new Action(Manager.EditUserScript));
				}
				buttonInfo2.method = method;
				buttonInfo2.isTogglable = false;
				buttonInfo2.toolTip = "Opens your custom script for this map.";
				array[num] = buttonInfo2;
				int num2 = 2;
				ButtonInfo buttonInfo3 = new ButtonInfo();
				buttonInfo3.buttonText = "Delete Custom Script";
				Action method2;
				if ((method2 = Manager.<>O.<1>__DeleteUserScript) == null)
				{
					method2 = (Manager.<>O.<1>__DeleteUserScript = new Action(Manager.DeleteUserScript));
				}
				buttonInfo3.method = method2;
				buttonInfo3.isTogglable = false;
				buttonInfo3.toolTip = "Deletes your custom script for this map.";
				array[num2] = buttonInfo3;
				int num3 = 3;
				ButtonInfo buttonInfo4 = new ButtonInfo();
				buttonInfo4.buttonText = "Run Custom Script";
				Action enableMethod;
				if ((enableMethod = Manager.<>O.<2>__StartUserScript) == null)
				{
					enableMethod = (Manager.<>O.<2>__StartUserScript = new Action(Manager.StartUserScript));
				}
				buttonInfo4.enableMethod = enableMethod;
				Action disableMethod;
				if ((disableMethod = Manager.<>O.<3>__StopUserScript) == null)
				{
					disableMethod = (Manager.<>O.<3>__StopUserScript = new Action(Manager.StopUserScript));
				}
				buttonInfo4.disableMethod = disableMethod;
				buttonInfo4.toolTip = "Runs your custom script for this map.";
				array[num3] = buttonInfo4;
				list3.AddRange(array);
			}
			else
			{
				list2.Add(new ButtonInfo
				{
					buttonText = "You have not loaded a map.",
					label = true
				});
			}
			Buttons.buttons[category] = list2.ToArray();
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00071630 File Offset: 0x0006F830
		public static void ModifyCustomScript(Dictionary<int, string> replacements)
		{
			string[] array = CustomGameMode.LuaScript.Split(new string[]
			{
				"\r\n",
				"\n"
			}, StringSplitOptions.None);
			foreach (KeyValuePair<int, string> keyValuePair in replacements)
			{
				int num;
				string text;
				keyValuePair.Deconstruct(out num, out text);
				int num2 = num;
				string text2 = text;
				if (num2 >= 0 && num2 < array.Length)
				{
					LogManager.Log("Replacing " + array[num2] + " with " + text2);
					array[num2] = text2;
				}
			}
			CustomGameMode.LuaScript = string.Join(Environment.NewLine, array);
			if (NetworkSystem.Instance.InRoom)
			{
				LuauHud.Instance.RestartLuauScript();
			}
			CustomMapManager.ReturnToVirtualStump();
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x000716FC File Offset: 0x0006F8FC
		public static void EditUserScript()
		{
			string text = FileUtilities.GetGamePath() + string.Format("/{0}/CustomScripts/{1}.luau", "SeralythReborn", CustomMapLoader.LoadedMapModId);
			if (!File.Exists(text))
			{
				string text2 = CustomGameMode.LuaScript;
				string text3;
				if (!string.IsNullOrEmpty(text2) && Manager.mapScriptArchives.TryGetValue(CustomMapManager.currentRoomMapModId, out text3))
				{
					text2 = text3;
				}
				else if (string.IsNullOrEmpty(text2))
				{
					text2 = "-- This map does not have a Lua script.\n-- You can write your own script here and click \"Run Custom Script\" to execute it.";
				}
				File.WriteAllText(text, text2);
			}
			Process.Start(text);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0007177C File Offset: 0x0006F97C
		public static void DeleteUserScript()
		{
			string path = FileUtilities.GetGamePath() + string.Format("/{0}/CustomScripts/{1}.luau", "SeralythReborn", CustomMapLoader.LoadedMapModId);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x000717BC File Offset: 0x0006F9BC
		public static void StartUserScript()
		{
			string path = FileUtilities.GetGamePath() + string.Format("/{0}/CustomScripts/{1}.luau", "SeralythReborn", CustomMapLoader.LoadedMapModId);
			if (File.Exists(path))
			{
				CustomGameMode.LuaScript = File.ReadAllText(path);
			}
			if (NetworkSystem.Instance.InRoom)
			{
				LuauHud.Instance.RestartLuauScript();
			}
			CustomMapManager.ReturnToVirtualStump();
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0007181B File Offset: 0x0006FA1B
		public static void StopUserScript()
		{
			CustomGameMode.LuaScript = Manager.mapScriptArchives[CustomMapManager.currentRoomMapModId];
			if (NetworkSystem.Instance.InRoom)
			{
				LuauHud.Instance.RestartLuauScript();
			}
			CustomMapManager.ReturnToVirtualStump();
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x00071854 File Offset: 0x0006FA54
		public static void RevertCustomScript(int[] lines)
		{
			Manager.ModifyCustomScript(Enumerable.ToDictionary<int, int, string>(lines, (int line) => line, (int line) => Manager.mapScriptArchives[CustomMapManager.currentRoomMapModId].Split(new string[]
			{
				"\r\n",
				"\n"
			}, StringSplitOptions.None)[line]));
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x000718AA File Offset: 0x0006FAAA
		public static void RevertCustomScript(int line)
		{
			Manager.RevertCustomScript(new int[]
			{
				line
			});
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x000718BC File Offset: 0x0006FABC
		public static CustomMap GetMapByID(long id)
		{
			CustomMap customMap;
			if (Manager.mapCache.TryGetValue(id, out customMap))
			{
				return customMap;
			}
			Type[] array;
			try
			{
				array = Assembly.GetExecutingAssembly().GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				array = Enumerable.ToArray<Type>(Enumerable.Where<Type>(ex.Types, (Type t) => t != null));
			}
			foreach (Type type in Enumerable.Where<Type>(array, (Type t) => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(CustomMap))))
			{
				CustomMap customMap2 = (CustomMap)Activator.CreateInstance(type);
				if (customMap2.MapID == id)
				{
					customMap = customMap2;
					break;
				}
			}
			Manager.mapCache[id] = customMap;
			return customMap;
		}

		// Token: 0x040004A1 RID: 1185
		public static readonly Dictionary<long, string> mapScriptArchives = new Dictionary<long, string>();

		// Token: 0x040004A2 RID: 1186
		public static readonly Dictionary<long, CustomMap> mapCache = new Dictionary<long, CustomMap>();

		// Token: 0x040004A3 RID: 1187
		public static long? currentMapId;

		// Token: 0x0200029A RID: 666
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000DAC RID: 3500
			public static Action <0>__EditUserScript;

			// Token: 0x04000DAD RID: 3501
			public static Action <1>__DeleteUserScript;

			// Token: 0x04000DAE RID: 3502
			public static Action <2>__StartUserScript;

			// Token: 0x04000DAF RID: 3503
			public static Action <3>__StopUserScript;
		}
	}
}
