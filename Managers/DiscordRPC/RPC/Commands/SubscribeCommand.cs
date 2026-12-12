using System;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Commands
{
	// Token: 0x020000E5 RID: 229
	internal class SubscribeCommand : ICommand
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x000B00A8 File Offset: 0x000AE2A8
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x000B00B0 File Offset: 0x000AE2B0
		public ServerEvent Event { get; set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x000B00B9 File Offset: 0x000AE2B9
		// (set) Token: 0x06000D1B RID: 3355 RVA: 0x000B00C1 File Offset: 0x000AE2C1
		public bool IsUnsubscribe { get; set; }

		// Token: 0x06000D1C RID: 3356 RVA: 0x000B00CA File Offset: 0x000AE2CA
		public IPayload PreparePayload(long nonce)
		{
			return new EventPayload(nonce)
			{
				Command = (this.IsUnsubscribe ? Command.Unsubscribe : Command.Subscribe),
				Event = new ServerEvent?(this.Event)
			};
		}
	}
}
