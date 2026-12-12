using System;

namespace SeralythReborn.Managers.DiscordRPC.Message
{
	// Token: 0x020000EF RID: 239
	public class PresenceMessage : IMessage
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x000B01F3 File Offset: 0x000AE3F3
		public override MessageType Type
		{
			get
			{
				return MessageType.PresenceUpdate;
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x000B01F6 File Offset: 0x000AE3F6
		internal PresenceMessage() : this(null)
		{
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x000B0200 File Offset: 0x000AE400
		internal PresenceMessage(RichPresenceResponse rpr)
		{
			if (rpr == null)
			{
				this.Presence = null;
				this.Name = "No Rich Presence";
				this.ApplicationID = "";
				return;
			}
			this.Presence = rpr;
			this.Name = rpr.Name;
			this.ApplicationID = rpr.ClientID;
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x000B0253 File Offset: 0x000AE453
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x000B025B File Offset: 0x000AE45B
		public BaseRichPresence Presence { get; internal set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x000B0264 File Offset: 0x000AE464
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x000B026C File Offset: 0x000AE46C
		public string Name { get; internal set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x000B0275 File Offset: 0x000AE475
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x000B027D File Offset: 0x000AE47D
		public string ApplicationID { get; internal set; }
	}
}
