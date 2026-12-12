using System;
using SeralythReborn.Managers.DiscordRPC.Message;

namespace SeralythReborn.Managers.DiscordRPC.Events
{
	// Token: 0x0200010E RID: 270
	// (Invoke) Token: 0x06000DFE RID: 3582
	[Obsolete("Spectating is no longer supported by Discord.")]
	public delegate void OnSpectateEvent(object sender, SpectateMessage args);
}
