using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Threading;
using SeralythReborn.Managers.DiscordRPC.Logging;

namespace SeralythReborn.Managers.DiscordRPC.IO
{
	// Token: 0x020000FC RID: 252
	public sealed class ManagedNamedPipeClient : INamedPipeClient, IDisposable
	{
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x000B0847 File Offset: 0x000AEA47
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x000B084F File Offset: 0x000AEA4F
		public ILogger Logger { get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x000B0858 File Offset: 0x000AEA58
		public bool IsConnected
		{
			get
			{
				if (this._isClosed)
				{
					return false;
				}
				object obj = this.l_stream;
				bool result;
				lock (obj)
				{
					result = (this._stream != null && this._stream.IsConnected);
				}
				return result;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000B08B8 File Offset: 0x000AEAB8
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x000B08C0 File Offset: 0x000AEAC0
		public int ConnectedPipe { get; private set; }

		// Token: 0x06000D9C RID: 3484 RVA: 0x000B08CC File Offset: 0x000AEACC
		public ManagedNamedPipeClient()
		{
			this._buffer = new byte[PipeFrame.MAX_SIZE];
			this.Logger = new NullLogger();
			this._stream = null;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x000B093C File Offset: 0x000AEB3C
		public bool Connect(int pipe)
		{
			this.Logger.Trace("ManagedNamedPipeClient.Connection({0})", new object[]
			{
				pipe
			});
			if (this._isDisposed)
			{
				throw new ObjectDisposedException("NamedPipe");
			}
			if (pipe > 9)
			{
				throw new ArgumentOutOfRangeException("pipe", "Argument cannot be greater than 9");
			}
			int startPipe = 0;
			if (pipe >= 0)
			{
				startPipe = pipe;
			}
			foreach (string pipename in PipeLocation.GetPipes(startPipe))
			{
				if (this.AttemptConnection(pipename))
				{
					this.BeginReadStream();
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x000B09EC File Offset: 0x000AEBEC
		private bool AttemptConnection(string pipename)
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException("_stream");
			}
			try
			{
				object obj = this.l_stream;
				lock (obj)
				{
					this.Logger.Info("Attempting to connect to '{0}'", new object[]
					{
						pipename
					});
					this._stream = new NamedPipeClientStream(".", pipename, PipeDirection.InOut, PipeOptions.Asynchronous);
					this._stream.Connect(0);
					this.Logger.Trace("Waiting for connection...", Array.Empty<object>());
					do
					{
						Thread.Sleep(10);
					}
					while (!this._stream.IsConnected);
				}
				this.Logger.Info("Connected to '{0}'", new object[]
				{
					pipename
				});
				this.ConnectedPipe = int.Parse(pipename.Substring(pipename.LastIndexOf('-')));
				this._isClosed = false;
			}
			catch (Exception ex)
			{
				this.Logger.Error("Failed connection to {0}. {1}", new object[]
				{
					pipename,
					ex.Message
				});
				this.Close();
			}
			this.Logger.Trace("Done. Result: {0}", new object[]
			{
				this._isClosed
			});
			return !this._isClosed;
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x000B0B4C File Offset: 0x000AED4C
		private void BeginReadStream()
		{
			if (this._isClosed)
			{
				return;
			}
			try
			{
				object obj = this.l_stream;
				lock (obj)
				{
					if (this._stream != null && this._stream.IsConnected)
					{
						this.Logger.Trace("Begining Read of {0} bytes", new object[]
						{
							this._buffer.Length
						});
						this._stream.BeginRead(this._buffer, 0, this._buffer.Length, new AsyncCallback(this.EndReadStream), this._stream.IsConnected);
					}
				}
			}
			catch (ObjectDisposedException)
			{
				this.Logger.Warning("Attempted to start reading from a disposed pipe", Array.Empty<object>());
			}
			catch (InvalidOperationException)
			{
				this.Logger.Warning("Attempted to start reading from a closed pipe", Array.Empty<object>());
			}
			catch (Exception ex)
			{
				this.Logger.Error("An exception occured while starting to read a stream: {0}", new object[]
				{
					ex.Message
				});
				this.Logger.Error(ex.StackTrace, Array.Empty<object>());
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x000B0C98 File Offset: 0x000AEE98
		private void EndReadStream(IAsyncResult callback)
		{
			this.Logger.Trace("Ending Read", Array.Empty<object>());
			int num = 0;
			try
			{
				object framequeuelock = this.l_stream;
				lock (framequeuelock)
				{
					if (this._stream == null || !this._stream.IsConnected)
					{
						return;
					}
					num = this._stream.EndRead(callback);
				}
			}
			catch (IOException)
			{
				this.Logger.Warning("Attempted to end reading from a closed pipe", Array.Empty<object>());
				return;
			}
			catch (NullReferenceException)
			{
				this.Logger.Warning("Attempted to read from a null pipe", Array.Empty<object>());
				return;
			}
			catch (ObjectDisposedException)
			{
				this.Logger.Warning("Attemped to end reading from a disposed pipe", Array.Empty<object>());
				return;
			}
			catch (Exception ex)
			{
				this.Logger.Error("An exception occured while ending a read of a stream: {0}", new object[]
				{
					ex.Message
				});
				this.Logger.Error(ex.StackTrace, Array.Empty<object>());
				return;
			}
			this.Logger.Trace("Read {0} bytes", new object[]
			{
				num
			});
			if (num > 0)
			{
				using (MemoryStream memoryStream = new MemoryStream(this._buffer, 0, num))
				{
					try
					{
						PipeFrame item = default(PipeFrame);
						if (item.ReadStream(memoryStream))
						{
							this.Logger.Trace("Read a frame: {0}", new object[]
							{
								item.Opcode
							});
							object framequeuelock = this._framequeuelock;
							lock (framequeuelock)
							{
								this._framequeue.Enqueue(item);
								goto IL_19E;
							}
						}
						this.Logger.Error("Pipe failed to read from the data received by the stream.", Array.Empty<object>());
						this.Close();
						IL_19E:
						goto IL_1FA;
					}
					catch (Exception ex2)
					{
						this.Logger.Error("A exception has occured while trying to parse the pipe data: {0}", new object[]
						{
							ex2.Message
						});
						this.Close();
						goto IL_1FA;
					}
				}
			}
			this.Logger.Error("Empty frame was read on {0}, aborting.", new object[]
			{
				Environment.OSVersion
			});
			this.Close();
			IL_1FA:
			if (!this._isClosed && this.IsConnected)
			{
				this.Logger.Trace("Starting another read", Array.Empty<object>());
				this.BeginReadStream();
			}
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x000B0F30 File Offset: 0x000AF130
		public bool ReadFrame(out PipeFrame frame)
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException("_stream");
			}
			object framequeuelock = this._framequeuelock;
			bool result;
			lock (framequeuelock)
			{
				if (this._framequeue.Count == 0)
				{
					frame = default(PipeFrame);
					result = false;
				}
				else
				{
					frame = this._framequeue.Dequeue();
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x000B0FAC File Offset: 0x000AF1AC
		public bool WriteFrame(PipeFrame frame)
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException("_stream");
			}
			if (this._isClosed || !this.IsConnected)
			{
				this.Logger.Error("Failed to write frame because the stream is closed", Array.Empty<object>());
				return false;
			}
			try
			{
				frame.WriteStream(this._stream);
				return true;
			}
			catch (IOException ex)
			{
				this.Logger.Error("Failed to write frame because of a IO Exception: {0}", new object[]
				{
					ex.Message
				});
			}
			catch (ObjectDisposedException)
			{
				this.Logger.Warning("Failed to write frame as the stream was already disposed", Array.Empty<object>());
			}
			catch (InvalidOperationException)
			{
				this.Logger.Warning("Failed to write frame because of a invalid operation", Array.Empty<object>());
			}
			return false;
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x000B1088 File Offset: 0x000AF288
		public void Close()
		{
			if (this._isClosed)
			{
				this.Logger.Warning("Tried to close a already closed pipe.", Array.Empty<object>());
				return;
			}
			try
			{
				object obj = this.l_stream;
				lock (obj)
				{
					if (this._stream != null)
					{
						try
						{
							this._stream.Flush();
							this._stream.Dispose();
						}
						catch (Exception)
						{
						}
						this._stream = null;
						this._isClosed = true;
					}
					else
					{
						this.Logger.Warning("Stream was closed, but no stream was available to begin with!", Array.Empty<object>());
					}
				}
			}
			catch (ObjectDisposedException)
			{
				this.Logger.Warning("Tried to dispose already disposed stream", Array.Empty<object>());
			}
			finally
			{
				this._isClosed = true;
			}
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x000B1178 File Offset: 0x000AF378
		public void Dispose()
		{
			if (this._isDisposed)
			{
				return;
			}
			if (!this._isClosed)
			{
				this.Close();
			}
			object obj = this.l_stream;
			lock (obj)
			{
				if (this._stream != null)
				{
					this._stream.Dispose();
					this._stream = null;
				}
			}
			this._isDisposed = true;
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x000B11F0 File Offset: 0x000AF3F0
		[Obsolete("Use PipePermutation.GetPipes instead", true)]
		public static string GetPipeName(int pipe)
		{
			return string.Empty;
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x000B11F7 File Offset: 0x000AF3F7
		[Obsolete("Use PipePermutation.GetPipes instead", true)]
		public static string GetPipeName(int pipe, string sandbox)
		{
			return string.Empty;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x000B11FE File Offset: 0x000AF3FE
		[Obsolete("Use PipePermutation.GetPipes instead", true)]
		public static string GetPipeSandbox()
		{
			return string.Empty;
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x000B1205 File Offset: 0x000AF405
		[Obsolete("Use PipePermutation.GetPipes instead", true)]
		public static bool IsUnix()
		{
			return true;
		}

		// Token: 0x04000798 RID: 1944
		private NamedPipeClientStream _stream;

		// Token: 0x04000799 RID: 1945
		private readonly byte[] _buffer = new byte[PipeFrame.MAX_SIZE];

		// Token: 0x0400079A RID: 1946
		private readonly Queue<PipeFrame> _framequeue = new Queue<PipeFrame>();

		// Token: 0x0400079B RID: 1947
		private readonly object _framequeuelock = new object();

		// Token: 0x0400079C RID: 1948
		private volatile bool _isDisposed;

		// Token: 0x0400079D RID: 1949
		private volatile bool _isClosed = true;

		// Token: 0x0400079E RID: 1950
		private readonly object l_stream = new object();
	}
}
