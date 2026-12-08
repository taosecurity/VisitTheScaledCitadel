#:package Mutagen.Bethesda.Starfield@0.54.4
// Read-only: list persistent references in the Dazra worldspace (candidates to anchor the hidden door to), with
// position, base and teleport target for doors.
//   dotnet run inspect-dazra.cs -- <Starfield Data folder> > report.txt
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Starfield;

var data = args[0];
var sf = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(data, "Starfield.esm"), StarfieldRelease.Starfield);
var ss = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(data, "ShatteredSpace.esm"), StarfieldRelease.Starfield,
    new BinaryReadParameters { MasterFlagsLookup = new LoadOrder<IModMasterStyledGetter>(new List<IModMasterStyledGetter> { sf }) });
var cache = new List<IStarfieldModGetter> { sf, ss }.ToImmutableLinkCache();
string Ed(FormKey fk) => fk.IsNull ? "-" : cache.TryResolve<IStarfieldMajorRecordGetter>(fk, out var r) ? $"{r.EditorID ?? "(none)"}[{fk.ID:X6}]" : $"?[{fk}]";
var interiorName = new Dictionary<FormKey, string>();
foreach (var blk in ss.Cells) foreach (var sb in blk.SubBlocks) foreach (var c in sb.Cells)
    foreach (var r in c.Persistent.Concat(c.Temporary)) interiorName[r.FormKey] = c.EditorID ?? "?";

var ws = ss.Worldspaces.Single(w => w.EditorID == "SFBGS001DazraWorld");
void Dump(string where, ICellGetter c, bool persistentOnly)
{
    foreach (var r in persistentOnly ? c.Persistent : c.Persistent.Concat(c.Temporary))
    {
        if (r is not IPlacedObjectGetter o) continue;
        var p = o.Position; var a = o.Rotation;
        var tele = o.TeleportDestination is { } t ? $" -> {Ed(t.Door.FormKey)} in {interiorName.GetValueOrDefault(t.Door.FormKey, "exterior")}" : "";
        var baseEd = Ed(o.Base.FormKey);
        if (o.EditorID == null && tele == "" && !baseEd.Contains("MapMarker")) continue;
        Console.WriteLine($"{where}\t{o.FormKey.ID:X6}\t{o.EditorID}\t{baseEd}\t{p.X:F0},{p.Y:F0},{p.Z:F0}\trotZ={a.Z:F3}{tele}");
    }
}
if (ws.TopCell is { } top) Dump("persistent", top, true);
foreach (var blk in ws.SubCells) foreach (var sb in blk.Items) foreach (var c in sb.Items)
    if (c.EditorID is { } e && (e.StartsWith("DazraCity") || e.StartsWith("DazraTheKeep") || e.StartsWith("SFBGS001LC06Ext"))) Dump(e, c, false);
return 0;
