using System;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000EB RID: 235
	public abstract class IMessage
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000D33 RID: 3379
		public abstract MessageType Type { get; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x000B01A0 File Offset: 0x000AE3A0
		public DateTime TimeCreated
		{
			get
			{
				return this._timecreated;
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x000B01A8 File Offset: 0x000AE3A8
		public IMessage()
		{
			this._timecreated = DateTime.Now;
		}

		// Token: 0x0400076F RID: 1903
		private readonly DateTime _timecreated;
	}
}
