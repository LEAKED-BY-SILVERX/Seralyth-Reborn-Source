using System;

namespace SeralythReborn.Managers.DiscordRPC.Logging
{
	// Token: 0x020000F7 RID: 247
	public interface ILogger
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000D7D RID: 3453
		// (set) Token: 0x06000D7E RID: 3454
		LogLevel Level { get; set; }

		// Token: 0x06000D7F RID: 3455
		void Trace(string message, params object[] args);

		// Token: 0x06000D80 RID: 3456
		void Info(string message, params object[] args);

		// Token: 0x06000D81 RID: 3457
		void Warning(string message, params object[] args);

		// Token: 0x06000D82 RID: 3458
		void Error(string message, params object[] args);
	}
}
