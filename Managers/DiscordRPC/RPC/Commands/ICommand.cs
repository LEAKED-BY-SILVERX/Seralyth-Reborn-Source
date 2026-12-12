using System;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Commands
{
	// Token: 0x020000E2 RID: 226
	internal interface ICommand
	{
		// Token: 0x06000D0B RID: 3339
		IPayload PreparePayload(long nonce);
	}
}
