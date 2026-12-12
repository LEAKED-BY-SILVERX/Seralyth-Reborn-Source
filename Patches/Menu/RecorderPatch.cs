using System;
using HarmonyLib;
using Photon.Voice;
using Photon.Voice.Unity;
using SeralythReborn.Managers;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000081 RID: 129
	[HarmonyPatch(typeof(Recorder))]
	public class RecorderPatch
	{
		// Token: 0x0600026D RID: 621 RVA: 0x00011DB8 File Offset: 0x0000FFB8
		[HarmonyPatch("SourceType", MethodType.Getter)]
		public static bool Prefix(ref Recorder.InputSourceType __result)
		{
			if (RecorderPatch.enabled)
			{
				__result = Recorder.InputSourceType.Factory;
				return false;
			}
			return true;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00011DC7 File Offset: 0x0000FFC7
		[HarmonyPatch("InputFactory", MethodType.Getter)]
		public static bool Prefix(ref Func<IAudioDesc> __result)
		{
			if (RecorderPatch.enabled)
			{
				__result = (() => VoiceManager.Get(1, null));
				return false;
			}
			return true;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00011DF4 File Offset: 0x0000FFF4
		[HarmonyPatch("CreateLocalVoiceAudioAndSource")]
		public static bool Prefix(Recorder __instance)
		{
			if (RecorderPatch.enabled)
			{
				__instance.SourceType = Recorder.InputSourceType.Factory;
				__instance.InputFactory = (() => VoiceManager.Get(1, null));
			}
			return true;
		}

		// Token: 0x04000151 RID: 337
		public static bool enabled = true;
	}
}
