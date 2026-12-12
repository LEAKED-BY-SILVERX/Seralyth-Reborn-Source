using System;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000D8 RID: 216
	[Flags]
	public enum EventType
	{
		// Token: 0x04000714 RID: 1812
		None = 0,
		// Token: 0x04000715 RID: 1813
		[Obsolete("Spectating is no longer supported by Discord.")]
		Spectate = 1,
		// Token: 0x04000716 RID: 1814
		Join = 2,
		// Token: 0x04000717 RID: 1815
		JoinRequest = 4
	}
}
