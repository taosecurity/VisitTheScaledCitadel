#:package Mutagen.Bethesda.Starfield@0.54.4
// Read-only (0.0.8 planning, 2026-12-06): how the five Scaled Citadel levels connect.
//   dotnet run inspect-levels.cs -- <Starfield Data folder> > levels.txt
// For each level cell: every load door (its teleport destination door, that door's cell, its base, enable parent,
// layer, initially-disabled flag, lock), and every load-elevator part (base, script names and properties, linked refs).
// Writes nothing.
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Starfield;

var data = args[0];
var sf = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(data, "Starfield.esm"), StarfieldRelease.Starfield);
var ss = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(data, "ShatteredSpace.esm"), StarfieldRelease.Starfield,
    new BinaryReadParameters { MasterFlagsLookup = new LoadOrder<IModMasterStyledGetter>(new List<IModMasterStyledGetter> { sf }) });
var cache = new List<IStarfieldModGetter> { sf, ss }.ToImmutableLinkCache();
string Ed(FormKey fk) => fk.IsNull ? "-" : cache.TryResolve<IStarfieldMajorRecordGetter>(fk, out var r) ? r.EditorID ?? $"[{fk.ID:X6}]" : $"?{fk}";
string TypeOf(FormKey fk) => cache.TryResolve<IStarfieldMajorRecordGetter>(fk, out var r) ? r.GetType().Name.Replace("BinaryOverlay", "") : "?";

uint[] ids = { 0x0008CF, 0x018D9F, 0x014C9C, 0x00FFC9, 0x005339 };
var cells = ss.Cells.SelectMany(b => b.SubBlocks).SelectMany(s => s.Cells).ToList();
// Where every ref lives, for the whole plugin's interiors (so a destination in another cell is named).
var refCell = new Dictionary<FormKey, string>();
foreach (var c in cells)
    foreach (var r in c.Persistent.Concat(c.Temporary)) refCell[r.FormKey] = c.EditorID ?? c.FormKey.ToString();

foreach (var id in ids)
{
    var cell = cells.Single(c => c.FormKey.ID == id);
    var refs = cell.Persistent.Concat(cell.Temporary).OfType<IPlacedObjectGetter>().ToList();
    Console.WriteLine($"\n===== {cell.EditorID} {cell.FormKey} \"{cell.Name?.String}\" location {Ed(cell.Location.FormKey)}");
    var dests = new Dictionary<string, int>();
    foreach (var o in refs.Where(o => o.TeleportDestination != null))
    {
        var t = o.TeleportDestination!;
        var dc = refCell.GetValueOrDefault(t.Door.FormKey, "?exterior/other");
        dests[dc] = dests.GetValueOrDefault(dc) + 1;
        var flags = ((o.MajorRecordFlagsRaw & 0x800) != 0 ? " DISABLED" : "") + ((o.MajorRecordFlagsRaw & 0x400) != 0 ? " persistent" : "");
        Console.WriteLine($"  DOOR {o.FormKey.ID:X6} {o.EditorID ?? "-"} base {Ed(o.Base.FormKey)} at ({o.Position.X:F1},{o.Position.Y:F1},{o.Position.Z:F1}){flags}" +
            $" -> {t.Door.FormKey.ID:X6} in {dc}; parent {(o.EnableParent is { } ep ? Ed(ep.Reference.FormKey) + ((ep.Flags & EnableParent.Flag.SetEnableStateToOppositeOfParent) != 0 ? "(opposite)" : "") : "-")}" +
            $"; layer {(o.Layer.IsNull ? "-" : Ed(o.Layer.FormKey))}; lock {o.Lock?.Level.ToString() ?? "-"}");
    }
    Console.WriteLine("  destinations: " + string.Join(", ", dests.Select(d => $"{d.Key} x{d.Value}")));
    foreach (var o in refs.Where(o => Ed(o.Base.FormKey).Contains("Elevator", StringComparison.OrdinalIgnoreCase)
                                       || o.LinkedReferences.Any(l => Ed(l.KeywordOrReference.FormKey).Contains("Elevator", StringComparison.OrdinalIgnoreCase))))
    {
        Console.WriteLine($"  ELEV {o.FormKey.ID:X6} {o.EditorID ?? "-"} base {Ed(o.Base.FormKey)} ({TypeOf(o.Base.FormKey)}) at ({o.Position.X:F1},{o.Position.Y:F1},{o.Position.Z:F1})" +
            $"{((o.MajorRecordFlagsRaw & 0x800) != 0 ? " DISABLED" : "")} parent {(o.EnableParent is { } ep ? Ed(ep.Reference.FormKey) : "-")} layer {(o.Layer.IsNull ? "-" : Ed(o.Layer.FormKey))}");
        foreach (var l in o.LinkedReferences)
            Console.WriteLine($"      link {Ed(l.KeywordOrReference.FormKey)} -> {l.Reference.FormKey.ID:X6} {Ed(l.Reference.FormKey)} in {refCell.GetValueOrDefault(l.Reference.FormKey, "?")}");
        var scripts = o.VirtualMachineAdapter?.Scripts ?? (cache.TryResolve<IActivatorGetter>(o.Base.FormKey, out var ab) ? ab.VirtualMachineAdapter?.Scripts : null);
        if (scripts != null)
            foreach (var s in scripts)
            {
                Console.WriteLine($"      script {s.Name}{(o.VirtualMachineAdapter != null ? " (on ref)" : " (on base)")}");
                foreach (var p in s.Properties)
                    Console.WriteLine($"        {p.Name} = " + p switch
                    {
                        IScriptObjectPropertyGetter op => $"{op.Object.FormKey.ID:X6} {Ed(op.Object.FormKey)} {TypeOf(op.Object.FormKey)} in {refCell.GetValueOrDefault(op.Object.FormKey, "-")}",
                        IScriptIntPropertyGetter ip => ip.Data.ToString(),
                        IScriptFloatPropertyGetter fp => fp.Data.ToString(),
                        IScriptBoolPropertyGetter bp => bp.Data.ToString(),
                        IScriptStringPropertyGetter sp => sp.Data,
                        _ => p.GetType().Name,
                    });
            }
    }
}
return 0;
