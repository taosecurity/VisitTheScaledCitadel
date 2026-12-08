#:package Mutagen.Bethesda.Starfield@0.54.4
// Retired (2026-11-27): use the pinned PMT release instead, `sf-mod-check cell <cell> (0.27.0)` (tools\pmt\pins.json). Kept for its recorded results only.
// Read-only: describe one Shattered Space interior cell, to plan what a peaceful copy keeps and drops.
//   dotnet run inspect-cell.cs -- <Starfield Data folder> <cell FormID in ShatteredSpace.esm, e.g. 0008CF> > report.txt
// Prints: cell fields, placed refs by kind and base type, initially disabled refs, enable parents (with counts),
// layers, scripted refs, location ref types and linked-ref keywords. Writes nothing.
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Starfield;

var data = args[0];
var cellKey = FormKey.Factory($"{args[1]}:ShatteredSpace.esm");
var sf = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(data, "Starfield.esm"), StarfieldRelease.Starfield);
var ss = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(data, "ShatteredSpace.esm"), StarfieldRelease.Starfield,
    new BinaryReadParameters { MasterFlagsLookup = new LoadOrder<IModMasterStyledGetter>(new List<IModMasterStyledGetter> { sf }) });
var cache = new List<IStarfieldModGetter> { sf, ss }.ToImmutableLinkCache();

ICellGetter? cell = null;
foreach (var blk in ss.Cells) foreach (var sb in blk.SubBlocks) foreach (var c in sb.Cells) if (c.FormKey == cellKey) cell = c;
if (cell == null) { Console.Error.WriteLine($"cell {cellKey} not found in ShatteredSpace.esm"); return 1; }

string Ed(FormKey fk)
{
    if (fk.IsNull) return "-";
    return cache.TryResolve(fk, out var r) ? $"{r.EditorID ?? "(no edid)"}[{fk.ID:X6}]" : $"?[{fk}]";
}
string TypeOf(FormKey fk) => cache.TryResolve(fk, out var r) ? r.GetType().Name.Replace("BinaryOverlay", "") : "?";
void Top(string title, Dictionary<string, int> d, int n = 60)
{
    Console.WriteLine($"\n## {title} ({d.Count} distinct, {d.Values.Sum()} total)");
    foreach (var (k, v) in d.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(n)) Console.WriteLine($"  {v,6}  {k}");
}
void Inc(Dictionary<string, int> d, string k) => d[k] = d.GetValueOrDefault(k) + 1;

Console.WriteLine($"# CELL {cell.EditorID} [{cell.FormKey}]  name='{cell.Name?.String}'");
Console.WriteLine($"persistent={cell.Persistent.Count} temporary={cell.Temporary.Count} navmeshes={cell.NavigationMeshes.Count}");
Console.WriteLine($"flags={cell.Flags} lightingTemplate={Ed(cell.LightingTemplate.FormKey)} imageSpace={Ed(cell.ImageSpace.FormKey)}");
Console.WriteLine($"acoustic={Ed(cell.AcousticSpace.FormKey)} music={Ed(cell.Music.FormKey)} location={Ed(cell.Location.FormKey)}");

var kinds = new Dictionary<string, int>(); var baseTypes = new Dictionary<string, int>();
var disabledBase = new Dictionary<string, int>(); var epar = new Dictionary<string, int>(); var layers = new Dictionary<string, int>();
var scripted = new Dictionary<string, int>(); var lrt = new Dictionary<string, int>(); var linkKw = new Dictionary<string, int>();
var npcBases = new Dictionary<string, int>(); var parentKeys = new Dictionary<FormKey, int>();
var parentLayer = new Dictionary<string, int>(); var noParentLayer = new Dictionary<string, int>();
var refsById = cell.Persistent.Concat(cell.Temporary).ToDictionary(r => r.FormKey, r => r);
int persistent = 0;
foreach (var r in cell.Persistent.Concat(cell.Temporary))
{
    var kind = r.GetType().Name.Replace("BinaryOverlay", "");
    Inc(kinds, kind);
    if (cell.Persistent.Contains(r)) persistent++;
    bool disabled = (r.MajorRecordFlagsRaw & 0x800) != 0;
    switch (r)
    {
        case IPlacedObjectGetter o:
            var bt = TypeOf(o.Base.FormKey); Inc(baseTypes, bt);
            if (disabled) Inc(disabledBase, $"{bt} {Ed(o.Base.FormKey)}");
            if (o.EnableParent is { } ep)
            {
                parentKeys[ep.Reference.FormKey] = parentKeys.GetValueOrDefault(ep.Reference.FormKey) + 1;
                Inc(parentLayer, $"{refsById[ep.Reference.FormKey].EditorID}  opp={ep.Flags}  {(o.Layer.IsNull ? "-" : Ed(o.Layer.FormKey))}  {bt}");
            }
            else Inc(noParentLayer, $"{(o.Layer.IsNull ? "-" : Ed(o.Layer.FormKey))}  {bt}");
            if (o.Layer.FormKey is var lk && !lk.IsNull) Inc(layers, Ed(lk));
            if (o.VirtualMachineAdapter is { } v) foreach (var s in v.Scripts) Inc(scripted, $"{s.Name}  on {bt}");
            if (o.LocationRefTypes != null) foreach (var t in o.LocationRefTypes) Inc(lrt, Ed(t.FormKey));
            foreach (var l in o.LinkedReferences) Inc(linkKw, Ed(l.KeywordOrReference.FormKey));
            break;
        case IPlacedNpcGetter n:
            Inc(npcBases, Ed(n.Base.FormKey));
            if (n.EnableParent is { } ep2) parentKeys[ep2.Reference.FormKey] = parentKeys.GetValueOrDefault(ep2.Reference.FormKey) + 1;
            break;
    }
}
Console.WriteLine($"persistent refs counted: {persistent}");
Top("Placed kinds", kinds);
Top("Base types of placed objects", baseTypes);
Top("Initially disabled placed objects, by base", disabledBase, 80);
foreach (var (pk, n) in parentKeys) {
    string desc;
    if (refsById.TryGetValue(pk, out var pr)) {
        var pb = pr is IPlacedObjectGetter po ? Ed(po.Base.FormKey) : pr.GetType().Name;
        desc = $"{pr.EditorID ?? "(no edid)"}[{pk.ID:X6}] base={pb} parentDisabled={(pr.MajorRecordFlagsRaw & 0x800) != 0} (in this cell)";
    } else desc = $"{Ed(pk)} (outside this cell)";
    Inc(epar, desc); epar[desc] = n;
}
Top("Enable parents (children count)", epar, 150);
Top("Layers", layers, 150);
Top("Scripts on placed objects", scripted, 100);
Top("Location ref types", lrt, 150);
Top("Linked-ref keywords", linkKw, 80);
Top("Placed NPC bases", npcBases, 40);
Top("Enable parent x opposite flag x layer x base type", parentLayer, 400);
Top("No enable parent: layer x base type", noParentLayer, 400);
Console.WriteLine("\n## Cell precombine / misc fields");
foreach (var p in cell.GetType().GetProperties())
{
    if (p.Name is "Persistent" or "Temporary" or "NavigationMeshes") continue;
    object? v; try { v = p.GetValue(cell); } catch { continue; }
    if (v == null) continue;
    var s = v is System.Collections.IEnumerable e and not string ? $"[{e.Cast<object>().Count()} items]" : v.ToString();
    if (s is { Length: > 0 } && s.Length < 200) Console.WriteLine($"  {p.Name} = {s}");
}
return 0;
