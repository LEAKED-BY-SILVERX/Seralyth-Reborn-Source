using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000EC RID: 236
	public class JoinMessage : IMessage
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x000B01BB File Offset: 0x000AE3BB
		public override MessageType Type
		{
			get
			{
				return MessageType.Join;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x000B01BE File Offset: 0x000AE3BE
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x000B01C6 File Offset: 0x000AE3C6
		[JsonProperty("secret")]
		public string Secret { get; internal set; }
	}
}
