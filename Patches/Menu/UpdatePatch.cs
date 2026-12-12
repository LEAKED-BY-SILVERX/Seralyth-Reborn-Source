using System;
using HarmonyLib;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000099 RID: 153
	[HarmonyPatch(typeof(GorillaPlayerScoreboardLine), "UpdatePlayerText")]
	public class UpdatePatch
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x00012ADC File Offset: 0x00010CDC
		private static int GetPing(VRRig rig)
		{
			int ping = rig.GetPing();
			if (ping <= 150)
			{
				return 5;
			}
			if (ping <= 300)
			{
				return 4;
			}
			if (ping <= 450)
			{
				return 3;
			}
			if (ping > 600)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00012B1C File Offset: 0x00010D1C
		public static void Postfix(GorillaPlayerScoreboardLine __instance)
		{
			if (UpdatePatch.enabled)
			{
				string playerNameVisible = Main.CleanPlayerName(__instance.linePlayer.NickName, 12) + " ERR";
				try
				{
					VRRig vrrig = __instance.linePlayer.VRRig();
					playerNameVisible = string.Format("{0}<size=50> <sprite name=\"{1}\"> <sprite name=\"Ping{2}\">{3}</size>", new object[]
					{
						Main.CleanPlayerName(__instance.linePlayer.NickName, 12),
						vrrig.GetPlatform(),
						UpdatePatch.GetPing(vrrig),
						vrrig.fps
					});
				}
				catch
				{
				}
				__instance.playerNameVisible = playerNameVisible;
			}
		}

		// Token: 0x04000177 RID: 375
		public static bool enabled;
	}
}
