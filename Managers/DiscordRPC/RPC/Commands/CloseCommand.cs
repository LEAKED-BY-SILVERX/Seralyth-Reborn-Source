using System;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Commands
{
	// Token: 0x020000E1 RID: 225
	internal class CloseCommand : ICommand
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x000AFFE9 File Offset: 0x000AE1E9
		// (set) Token: 0x06000D08 RID: 3336 RVA: 0x000AFFF1 File Offset: 0x000AE1F1
		[JsonProperty("pid")]
		public int PID { get; set; }

		// Token: 0x06000D09 RID: 3337 RVA: 0x000AFFFA File Offset: 0x000AE1FA
		public IPayload PreparePayload(long nonce)
		{
			return new ArgumentPayload
			{
				Command = Command.Dispatch,
				Nonce = null,
				Arguments = null
			};
		}

		// Token: 0x04000759 RID: 1881
		[JsonProperty("close_reason")]
		public string value = "Unity 5.5 doesn't handle thread aborts. Can you please close me discord?";
	}
}
