using System;
using SeralythReborn.Managers.DiscordRPC.Logging;

namespace SeralythReborn.Managers.DiscordRPC.IO
{
	// Token: 0x020000FB RID: 251
	public interface INamedPipeClient : IDisposable
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000D8F RID: 3471
		// (set) Token: 0x06000D90 RID: 3472
		ILogger Logger { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000D91 RID: 3473
		bool IsConnected { get; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000D92 RID: 3474
		[Obsolete("The connected pipe is not neccessary information.")]
		int ConnectedPipe { get; }

		// Token: 0x06000D93 RID: 3475
		bool Connect(int pipe);

		// Token: 0x06000D94 RID: 3476
		bool ReadFrame(out PipeFrame frame);

		// Token: 0x06000D95 RID: 3477
		bool WriteFrame(PipeFrame frame);

		// Token: 0x06000D96 RID: 3478
		void Close();
	}
}
