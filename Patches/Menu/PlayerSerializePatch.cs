using System;
using HarmonyLib;
using SeralythReborn.Managers;
using SeralythReborn.Menu;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000079 RID: 121
	[HarmonyPatch(typeof(VRRig), "SerializeReadShared")]
	public class PlayerSerializePatch
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600025A RID: 602 RVA: 0x00011A8C File Offset: 0x0000FC8C
		// (remove) Token: 0x0600025B RID: 603 RVA: 0x00011AC0 File Offset: 0x0000FCC0
		public static event Action<VRRig> OnPlayerSerialize;

		// Token: 0x0600025C RID: 604 RVA: 0x00011AF4 File Offset: 0x0000FCF4
		public static bool Prefix(VRRig __instance, InputStruct data)
		{
			if (PlayerSerializePatch.stopSerialization)
			{
				return false;
			}
			if (PlayerSerializePatch.delay != null)
			{
				CoroutineManager.instance.StartCoroutine(Main.SerializationDelay(delegate
				{
					float value = PlayerSerializePatch.delay.Value;
					PlayerSerializePatch.delay = null;
					try
					{
						__instance.SerializeReadShared(data);
					}
					catch
					{
					}
					PlayerSerializePatch.delay = new float?(value);
				}, PlayerSerializePatch.delay.Value));
				return false;
			}
			return true;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00011B53 File Offset: 0x0000FD53
		public static void Postfix(VRRig __instance, InputStruct data)
		{
			Action<VRRig> onPlayerSerialize = PlayerSerializePatch.OnPlayerSerialize;
			if (onPlayerSerialize == null)
			{
				return;
			}
			onPlayerSerialize(__instance);
		}

		// Token: 0x04000144 RID: 324
		public static bool stopSerialization;

		// Token: 0x04000145 RID: 325
		public static float? delay;
	}
}
