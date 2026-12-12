using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200007A RID: 122
	[HarmonyPatch(typeof(FriendCard), "Populate", new Type[]
	{
		typeof(FriendBackendController.Friend),
		typeof(bool)
	})]
	public class PopulatePatch
	{
		// Token: 0x0600025F RID: 607 RVA: 0x00011B70 File Offset: 0x0000FD70
		public static void Postfix(FriendCard __instance, FriendBackendController.Friend friend)
		{
			if (PopulatePatch.enabled)
			{
				bool flag = friend.Presence.RoomId[0] == '@';
				string text;
				if (!flag)
				{
					text = friend.Presence.RoomId;
				}
				else
				{
					string roomId = friend.Presence.RoomId;
					text = roomId.Substring(1, roomId.Length - 1);
				}
				__instance.SetRoom(text.ToUpper());
				__instance.SetZone((flag ? "CUSTOM" : friend.Presence.Zone).ToUpper());
				__instance.joinable = true;
				__instance.UpdateComponentStates();
			}
		}

		// Token: 0x04000147 RID: 327
		public static bool enabled;
	}
}
