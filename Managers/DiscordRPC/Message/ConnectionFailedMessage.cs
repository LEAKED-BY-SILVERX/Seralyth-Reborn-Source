using System;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000E8 RID: 232
	public class ConnectionFailedMessage : IMessage
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x000B0156 File Offset: 0x000AE356
		public override MessageType Type
		{
			get
			{
				return MessageType.ConnectionFailed;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x000B015A File Offset: 0x000AE35A
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x000B0162 File Offset: 0x000AE362
		public int FailedPipe { get; internal set; }
	}
}
