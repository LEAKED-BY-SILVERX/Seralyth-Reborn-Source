using System;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000E6 RID: 230
	public class CloseMessage : IMessage
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x000B00FD File Offset: 0x000AE2FD
		public override MessageType Type
		{
			get
			{
				return MessageType.Close;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x000B0100 File Offset: 0x000AE300
		// (set) Token: 0x06000D20 RID: 3360 RVA: 0x000B0108 File Offset: 0x000AE308
		public string Reason { get; internal set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x000B0111 File Offset: 0x000AE311
		// (set) Token: 0x06000D22 RID: 3362 RVA: 0x000B0119 File Offset: 0x000AE319
		public int Code { get; internal set; }

		// Token: 0x06000D23 RID: 3363 RVA: 0x000B0122 File Offset: 0x000AE322
		internal CloseMessage()
		{
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x000B012A File Offset: 0x000AE32A
		internal CloseMessage(string reason)
		{
			this.Reason = reason;
		}
	}
}
