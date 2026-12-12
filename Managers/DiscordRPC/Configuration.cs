using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000CB RID: 203
	public class Configuration
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x000AC0CD File Offset: 0x000AA2CD
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x000AC0D5 File Offset: 0x000AA2D5
		[JsonProperty("api_endpoint")]
		public string ApiEndpoint { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x000AC0DE File Offset: 0x000AA2DE
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x000AC0E6 File Offset: 0x000AA2E6
		[JsonProperty("cdn_host")]
		public string CdnHost { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x000AC0EF File Offset: 0x000AA2EF
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x000AC0F7 File Offset: 0x000AA2F7
		[JsonProperty("environment")]
		public string Environment { get; set; }
	}
}
