using System;

namespace SeralythReborn.Managers.DiscordRPC.Converters
{
	// Token: 0x02000114 RID: 276
	internal class EnumValueAttribute : Attribute
	{
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x000B194A File Offset: 0x000AFB4A
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x000B1952 File Offset: 0x000AFB52
		public string Value { get; set; }

		// Token: 0x06000E18 RID: 3608 RVA: 0x000B195B File Offset: 0x000AFB5B
		public EnumValueAttribute(string value)
		{
			this.Value = value;
		}
	}
}
