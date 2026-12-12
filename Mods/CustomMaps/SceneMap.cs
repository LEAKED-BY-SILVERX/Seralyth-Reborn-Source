using System;

namespace SeralythReborn.Mods.CustomMaps
{
	// Token: 0x020000B1 RID: 177
	public class SceneMap
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x000719BA File Offset: 0x0006FBBA
		public long MapID { get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x000719C2 File Offset: 0x0006FBC2
		public string SceneName { get; }

		// Token: 0x06000A22 RID: 2594 RVA: 0x000719CA File Offset: 0x0006FBCA
		public SceneMap(long mapID, string sceneName)
		{
			this.MapID = mapID;
			this.SceneName = sceneName;
		}
	}
}
