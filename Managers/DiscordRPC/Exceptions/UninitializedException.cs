using System;

namespace SeralythReborn.Managers.DiscordRPC.Exceptions
{
	// Token: 0x02000106 RID: 262
	public class UninitializedException : Exception
	{
		// Token: 0x06000DDF RID: 3551 RVA: 0x000B17AE File Offset: 0x000AF9AE
		internal UninitializedException(string message) : base(message)
		{
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x000B17B7 File Offset: 0x000AF9B7
		internal UninitializedException() : this("Cannot perform action because the client has not been initialized yet or has been deinitialized.")
		{
		}
	}
}
