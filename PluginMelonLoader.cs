using System;
using MelonLoader;
using SeralythReborn.Managers;
using SeralythReborn.Menu;

namespace SeralythReborn
{
	// Token: 0x0200002E RID: 46
	public class PluginMelonLoader : MelonMod
	{
		// Token: 0x0600017F RID: 383 RVA: 0x0000E64C File Offset: 0x0000C84C
		public override void OnInitializeMelon()
		{
			LogManager.SetLogger(delegate(Level level, string msg)
			{
				if (level == Level.Warning)
				{
					base.LoggerInstance.Warning(msg);
					return;
				}
				if (level == Level.Error)
				{
					base.LoggerInstance.Error(msg);
					return;
				}
				base.LoggerInstance.Msg(msg);
			});
			Bootstrapper.Initialize();
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000E664 File Offset: 0x0000C864
		public override void OnDeinitializeMelon()
		{
			Main.UnloadMenu();
		}
	}
}
