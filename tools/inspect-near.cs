#:package Mutagen.Bethesda.Starfield@0.54.4
// Retired (2026-11-27): use the pinned PMT release instead, `sf-mod-check cell --near <worldspace> <x> <y> <radius> (0.27.0)` (tools\pmt\pins.json). Kept for its recorded results only.
// Read-only: list placed objects in the Dazra worldspace within a radius of a point, with base, position, rotation,
// bounds and flags (to pick a spot for the hidden door against a real wall).
//   dotnet run inspect-near.cs -- <Starfield Data folder> <x> <y> <radius> [filter text] > report.txt
using System.Globalization;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Starfield;

var data = args[0];
float cx = float.Parse(args[1], CultureInfo.InvariantCulture), cy = float.Parse(args[2], CultureInfo.InvariantCulture);
float radius = float.Parse(args[3], CultureInfo.InvariantCulture);
var filter = args.Length > 4 ? args[4] : "";
var sf = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(data, "Starfield.esm"), StarfieldRelease.Starfield);
var ss = StarfieldMod.CreateFromBinaryOverlay(Path.Combine(data, "ShatteredSpace.esm"), StarfieldRelease.Starfield,
    new BinaryReadParameters { MasterFlagsLookup = new LoadOrder<IModMasterStyledGetter>(new List<IModMasterStyledGetter> { sf }) });
var cache = new List<IStarfieldModGetter> { sf, ss }.ToImmutableLinkCache();
var ws = ss.Worldspaces.Single(w => w.EditorID == "SFBGS001DazraWorld");
var cells = new List<(string, ICellGetter)>();
if (ws.TopCell is { } top) cells.Add(("persistent", top));
foreach (var blk in ws.SubCells) foreach (var sb in blk.Items) foreach (var c in sb.Items) cells.Add((c.EditorID ?? $"{c.FormKey.ID:X6}", c));
var rows = new List<(float d, string line)>();
foreach (var (name, c) in cells)
    foreach (var r in c.Persistent.Concat(c.Temporary))
    {
        if (r is not IPlacedObjectGetter o) continue;
        var p = o.Position;
        var d = MathF.Sqrt((p.X - cx) * (p.X - cx) + (p.Y - cy) * (p.Y - cy));
        if (d > radius) continue;
        var b = cache.TryResolve<IStarfieldMajorRecordGetter>(o.Base.FormKey, out var br) ? br : null;
        var be = b?.EditorID ?? "?";
        if (filter != "" && !be.Contains(filter, StringComparison.OrdinalIgnoreCase)) continue;
        var bounds = b is IObjectBoundedGetter ob && ob.ObjectBounds is { } bb ? $"bounds {bb.First} .. {bb.Second}" : "";
        var flags = (o.MajorRecordFlagsRaw & 0x800) != 0 ? " DISABLED" : "";
        var ep = o.EnableParent is { } e ? $" parent {e.Reference.FormKey.ID:X6}" : "";
        rows.Add((d, $"{d,6:F1}  {o.FormKey.ID:X6} {name,-22} {b?.GetType().Name.Replace("BinaryOverlay", ""),-14} {be,-55} pos {p.X:F1},{p.Y:F1},{p.Z:F1} rotZ {o.Rotation.Z:F3} scale {o.Scale ?? 1:F2} {bounds}{flags}{ep}"));
    }
foreach (var (_, line) in rows.OrderBy(x => x.d)) Console.WriteLine(line);
Console.Error.WriteLine($"{rows.Count} refs within {radius} of {cx},{cy}");
return 0;
