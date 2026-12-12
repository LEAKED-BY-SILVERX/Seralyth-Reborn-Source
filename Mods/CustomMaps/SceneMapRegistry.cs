using System;
using System.Collections.Generic;

namespace SeralythReborn.Mods.CustomMaps
{
	// Token: 0x020000B3 RID: 179
	public static class SceneMapRegistry
	{
		// Token: 0x06000A26 RID: 2598 RVA: 0x00071A6A File Offset: 0x0006FC6A
		public static void RegisterMap(long mapID, string sceneName)
		{
			if (!SceneMapRegistry.sceneMapLookup.ContainsKey(sceneName))
			{
				SceneMapRegistry.sceneMapLookup.Add(sceneName, new SceneMap(mapID, sceneName));
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00071A8C File Offset: 0x0006FC8C
		public static SceneMap GetMapForScene(string sceneName)
		{
			SceneMap result;
			SceneMapRegistry.sceneMapLookup.TryGetValue(sceneName, out result);
			return result;
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00071AA8 File Offset: 0x0006FCA8
		public static void FillRegistry()
		{
			SceneMapRegistry.RegisterMap(5107228L, "monke-magic-halloween-alt");
			SceneMapRegistry.RegisterMap(5135423L, "Guns");
			SceneMapRegistry.RegisterMap(5024157L, "Flight-Simulator");
			SceneMapRegistry.RegisterMap(4977315L, "MiningSimulator");
		}

		// Token: 0x040004A6 RID: 1190
		public static readonly Dictionary<string, SceneMap> sceneMapLookup = new Dictionary<string, SceneMap>();
	}
}
