using System;
using SeralythReborn.Managers.DiscordRPC.Converters;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Payload
{
	// Token: 0x020000DD RID: 221
	internal abstract class IPayload
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x000AFE65 File Offset: 0x000AE065
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x000AFE6D File Offset: 0x000AE06D
		[JsonProperty("cmd")]
		[JsonConverter(typeof(EnumSnakeCaseConverter))]
		public Command Command { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x000AFE76 File Offset: 0x000AE076
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x000AFE7E File Offset: 0x000AE07E
		[JsonProperty("nonce")]
		public string Nonce { get; set; }

		// Token: 0x06000CF4 RID: 3316 RVA: 0x000AFE87 File Offset: 0x000AE087
		protected IPayload()
		{
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x000AFE8F File Offset: 0x000AE08F
		protected IPayload(long nonce)
		{
			this.Nonce = nonce.ToString();
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x000AFEA4 File Offset: 0x000AE0A4
		public override string ToString()
		{
			return string.Format("Payload || Command: {0}, Nonce: {1}", this.Command, this.Nonce);
		}
	}
}
