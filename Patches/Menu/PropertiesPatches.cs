using System;
using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon;
using HarmonyLib;
using Photon.Realtime;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200007C RID: 124
	public class PropertiesPatches
	{
		// Token: 0x04000149 RID: 329
		public static bool enabled;

		// Token: 0x020001B1 RID: 433
		[HarmonyPatch(typeof(Player), "SetCustomProperties")]
		public class SetCustomPropertiesMethod
		{
			// Token: 0x06001028 RID: 4136 RVA: 0x000B9AA4 File Offset: 0x000B7CA4
			public static bool Prefix(Player __instance, ref Hashtable propertiesToSet)
			{
				if (__instance.IsLocal && PropertiesPatches.enabled)
				{
					if (Enumerable.Any<KeyValuePair<object, object>>(propertiesToSet, (KeyValuePair<object, object> prop) => prop.Key.ToString() != "didTutorial"))
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x020001B2 RID: 434
		[HarmonyPatch(typeof(Player), "CustomProperties", MethodType.Setter)]
		public class SetCustomPropertiesField
		{
			// Token: 0x0600102A RID: 4138 RVA: 0x000B9AE8 File Offset: 0x000B7CE8
			public static bool Prefix(Player __instance, ref Hashtable value)
			{
				if (__instance.IsLocal && PropertiesPatches.enabled)
				{
					if (Enumerable.Any<KeyValuePair<object, object>>(value, (KeyValuePair<object, object> prop) => prop.Key.ToString() != "didTutorial"))
					{
						return false;
					}
				}
				return true;
			}
		}
	}
}
