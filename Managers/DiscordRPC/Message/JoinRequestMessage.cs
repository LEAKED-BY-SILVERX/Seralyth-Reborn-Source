using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000ED RID: 237
	public class JoinRequestMessage : IMessage
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x000B01D7 File Offset: 0x000AE3D7
		public override MessageType Type
		{
			get
			{
				return MessageType.JoinRequest;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x000B01DA File Offset: 0x000AE3DA
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x000B01E2 File Offset: 0x000AE3E2
		[JsonProperty("user")]
		public User User { get; internal set; }
	}
}
