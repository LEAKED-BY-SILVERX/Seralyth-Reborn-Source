using System;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Commands
{
	// Token: 0x020000E3 RID: 227
	internal class PresenceCommand : ICommand
	{
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x000B0029 File Offset: 0x000AE229
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x000B0031 File Offset: 0x000AE231
		[JsonProperty("pid")]
		public int PID { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x000B003A File Offset: 0x000AE23A
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x000B0042 File Offset: 0x000AE242
		[JsonProperty("activity")]
		public RichPresence Presence { get; set; }

		// Token: 0x06000D10 RID: 3344 RVA: 0x000B004B File Offset: 0x000AE24B
		public IPayload PreparePayload(long nonce)
		{
			return new ArgumentPayload(this, nonce)
			{
				Command = Command.SetActivity
			};
		}
	}
}
