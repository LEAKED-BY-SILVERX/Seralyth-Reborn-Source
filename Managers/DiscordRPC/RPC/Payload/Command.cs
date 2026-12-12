using System;
using SeralythReborn.Managers.DiscordRPC.Converters;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Payload
{
	// Token: 0x020000DC RID: 220
	internal enum Command
	{
		// Token: 0x0400073A RID: 1850
		[EnumValue("DISPATCH")]
		Dispatch,
		// Token: 0x0400073B RID: 1851
		[EnumValue("SET_ACTIVITY")]
		SetActivity,
		// Token: 0x0400073C RID: 1852
		[EnumValue("SUBSCRIBE")]
		Subscribe,
		// Token: 0x0400073D RID: 1853
		[EnumValue("UNSUBSCRIBE")]
		Unsubscribe,
		// Token: 0x0400073E RID: 1854
		[EnumValue("SEND_ACTIVITY_JOIN_INVITE")]
		SendActivityJoinInvite,
		// Token: 0x0400073F RID: 1855
		[EnumValue("CLOSE_ACTIVITY_JOIN_REQUEST")]
		CloseActivityJoinRequest,
		// Token: 0x04000740 RID: 1856
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		Authorize,
		// Token: 0x04000741 RID: 1857
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		Authenticate,
		// Token: 0x04000742 RID: 1858
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		GetGuild,
		// Token: 0x04000743 RID: 1859
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		GetGuilds,
		// Token: 0x04000744 RID: 1860
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		GetChannel,
		// Token: 0x04000745 RID: 1861
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		GetChannels,
		// Token: 0x04000746 RID: 1862
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		SetUserVoiceSettings,
		// Token: 0x04000747 RID: 1863
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		SelectVoiceChannel,
		// Token: 0x04000748 RID: 1864
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		GetSelectedVoiceChannel,
		// Token: 0x04000749 RID: 1865
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		SelectTextChannel,
		// Token: 0x0400074A RID: 1866
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		GetVoiceSettings,
		// Token: 0x0400074B RID: 1867
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		SetVoiceSettings,
		// Token: 0x0400074C RID: 1868
		[Obsolete("This value is appart of the RPC API and is not supported by this library.", true)]
		CaptureShortcut
	}
}
