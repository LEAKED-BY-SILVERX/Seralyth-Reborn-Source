using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches;
using SeralythReborn.Patches.Menu;
using UnityEngine;

namespace SeralythReborn
{
	// Token: 0x0200002B RID: 43
	internal static class Bootstrapper
	{
		// Token: 0x06000176 RID: 374 RVA: 0x0000E3F8 File Offset: 0x0000C5F8
		internal static void Initialize()
		{
			if (Bootstrapper.initialized)
			{
				return;
			}
			Bootstrapper.initialized = true;
			Bootstrapper.FirstLaunch = !Directory.Exists("SeralythReborn");
			foreach (string str in new string[]
			{
				"",
				"/Sounds",
				"/Plugins",
				"/Backups",
				"/Macros",
				"/TTS",
				"/PlayerInfo",
				"/CustomScripts",
				"/Friends",
				"/Friends/Messages",
				"/Achievements"
			})
			{
				string path = "SeralythReborn" + str;
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
			}
			PatchHandler.PatchAll(true);
			if (File.Exists("SeralythReborn/SeralythReborn_Preferences.txt") && Enumerable.Contains<string>(File.ReadAllLines("SeralythReborn/SeralythReborn_Preferences.txt")[0].Split(";;", StringSplitOptions.None), "Accept TOS"))
			{
				TOSPatches.enabled = true;
			}
			if (File.Exists("SeralythReborn/SeralythReborn_DisableTelemetry.txt"))
			{
				ServerData.DisableTelemetry = true;
			}
			Action action;
			if ((action = Bootstrapper.<>O.<0>__LoadMenu) == null)
			{
				action = (Bootstrapper.<>O.<0>__LoadMenu = new Action(Bootstrapper.LoadMenu));
			}
			GorillaTagger.OnPlayerSpawned(action);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000E524 File Offset: 0x0000C724
		private static void LoadMenu()
		{
			PatchHandler.PatchAll(false);
			Bootstrapper.Loader = new GameObject("SeralythReborn_Loader");
			MonoBehaviour monoBehaviour = Bootstrapper.Loader.AddComponent<CoroutineManager>();
			Bootstrapper.Loader.AddComponent<NotificationManager>();
			Bootstrapper.Loader.AddComponent<CustomBoardManager>();
			Bootstrapper.Loader.AddComponent<UI>();
			Object.DontDestroyOnLoad(Bootstrapper.Loader);
			monoBehaviour.StartCoroutine(Bootstrapper.PatchIntegrityLoop());
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000E586 File Offset: 0x0000C786
		private static IEnumerator PatchIntegrityLoop()
		{
			return new Bootstrapper.<PatchIntegrityLoop>d__6(0);
		}

		// Token: 0x040000DA RID: 218
		private static bool initialized;

		// Token: 0x040000DB RID: 219
		public static bool FirstLaunch;

		// Token: 0x040000DC RID: 220
		public static GameObject Loader;

		// Token: 0x040000DD RID: 221
		private const float IntegrityCheckIntervalSeconds = 120f;

		// Token: 0x02000151 RID: 337
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040008EE RID: 2286
			public static Action <0>__LoadMenu;
		}
	}
}
