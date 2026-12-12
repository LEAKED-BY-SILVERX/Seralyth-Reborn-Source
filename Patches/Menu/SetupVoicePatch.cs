using System;
using HarmonyLib;
using SeralythReborn.Menu;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200008C RID: 140
	[HarmonyPatch(typeof(NetworkSystemPUN), "SetupVoice")]
	public class SetupVoicePatch
	{
		// Token: 0x0600028B RID: 651 RVA: 0x0001243A File Offset: 0x0001063A
		public static void Postfix()
		{
			if (Buttons.GetIndex("High Quality Microphone").enabled)
			{
				Buttons.GetIndex("High Quality Microphone").enableMethod();
			}
		}
	}
}
