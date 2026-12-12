using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeralythReborn.Managers;

namespace SeralythReborn.Patches
{
	// Token: 0x02000037 RID: 55
	public class PatchHandler
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000F768 File Offset: 0x0000D968
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000F76F File Offset: 0x0000D96F
		public static bool IsPatched { get; internal set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000F777 File Offset: 0x0000D977
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000F77E File Offset: 0x0000D97E
		public static int PatchErrors { get; internal set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000F786 File Offset: 0x0000D986
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000F78D File Offset: 0x0000D98D
		public static bool CriticalPatchFailed { get; internal set; }

		// Token: 0x060001C1 RID: 449 RVA: 0x0000F798 File Offset: 0x0000D998
		public static void PatchAll(bool awake = false)
		{
			if (PatchHandler.IsPatched && !awake)
			{
				return;
			}
			if (PatchHandler.instance == null)
			{
				PatchHandler.instance = new Harmony("org.seralythreborn.gorillatag.seralythreborn");
			}
			Type[] array;
			try
			{
				array = Assembly.GetExecutingAssembly().GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				array = Enumerable.ToArray<Type>(Enumerable.Where<Type>(ex.Types, (Type t) => t != null));
			}
			IEnumerable<Type> enumerable = array;
			Func<Type, bool> <>9__1;
			Func<Type, bool> func;
			if ((func = <>9__1) == null)
			{
				func = (<>9__1 = ((Type t) => t != null && t.IsClass && t.GetCustomAttribute<HarmonyPatch>() != null && t.GetCustomAttribute<PatchHandler.PatchOnAwake>() != null == awake));
			}
			foreach (Type type in Enumerable.Where<Type>(enumerable, func))
			{
				try
				{
					List<MethodInfo> list = PatchHandler.instance.CreateClassProcessor(type).Patch();
					if (type.GetCustomAttribute<PatchHandler.SecurityPatch>() != null && list != null)
					{
						object obj = PatchHandler.protectedLock;
						lock (obj)
						{
							HashSet<MethodBase> hashSet;
							if (!PatchHandler.PatchClassOriginals.TryGetValue(type, out hashSet))
							{
								hashSet = new HashSet<MethodBase>();
								PatchHandler.PatchClassOriginals[type] = hashSet;
							}
							foreach (MethodInfo methodInfo in list)
							{
								if (!(methodInfo == null))
								{
									PatchHandler.ProtectedMethods.Add(methodInfo);
									hashSet.Add(methodInfo);
								}
							}
						}
					}
				}
				catch (Exception arg)
				{
					PatchHandler.PatchErrors++;
					if (type.GetCustomAttribute<PatchHandler.SecurityPatch>() != null)
					{
						PatchHandler.CriticalPatchFailed = true;
					}
					LogManager.LogError(string.Format("Failed to patch {0}: {1}", type.FullName, arg));
				}
			}
			LogManager.Log(string.Format("Patched with {0} errors", PatchHandler.PatchErrors));
			if (!awake)
			{
				PatchHandler.IsPatched = true;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000F9FC File Offset: 0x0000DBFC
		public static void UnpatchAll()
		{
			if (PatchHandler.instance == null || !PatchHandler.IsPatched)
			{
				return;
			}
			Type[] array = Enumerable.ToArray<Type>(Enumerable.Where<Type>(PatchHandler.GetTypes(), (Type t) => ((t != null) ? t.GetCustomAttribute<PatchHandler.SecurityPatch>() : null) != null));
			PatchHandler.instance.UnpatchSelf();
			PatchHandler.IsPatched = false;
			if (array.Length != 0)
			{
				Harmony harmony = new Harmony("org.seralythreborn.gorillatag.seralythreborn");
				foreach (Type type in array)
				{
					try
					{
						harmony.CreateClassProcessor(type).Patch();
					}
					catch (Exception arg)
					{
						LogManager.LogError(string.Format("Failed to restore security patch {0} after UnpatchAll: {1}", type.FullName, arg));
						PatchHandler.CriticalPatchFailed = true;
					}
				}
				PatchHandler.instance = harmony;
				PatchHandler.IsPatched = true;
				return;
			}
			PatchHandler.instance = null;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000FAD0 File Offset: 0x0000DCD0
		internal static void ApplyPatch(Type targetClass, string methodName, MethodInfo prefix = null, MethodInfo postfix = null, Type[] parameterTypes = null)
		{
			if (targetClass == null)
			{
				throw new ArgumentNullException("targetClass");
			}
			if (string.IsNullOrWhiteSpace(methodName))
			{
				throw new ArgumentException("Method name cannot be null or empty.", "methodName");
			}
			if (PatchHandler.instance == null)
			{
				PatchHandler.instance = new Harmony("org.seralythreborn.gorillatag.seralythreborn");
			}
			MethodInfo methodInfo = (parameterTypes == null) ? targetClass.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) : targetClass.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, parameterTypes, null);
			if (methodInfo == null)
			{
				throw new Exception("Method '" + methodName + "' not found on " + targetClass.FullName);
			}
			MethodInfo original = methodInfo;
			PatchHandler.instance.Patch(original, (prefix != null) ? new HarmonyMethod(prefix) : null, (postfix != null) ? new HarmonyMethod(postfix) : null, null, null, null);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000FB90 File Offset: 0x0000DD90
		internal static void RemovePatch(Type targetClass, string methodName, Type[] parameterTypes = null)
		{
			if (PatchHandler.instance == null)
			{
				return;
			}
			if (targetClass == null)
			{
				throw new ArgumentNullException("targetClass");
			}
			if (string.IsNullOrWhiteSpace(methodName))
			{
				throw new ArgumentException("Method name cannot be null or empty.", "methodName");
			}
			MethodInfo methodInfo = (parameterTypes == null) ? targetClass.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) : targetClass.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, parameterTypes, null);
			if (methodInfo == null)
			{
				throw new Exception("Method '" + methodName + "' not found on " + targetClass.FullName);
			}
			MethodInfo methodInfo2 = methodInfo;
			object obj = PatchHandler.protectedLock;
			lock (obj)
			{
				if (PatchHandler.ProtectedMethods.Contains(methodInfo2))
				{
					LogManager.LogError("Refused to remove protected patch: " + targetClass.FullName + "." + methodName);
					return;
				}
			}
			PatchHandler.instance.Unpatch(methodInfo2, HarmonyPatchType.All, PatchHandler.instance.Id);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000FC78 File Offset: 0x0000DE78
		private static Type[] GetTypes()
		{
			Type[] result;
			try
			{
				result = Assembly.GetExecutingAssembly().GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				result = Enumerable.ToArray<Type>(Enumerable.Where<Type>(ex.Types, (Type t) => t != null));
			}
			return result;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000FCD4 File Offset: 0x0000DED4
		public static void PatchIntegrityCheck()
		{
			if (PatchHandler.instance == null)
			{
				return;
			}
			object obj = PatchHandler.protectedLock;
			List<MethodBase> list;
			lock (obj)
			{
				list = Enumerable.ToList<MethodBase>(PatchHandler.ProtectedMethods);
			}
			Dictionary<MethodBase, Patches> infoCache = new Dictionary<MethodBase, Patches>(list.Count);
			new HashSet<Type>();
			foreach (MethodBase methodBase in list)
			{
				Patches patchInfo = Harmony.GetPatchInfo(methodBase);
				infoCache[methodBase] = patchInfo;
				if (patchInfo == null)
				{
					PatchHandler.CriticalPatchFailed = true;
				}
				else
				{
					bool flag2;
					if (!PatchHandler.ContainsOwner(patchInfo.Prefixes, PatchHandler.instance.Id) && !PatchHandler.ContainsOwner(patchInfo.Postfixes, PatchHandler.instance.Id) && !PatchHandler.ContainsOwner(patchInfo.Transpilers, PatchHandler.instance.Id) && !PatchHandler.ContainsOwner(patchInfo.Finalizers, PatchHandler.instance.Id))
					{
						PatchHandler.RemoveForeignOwners(methodBase, patchInfo);
						flag2 = false;
					}
					else
					{
						flag2 = true;
					}
					if (!flag2)
					{
						PatchHandler.CriticalPatchFailed = true;
					}
				}
			}
			using (IEnumerator<Type> enumerator2 = Enumerable.Where<Type>(PatchHandler.GetTypes(), (Type t) => ((t != null) ? t.GetCustomAttribute<PatchHandler.SecurityPatch>() : null) != null).GetEnumerator())
			{
				Func<MethodBase, bool> <>9__2;
				while (enumerator2.MoveNext())
				{
					Type type = enumerator2.Current;
					IEnumerable<MethodBase> enumerable = Enumerable.Where<MethodBase>(list, (MethodBase m) => PatchHandler.ProtectedMethodBelongsToPatchClass(type, m));
					Func<MethodBase, bool> func;
					if ((func = <>9__2) == null)
					{
						func = (<>9__2 = delegate(MethodBase m)
						{
							Patches patches;
							return !infoCache.TryGetValue(m, out patches) || patches == null || (!PatchHandler.ContainsOwner(patches.Prefixes, PatchHandler.instance.Id) && !PatchHandler.ContainsOwner(patches.Postfixes, PatchHandler.instance.Id) && !PatchHandler.ContainsOwner(patches.Transpilers, PatchHandler.instance.Id) && !PatchHandler.ContainsOwner(patches.Finalizers, PatchHandler.instance.Id));
						});
					}
					if (Enumerable.Any<MethodBase>(enumerable, func))
					{
						PatchHandler.ReapplySecurityPatch(type);
					}
				}
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		private static void ReapplySecurityPatch(Type type)
		{
			try
			{
				List<MethodInfo> list = PatchHandler.instance.CreateClassProcessor(type).Patch();
				if (list != null)
				{
					object obj = PatchHandler.protectedLock;
					lock (obj)
					{
						HashSet<MethodBase> hashSet;
						if (!PatchHandler.PatchClassOriginals.TryGetValue(type, out hashSet))
						{
							hashSet = new HashSet<MethodBase>();
							PatchHandler.PatchClassOriginals[type] = hashSet;
						}
						foreach (MethodInfo methodInfo in list)
						{
							if (!(methodInfo == null))
							{
								PatchHandler.ProtectedMethods.Add(methodInfo);
								hashSet.Add(methodInfo);
							}
						}
					}
				}
			}
			catch (Exception arg)
			{
				LogManager.LogError(string.Format("Failed to reapply security patch on {0}: {1}", type.FullName, arg));
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000FFC4 File Offset: 0x0000E1C4
		private static bool ContainsOwner(IEnumerable<Patch> patches, string ownerId)
		{
			using (IEnumerator<Patch> enumerator = patches.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.owner == ownerId)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00010018 File Offset: 0x0000E218
		private static void RemoveForeignOwners(MethodBase method, Patches info)
		{
			HashSet<string> hashSet = new HashSet<string>();
			PatchHandler.CollectOwners(info.Prefixes, PatchHandler.instance.Id, hashSet);
			PatchHandler.CollectOwners(info.Postfixes, PatchHandler.instance.Id, hashSet);
			PatchHandler.CollectOwners(info.Transpilers, PatchHandler.instance.Id, hashSet);
			PatchHandler.CollectOwners(info.Finalizers, PatchHandler.instance.Id, hashSet);
			foreach (string harmonyID in hashSet)
			{
				try
				{
					PatchHandler.instance.Unpatch(method, HarmonyPatchType.All, harmonyID);
				}
				catch (Exception arg)
				{
					LogManager.LogError(string.Format("Failed to remove patch from {0}: {1}", method.Name, arg));
				}
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000100F4 File Offset: 0x0000E2F4
		private static void CollectOwners(IEnumerable<Patch> patches, string excludeId, HashSet<string> into)
		{
			foreach (Patch patch in patches)
			{
				if (!string.IsNullOrEmpty(patch.owner) && patch.owner != excludeId)
				{
					into.Add(patch.owner);
				}
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00010160 File Offset: 0x0000E360
		private static bool ProtectedMethodBelongsToPatchClass(Type patchClass, MethodBase original)
		{
			object obj = PatchHandler.protectedLock;
			bool result;
			lock (obj)
			{
				HashSet<MethodBase> hashSet;
				result = (PatchHandler.PatchClassOriginals.TryGetValue(patchClass, out hashSet) && hashSet.Contains(original));
			}
			return result;
		}

		// Token: 0x040000F9 RID: 249
		private static readonly HashSet<MethodBase> ProtectedMethods = new HashSet<MethodBase>();

		// Token: 0x040000FA RID: 250
		private static readonly Dictionary<Type, HashSet<MethodBase>> PatchClassOriginals = new Dictionary<Type, HashSet<MethodBase>>();

		// Token: 0x040000FB RID: 251
		private static readonly object protectedLock = new object();

		// Token: 0x040000FC RID: 252
		internal static Harmony instance;

		// Token: 0x040000FD RID: 253
		public const string InstanceId = "org.seralythreborn.gorillatag.seralythreborn";

		// Token: 0x0200015F RID: 351
		[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
		public class SecurityPatch : Attribute
		{
		}

		// Token: 0x02000160 RID: 352
		[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
		public class PatchOnAwake : Attribute
		{
		}
	}
}
