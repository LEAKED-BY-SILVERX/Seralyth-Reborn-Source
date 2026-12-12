using System;
using Valve.Newtonsoft.Json;
using Valve.Newtonsoft.Json.Linq;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Payload
{
	// Token: 0x020000DE RID: 222
	internal class ArgumentPayload : IPayload
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x000AFEC1 File Offset: 0x000AE0C1
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x000AFEC9 File Offset: 0x000AE0C9
		[JsonProperty("args", NullValueHandling = 1)]
		public JObject Arguments { get; set; }

		// Token: 0x06000CF9 RID: 3321 RVA: 0x000AFED2 File Offset: 0x000AE0D2
		public ArgumentPayload()
		{
			this.Arguments = null;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x000AFEE1 File Offset: 0x000AE0E1
		public ArgumentPayload(long nonce) : base(nonce)
		{
			this.Arguments = null;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000AFEF1 File Offset: 0x000AE0F1
		public ArgumentPayload(object args, long nonce) : base(nonce)
		{
			this.SetObject(args);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000AFF01 File Offset: 0x000AE101
		public void SetObject(object obj)
		{
			this.Arguments = JObject.FromObject(obj);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x000AFF0F File Offset: 0x000AE10F
		public T GetObject<T>()
		{
			return this.Arguments.ToObject<T>();
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x000AFF1C File Offset: 0x000AE11C
		public override string ToString()
		{
			return "Argument " + base.ToString();
		}
	}
}
