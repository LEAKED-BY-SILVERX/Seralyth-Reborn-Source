using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using SeralythReborn.Managers.DiscordRPC.Converters;
using SeralythReborn.Managers.DiscordRPC.Events;
using SeralythReborn.Managers.DiscordRPC.Helper;
using SeralythReborn.Managers.DiscordRPC.IO;
using SeralythReborn.Managers.DiscordRPC.Logging;
using SeralythReborn.Managers.DiscordRPC.Message;
using SeralythReborn.Managers.DiscordRPC.RPC.Commands;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.RPC
{
	// Token: 0x020000D9 RID: 217
	internal class RpcConnection : IDisposable
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x000AE91B File Offset: 0x000ACB1B
		// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x000AE923 File Offset: 0x000ACB23
		public ILogger Logger
		{
			get
			{
				return this._logger;
			}
			set
			{
				this._logger = value;
				if (this.namedPipe != null)
				{
					this.namedPipe.Logger = value;
				}
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000CD2 RID: 3282 RVA: 0x000AE940 File Offset: 0x000ACB40
		// (remove) Token: 0x06000CD3 RID: 3283 RVA: 0x000AE978 File Offset: 0x000ACB78
		public event OnRpcMessageEvent OnRpcMessage;

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x000AE9B0 File Offset: 0x000ACBB0
		public RpcState State
		{
			get
			{
				object obj = this.l_states;
				RpcState state;
				lock (obj)
				{
					state = this._state;
				}
				return state;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x000AE9F4 File Offset: 0x000ACBF4
		public Configuration Configuration
		{
			get
			{
				Configuration result = null;
				object obj = this.l_config;
				lock (obj)
				{
					result = this._configuration;
				}
				return result;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x000AEA38 File Offset: 0x000ACC38
		public bool IsRunning
		{
			get
			{
				return this.thread != null;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x000AEA43 File Offset: 0x000ACC43
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x000AEA4B File Offset: 0x000ACC4B
		public bool ShutdownOnly { get; set; }

		// Token: 0x06000CD9 RID: 3289 RVA: 0x000AEA54 File Offset: 0x000ACC54
		public RpcConnection(string applicationID, int processID, int targetPipe, INamedPipeClient client, uint maxRxQueueSize = 128U, uint maxRtQueueSize = 512U)
		{
			this.applicationID = applicationID;
			this.processID = processID;
			this.targetPipe = targetPipe;
			this.namedPipe = client;
			this.ShutdownOnly = true;
			this.Logger = new ConsoleLogger();
			this.delay = new BackoffDelay(500, 60000);
			this._maxRtQueueSize = maxRtQueueSize;
			this._rtqueue = new Queue<ICommand>((int)(this._maxRtQueueSize + 1U));
			this._maxRxQueueSize = maxRxQueueSize;
			this._rxqueue = new Queue<IMessage>((int)(this._maxRxQueueSize + 1U));
			this.nonce = 0L;
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x000AEB21 File Offset: 0x000ACD21
		private long GetNextNonce()
		{
			this.nonce += 1L;
			return this.nonce;
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x000AEB38 File Offset: 0x000ACD38
		internal void EnqueueCommand(ICommand command)
		{
			this.Logger.Trace("Enqueue Command: {0}", new object[]
			{
				command.GetType().FullName
			});
			if (this.aborting || this.shutdown)
			{
				return;
			}
			object obj = this.l_rtqueue;
			lock (obj)
			{
				if ((long)this._rtqueue.Count == (long)((ulong)this._maxRtQueueSize))
				{
					this.Logger.Error("Too many enqueued commands, dropping oldest one. Maybe you are pushing new presences to fast?", Array.Empty<object>());
					this._rtqueue.Dequeue();
				}
				this._rtqueue.Enqueue(command);
			}
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x000AEBF0 File Offset: 0x000ACDF0
		private void EnqueueMessage(IMessage message)
		{
			try
			{
				if (this.OnRpcMessage != null)
				{
					this.OnRpcMessage(this, message);
				}
			}
			catch (Exception ex)
			{
				this.Logger.Error("Unhandled Exception while processing event: {0}", new object[]
				{
					ex.GetType().FullName
				});
				this.Logger.Error(ex.Message, Array.Empty<object>());
				this.Logger.Error(ex.StackTrace, Array.Empty<object>());
			}
			if (this._maxRxQueueSize <= 0U)
			{
				this.Logger.Trace("Enqueued Message, but queue size is 0.", Array.Empty<object>());
				return;
			}
			this.Logger.Trace("Enqueue Message: {0}", new object[]
			{
				message.Type
			});
			object obj = this.l_rxqueue;
			lock (obj)
			{
				if ((long)this._rxqueue.Count == (long)((ulong)this._maxRxQueueSize))
				{
					this.Logger.Warning("Too many enqueued messages, dropping oldest one.", Array.Empty<object>());
					this._rxqueue.Dequeue();
				}
				this._rxqueue.Enqueue(message);
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x000AED28 File Offset: 0x000ACF28
		internal IMessage DequeueMessage()
		{
			object obj = this.l_rxqueue;
			IMessage result;
			lock (obj)
			{
				if (this._rxqueue.Count == 0)
				{
					result = null;
				}
				else
				{
					result = this._rxqueue.Dequeue();
				}
			}
			return result;
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x000AED80 File Offset: 0x000ACF80
		internal IMessage[] DequeueMessages()
		{
			object obj = this.l_rxqueue;
			IMessage[] result;
			lock (obj)
			{
				IMessage[] array = this._rxqueue.ToArray();
				this._rxqueue.Clear();
				result = array;
			}
			return result;
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x000AEDD4 File Offset: 0x000ACFD4
		private void MainLoop()
		{
			this.Logger.Info("RPC Connection Started", Array.Empty<object>());
			if (this.Logger.Level <= LogLevel.Trace)
			{
				this.Logger.Trace("============================", Array.Empty<object>());
				this.Logger.Trace("Assembly:             " + Assembly.GetAssembly(typeof(RichPresence)).FullName, Array.Empty<object>());
				this.Logger.Trace("Pipe:                 " + this.namedPipe.GetType().FullName, Array.Empty<object>());
				ILogger logger = this.Logger;
				string str = "Platform:             ";
				OperatingSystem osversion = Environment.OSVersion;
				logger.Trace(str + ((osversion != null) ? osversion.ToString() : null), Array.Empty<object>());
				ILogger logger2 = this.Logger;
				string str2 = "DotNet:               ";
				Version version = Environment.Version;
				logger2.Trace(str2 + ((version != null) ? version.ToString() : null), Array.Empty<object>());
				this.Logger.Trace("applicationID:        " + this.applicationID, Array.Empty<object>());
				this.Logger.Trace("targetPipe:           " + this.targetPipe.ToString(), Array.Empty<object>());
				this.Logger.Trace("POLL_RATE:            " + RpcConnection.POLL_RATE.ToString(), Array.Empty<object>());
				this.Logger.Trace("_maxRtQueueSize:      " + this._maxRtQueueSize.ToString(), Array.Empty<object>());
				this.Logger.Trace("_maxRxQueueSize:      " + this._maxRxQueueSize.ToString(), Array.Empty<object>());
				this.Logger.Trace("============================", Array.Empty<object>());
			}
			while (!this.aborting && !this.shutdown)
			{
				try
				{
					if (this.namedPipe == null)
					{
						this.Logger.Error("Something bad has happened with our pipe client!", Array.Empty<object>());
						this.aborting = true;
						return;
					}
					this.Logger.Trace("Connecting to the pipe through the {0}", new object[]
					{
						this.namedPipe.GetType().FullName
					});
					if (this.namedPipe.Connect(this.targetPipe))
					{
						this.Logger.Trace("Connected to the pipe. Attempting to establish handshake...", Array.Empty<object>());
						this.EnqueueMessage(new ConnectionEstablishedMessage
						{
							ConnectedPipe = this.namedPipe.ConnectedPipe
						});
						this.EstablishHandshake();
						this.Logger.Trace("Connection Established. Starting reading loop...", Array.Empty<object>());
						bool flag = true;
						while (flag && !this.aborting && !this.shutdown && this.namedPipe.IsConnected)
						{
							PipeFrame frame;
							if (this.namedPipe.ReadFrame(out frame))
							{
								this.Logger.Trace("Read Payload: {0}", new object[]
								{
									frame.Opcode
								});
								switch (frame.Opcode)
								{
								case Opcode.Frame:
								{
									if (this.shutdown)
									{
										this.Logger.Warning("Skipping frame because we are shutting down.", Array.Empty<object>());
										goto IL_48B;
									}
									if (frame.Data == null)
									{
										this.Logger.Error("We received no data from the frame so we cannot get the event payload!", Array.Empty<object>());
										goto IL_48B;
									}
									EventPayload eventPayload = null;
									try
									{
										eventPayload = frame.GetObject<EventPayload>();
									}
									catch (Exception ex)
									{
										this.Logger.Error("Failed to parse event! {0}", new object[]
										{
											ex.Message
										});
										this.Logger.Error("Data: {0}", new object[]
										{
											frame.Message
										});
									}
									try
									{
										if (eventPayload != null)
										{
											this.ProcessFrame(eventPayload);
										}
										goto IL_48B;
									}
									catch (Exception ex2)
									{
										this.Logger.Error("Failed to process event! {0}", new object[]
										{
											ex2.Message
										});
										this.Logger.Error("Data: {0}", new object[]
										{
											frame.Message
										});
										goto IL_48B;
									}
									break;
								}
								case Opcode.Close:
								{
									ClosePayload @object = frame.GetObject<ClosePayload>();
									this.Logger.Warning("We have been told to terminate by discord: ({0}) {1}", new object[]
									{
										@object.Code,
										@object.Reason
									});
									this.EnqueueMessage(new CloseMessage
									{
										Code = @object.Code,
										Reason = @object.Reason
									});
									flag = false;
									goto IL_48B;
								}
								case Opcode.Ping:
									this.Logger.Trace("PING", Array.Empty<object>());
									frame.Opcode = Opcode.Pong;
									this.namedPipe.WriteFrame(frame);
									goto IL_48B;
								case Opcode.Pong:
									this.Logger.Trace("PONG", Array.Empty<object>());
									goto IL_48B;
								}
								this.Logger.Error("Invalid opcode: {0}", new object[]
								{
									frame.Opcode
								});
								flag = false;
							}
							IL_48B:
							if (!this.aborting && this.namedPipe.IsConnected)
							{
								this.ProcessCommandQueue();
								this.queueUpdatedEvent.WaitOne(RpcConnection.POLL_RATE);
							}
						}
						this.Logger.Trace("Left main read loop for some reason. Aborting: {0}, Shutting Down: {1}", new object[]
						{
							this.aborting,
							this.shutdown
						});
					}
					else
					{
						this.Logger.Error("Failed to connect for some reason.", Array.Empty<object>());
						this.EnqueueMessage(new ConnectionFailedMessage
						{
							FailedPipe = this.targetPipe
						});
					}
					if (!this.aborting && !this.shutdown)
					{
						long num = (long)this.delay.NextDelay();
						this.Logger.Trace("Waiting {0}ms before attempting to connect again", new object[]
						{
							num
						});
						Thread.Sleep(this.delay.NextDelay());
					}
				}
				catch (Exception ex3)
				{
					this.Logger.Error("Unhandled Exception: {0}", new object[]
					{
						ex3.GetType().FullName
					});
					this.Logger.Error(ex3.Message, Array.Empty<object>());
					this.Logger.Error(ex3.StackTrace, Array.Empty<object>());
				}
				finally
				{
					if (this.namedPipe.IsConnected)
					{
						this.Logger.Trace("Closing the named pipe.", Array.Empty<object>());
						this.namedPipe.Close();
					}
					this.SetConnectionState(RpcState.Disconnected);
				}
			}
			this.Logger.Trace("Left Main Loop", Array.Empty<object>());
			if (this.namedPipe != null)
			{
				this.namedPipe.Dispose();
			}
			this.Logger.Info("Thread Terminated, no longer performing RPC connection.", Array.Empty<object>());
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x000AF4C0 File Offset: 0x000AD6C0
		private void ProcessFrame(EventPayload response)
		{
			this.Logger.Info("Handling Response. Cmd: {0}, Event: {1}", new object[]
			{
				response.Command,
				response.Event
			});
			if (response.Event != null && response.Event.Value == ServerEvent.Error)
			{
				this.Logger.Error("Error received from the RPC", Array.Empty<object>());
				ErrorMessage @object = response.GetObject<ErrorMessage>();
				this.Logger.Error("Server responded with an error message: ({0}) {1}", new object[]
				{
					@object.Code.ToString(),
					@object.Message
				});
				this.EnqueueMessage(@object);
				return;
			}
			if (this.State == RpcState.Connecting && response.Command == Command.Dispatch && response.Event != null && response.Event.Value == ServerEvent.Ready)
			{
				this.Logger.Info("Connection established with the RPC", Array.Empty<object>());
				this.SetConnectionState(RpcState.Connected);
				this.delay.Reset();
				ReadyMessage object2 = response.GetObject<ReadyMessage>();
				object obj = this.l_config;
				lock (obj)
				{
					this._configuration = object2.Configuration;
					object2.User.SetConfiguration(this._configuration);
				}
				this.EnqueueMessage(object2);
				return;
			}
			if (this.State != RpcState.Connected)
			{
				this.Logger.Trace("Received a frame while we are disconnected. Ignoring. Cmd: {0}, Event: {1}", new object[]
				{
					response.Command,
					response.Event
				});
				return;
			}
			switch (response.Command)
			{
			case Command.Dispatch:
				this.ProcessDispatch(response);
				return;
			case Command.SetActivity:
			{
				if (response.Data == null)
				{
					this.EnqueueMessage(new PresenceMessage());
					return;
				}
				RichPresenceResponse object3 = response.GetObject<RichPresenceResponse>();
				this.EnqueueMessage(new PresenceMessage(object3));
				return;
			}
			case Command.Subscribe:
			case Command.Unsubscribe:
			{
				new JsonSerializer().Converters.Add(new EnumSnakeCaseConverter());
				ServerEvent value = response.GetObject<EventPayload>().Event.Value;
				if (response.Command == Command.Subscribe)
				{
					this.EnqueueMessage(new SubscribeMessage(value));
					return;
				}
				this.EnqueueMessage(new UnsubscribeMessage(value));
				return;
			}
			case Command.SendActivityJoinInvite:
				this.Logger.Trace("Got invite response ack.", Array.Empty<object>());
				return;
			case Command.CloseActivityJoinRequest:
				this.Logger.Trace("Got invite response reject ack.", Array.Empty<object>());
				return;
			default:
				this.Logger.Error("Unknown frame was received! {0}", new object[]
				{
					response.Command
				});
				return;
			}
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x000AF774 File Offset: 0x000AD974
		private void ProcessDispatch(EventPayload response)
		{
			if (response.Command != Command.Dispatch)
			{
				return;
			}
			if (response.Event == null)
			{
				return;
			}
			switch (response.Event.Value)
			{
			case ServerEvent.ActivityJoin:
			{
				JoinMessage @object = response.GetObject<JoinMessage>();
				this.EnqueueMessage(@object);
				return;
			}
			case ServerEvent.ActivitySpectate:
			{
				SpectateMessage object2 = response.GetObject<SpectateMessage>();
				this.EnqueueMessage(object2);
				return;
			}
			case ServerEvent.ActivityJoinRequest:
			{
				JoinRequestMessage object3 = response.GetObject<JoinRequestMessage>();
				this.EnqueueMessage(object3);
				return;
			}
			default:
				this.Logger.Warning("Ignoring {0}", new object[]
				{
					response.Event.Value
				});
				return;
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x000AF81C File Offset: 0x000ADA1C
		private void ProcessCommandQueue()
		{
			if (this.State != RpcState.Connected)
			{
				return;
			}
			if (this.aborting)
			{
				this.Logger.Warning("We have been told to write a queue but we have also been aborted.", Array.Empty<object>());
			}
			bool flag = true;
			ICommand command = null;
			while (flag && this.namedPipe.IsConnected)
			{
				object obj = this.l_rtqueue;
				lock (obj)
				{
					flag = (this._rtqueue.Count > 0);
					if (!flag)
					{
						break;
					}
					command = this._rtqueue.Peek();
				}
				if (this.shutdown || (!this.aborting && RpcConnection.LOCK_STEP))
				{
					flag = false;
				}
				IPayload payload = command.PreparePayload(this.GetNextNonce());
				this.Logger.Trace("Attempting to send payload: {0}", new object[]
				{
					payload.Command
				});
				PipeFrame frame = default(PipeFrame);
				if (command is CloseCommand)
				{
					this.SendHandwave();
					this.Logger.Trace("Handwave sent, ending queue processing.", Array.Empty<object>());
					obj = this.l_rtqueue;
					lock (obj)
					{
						this._rtqueue.Dequeue();
					}
					return;
				}
				if (this.aborting)
				{
					this.Logger.Warning("- skipping frame because of abort.", Array.Empty<object>());
					obj = this.l_rtqueue;
					lock (obj)
					{
						this._rtqueue.Dequeue();
						continue;
					}
				}
				frame.SetObject(Opcode.Frame, payload);
				this.Logger.Trace("Sending payload: {0}", new object[]
				{
					payload.Command
				});
				if (this.namedPipe.WriteFrame(frame))
				{
					this.Logger.Trace("Sent Successfully.", Array.Empty<object>());
					obj = this.l_rtqueue;
					lock (obj)
					{
						this._rtqueue.Dequeue();
						continue;
					}
				}
				this.Logger.Warning("Something went wrong during writing!", Array.Empty<object>());
				return;
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x000AFA74 File Offset: 0x000ADC74
		private void EstablishHandshake()
		{
			this.Logger.Trace("Attempting to establish a handshake...", Array.Empty<object>());
			if (this.State != RpcState.Disconnected)
			{
				this.Logger.Error("State must be disconnected in order to start a handshake!", Array.Empty<object>());
				return;
			}
			this.Logger.Trace("Sending Handshake...", Array.Empty<object>());
			if (!this.namedPipe.WriteFrame(new PipeFrame(Opcode.Handshake, new Handshake
			{
				Version = RpcConnection.VERSION,
				ClientID = this.applicationID
			})))
			{
				this.Logger.Error("Failed to write a handshake.", Array.Empty<object>());
				return;
			}
			this.SetConnectionState(RpcState.Connecting);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x000AFB18 File Offset: 0x000ADD18
		private void SendHandwave()
		{
			this.Logger.Info("Attempting to wave goodbye...", Array.Empty<object>());
			if (this.State == RpcState.Disconnected)
			{
				this.Logger.Error("State must NOT be disconnected in order to send a handwave!", Array.Empty<object>());
				return;
			}
			if (!this.namedPipe.WriteFrame(new PipeFrame(Opcode.Close, new Handshake
			{
				Version = RpcConnection.VERSION,
				ClientID = this.applicationID
			})))
			{
				this.Logger.Error("failed to write a handwave.", Array.Empty<object>());
				return;
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x000AFBA0 File Offset: 0x000ADDA0
		public bool AttemptConnection()
		{
			this.Logger.Info("Attempting a new connection", Array.Empty<object>());
			if (this.thread != null)
			{
				this.Logger.Error("Cannot attempt a new connection as the previous connection thread is not null!", Array.Empty<object>());
				return false;
			}
			if (this.State != RpcState.Disconnected)
			{
				this.Logger.Warning("Cannot attempt a new connection as the previous connection hasn't changed state yet.", Array.Empty<object>());
				return false;
			}
			if (this.aborting)
			{
				this.Logger.Error("Cannot attempt a new connection while aborting!", Array.Empty<object>());
				return false;
			}
			this.thread = new Thread(new ThreadStart(this.MainLoop))
			{
				Name = "Discord IPC Thread",
				IsBackground = true
			};
			this.thread.Start();
			return true;
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x000AFC58 File Offset: 0x000ADE58
		private void SetConnectionState(RpcState state)
		{
			this.Logger.Trace("Setting the connection state to {0}", new object[]
			{
				state.ToString().ToSnakeCase().ToUpperInvariant()
			});
			object obj = this.l_states;
			lock (obj)
			{
				this._state = state;
			}
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x000AFCCC File Offset: 0x000ADECC
		public void Shutdown()
		{
			this.Logger.Trace("Initiated shutdown procedure", Array.Empty<object>());
			this.shutdown = true;
			object obj = this.l_rtqueue;
			lock (obj)
			{
				this._rtqueue.Clear();
				if (RpcConnection.CLEAR_ON_SHUTDOWN)
				{
					this._rtqueue.Enqueue(new PresenceCommand
					{
						PID = this.processID,
						Presence = null
					});
				}
				this._rtqueue.Enqueue(new CloseCommand());
			}
			this.queueUpdatedEvent.Set();
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x000AFD78 File Offset: 0x000ADF78
		public void Close()
		{
			if (this.thread == null)
			{
				this.Logger.Error("Cannot close as it is not available!", Array.Empty<object>());
				return;
			}
			if (this.aborting)
			{
				this.Logger.Error("Cannot abort as it has already been aborted", Array.Empty<object>());
				return;
			}
			if (this.ShutdownOnly)
			{
				this.Shutdown();
				return;
			}
			this.Logger.Trace("Updating Abort State...", Array.Empty<object>());
			this.aborting = true;
			this.queueUpdatedEvent.Set();
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000AFDFC File Offset: 0x000ADFFC
		public void Dispose()
		{
			this.ShutdownOnly = false;
			this.Close();
		}

		// Token: 0x04000718 RID: 1816
		public static readonly int VERSION = 1;

		// Token: 0x04000719 RID: 1817
		public static readonly int POLL_RATE = 1000;

		// Token: 0x0400071A RID: 1818
		private static readonly bool CLEAR_ON_SHUTDOWN = true;

		// Token: 0x0400071B RID: 1819
		private static readonly bool LOCK_STEP = false;

		// Token: 0x0400071C RID: 1820
		private ILogger _logger;

		// Token: 0x0400071E RID: 1822
		private RpcState _state;

		// Token: 0x0400071F RID: 1823
		private readonly object l_states = new object();

		// Token: 0x04000720 RID: 1824
		private Configuration _configuration;

		// Token: 0x04000721 RID: 1825
		private readonly object l_config = new object();

		// Token: 0x04000722 RID: 1826
		private volatile bool aborting;

		// Token: 0x04000723 RID: 1827
		private volatile bool shutdown;

		// Token: 0x04000725 RID: 1829
		private readonly string applicationID;

		// Token: 0x04000726 RID: 1830
		private readonly int processID;

		// Token: 0x04000727 RID: 1831
		private long nonce;

		// Token: 0x04000728 RID: 1832
		private Thread thread;

		// Token: 0x04000729 RID: 1833
		private readonly INamedPipeClient namedPipe;

		// Token: 0x0400072A RID: 1834
		private readonly int targetPipe;

		// Token: 0x0400072B RID: 1835
		private readonly object l_rtqueue = new object();

		// Token: 0x0400072C RID: 1836
		private readonly uint _maxRtQueueSize;

		// Token: 0x0400072D RID: 1837
		private readonly Queue<ICommand> _rtqueue;

		// Token: 0x0400072E RID: 1838
		private readonly object l_rxqueue = new object();

		// Token: 0x0400072F RID: 1839
		private readonly uint _maxRxQueueSize;

		// Token: 0x04000730 RID: 1840
		private readonly Queue<IMessage> _rxqueue;

		// Token: 0x04000731 RID: 1841
		private readonly AutoResetEvent queueUpdatedEvent = new AutoResetEvent(false);

		// Token: 0x04000732 RID: 1842
		private readonly BackoffDelay delay;
	}
}
