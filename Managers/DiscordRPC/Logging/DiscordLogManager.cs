using System;

namespace SeralythReborn.Managers.DiscordRPC.Logging
{
	// Token: 0x020000F5 RID: 245
	public class DiscordLogManager : ILogger
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x000B04B4 File Offset: 0x000AE6B4
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x000B04BC File Offset: 0x000AE6BC
		public LogLevel Level { get; set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x000B04C5 File Offset: 0x000AE6C5
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x000B04CD File Offset: 0x000AE6CD
		public bool Coloured { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x000B04D6 File Offset: 0x000AE6D6
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x000B04DE File Offset: 0x000AE6DE
		[Obsolete("Use Coloured")]
		public bool Colored
		{
			get
			{
				return this.Coloured;
			}
			set
			{
				this.Coloured = value;
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x000B04E7 File Offset: 0x000AE6E7
		public DiscordLogManager()
		{
			this.Level = LogLevel.Info;
			this.Coloured = false;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x000B04FD File Offset: 0x000AE6FD
		public DiscordLogManager(LogLevel level) : this()
		{
			this.Level = level;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x000B050C File Offset: 0x000AE70C
		public DiscordLogManager(LogLevel level, bool coloured)
		{
			this.Level = level;
			this.Coloured = coloured;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x000B0524 File Offset: 0x000AE724
		public void Trace(string message, params object[] args)
		{
			if (this.Level > LogLevel.Trace)
			{
				return;
			}
			if (this.Coloured)
			{
				Console.ForegroundColor = ConsoleColor.Gray;
			}
			string log = "TRACE: " + message;
			if (args.Length != 0)
			{
				LogManager.Log(log, args);
				return;
			}
			LogManager.Log(log);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x000B0568 File Offset: 0x000AE768
		public void Info(string message, params object[] args)
		{
			if (this.Level > LogLevel.Info)
			{
				return;
			}
			string log = "INFO: " + message;
			if (args.Length != 0)
			{
				LogManager.Log(log, args);
				return;
			}
			LogManager.Log(log);
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x000B05A0 File Offset: 0x000AE7A0
		public void Warning(string message, params object[] args)
		{
			if (this.Level > LogLevel.Warning)
			{
				return;
			}
			string log = "WARN: " + message;
			if (args.Length != 0)
			{
				LogManager.LogWarning(log, args);
				return;
			}
			LogManager.LogWarning(log);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x000B05D8 File Offset: 0x000AE7D8
		public void Error(string message, params object[] args)
		{
			if (this.Level > LogLevel.Error)
			{
				return;
			}
			string log = "ERR : " + message;
			if (args.Length != 0)
			{
				LogManager.LogError(log, args);
				return;
			}
			LogManager.LogError(log);
		}
	}
}
