using System;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000F1 RID: 241
	public class SpectateMessage : JoinMessage
	{
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x000B02C4 File Offset: 0x000AE4C4
		public override MessageType Type
		{
			get
			{
				return MessageType.Spectate;
			}
		}
	}
}
