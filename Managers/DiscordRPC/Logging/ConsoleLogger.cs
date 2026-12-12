using System;

namespace SeralythReborn.Managers.DiscordRPC.Logging
{
	// Token: 0x020000F4 RID: 244
	public class ConsoleLogger : ILogger
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x000B0335 File Offset: 0x000AE535
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x000B033D File Offset: 0x000AE53D
		public LogLevel Level { get; set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x000B0346 File Offset: 0x000AE546
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x000B034E File Offset: 0x000AE54E
		public bool Coloured { get; set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x000B0357 File Offset: 0x000AE557
		// (set) Token: 0x06000D5E RID: 3422 RVA: 0x000B035F File Offset: 0x000AE55F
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

		// Token: 0x06000D5F RID: 3423 RVA: 0x000B0368 File Offset: 0x000AE568
		public ConsoleLogger()
		{
			this.Level = LogLevel.Info;
			this.Coloured = false;
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x000B037E File Offset: 0x000AE57E
		public ConsoleLogger(LogLevel level) : this()
		{
			this.Level = level;
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x000B038D File Offset: 0x000AE58D
		public ConsoleLogger(LogLevel level, bool coloured)
		{
			this.Level = level;
			this.Coloured = coloured;
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x000B03A4 File Offset: 0x000AE5A4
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
			string text = "TRACE: " + message;
			if (args.Length != 0)
			{
				Console.WriteLine(text, args);
				return;
			}
			Console.WriteLine(text);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x000B03E8 File Offset: 0x000AE5E8
		public void Info(string message, params object[] args)
		{
			if (this.Level > LogLevel.Info)
			{
				return;
			}
			if (this.Coloured)
			{
				Console.ForegroundColor = ConsoleColor.White;
			}
			string text = "INFO: " + message;
			if (args.Length != 0)
			{
				Console.WriteLine(text, args);
				return;
			}
			Console.WriteLine(text);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x000B042C File Offset: 0x000AE62C
		public void Warning(string message, params object[] args)
		{
			if (this.Level > LogLevel.Warning)
			{
				return;
			}
			if (this.Coloured)
			{
				Console.ForegroundColor = ConsoleColor.Yellow;
			}
			string text = "WARN: " + message;
			if (args.Length != 0)
			{
				Console.WriteLine(text, args);
				return;
			}
			Console.WriteLine(text);
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x000B0470 File Offset: 0x000AE670
		public void Error(string message, params object[] args)
		{
			if (this.Level > LogLevel.Error)
			{
				return;
			}
			if (this.Coloured)
			{
				Console.ForegroundColor = ConsoleColor.Red;
			}
			string text = "ERR : " + message;
			if (args.Length != 0)
			{
				Console.WriteLine(text, args);
				return;
			}
			Console.WriteLine(text);
		}
	}
}
