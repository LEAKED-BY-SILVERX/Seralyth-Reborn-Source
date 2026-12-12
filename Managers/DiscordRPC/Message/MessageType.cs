using System;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000EE RID: 238
	public enum MessageType
	{
		// Token: 0x04000773 RID: 1907
		Ready,
		// Token: 0x04000774 RID: 1908
		Close,
		// Token: 0x04000775 RID: 1909
		Error,
		// Token: 0x04000776 RID: 1910
		PresenceUpdate,
		// Token: 0x04000777 RID: 1911
		Subscribe,
		// Token: 0x04000778 RID: 1912
		Unsubscribe,
		// Token: 0x04000779 RID: 1913
		Join,
		// Token: 0x0400077A RID: 1914
		Spectate,
		// Token: 0x0400077B RID: 1915
		JoinRequest,
		// Token: 0x0400077C RID: 1916
		ConnectionEstablished,
		// Token: 0x0400077D RID: 1917
		ConnectionFailed
	}
}
