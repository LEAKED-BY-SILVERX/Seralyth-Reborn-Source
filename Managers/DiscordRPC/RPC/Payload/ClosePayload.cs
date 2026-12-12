using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Payload
{
	// Token: 0x020000DB RID: 219
	internal class ClosePayload : IPayload
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x000AFE29 File Offset: 0x000AE029
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x000AFE31 File Offset: 0x000AE031
		[JsonProperty("code")]
		public int Code { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x000AFE3A File Offset: 0x000AE03A
		// (set) Token: 0x06000CEE RID: 3310 RVA: 0x000AFE42 File Offset: 0x000AE042
		[JsonProperty("message")]
		public string Reason { get; set; }

		// Token: 0x06000CEF RID: 3311 RVA: 0x000AFE4B File Offset: 0x000AE04B
		[JsonConstructor]
		public ClosePayload()
		{
			this.Code = -1;
			this.Reason = "";
		}
	}
}
