using System;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000F3 RID: 243
	public class UnsubscribeMessage : IMessage
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x000B0302 File Offset: 0x000AE502
		public override MessageType Type
		{
			get
			{
				return MessageType.Unsubscribe;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x000B0305 File Offset: 0x000AE505
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x000B030D File Offset: 0x000AE50D
		public EventType Event { get; internal set; }

		// Token: 0x06000D58 RID: 3416 RVA: 0x000B0316 File Offset: 0x000AE516
		internal UnsubscribeMessage(ServerEvent evt)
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
