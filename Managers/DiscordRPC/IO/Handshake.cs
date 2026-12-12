using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.IO
{
	// Token: 0x020000FA RID: 250
	internal class Handshake
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x000B081D File Offset: 0x000AEA1D
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x000B0825 File Offset: 0x000AEA25
		[JsonProperty("v")]
		public int Version { get; set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x000B082E File Offset: 0x000AEA2E
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x000B0836 File Offset: 0x000AEA36
		[JsonProperty("client_id")]
		public string ClientID { get; set; }
	}
}
