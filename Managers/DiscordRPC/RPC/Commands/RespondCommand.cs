using System;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Commands
{
	// Token: 0x020000E4 RID: 228
	internal class RespondCommand : ICommand
	{
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x000B0063 File Offset: 0x000AE263
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x000B006B File Offset: 0x000AE26B
		[JsonProperty("user_id")]
		public string UserID { get; set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x000B0074 File Offset: 0x000AE274
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x000B007C File Offset: 0x000AE27C
		[JsonIgnore]
		public bool Accept { get; set; }

		// Token: 0x06000D16 RID: 3350 RVA: 0x000B0085 File Offset: 0x000AE285
		public IPayload PreparePayload(long nonce)
		{
			return new ArgumentPayload(this, nonce)
			{
				Command = (this.Accept ? Command.SendActivityJoinInvite : Command.CloseActivityJoinRequest)
			};
		}
	}
}
