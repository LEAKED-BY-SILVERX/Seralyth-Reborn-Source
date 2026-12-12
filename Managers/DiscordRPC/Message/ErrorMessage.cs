using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000E9 RID: 233
	public class ErrorMessage : IMessage
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x000B0173 File Offset: 0x000AE373
		public override MessageType Type
		{
			get
			{
				return MessageType.Error;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x000B0176 File Offset: 0x000AE376
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x000B017E File Offset: 0x000AE37E
		[JsonProperty("code")]
		public ErrorCode Code { get; internal set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x000B0187 File Offset: 0x000AE387
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x000B018F File Offset: 0x000AE38F
		[JsonProperty("message")]
		public string Message { get; internal set; }
	}
}
