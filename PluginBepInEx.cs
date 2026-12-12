using System;
using System.ComponentModel;
using BepInEx;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using Sotion.ConsoleSdk;

namespace SeralythReborn
{
	// Token: 0x0200002C RID: 44
	[Description("Community powered mod menu for Gorilla Tag.")]
	[BepInPlugin("org.seralythreborn.gorillatag.seralythreborn", "Seralyth Reborn", "5.0.1")]
	public class PluginBepInEx : BaseUnityPlugin
	{
		// Token: 0x06000179 RID: 377 RVA: 0x0000E58E File Offset: 0x0000C78E
		private void Awake()
		{
			LogManager.SetLogger(delegate(Level level, string msg)
			{
				switch (level)
				{
				case Level.Warning:
					base.Logger.LogWarning(msg);
					return;
				case Level.Error:
					base.Logger.LogError(msg);
					return;
				case Level.Debug:
					base.Logger.LogDebug(msg);
					return;
				default:
					base.Logger.LogInfo(msg);
					return;
				}
			});
			ConsoleClient.Initialize(this, "Seralyth Reborn", "5.0.1");
			Bootstrapper.Initialize();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000E5B6 File Offset: 0x0000C7B6
		private void OnDestroy()
		{
			ConsoleClient.Shutdown(this);
			Main.UnloadMenu();
		}

		// Token: 0x040000DE RID: 222
		public static bool FirstLaunch;
	}
}
