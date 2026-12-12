using System;
using GorillaTagScripts;
using SeralythReborn.Menu;

namespace SeralythReborn.Utilities
{
	// Token: 0x02000034 RID: 52
	public class ManagerRegistry
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000F40E File Offset: 0x0000D60E
		public static BuilderTable BuilderTable
		{
			get
			{
				return ManagerRegistry.GetBuilderTable();
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000F415 File Offset: 0x0000D615
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x0000F43D File Offset: 0x0000D63D
		public static LightningManager LightningManager
		{
			get
			{
				if (ManagerRegistry._lightningManager == null)
				{
					ManagerRegistry._lightningManager = Main.GetObject("Environment Objects/05Maze_PersistentObjects/2025_Halloween1_PersistentObjects/LightningManager").GetComponent<LightningManager>();
				}
				return ManagerRegistry._lightningManager;
			}
			set
			{
				ManagerRegistry._lightningManager = value;
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000F448 File Offset: 0x0000D648
		private static BuilderTable GetBuilderTable()
		{
			BuilderTable result;
			BuilderTable.TryGetBuilderTableForZone(VRRig.LocalRig.zoneEntity.currentZone, out result);
			return result;
		}

		// Token: 0x040000F1 RID: 241
		private static LightningManager _lightningManager;

		// Token: 0x0200015A RID: 346
		public class GhostReactor
		{
			// Token: 0x1700014E RID: 334
			// (get) Token: 0x06000F63 RID: 3939 RVA: 0x000B8660 File Offset: 0x000B6860
			public static GhostReactorManager GhostReactorManager
			{
				get
				{
					return global::GhostReactor.instance.grManager;
				}
			}

			// Token: 0x1700014F RID: 335
			// (get) Token: 0x06000F64 RID: 3940 RVA: 0x000B866C File Offset: 0x000B686C
			public static GameEntityManager GameEntityManager
			{
				get
				{
					return GameEntityManager.GetManagerForZone(global::GhostReactor.instance.zone);
				}
			}
		}

		// Token: 0x0200015B RID: 347
		public class SuperInfection
		{
			// Token: 0x17000150 RID: 336
			// (get) Token: 0x06000F66 RID: 3942 RVA: 0x000B8685 File Offset: 0x000B6885
			public static SuperInfectionManager SuperInfectionManager
			{
				get
				{
					return SuperInfectionManager.activeSuperInfectionManager;
				}
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x06000F67 RID: 3943 RVA: 0x000B868C File Offset: 0x000B688C
			public static global::SuperInfection ZoneSuperInfection
			{
				get
				{
					return ManagerRegistry.SuperInfection.SuperInfectionManager.zoneSuperInfection;
				}
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x06000F68 RID: 3944 RVA: 0x000B8698 File Offset: 0x000B6898
			public static GameEntityManager GameEntityManager
			{
				get
				{
					return ManagerRegistry.SuperInfection.SuperInfectionManager.gameEntityManager;
				}
			}
		}

		// Token: 0x0200015C RID: 348
		public class CustomMaps
		{
			// Token: 0x17000153 RID: 339
			// (get) Token: 0x06000F6A RID: 3946 RVA: 0x000B86AC File Offset: 0x000B68AC
			public static CustomMapsGameManager CustomMapsGameManager
			{
				get
				{
					return CustomMapsGameManager.instance;
				}
			}

			// Token: 0x17000154 RID: 340
			// (get) Token: 0x06000F6B RID: 3947 RVA: 0x000B86B3 File Offset: 0x000B68B3
			public static GameEntityManager GameEntityManager
			{
				get
				{
					return ManagerRegistry.CustomMaps.CustomMapsGameManager.gameEntityManager;
				}
			}
		}
	}
}
