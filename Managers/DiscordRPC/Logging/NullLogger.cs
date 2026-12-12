using System;

namespace SeralythReborn.Managers.DiscordRPC.Logging
{
	// Token: 0x020000F9 RID: 249
	public class NullLogger : ILogger
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x000B07FC File Offset: 0x000AE9FC
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x000B0804 File Offset: 0x000AEA04
		public LogLevel Level { get; set; }

		// Token: 0x06000D85 RID: 3461 RVA: 0x000B080D File Offset: 0x000AEA0D
		public void Trace(string message, params object[] args)
		{
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000B080F File Offset: 0x000AEA0F
		public void Info(string message, params object[] args)
		{
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x000B0811 File Offset: 0x000AEA11
		public void Warning(string message, params object[] args)
		{
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x000B0813 File Offset: 0x000AEA13
		public void Error(string message, params object[] args)
		{
		}
	}
}
