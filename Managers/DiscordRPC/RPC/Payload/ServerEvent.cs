using System;
using SeralythReborn.Managers.DiscordRPC.Converters;

namespace SeralythReborn.Managers.DiscordRPC.RPC.Payload
{
	// Token: 0x020000E0 RID: 224
	internal enum ServerEvent
	{
		// Token: 0x04000753 RID: 1875
		[EnumValue("READY")]
		Ready,
		// Token: 0x04000754 RID: 1876
		[EnumValue("ERROR")]
		Error,
		// Token: 0x04000755 RID: 1877
		[EnumValue("ACTIVITY_JOIN")]
		ActivityJoin,
		// Token: 0x04000756 RID: 1878
		[EnumValue("ACTIVITY_SPECTATE")]
		ActivitySpectate,
		// Token: 0x04000757 RID: 1879
		[EnumValue("ACTIVITY_JOIN_REQUEST")]
		ActivityJoinRequest
	}
}
