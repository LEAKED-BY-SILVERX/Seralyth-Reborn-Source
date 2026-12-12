using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Menu;
using SeralythReborn.Mods;
using SeralythReborn.Utilities;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C5 RID: 197
	public class PluginManager
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x000A94B8 File Offset: 0x000A76B8
		public static void LoadPlugins()
		{
			ButtonInfo[][] buttons = Buttons.buttons;
			int category = Buttons.GetCategory("Plugin Settings");
			ButtonInfo[] array = new ButtonInfo[1];
			int num = 0;
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Plugin Settings";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Settings";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the settings menu.";
			array[num] = buttonInfo;
			buttons[category] = array;
			if (PluginManager.Plugins.Count > 0)
			{
				foreach (PluginManager.Plugin plugin3 in Enumerable.Where<PluginManager.Plugin>(PluginManager.Plugins, (PluginManager.Plugin plugin) => plugin.Enabled))
				{
					PluginManager.DisablePlugin(plugin3.Assembly);
				}
			}
			PluginManager.cacheHooks.Clear();
			PluginManager.cacheAssembly.Clear();
			PluginManager.Plugins.Clear();
			if (!Directory.Exists("SeralythReborn/Plugins"))
			{
				Directory.CreateDirectory("SeralythReborn/Plugins");
			}
			string[] array2 = new string[0];
			if (!File.Exists("SeralythReborn/Plugins/DisabledPlugins.txt"))
			{
				File.WriteAllText("SeralythReborn/Plugins/DisabledPlugins.txt", "");
			}
			else
			{
				string text = File.ReadAllText("SeralythReborn/Plugins/DisabledPlugins.txt");
				if (text.Length > 1)
				{
					array2 = Enumerable.ToArray<string>(Enumerable.Where<string>(Enumerable.Select<string, string>(text.Split('\n', StringSplitOptions.None), (string line) => line.Trim()), (string line) => line.Length > 0));
				}
			}
			foreach (string text2 in Directory.GetFiles("SeralythReborn/Plugins"))
			{
				try
				{
					if (FileUtilities.GetFileExtension(text2).Equals("dll", StringComparison.OrdinalIgnoreCase))
					{
						string text3 = text2.Replace("SeralythReborn/Plugins/", "");
						Assembly assembly = PluginManager.GetAssembly(text2);
						string[] pluginInfo = PluginManager.GetPluginInfo(assembly);
						PluginManager.Plugin plugin2 = new PluginManager.Plugin
						{
							FileName = text3,
							Name = pluginInfo[0],
							Description = pluginInfo[1],
							Assembly = assembly,
							Enabled = !Enumerable.Contains<string>(array2, text3)
						};
						if (plugin2.Enabled)
						{
							PluginManager.EnablePlugin(plugin2.Assembly);
						}
						PluginManager.Plugins.Add(plugin2);
					}
				}
				catch (Exception ex)
				{
					string str = "Error with loading plugin ";
					string str2 = text2;
					string str3 = ": ";
					Exception ex2 = ex;
					LogManager.Log(str + str2 + str3 + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
			using (List<PluginManager.Plugin>.Enumerator enumerator2 = PluginManager.Plugins.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					PluginManager.Plugin plugin = enumerator2.Current;
					try
					{
						Buttons.AddButton(Buttons.GetCategory("Plugin Settings"), new ButtonInfo
						{
							buttonText = plugin.FileName,
							overlapText = (plugin.Enabled ? "<color=grey>[</color><color=green>ON</color><color=grey>]</color>" : "<color=grey>[</color><color=red>OFF</color><color=grey>]</color>") + " " + plugin.Name,
							method = delegate()
							{
								PluginManager.TogglePlugin(plugin);
							},
							isTogglable = false,
							toolTip = plugin.Description
						}, -1);
					}
					catch (Exception ex3)
					{
						string str4 = "Error with enabling plugin ";
						string name = plugin.Name;
						string str5 = ": ";
						Exception ex4 = ex3;
						LogManager.Log(str4 + name + str5 + ((ex4 != null) ? ex4.ToString() : null));
					}
				}
			}
			int category2 = Buttons.GetCategory("Plugin Settings");
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "Open Plugins Folder";
			Action method;
			if ((method = PluginManager.<>O.<0>__OpenPluginsFolder) == null)
			{
				method = (PluginManager.<>O.<0>__OpenPluginsFolder = new Action(PluginManager.OpenPluginsFolder));
			}
			buttonInfo2.method = method;
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Opens a folder containing all of your plugins.";
			Buttons.AddButton(category2, buttonInfo2, -1);
			int category3 = Buttons.GetCategory("Plugin Settings");
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Reload Plugins";
			Action method2;
			if ((method2 = PluginManager.<>O.<1>__ReloadPlugins) == null)
			{
				method2 = (PluginManager.<>O.<1>__ReloadPlugins = new Action(PluginManager.ReloadPlugins));
			}
			buttonInfo3.method = method2;
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Reloads all of your plugins.";
			Buttons.AddButton(category3, buttonInfo3, -1);
			int category4 = Buttons.GetCategory("Plugin Settings");
			ButtonInfo buttonInfo4 = new ButtonInfo();
			buttonInfo4.buttonText = "Get More Plugins";
			Action method3;
			if ((method3 = PluginManager.<>O.<2>__LoadPluginLibrary) == null)
			{
				method3 = (PluginManager.<>O.<2>__LoadPluginLibrary = new Action(PluginManager.LoadPluginLibrary));
			}
			buttonInfo4.method = method3;
			buttonInfo4.isTogglable = false;
			buttonInfo4.toolTip = "Opens a public plugin library, where you can download your own plugins.";
			Buttons.AddButton(category4, buttonInfo4, -1);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x000A9968 File Offset: 0x000A7B68
		private static string SanitizeFileName(string name)
		{
			char[] invalid = Path.GetInvalidFileNameChars();
			return new string(Enumerable.ToArray<char>(Enumerable.Where<char>(name, (char c) => !Enumerable.Contains<char>(invalid, c)))).Replace("..", "");
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000A99B4 File Offset: 0x000A7BB4
		public static void DownloadPlugin(string name, string url)
		{
			Uri uri;
			if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps)
			{
				LogManager.Log(string.Concat(new string[]
				{
					"Refused to download plugin '",
					name,
					"': URL is not a valid HTTPS address (",
					url,
					")."
				}));
				NotificationManager.SendNotification("<color=grey>[</color><color=red>FAILED</color><color=grey>]</color> Refused to download " + name + ": invalid or insecure URL.", -1, true);
				return;
			}
			string[] segments = uri.Segments;
			string text = PluginManager.SanitizeFileName(segments[segments.Length - 1]);
			if (string.IsNullOrWhiteSpace(text) || !text.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
			{
				LogManager.Log(string.Concat(new string[]
				{
					"Refused to download plugin '",
					name,
					"': resolved filename '",
					text,
					"' is not a valid dll name."
				}));
				NotificationManager.SendNotification("<color=grey>[</color><color=red>FAILED</color><color=grey>]</color> Refused to download " + name + ": invalid file.", -1, true);
				return;
			}
			string path = Path.Combine("SeralythReborn/Plugins", text);
			try
			{
				byte[] result = PluginManager.httpClient.GetByteArrayAsync(uri).GetAwaiter().GetResult();
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				File.WriteAllBytes(path, result);
			}
			catch (Exception ex)
			{
				string str = "Error downloading plugin ";
				string str2 = ": ";
				Exception ex2 = ex;
				LogManager.Log(str + name + str2 + ((ex2 != null) ? ex2.ToString() : null));
				NotificationManager.SendNotification("<color=grey>[</color><color=red>FAILED</color><color=grey>]</color> Could not download " + name + ".", -1, true);
				return;
			}
			PluginManager.LoadPlugins();
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully downloaded " + name + " to your plugins.", -1, true);
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x000A9B40 File Offset: 0x000A7D40
		public static void TogglePlugin(PluginManager.Plugin plugin)
		{
			if (plugin.Enabled)
			{
				PluginManager.DisablePlugin(plugin.Assembly);
			}
			else
			{
				PluginManager.EnablePlugin(plugin.Assembly);
			}
			plugin.Enabled = !plugin.Enabled;
			string contents = Enumerable.Aggregate<string, string>(Enumerable.Select<PluginManager.Plugin, string>(Enumerable.Where<PluginManager.Plugin>(PluginManager.Plugins, (PluginManager.Plugin p) => !p.Enabled), (PluginManager.Plugin p) => p.FileName), "", (string current, string disabledPlugin) => current + disabledPlugin + "\n");
			File.WriteAllText("SeralythReborn/Plugins/DisabledPlugins.txt", contents);
			Buttons.GetIndex(plugin.FileName).overlapText = (plugin.Enabled ? "<color=grey>[</color><color=green>ON</color><color=grey>]</color>" : "<color=grey>[</color><color=red>OFF</color><color=grey>]</color>") + " " + plugin.Name;
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x000A9C34 File Offset: 0x000A7E34
		public static void ExecuteUpdate()
		{
			foreach (PluginManager.Plugin plugin2 in Enumerable.Where<PluginManager.Plugin>(PluginManager.Plugins, (PluginManager.Plugin plugin) => plugin.Enabled))
			{
				try
				{
					MethodInfo[] update = PluginManager.ResolveHooks(plugin2.Assembly).Update;
					for (int i = 0; i < update.Length; i++)
					{
						update[i].Invoke(null, null);
					}
				}
				catch (Exception ex)
				{
					string str = "Error with Update() with plugin ";
					string name = plugin2.Name;
					string str2 = ": ";
					Exception ex2 = ex;
					LogManager.Log(str + name + str2 + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x000A9D04 File Offset: 0x000A7F04
		public static void ExecuteOnGUI()
		{
			foreach (PluginManager.Plugin plugin2 in Enumerable.Where<PluginManager.Plugin>(PluginManager.Plugins, (PluginManager.Plugin plugin) => plugin.Enabled))
			{
				try
				{
					MethodInfo[] onGUI = PluginManager.ResolveHooks(plugin2.Assembly).OnGUI;
					for (int i = 0; i < onGUI.Length; i++)
					{
						onGUI[i].Invoke(null, null);
					}
				}
				catch (Exception ex)
				{
					string str = "Error with OnGUI() with plugin ";
					string name = plugin2.Name;
					string str2 = ": ";
					Exception ex2 = ex;
					LogManager.Log(str + name + str2 + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000A9DD4 File Offset: 0x000A7FD4
		private static Assembly GetAssembly(string dllName)
		{
			Assembly result;
			if (PluginManager.cacheAssembly.TryGetValue(dllName, out result))
			{
				return result;
			}
			Assembly assembly = Assembly.Load(File.ReadAllBytes(dllName.Replace("/", "\\")));
			PluginManager.cacheAssembly.Add(dllName, assembly);
			return assembly;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x000A9E1C File Offset: 0x000A801C
		private static string[] GetPluginInfo(Assembly assembly)
		{
			foreach (Type type in assembly.GetTypes())
			{
				FieldInfo field = type.GetField("Name", BindingFlags.Static | BindingFlags.Public);
				FieldInfo field2 = type.GetField("Description", BindingFlags.Static | BindingFlags.Public);
				if (field != null && field2 != null)
				{
					return new string[]
					{
						(string)field.GetValue(null),
						(string)field2.GetValue(null)
					};
				}
			}
			return new string[]
			{
				"null",
				"null"
			};
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x000A9EAC File Offset: 0x000A80AC
		private static PluginManager.PluginHooks ResolveHooks(Assembly assembly)
		{
			PluginManager.PluginHooks result;
			if (PluginManager.cacheHooks.TryGetValue(assembly, out result))
			{
				return result;
			}
			Type[] types = assembly.GetTypes();
			PluginManager.PluginHooks pluginHooks = new PluginManager.PluginHooks();
			pluginHooks.OnEnable = Enumerable.FirstOrDefault<MethodInfo>(Enumerable.Select<Type, MethodInfo>(types, (Type type) => type.GetMethod("OnEnable", BindingFlags.Static | BindingFlags.Public)), (MethodInfo method) => method != null);
			pluginHooks.OnDisable = Enumerable.FirstOrDefault<MethodInfo>(Enumerable.Select<Type, MethodInfo>(types, (Type type) => type.GetMethod("OnDisable", BindingFlags.Static | BindingFlags.Public)), (MethodInfo method) => method != null);
			pluginHooks.OnGUI = Enumerable.ToArray<MethodInfo>(Enumerable.Where<MethodInfo>(Enumerable.Select<Type, MethodInfo>(types, (Type type) => type.GetMethod("OnGUI", BindingFlags.Static | BindingFlags.Public)), (MethodInfo method) => method != null));
			pluginHooks.Update = Enumerable.ToArray<MethodInfo>(Enumerable.Where<MethodInfo>(Enumerable.Select<Type, MethodInfo>(types, (Type type) => type.GetMethod("Update", BindingFlags.Static | BindingFlags.Public)), (MethodInfo method) => method != null));
			PluginManager.PluginHooks pluginHooks2 = pluginHooks;
			PluginManager.cacheHooks.Add(assembly, pluginHooks2);
			return pluginHooks2;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x000AA02C File Offset: 0x000A822C
		private static void EnablePlugin(Assembly assembly)
		{
			try
			{
				MethodInfo onEnable = PluginManager.ResolveHooks(assembly).OnEnable;
				if (onEnable != null)
				{
					onEnable.Invoke(null, null);
				}
			}
			catch (Exception arg)
			{
				LogManager.Log(string.Format("Error invoking OnEnable() on {0}: {1}", assembly.GetName().Name, arg));
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x000AA084 File Offset: 0x000A8284
		private static void DisablePlugin(Assembly assembly)
		{
			try
			{
				MethodInfo onDisable = PluginManager.ResolveHooks(assembly).OnDisable;
				if (onDisable != null)
				{
					onDisable.Invoke(null, null);
				}
			}
			catch (Exception arg)
			{
				LogManager.Log(string.Format("Error invoking OnDisable() on {0}: {1}", assembly.GetName().Name, arg));
			}
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x000AA0DC File Offset: 0x000A82DC
		public static void ReloadPlugins()
		{
			Dictionary<string, bool> dictionary = Enumerable.ToDictionary<PluginManager.Plugin, string, bool>(PluginManager.Plugins, (PluginManager.Plugin p) => p.FileName, (PluginManager.Plugin p) => p.Enabled);
			PluginManager.LoadPlugins();
			foreach (PluginManager.Plugin plugin in PluginManager.Plugins)
			{
				bool flag;
				if (dictionary.TryGetValue(plugin.FileName, out flag) && plugin.Enabled != flag)
				{
					PluginManager.TogglePlugin(plugin);
				}
			}
			if (Main.isSearching)
			{
				Settings.Search();
			}
			Buttons.CurrentCategoryName = "Main";
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x000AA1AC File Offset: 0x000A83AC
		public static void OpenPluginsFolder()
		{
			Process.Start(FileUtilities.GetGamePath() + "/SeralythReborn/Plugins");
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x000AA1C4 File Offset: 0x000A83C4
		public static void LoadPluginLibrary()
		{
			string[] array = Main.AlphabetizeNoSkip(Main.GetHttp("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Plugins/PluginLibrary.txt").Split("\n", StringSplitOptions.None));
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Plugin Library";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Plugin Settings";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the plugin settings.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			int num = 0;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text = array2[i];
				if (text.Length > 2)
				{
					num++;
					string[] data = text.Split(";", StringSplitOptions.None);
					list2.Add(new ButtonInfo
					{
						buttonText = "PluginDownload" + num.ToString(),
						overlapText = data[0],
						method = delegate()
						{
							PluginManager.DownloadPlugin(data[0], data[2]);
						},
						isTogglable = false,
						toolTip = data[1]
					});
				}
			}
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x04000693 RID: 1683
		private static readonly HttpClient httpClient = new HttpClient();

		// Token: 0x04000694 RID: 1684
		public static readonly List<PluginManager.Plugin> Plugins = new List<PluginManager.Plugin>();

		// Token: 0x04000695 RID: 1685
		private static readonly Dictionary<string, Assembly> cacheAssembly = new Dictionary<string, Assembly>();

		// Token: 0x04000696 RID: 1686
		private static readonly Dictionary<Assembly, PluginManager.PluginHooks> cacheHooks = new Dictionary<Assembly, PluginManager.PluginHooks>();

		// Token: 0x020002E5 RID: 741
		public class Plugin
		{
			// Token: 0x04000F19 RID: 3865
			public string FileName;

			// Token: 0x04000F1A RID: 3866
			public bool Enabled;

			// Token: 0x04000F1B RID: 3867
			public string Name;

			// Token: 0x04000F1C RID: 3868
			public string Description;

			// Token: 0x04000F1D RID: 3869
			public Assembly Assembly;
		}

		// Token: 0x020002E6 RID: 742
		private class PluginHooks
		{
			// Token: 0x04000F1E RID: 3870
			public MethodInfo OnEnable;

			// Token: 0x04000F1F RID: 3871
			public MethodInfo OnDisable;

			// Token: 0x04000F20 RID: 3872
			public MethodInfo[] OnGUI;

			// Token: 0x04000F21 RID: 3873
			public MethodInfo[] Update;
		}

		// Token: 0x020002E7 RID: 743
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000F22 RID: 3874
			public static Action <0>__OpenPluginsFolder;

			// Token: 0x04000F23 RID: 3875
			public static Action <1>__ReloadPlugins;

			// Token: 0x04000F24 RID: 3876
			public static Action <2>__LoadPluginLibrary;
		}
	}
}
