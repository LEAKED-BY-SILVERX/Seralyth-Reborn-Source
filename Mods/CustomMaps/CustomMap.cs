using System;
using SeralythReborn.Classes.Menu;

namespace SeralythReborn.Mods.CustomMaps
{
	// Token: 0x020000AF RID: 175
	public abstract class CustomMap
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000A13 RID: 2579
		public abstract long MapID { get; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000A14 RID: 2580
		public abstract ButtonInfo[] Buttons { get; }
	}
}
