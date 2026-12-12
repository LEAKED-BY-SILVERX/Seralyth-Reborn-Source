using System;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000F2 RID: 242
	public class SubscribeMessage : IMessage
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x000B02CF File Offset: 0x000AE4CF
		public override MessageType Type
		{
			get
			{
				return MessageType.Subscribe;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x000B02D2 File Offset: 0x000AE4D2
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x000B02DA File Offset: 0x000AE4DA
		public EventType Event { get; internal set; }

		// Token: 0x06000D54 RID: 3412 RVA: 0x000B02E3 File Offset: 0x000AE4E3
		internal SubscribeMessage(ServerEvent evt)
		{
			if (evt == ServerEvent.ActivityJoin || evt != ServerEvent.ActivityJoinRequest)
			{
				this.Event = EventType.Join;
				return;
			}
			this.Event = EventType.JoinRequest;
		}
	}
}
