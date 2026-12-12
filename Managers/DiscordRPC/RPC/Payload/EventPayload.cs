using System;
using SeralythReborn.Managers.DiscordRPC.Converters;
using Valve.Newtonsoft.Json;
using Valve.Newtonsoft.Json.Linq;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Payload
{
	// Token: 0x020000DF RID: 223
	internal class EventPayload : IPayload
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x000AFF2E File Offset: 0x000AE12E
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x000AFF36 File Offset: 0x000AE136
		[JsonProperty("data", NullValueHandling = 1)]
		public JObject Data { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x000AFF3F File Offset: 0x000AE13F
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x000AFF47 File Offset: 0x000AE147
		[JsonProperty("evt")]
		[JsonConverter(typeof(EnumSnakeCaseConverter))]
		public ServerEvent? Event { get; set; }

		// Token: 0x06000D03 RID: 3331 RVA: 0x000AFF50 File Offset: 0x000AE150
		public EventPayload()
		{
			this.Data = null;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x000AFF5F File Offset: 0x000AE15F
		public EventPayload(long nonce) : base(nonce)
		{
			this.Data = null;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x000AFF70 File Offset: 0x000AE170
		public T GetObject<T>()
		{
			if (this.Data != null)
			{
				return this.Data.ToObject<T>();
			}
			return default(T);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x000AFF9C File Offset: 0x000AE19C
		public override string ToString()
		{
			return "Event " + base.ToString() + ", Event: " + ((this.Event != null) ? this.Event.ToString() : "N/A");
		}
	}
}
