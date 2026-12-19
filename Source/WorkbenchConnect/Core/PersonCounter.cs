using System;
using System.Reflection;
using RimWorld;
using Verse;

namespace WorkbenchConnect.Core;

/// <summary>Everybody Gets One stores the people filter separately, keyed by the bill instance.</summary>
internal static class PersonCounter
{
    private static readonly Type? extensions = GenTypes.GetTypeInAnyAssembly("Everybody_Gets_One.MapCompExtensions");
    private static readonly MethodInfo? get = extensions?.GetMethod("GetPersonCounter", [typeof(Bill_Production)]);
    private static readonly MethodInfo? clone = get?.ReturnType.GetMethod("CloneForUseSingle", [typeof(Map), typeof(string)]);
    private static readonly MethodInfo? set = get == null ? null :
        extensions?.GetMethod("SetPersonCounter", [typeof(Bill_Production), get.ReturnType]);

    public static bool Available => get != null && clone != null && set != null;

    public static bool Copy(Bill from, Bill to)
    {
        if (!Available || from is not Bill_Production source || to is not Bill_Production target
            || source.repeatMode?.defName != "TD_XPerPerson" || target.repeatMode != source.repeatMode
            || source.billStack == null || target.billStack == null)
            return false;

        try
        {
            // A null map preserves a custom map selection when copying on the same map.
            var filter = get!.Invoke(null, [source]);
            var copy = clone!.Invoke(filter, [source.Map == target.Map ? null : target.Map, null]);
            set!.Invoke(null, [target, copy]);
            return true;
        }
        catch (TargetInvocationException e)
        {
            // An optional mod must not interrupt adding the rest of a row.
            Log.WarningOnce($"[WorkbenchConnect] Could not copy the people filter: {e.InnerException}", 7128521);
            return false;
        }
    }
}
