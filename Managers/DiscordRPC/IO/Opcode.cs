using System;

namespace SeralythReborn.Managers.DiscordRPC.IO
{
	// Token: 0x020000FD RID: 253
	public enum Opcode : uint
	{
		// Token: 0x040007A0 RID: 1952
		Handshake,
		// Token: 0x040007A1 RID: 1953
		Frame,
		// Token: 0x040007A2 RID: 1954
		Close,
		// Token: 0x040007A3 RID: 1955
		Ping,
		// Token: 0x040007A4 RID: 1956
		Pong
	}
}
