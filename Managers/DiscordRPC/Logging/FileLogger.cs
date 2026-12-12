using System;
using System.IO;

namespace SeralythReborn.Managers.DiscordRPC.Logging
{
	// Token: 0x020000F6 RID: 246
	public class FileLogger : ILogger
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x000B060D File Offset: 0x000AE80D
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x000B0615 File Offset: 0x000AE815
		public LogLevel Level { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x000B061E File Offset: 0x000AE81E
		// (set) Token: 0x06000D76 RID: 3446 RVA: 0x000B0626 File Offset: 0x000AE826
		public string File { get; set; }

		// Token: 0x06000D77 RID: 3447 RVA: 0x000B062F File Offset: 0x000AE82F
		public FileLogger(string path) : this(path, LogLevel.Info)
		{
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x000B0639 File Offset: 0x000AE839
		public FileLogger(string path, LogLevel level)
		{
			this.Level = level;
			this.File = path;
			this.filelock = new object();
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x000B065C File Offset: 0x000AE85C
		public void Trace(string message, params object[] args)
		{
			if (this.Level > LogLevel.Trace)
			{
				return;
			}
			object obj = this.filelock;
			lock (obj)
			{
				System.IO.File.AppendAllText(this.File, "\r\nTRCE: " + ((args.Length != 0) ? string.Format(message, args) : message));
			}
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x000B06C4 File Offset: 0x000AE8C4
		public void Info(string message, params object[] args)
		{
			if (this.Level > LogLevel.Info)
			{
				return;
			}
			object obj = this.filelock;
			lock (obj)
			{
				System.IO.File.AppendAllText(this.File, "\r\nINFO: " + ((args.Length != 0) ? string.Format(message, args) : message));
			}
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x000B072C File Offset: 0x000AE92C
		public void Warning(string message, params object[] args)
		{
			if (this.Level > LogLevel.Warning)
			{
				return;
			}
			object obj = this.filelock;
			lock (obj)
			{
				System.IO.File.AppendAllText(this.File, "\r\nWARN: " + ((args.Length != 0) ? string.Format(message, args) : message));
			}
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x000B0794 File Offset: 0x000AE994
		public void Error(string message, params object[] args)
		{
			if (this.Level > LogLevel.Error)
			{
				return;
			}
			object obj = this.filelock;
			lock (obj)
			{
				System.IO.File.AppendAllText(this.File, "\r\nERR : " + ((args.Length != 0) ? string.Format(message, args) : message));
			}
		}

		// Token: 0x0400078C RID: 1932
		private readonly object filelock;
	}
}
