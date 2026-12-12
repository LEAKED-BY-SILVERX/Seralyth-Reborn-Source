using System;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000EA RID: 234
	public enum ErrorCode
	{
		// Token: 0x04000767 RID: 1895
		Success,
		// Token: 0x04000768 RID: 1896
		PipeException,
		// Token: 0x04000769 RID: 1897
		ReadCorrupt,
		// Token: 0x0400076A RID: 1898
		NotImplemented = 10,
		// Token: 0x0400076B RID: 1899
		UnknownError = 1000,
		// Token: 0x0400076C RID: 1900
		InvalidPayload = 4000,
		// Token: 0x0400076D RID: 1901
		InvalidCommand = 4002,
		// Token: 0x0400076E RID: 1902
		InvalidEvent = 4004
	}
}
