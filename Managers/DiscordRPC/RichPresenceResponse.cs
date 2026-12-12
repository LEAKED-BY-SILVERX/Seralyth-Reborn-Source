using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000D3 RID: 211
	internal sealed class RichPresenceResponse : BaseRichPresence
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x000AE31F File Offset: 0x000AC51F
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x000AE327 File Offset: 0x000AC527
		[JsonProperty("application_id")]
		public string ClientID { get; private set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x000AE330 File Offset: 0x000AC530
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x000AE338 File Offset: 0x000AC538
		[JsonProperty("name")]
		public string Name { get; private set; }
	}
}
