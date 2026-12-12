using System;
using HarmonyLib;
using Photon.Pun;
using SeralythReborn.Managers;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000089 RID: 137
	[HarmonyPatch(typeof(PhotonNetwork), "RunViewUpdate")]
	public class SerializePatch
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000283 RID: 643 RVA: 0x000121D8 File Offset: 0x000103D8
		// (remove) Token: 0x06000284 RID: 644 RVA: 0x0001220C File Offset: 0x0001040C
		public static event Action OnSerialize;

		// Token: 0x06000285 RID: 645 RVA: 0x00012240 File Offset: 0x00010440
		public static bool Prefix()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return true;
			}
			try
			{
				Action onSerialize = SerializePatch.OnSerialize;
				if (onSerialize != null)
				{
					onSerialize();
				}
			}
			catch (Exception arg)
			{
				LogManager.LogError(string.Format("Error in SerializePatch.OnSerialize: {0}", arg));
			}
			if (SerializePatch.OverrideSerialization == null)
			{
				return true;
			}
			bool result;
			try
			{
				result = SerializePatch.OverrideSerialization();
			}
			catch (Exception arg2)
			{
				LogManager.LogError(string.Format("Error in SerializePatch.OverrideSerialization: {0}", arg2));
				result = false;
			}
			return result;
		}

		// Token: 0x0400015E RID: 350
		public static Func<bool> OverrideSerialization;
	}
}
