using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000F0 RID: 240
	public class ReadyMessage : IMessage
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x000B0286 File Offset: 0x000AE486
		public override MessageType Type
		{
			get
			{
				return MessageType.Ready;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x000B0289 File Offset: 0x000AE489
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x000B0291 File Offset: 0x000AE491
		[JsonProperty("config")]
		public Configuration Configuration { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x000B029A File Offset: 0x000AE49A
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x000B02A2 File Offset: 0x000AE4A2
		[JsonProperty("user")]
		public User User { get; set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x000B02AB File Offset: 0x000AE4AB
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x000B02B3 File Offset: 0x000AE4B3
		[JsonProperty("v")]
		public int Version { get; set; }
	}
}
