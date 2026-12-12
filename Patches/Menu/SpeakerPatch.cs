using System;
using System.Collections.Generic;
using HarmonyLib;
using Photon.Voice;
using Photon.Voice.Unity;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000092 RID: 146
	[HarmonyPatch(typeof(Speaker), "OnAudioFrame")]
	public class SpeakerPatch
	{
		// Token: 0x06000298 RID: 664 RVA: 0x00012674 File Offset: 0x00010874
		private static void Postfix(Speaker __instance, FrameOut<float> frame)
		{
			if (!SpeakerPatch.enabled || SpeakerPatch.targetSpeaker == null || __instance != SpeakerPatch.targetSpeaker)
			{
				return;
			}
			float[] buf = frame.Buf;
			if (buf == null || buf.Length == 0)
			{
				return;
			}
			object obj = SpeakerPatch.locked;
			lock (obj)
			{
				SpeakerPatch.SampleQueue.AddRange(buf);
				if (SpeakerPatch.SampleQueue.Count > SpeakerPatch.targetSpeaker.RemoteVoiceLink.Info.SamplingRate)
				{
					SpeakerPatch.SampleQueue.RemoveRange(0, SpeakerPatch.SampleQueue.Count - SpeakerPatch.targetSpeaker.RemoteVoiceLink.Info.SamplingRate);
				}
			}
		}

		// Token: 0x04000167 RID: 359
		public static bool enabled;

		// Token: 0x04000168 RID: 360
		public static Speaker targetSpeaker;

		// Token: 0x04000169 RID: 361
		public static List<float> SampleQueue = new List<float>();

		// Token: 0x0400016A RID: 362
		public static readonly object locked = new object();
	}
}
