using System;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000E7 RID: 231
	public class ConnectionEstablishedMessage : IMessage
	{
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x000B0139 File Offset: 0x000AE339
		public override MessageType Type
		{
			get
			{
				return MessageType.ConnectionEstablished;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x000B013D File Offset: 0x000AE33D
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x000B0145 File Offset: 0x000AE345
		[Obsolete("The connected pipe is not neccessary information.")]
		public int ConnectedPipe { get; internal set; }
	}
}
