// Builds VisitTheScaledCitadel.esm with Mutagen (no Creation Kit), on BuildKit (nuget.org).
//   dotnet run -c Release -- <Starfield Data folder> <output folder> <version> <copy report file> [--release]
//
// What it makes (no vanilla record is edited; masters Starfield.esm and ShatteredSpace.esm):
//   0x800 QUST BejVSC_Quest            start-game controller, VSC:ControllerScript; alias 0 Player (VSC:PlayerAliasScript)
//   0x801 QUST BejVSC_PassageQuest     "The Hidden Passage": objective 10 -> alias 0 HiddenDoor, objective 20, stage 100 ends
//   0x802 BOOK BejVSC_Slate            "Pilgrim's Note" data slate, VSC:SlateScript (reading starts the passage quest)
//   0x803 ACTI BejVSC_HiddenDoor       the door the controller places in Dazra, VSC:PassageDoorScript
//   0x804 ACTI BejVSC_ExitDoor         the way out of the copy, VSC:PassageDoorScript (IsExit)
//   0x805 CELL BejVSC_Citadel01        a peaceful copy of the Main Level (SFBGS001LC06ScaledCitadel01, 0008CF)
//   0x806 LCTN BejVSC_Citadel01Location
//   0x807 REFR BejVSC_EntryMarkerRef   where the player arrives (the vanilla arrival point of the front door)
//   0x808 REFR BejVSC_ExitDoorRef      BejVSC_ExitDoor where the vanilla front load door stands
//   GMOP BejVSC_Option_Debug + GPOG BejVSC_Options (Gameplay Options: Show Debug Messages (PC only), off)
//   MESG BejVSC_Msg_*                  the on-screen messages (Message records, so they show on every platform)
//   0x81D GMOP BejVSC_Option_Gateway   0.0.6 "The Gateway Endures"; 0x81E MESG BejVSC_Msg_Gateway, its pop-up
//   0.0.10 the Citadel Lift: 0x85C MESG BejVSC_Msg_Lift (its menu), 0x85E-0x861 REFR BejVSC_LiftArrival02Ref-05Ref,
//   0x862+ ACTI BejVSC_Lift_* (one per dead door model, VSC:PassageDoorScript IsLift), 0x870+ ACTI BejVSC_Sealed_*
//   0.0.11: one lift menu per level (0x85C BejVSC_Msg_Lift01, 0x880-0x883 Lift02-05), 0x85D BejVSC_LiftArrival01Ref,
//   0x884 BejVSC_Msg_Sealed, 0x885-0x886 elevator floor names (0x888-0x889, the 0.0.11-0.0.12 lift consoles, are gone),
//   0x8A0+ more friendly kinds, 0x8B0+ BejVSC_Worshipper_* (prayer groups); sealed doors are activators now
//   0.0.12: 0x887 MESG BejVSC_Msg_NoteHint; terminal-only doors use the game's ordinary door; the note waits on a
//   wayshrine by the hidden door; no Vortex walls; the Research elevators are Citadel Lift doors
//   0.0.13: 0x88A ACTI BejVSC_Lift_VortexPod (the Reactor Level's lift); one Palace-Pinnacle elevator is the
//   Citadel Lift at both ends; the wayshrine stands by the landing pad; the hidden door backs onto the tank
//   0.0.18: the hidden door stands against a rock outcropping southwest of the city; 0x88D ACTI BejVSC_PodLightsLever
//   (VSC:PodLightsScript) and 0x88E REFR BejVSC_PodLightsLeverRef, 0x892-0x895 REFR BejVSC_PodLights01Ref-04Ref (the
//   pod room and pod hall lights); 0x88F ACTI BejVSC_SoldierPod (VSC:SoldierPodScript), 0x890-0x891 KYWD
//   BejVSC_LinkPodFigure and BejVSC_LinkPodPhantom; the soldier pods' Phantoms are 0x2FF00 up (Reactor resident range)
//   0.0.19: the hidden door is a hatch on the ground (GenHatch_Door01's model); 0x896 (0.0.20: KYWD BejVSC_LinkResident) and
//   0x897 FACT BejVSC_PodAlarmFaction (residents near an opened soldier pod turn on the player until they unload)
//   0.0.20: the hatch lies at the user's second spot among the rocks, 15 cm into the ground; 0x896 is now KYWD
//   BejVSC_LinkResident (every Friendly resident links to BejVSC_FriendlyEnableRef with it) in place of the FLST
//   0.0.17: 0x88C REFR BejVSC_PodHallStepRef (the step at the opening into the Reactor Level's Vortex pod hall)
//   0.0.24: 0x900-0x909 QUST BejVSC_Place_* (the "Visit <place>" activities), 0x910-0x919 REFR BejVSC_PlaceMarker_*Ref,
//   0x920-0x929 MESG BejVSC_Msg_Reached* (shown on arriving)
//   0.0.31: 0x89A REFR BejVSC_LiftArrival05LobbyRef, Pinnacle Park's lift arrival (0x861 BejVSC_LiftArrival05Ref is gone;
//   0.0.29-0.0.30's Pinnacle Vortex device 0x898 and its arrival 0x899 are gone too)
//   0.6.0: 0x930 QUST BejVSC_ReturnQuest ("Return to the Scaled Citadel"), 0x940 ACTI BejVSC_VortexPodProp (the Vortex pod
//   without the game's script), 0xA00+ TERM BejVSC_Term_* (or STAT BejVSC_TermProp_*) and 0xA40+ TMLM BejVSC_TermMenu_*
//   (the copied computers without scripts); refs.lock.json (the moved-reference check). Usage: a fifth argument
//   --release makes that check stop the build.
//   0.6.1: the game's elevators run again as in 0.0.31 (0.6.0 wrongly retired them); only the five Grand Foyer
//   Main Level floors that no manager reaches are left out, with their own parts.
//   0.6.2: 0x931 GPOF BejVSC_Option_FewerResidents, 0x932 MESG BejVSC_Msg_FallenNotice, 0x933-0x934 REFR
//   BejVSC_FriendlyExtraEnableRef / BejVSC_HostileExtraEnableRef (the residents Fewer Residents leaves out).
// 0.0.6: every own EditorID starts with BejVSC_ (house rule 2026-12-05); the FormIDs are unchanged (ids.lock.json).
// 0.0.5: a medium plugin (own records 0x800-0xFFF, locked by ids.lock.json; copies from 0x1000). Copied references
// and navmeshes are numbered CopyFirst + the original's rank among every reference and navmesh of the source level
// (by FormID), so a copy's number depends only on the level, never on the copy filter. The copy filter and its counts
// go to the report.
using BuildKit;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Starfield;
using Noggog;
using Activator = Mutagen.Bethesda.Starfield.Activator;

if (args.Length < 4)
{
    Console.Error.WriteLine("usage: ScaledCitadel.Builder <Starfield Data folder> <output folder> <version> <copy report file> [--release]");
    return 2;
}
var (dataDir, outDir, version, reportPath) = (args[0], args[1], args[2], args[3]);
// 0.6.0: "--release" (a fifth builder argument in sfmod.json, only for a release build) makes the moved-reference check
// stop the build (see "moved references" near the end).
var release = args.Length > 4 && args[4] == "--release";
if (args.Length > 4 && !release) throw new Exception($"unknown builder argument {args[4]} (only --release)");
var projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
if (!File.Exists(Path.Combine(projectDir, "sfmod.json"))) throw new Exception($"project folder not found ({projectDir} has no sfmod.json)");
var scriptDir = Path.Combine(projectDir, "Scripts", "Source");
var report = new List<string>();
void R(string line) { report.Add(line); Console.WriteLine(line); }

using var game = new GameData(dataDir);
var sf = game.Open("Starfield.esm");
var ss = game.Open("ShatteredSpace.esm");
var cache = game.LinkCache;
var mod = Plugin.New("VisitTheScaledCitadel.esm", PluginStyle.Full, "taosecurity",
    $"Visit the Scaled Citadel {version}: a hidden passage in Dazra to a peaceful copy of the Scaled Citadel (all five levels), open until the Citadel is destroyed (or after it, with The Gateway Endures).");
mod.ModHeader.InteriorCellCount = 5;
mod.ModHeader.Stats.NextFormID = 0x810;   // 0x800-0x80F are set by hand below; Mutagen numbers the options from 0x810
var modKey = mod.ModKey;
FormKey FK(uint id) => new(modKey, id);
T Own<T>(T rec, string edid) where T : StarfieldMajorRecord { rec.EditorID = edid; rec.FormVersion = Plugin.CkFormVersion; return rec; }
string Ed(FormKey fk) => fk.IsNull ? "-" : cache.TryResolve<IStarfieldMajorRecordGetter>(fk, out var r) ? r.EditorID ?? $"[{fk.ID:X6}]" : $"?{fk}";
T V<T>(IStarfieldModGetter m, string edid) where T : class, IStarfieldMajorRecordGetter =>
    m.EnumerateMajorRecords<T>().FirstOrDefault(r => r.EditorID == edid) ?? throw new Exception($"{m.ModKey} has no {typeof(T).Name} {edid}");
var nullVoice = new FormLinkNullable<IAliasVoiceTypeGetter>(FormKey.Null);
var player = new FormKey(sf.ModKey, 0x000014);

// ---- the source cells -----------------------------------------------------------------------------------------
// 0.0.8 (user, 2026-12-06): all five levels. Each becomes a cell of ours (Main keeps 0x805) with its own location
// under BejVSC_CitadelLocation. The levels join through four pairs of plain load doors (tools\inspect-levels.cs,
// 2026-12-06): Main-Research (01D383/01D382), Research-Reactor (01938C/018DBB), Main-Palace (01665E/016675) and
// Palace-Pinnacle (090EAD/013F04). The load elevators are left out (their managers start non-operational).
var levels = new (uint Src, string SrcEdid, string Name, uint CellId, uint LocId)[]
{
    (0x0008CF, "SFBGS001LC06ScaledCitadel01", "Scaled Citadel - Main Level", 0x805, 0x824),
    (0x018D9F, "SFBGS001LC06ScaledCitadel02", "Scaled Citadel - Research Level", 0x820, 0x825),
    (0x014C9C, "SFBGS001LC06ScaledCitadel03", "Scaled Citadel - Reactor Level", 0x821, 0x826),
    (0x00FFC9, "SFBGS001LC06ScaledCitadel04", "Scaled Citadel - Palace Level", 0x822, 0x827),
    (0x005339, "SFBGS001LC06ScaledCitadel05", "Scaled Citadel - Pinnacle Park", 0x823, 0x828),   // 0.6.0: "Pinnacle Park", as everywhere else
};
var ssCells = ss.Cells.SelectMany(b => b.SubBlocks).SelectMany(s => s.Cells).ToList();
var srcCells = levels.Select(l =>
{
    var c = ssCells.Single(x => x.FormKey == new FormKey(ss.ModKey, l.Src));
    if (c.EditorID != l.SrcEdid) throw new Exception($"{l.Src:X6} is {c.EditorID}, not {l.SrcEdid}");
    return c;
}).ToList();
var src = srcCells[0];
var srcKey = src.FormKey;
var srcRefs = srcCells.SelectMany(c => c.Persistent.Concat(c.Temporary)).ToList();
var srcById = srcRefs.ToDictionary(r => r.FormKey);
var levelOf = srcCells.SelectMany((c, i) => c.Persistent.Concat(c.Temporary).Select(r => (r.FormKey, i))).ToDictionary(x => x.FormKey, x => x.i);

// 0.0.11: each level's navmesh triangles, to test that a spot the builder picks (lift arrivals, the lift consoles,
// prayer groups, extra resident spots) is walkable floor. The navmesh is cut around furniture and walls, so a spot
// whose ring of points is all on it has room around it.
var navTris = srcCells.Select(c => c.NavigationMeshes.SelectMany(n =>
{
    var g = n.NavmeshGeometry;
    if (g == null) return Enumerable.Empty<NavTri>();
    var v = g.Vertices.Select(x => x.Point).ToList();
    return g.Triangles.Select(t => new NavTri(v[(ushort)t.Vertices.X], v[(ushort)t.Vertices.Y], v[(ushort)t.Vertices.Z]));
}).ToList()).ToList();
// The floor height under (x, y) nearest to nearZ, if a triangle is there within tol meters of it.
float? FloorZ(int li, double x, double y, double nearZ, double tol = 1.0) => FloorZIn(navTris[li], x, y, nearZ, tol);
float? FloorZIn(List<NavTri> tris, double x, double y, double nearZ, double tol)
{
    float? best = null;
    var bestD = double.MaxValue;
    foreach (var t in tris)
    {
        if (x < t.MinX || x > t.MaxX || y < t.MinY || y > t.MaxY) continue;
        var (a, b, c) = (t.A, t.B, t.C);
        var d = (b.Y - c.Y) * (a.X - c.X) + (c.X - b.X) * (a.Y - c.Y);
        if (Math.Abs(d) < 1e-9) continue;
        var w1 = ((b.Y - c.Y) * (x - c.X) + (c.X - b.X) * (y - c.Y)) / d;
        var w2 = ((c.Y - a.Y) * (x - c.X) + (a.X - c.X) * (y - c.Y)) / d;
        var w3 = 1 - w1 - w2;
        if (w1 < -1e-6 || w2 < -1e-6 || w3 < -1e-6) continue;
        var z = w1 * a.Z + w2 * b.Z + w3 * c.Z;
        var dz = Math.Abs(z - nearZ);
        if (dz <= tol && dz < bestD) { bestD = dz; best = (float)z; }
    }
    return best;
}
// Walkable with room: the spot and 8 points on a ring of radius r around it are on the navmesh at about the same height.
bool Clear(int li, double x, double y, double z, double r) => ClearIn(navTris[li], x, y, z, r);
bool ClearIn(List<NavTri> tris, double x, double y, double z, double r)
{
    if (FloorZIn(tris, x, y, z, 0.5) == null) return false;
    for (var k = 0; k < 8; k++)
        if (FloorZIn(tris, x + r * Math.Cos(k * Math.PI / 4), y + r * Math.Sin(k * Math.PI / 4), z, 0.5) == null) return false;
    return true;
}
List<NavTri> TrisOf(INavigationMeshGetter n)
{
    var g = n.NavmeshGeometry;
    if (g == null) return new();
    var v = g.Vertices.Select(x => x.Point).ToList();
    return g.Triangles.Select(t => new NavTri(v[(ushort)t.Vertices.X], v[(ushort)t.Vertices.Y], v[(ushort)t.Vertices.Z])).ToList();
}
// Heading h (radians) faces (sin h, cos h) in world X, Y.
float HeadingOf(double dx, double dy) => (float)Math.Atan2(dx, dy);
double Dist2D(P3Float a, P3Float b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));

// The front door: the exterior door SFBGS001LC06...ExitDoorRef054 in Dazra teleports to it; its XTEL is the arrival point.
var dazra = ss.Worldspaces.Single(w => w.EditorID == "SFBGS001DazraWorld");
var dazraPersistent = dazra.TopCell?.Persistent ?? throw new Exception("Dazra has no persistent cell");
var extFront = dazraPersistent.OfType<IPlacedObjectGetter>().Single(r => r.EditorID == "DLC001LC06_ScaledCitadelExitDoorRef054");
var arrival = extFront.TeleportDestination ?? throw new Exception("ExitDoorRef054 has no teleport");
var frontDoorKey = arrival.Door.FormKey;
if (!srcById.TryGetValue(frontDoorKey, out var frontDoorGetter)) throw new Exception($"front door {frontDoorKey} is not in the Main Level");
// 0.0.7 (user, 2026-12-06): the hidden door stands at a spot the user measured in game (in the 0.0.7 test it stands
// upright among the rocks there, screenshot "Scaled works" 2026-12-06). Placed by a moveto on the landing pad, the
// door model showed as a flat "LIFT HERE" hatch, so the 0.0.3-0.0.6 spot, worked out from wall block 0CD160's bounds at height 80.74, left it lying under
// the rocks at the wall's base, where nobody could see or reach it. The user stood with their back to the outer wall
// at x -243.71, y -296.13, z 101.70, facing 190.73 degrees (player.getpos / getangle). The hatch lies 1 m out from
// there along that facing, so it sits on open ground, not under the wall.
// Anchor: a persistent XMarkerHeading outside the main gate (0ACD55); the script creates the door there, then moves it
// to the world position below (SetPosition worked in the 0.0.6 test: getpos on the door matched the log exactly).
var anchor = dazraPersistent.OfType<IPlacedObjectGetter>().Single(r => r.FormKey == new FormKey(ss.ModKey, 0x0ACD55));
if ((anchor.MajorRecordFlagsRaw & 0x800) != 0 || Ed(anchor.Base.FormKey) != "XMarkerHeading") throw new Exception("0ACD55 is no longer an enabled XMarkerHeading");
// 0.0.18 (user, 2026-12-07, screenshot 15:18: in 0.0.17 the door stood on its own on a ridge far from the round tank;
// "there is a good rock outcropping near there which might work better"): the user stood with their back to that
// outcropping at x -379.76, y -399.69, z 120.79, facing 235.33 (player.getpos / getangle). The door's centre goes
// 0.2 m behind that spot, so its back sits just inside the rock, and it faces the way the user faced. The 0.0.13-0.0.17
// spot was against a round tank at about -242.7, -298.2 (the tank isn't a reference, so its curve couldn't be read).
// 0.0.20 (user, 2026-12-07, screenshot 16:50: the 0.0.19 hatch levitated a bit on the uneven ground; "This spot looks
// better"): the user's new spot, among the rocks about 9 m west of the 0.0.19 hatch, x -386.48, y -406.35, z 119.44,
// facing 257.50. The hatch's centre is that spot.
const double standX = -386.48, standY = -406.35, standZ = 119.44, standHeading = 257.50;
const double oldDoorX = -380.58, oldDoorY = -400.26;   // the 0.0.19 hatch
double hr = standHeading * Math.PI / 180;

// 0.0.12 (user, 2026-12-07): the Pilgrim's Note no longer arrives in the inventory. It lies on a small wayshrine
// (Shattered Space's SFBGS001_Wayshrine_Base_01, 3 m wide, 1 m tall, placed as it is), and a one-time hint on
// reaching Dazra says where. 0.0.13 (user, 2026-12-07: the shrine stood right next to the door; "more out in the
// open"): it stands at the edge of Dazra's landing pad, beside the walk from the pad to the main gate, where every
// visitor passes. The pad is the ship landing marker (the one ShipLandingMarker_* within 80 m of the anchor; in
// 2026-12 data ShipLandingMarker_80m_Large at -98.4, -244.3; the tarmac at -170, -245 is not where ships set down);
// the walk runs from it to the anchor outside the gate, where the guard meets you. The builder walks that line from
// 35 m out (clear of a parked ship) toward the gate and takes the first spot 4 to 6 m to either side of it that is
// flat ground navmesh (within 0.3 m of the line's floor) with 1.5 m of room, and 2 m or more from any marker the
// game's scenes use. The shrine faces the line. No spot: the build stops.
var shrineBase = V<IStaticGetter>(ss, "SFBGS001_Wayshrine_Base_01");
var shrineTop = shrineBase.ObjectBounds?.Second.Z ?? throw new Exception("the wayshrine base has no bounds");
var dazraRefs = dazraPersistent.OfType<IPlacedObjectGetter>()
    .Concat(dazra.SubCells.SelectMany(b => b.Items).SelectMany(s => s.Items).SelectMany(c => c.Persistent.Concat(c.Temporary)).OfType<IPlacedObjectGetter>()).ToList();
var padMarker = dazraRefs.Where(r => Ed(r.Base.FormKey).StartsWith("ShipLandingMarker", StringComparison.OrdinalIgnoreCase)
        && Dist2D(r.Position, anchor.Position) < 80).ToList() is { Count: 1 } pm ? pm[0]
    : throw new Exception("no single ship landing marker within 80 m of the gate anchor 0ACD55");
var dazraTris = dazra.SubCells.SelectMany(b => b.Items).SelectMany(s => s.Items).SelectMany(c => c.NavigationMeshes).SelectMany(TrisOf)
    .Where(t => Math.Sqrt(Math.Pow((t.A.X + t.B.X + t.C.X) / 3 - padMarker.Position.X, 2) + Math.Pow((t.A.Y + t.B.Y + t.C.Y) / 3 - padMarker.Position.Y, 2)) < 120).ToList();
// 0.0.19 (user, 2026-12-07, screenshot 16:06: "The new door is awkwardly placed ... Maybe convert it to a hatch on the
// ground?"): the hidden door is a hatch lying flat on the ground at the foot of the outcropping. Its model is the base
// game's GenHatch_Door01, which the game itself lays flat outdoors (OEJM012Ext, OEAF017Ext01: no pitch or roll); its
// parts sit up to about 1.4 m from its centre (the record's bounds are a placeholder). Its height is the user's own
// (getpos z); 0.0.19 set it 2 cm lower and one edge floated on the uneven ground, so 0.0.20 sets it 15 cm lower (the
// hatch's raised frame still shows). Dazra's navmesh can't give the height here: within 60 m of the rocks it lies at
// z 81 to 105, some 19 m below the ground the user stood on (build 2026-12-07), so the build only reports it. The way
// out puts the player 1 m past the hatch's far edge, along the user's facing.
var hatchBase = V<IDoorGetter>(sf, "GenHatch_Door01");
const double hatchHalf = 1.45, hatchOut = 0.0, hatchSink = 0.15;
double hfx = Math.Sin(hr), hfy = Math.Cos(hr);   // the user's facing in world X, Y
float doorX = (float)(standX + hfx * hatchOut), doorY = (float)(standY + hfy * hatchOut), doorZ = (float)(standZ - hatchSink);
var returnDistance = (float)(hatchHalf + 1.0);
var hatchNav = dazra.SubCells.SelectMany(b => b.Items).SelectMany(s => s.Items).SelectMany(c => c.NavigationMeshes).SelectMany(TrisOf)
    .Where(t => Math.Sqrt(Math.Pow((t.A.X + t.B.X + t.C.X) / 3 - standX, 2) + Math.Pow((t.A.Y + t.B.Y + t.C.Y) / 3 - standY, 2)) < 60)
    .Select(t => (t.A.Z + t.B.Z + t.C.Z) / 3).ToList();
// The script's way out (ReturnToDazra) puts the player along the door's local -X and turns them to the door's angle
// minus 90. Door angle = heading + 90 makes local -X point along the user's facing.
float doorAngle = (float)((standHeading + 90) % 360);
R($"anchor: {anchor.FormKey} at {anchor.Position}; hidden hatch ({hatchBase.EditorID}'s model) at {doorX:F2}, {doorY:F2}, {doorZ:F2} angle {doorAngle:F1}, " +
  $"{hatchOut:F1} m out from the user's spot among the rocks ({standX}, {standY}, {standZ}, facing {standHeading}), lying flat {hatchSink:F2} m below the user's height; " +
  $"Dazra's navmesh within 60 m: {hatchNav.Count} triangles at z {(hatchNav.Count == 0 ? "none" : $"{hatchNav.Min():F1} to {hatchNav.Max():F1}")} (not used: below the ground there); " +
  $"way out {returnDistance:F2} m from its centre; {Math.Sqrt(Math.Pow(doorX - oldDoorX, 2) + Math.Pow(doorY - oldDoorY, 2)):F1} m from the 0.0.19 hatch; front door {frontDoorKey}; arrival {arrival.Position}");
var sceneMarkers = dazraRefs.Where(r => Ed(r.Base.FormKey) is "XMarkerHeading" or "XMarker" or "COCMarkerHeading" && Dist2D(r.Position, anchor.Position) < 40).ToList();
double walkX = anchor.Position.X - padMarker.Position.X, walkY = anchor.Position.Y - padMarker.Position.Y, walkLen = Math.Sqrt(walkX * walkX + walkY * walkY);
walkX /= walkLen; walkY /= walkLen;
(double X, double Y, float Z, double Along, double Side)? shrineSpot = null;
for (var along = 35.0; along <= walkLen && shrineSpot == null; along += 1.0)
{
    double lx = padMarker.Position.X + walkX * along, ly = padMarker.Position.Y + walkY * along;
    if (FloorZIn(dazraTris, lx, ly, anchor.Position.Z, 1.5) is not { } lineZ) continue;
    foreach (var side in new[] { 4.0, -4.0, 5.0, -5.0, 6.0, -6.0 })
    {
        double x = lx - walkY * side, y = ly + walkX * side;   // the line's normal
        if (FloorZIn(dazraTris, x, y, lineZ, 0.3) is not { } z || !ClearIn(dazraTris, x, y, z, 1.5)) continue;
        if (sceneMarkers.Any(m => Math.Sqrt(Math.Pow(m.Position.X - x, 2) + Math.Pow(m.Position.Y - y, 2)) < 2.0)) continue;
        shrineSpot = (x, y, z, along, side);
        break;
    }
}
var ss0 = shrineSpot ?? throw new Exception($"no flat open spot 4 to 6 m beside the walk from the landing pad {padMarker.FormKey} to the gate anchor, 35 to {walkLen:F0} m from the pad");
double shrineX = ss0.X, shrineY = ss0.Y;
float shrineZ = ss0.Z;
// The shrine faces the line (back toward the side it stands on).
double shr = Math.Atan2(walkY * ss0.Side, -walkX * ss0.Side);   // heading toward the line: (sin h, cos h) = -normal * sign
float shrineAngle = (float)(((shr * 180 / Math.PI) % 360 + 360) % 360);
var shrineHow = $"beside the walk from the landing pad (ship landing marker {padMarker.FormKey.ID:X6} at {padMarker.Position.X:F1}, {padMarker.Position.Y:F1}) to the gate anchor, {ss0.Along:F0} m from the pad, {Math.Abs(ss0.Side):F0} m to the {(ss0.Side > 0 ? "left" : "right")} of the walk, on the navmesh at z {ss0.Z:F2}";
// The note lies on top, at the middle of the shrine's footprint (its bounds run -1.3 to 0.6 front to back).
var midBack = ((shrineBase.ObjectBounds!.First.Y + shrineBase.ObjectBounds.Second.Y) / 2);
float noteX = (float)(shrineX + Math.Sin(shr) * midBack), noteY = (float)(shrineY + Math.Cos(shr) * midBack), noteZ = shrineZ + shrineTop + 0.02f;
R($"wayshrine for the note at ({shrineX:F2}, {shrineY:F2}, {shrineZ:F2}) angle {shrineAngle:F1}, {shrineHow}; {Math.Sqrt(Math.Pow(shrineX - anchor.Position.X, 2) + Math.Pow(shrineY - anchor.Position.Y, 2)):F1} m from the gate anchor, {Math.Sqrt(Math.Pow(shrineX - doorX, 2) + Math.Pow(shrineY - doorY, 2)):F0} m from the hidden door; note on top at ({noteX:F2}, {noteY:F2}, {noteZ:F2})");

// ---- the copy filter ------------------------------------------------------------------------------------------
// Enable parents decide the quest phase. Escape_DisableMarker is on at game start and its children are the intact
// Citadel (normal lights and fixtures); every other parent holds vortex fields, escape damage, ascent corpses or
// descent effects, so their children are left out.
var keepParent = srcRefs.Single(r => r.EditorID == "SFBGS001LC06_01_Escape_DisableMarkerRef").FormKey;
string[] dropLayerWords = { "Vortex", "Escape_", "Ascent", "Descent", "Encounter", "Trigger", "TeleportMarker", "Corpses",
    "NavmeshGenOnly", "Elevator", "QuestMarkers", "LGT_Temp_Char" };
bool DropLayer(string layer)
{
    if (layer == "Companions") return true;                      // the layer, not the companion benches
    if (layer.StartsWith("LGT_") && !layer.Contains("Vortex") && layer != "LGT_Temp_Char") return false;  // normal lighting
    return dropLayerWords.Any(w => layer.Contains(w, StringComparison.OrdinalIgnoreCase));
}
var owner = sf.Factions.FirstOrDefault(f => f.EditorID == "VaruunFaction")
    ?? throw new Exception("Starfield.esm has no VaruunFaction; candidates: " +
        string.Join(", ", sf.Factions.Concat(ss.Factions).Where(f => f.EditorID?.Contains("Varuun") == true).Select(f => f.EditorID)));
var takeable = new HashSet<string> { "MiscItem", "Armor", "Ingestible", "Book", "Flora", "Container", "Weapon", "Ammunition" };
// 0.6.0: Digipicks (any MISC named or EditorID'd Digipick) and the "In Memoriam" wall's Va'ruun Memorial Helmets are left out.
bool IsDigipick(FormKey fk) => cache.TryResolve<IMiscItemGetter>(fk, out var mi)
    && ((mi.EditorID ?? "").StartsWith("Digipick", StringComparison.OrdinalIgnoreCase) || mi.Name?.String == "Digipick");
var memorialHelmet = V<IArmorGetter>(ss, "SFBGS001_LC06_SpaceSuit_Varuun_Helmet_01_Memorial").FormKey;
if (memorialHelmet.ID != 0x0B732B) throw new Exception($"the Va'ruun Memorial Helmet is {memorialHelmet}, not 0B732B");
var digipicksDropped = 0; var helmetsDropped = 0;

// The five Main Level phase markers switch parts of every level. Escape_DisableMarker's children (the normal Citadel)
// are kept; the other four hold vortex fields, escape damage, ascent corpses and descent effects. 0.0.8: a level's
// own markers (the Reactor's pod rooms) keep what the game shows at the start: a child shows when its parent starts
// enabled, or starts disabled with the "opposite of parent" flag.
var phaseMarkers = new[] { "SFBGS001LC06_01_Escape_DisableMarkerRef", "SFBGS001LC06_01_Escape_EnableMarkerRef", "SFBGS001LC06_01_Descent_EnableMarkerRef",
    "SFBGS001LC06_01_Ascent_EnableMarkerRef", "SFBGS001LC06_01_Ascent_CorpsesEnableMarkerRef" }
    .Select(e => srcRefs.Single(r => r.EditorID == e).FormKey).ToHashSet();
// 0.0.9 (user, 2026-12-06: "Always working"): the game's load elevators are kept whole. A part is a manager or floor
// marker, an invisible elevator door (their bases are named LoadElevator...), or anything linked with a LoadElevator
// keyword: call buttons, the cars' cosmetic doors, and the proximity and occupancy triggers.
bool IsElevatorPart(IPlacedObjectGetter o) => Ed(o.Base.FormKey).Contains("LoadElevator", StringComparison.OrdinalIgnoreCase)
    || o.LinkedReferences.Any(l => Ed(l.KeywordOrReference.FormKey).StartsWith("LoadElevator", StringComparison.OrdinalIgnoreCase));
bool StartsEnabled(FormKey fk) => srcById.TryGetValue(fk, out var p) ? (p.MajorRecordFlagsRaw & 0x800) == 0
    : throw new Exception($"enable parent {Ed(fk)} is outside the five levels");
// 0.0.12 (user's 0.0.11 test, 2026-12-07): the Research Level's two elevators (managers 023E2B and 023E39) run to
// "Acolytes' Gate", a floor the game never built: only the car stands there, in gray space (a one-off probe of the elevators).
// The game keeps them out of service. Their machinery and both stub cars are dropped; their two front doors on the
// Research floor become Citadel Lift doors, like the Grand Foyer's elevator fronts.
var retiredManagers = new[] { 0x023E2Bu, 0x023E39u }.Select(id => srcById[new FormKey(ss.ModKey, id)] as IPlacedObjectGetter
    ?? throw new Exception($"{id:X6} is not an object")).ToList();
var retiredParts = new HashSet<FormKey>();
var retiredFronts = new HashSet<FormKey>();
foreach (var m in retiredManagers)
{
    if (Ed(m.Base.FormKey) != "LoadElevator_ManagerMarker" || levelOf[m.FormKey] != 1) throw new Exception($"{m.FormKey.ID:X6} is no longer a Research Level elevator manager");
    retiredParts.Add(m.FormKey);
    var floors = new List<IPlacedObjectGetter>();
    for (var cur = m; cur.LinkedReferences.FirstOrDefault(l => l.KeywordOrReference.IsNull) is { } nl && srcById.GetValueOrDefault(nl.Reference.FormKey) is IPlacedObjectGetter f && retiredParts.Add(f.FormKey); cur = f)
        floors.Add(f);
    if (floors.Count != 2) throw new Exception($"Research elevator {m.FormKey.ID:X6} has {floors.Count} floors, not 2");
    foreach (var f in floors) foreach (var l in f.LinkedReferences) retiredParts.Add(l.Reference.FormKey);   // lobby doors, panels
    // The floor with the Research Level around it keeps its front door; the other is the stub car, dropped whole.
    var stub = floors.OrderBy(f => srcCells[1].Temporary.OfType<IPlacedObjectGetter>().Count(o => Dist2D(o.Position, f.Position) < 10)).First();
    foreach (var o in srcCells[1].Persistent.Concat(srcCells[1].Temporary).OfType<IPlacedObjectGetter>())
        if (Dist2D(o.Position, stub.Position) < 3.5 && Math.Abs(o.Position.Z - stub.Position.Z) < 4) retiredParts.Add(o.FormKey);
    var resFloor = floors.Single(f => f != stub);
    foreach (var o in srcCells[1].Persistent.Concat(srcCells[1].Temporary).OfType<IPlacedObjectGetter>()
        .Where(o => Dist2D(o.Position, resFloor.Position) < 0.5 && Math.Abs(o.Position.Z - resFloor.Position.Z) < 0.5 && Ed(o.Base.FormKey).StartsWith("ElvGen_ExSm_DoorCombo")))
        retiredFronts.Add(o.FormKey);
}
if (retiredFronts.Count != 2) throw new Exception($"found {retiredFronts.Count} Research elevator front doors, not 2");
// 0.0.13 (user, 2026-12-07: Pinnacle Park's lift was a console standing in duct work): one of the game's elevators
// between the Palace Level and Pinnacle Park becomes the Citadel Lift at both ends. It's the one whose Pinnacle floor
// stands at (-40, 4, 1), the end of the bank of six by the stairs; the other five and the Palace one keep running.
// Both its floors are real rooms, so its cars stay; its manager, floor markers (the Main Level one too, inside the
// Foyer's floor), lobby doors, buttons and triggers go, and its two fronts become Citadel Lift doors.
var floorMarkerBase = V<IActivatorGetter>(sf, "LoadElevator_FloorMarker").FormKey;
FormKey? NextFloor(IPlacedObjectGetter f) => f.LinkedReferences.FirstOrDefault(l => l.KeywordOrReference.IsNull)?.Reference.FormKey;
var allSrcObjs = srcRefs.OfType<IPlacedObjectGetter>().ToList();
var pinFloor = allSrcObjs.Where(o => levelOf[o.FormKey] == 4 && o.Base.FormKey == floorMarkerBase
        && Math.Abs(o.Position.X + 40) < 1.5 && Math.Abs(o.Position.Y - 4) < 1.5 && Math.Abs(o.Position.Z - 1) < 1.5).ToList() is { Count: 1 } pf ? pf[0]
    : throw new Exception("no single Pinnacle Park elevator floor marker at (-40, 4, 1)");
var palFloor = allSrcObjs.SingleOrDefault(o => o.Base.FormKey == floorMarkerBase && NextFloor(o) == pinFloor.FormKey)
    ?? throw new Exception($"no floor marker links to the Pinnacle floor {pinFloor.FormKey.ID:X6}");
if (levelOf[palFloor.FormKey] != 3) throw new Exception($"the floor before {pinFloor.FormKey.ID:X6} is on {levels[levelOf[palFloor.FormKey]].Name}, not the Palace Level");
var pinChain = new List<IPlacedObjectGetter> { palFloor, pinFloor };
if (allSrcObjs.SingleOrDefault(o => o.Base.FormKey == floorMarkerBase && NextFloor(o) == palFloor.FormKey) is { } mainFloorOfPin) pinChain.Insert(0, mainFloorOfPin);
var pinManagers = allSrcObjs.Where(o => Ed(o.Base.FormKey) == "LoadElevator_ManagerMarker"
    && (pinChain.Any(f => NextFloor(o) == f.FormKey) || Dist2D(o.Position, pinChain[0].Position) < 0.5 && Math.Abs(o.Position.Z - pinChain[0].Position.Z) < 0.5)).ToList();
if (pinManagers.Count != 1) throw new Exception($"the Pinnacle elevator at (-40, 4, 1) has {pinManagers.Count} managers, not 1");
retiredParts.Add(pinManagers[0].FormKey);
foreach (var f in pinChain)
{
    retiredParts.Add(f.FormKey);
    foreach (var l in f.LinkedReferences) retiredParts.Add(l.Reference.FormKey);   // lobby doors, panels
}
var pinFronts = new List<IPlacedObjectGetter>();
foreach (var f in new[] { palFloor, pinFloor })
{
    var fr = allSrcObjs.Where(o => levelOf[o.FormKey] == levelOf[f.FormKey] && Dist2D(o.Position, f.Position) < 0.5 && Math.Abs(o.Position.Z - f.Position.Z) < 0.5
        && Ed(o.Base.FormKey).StartsWith("ElvGen_ExSm_DoorCombo")).ToList();
    if (fr.Count != 1) throw new Exception($"elevator floor {f.FormKey.ID:X6} on {levels[levelOf[f.FormKey]].Name} has {fr.Count} front doors, not 1");
    retiredFronts.Add(fr[0].FormKey);
    pinFronts.Add(fr[0]);
}
R($"Retired elevator for the Pinnacle lift: manager {pinManagers[0].FormKey.ID:X6}, floors {string.Join(" / ", pinChain.Select(f => $"{f.FormKey.ID:X6} on {levels[levelOf[f.FormKey]].Name.Replace("Scaled Citadel - ", "")}"))}; fronts {string.Join(", ", pinFronts.Select(f => $"{f.FormKey.ID:X6} at ({f.Position.X:0.0}, {f.Position.Y:0.0}, {f.Position.Z:0.0})"))} become Citadel Lift doors.");
// 0.0.22 (user's 0.0.21 test, 2026-12-07, screenshot 20:27: "could not be opened. There is no panel"): Anasko's
// elevator from the Speaker's Gardens (manager 023DDC; its Palace front is SFBGS001LC06_04_Ascent_AnaskosElevatorDoorRef)
// has no call trigger: in the game the quest opens its door through an ID card reader, which the copy drops. It is
// retired like the Pinnacle lift's elevator, its cars stay, and both its fronts become Citadel Lift doors.
var anaskoManager = srcById[new FormKey(ss.ModKey, 0x023DDC)] as IPlacedObjectGetter ?? throw new Exception("023DDC is not an object");
if (Ed(anaskoManager.Base.FormKey) != "LoadElevator_ManagerMarker" || levelOf[anaskoManager.FormKey] != 3) throw new Exception("023DDC is no longer the Palace Level's elevator manager");
retiredParts.Add(anaskoManager.FormKey);
var anaskoChain = new List<IPlacedObjectGetter>();
for (var cur = anaskoManager; NextFloor(cur) is { } nf && srcById.GetValueOrDefault(nf) is IPlacedObjectGetter f && f.Base.FormKey == floorMarkerBase && retiredParts.Add(f.FormKey); cur = f)
    anaskoChain.Add(f);
if (anaskoChain.Count != 2 || levelOf[anaskoChain[0].FormKey] != 3 || levelOf[anaskoChain[1].FormKey] != 4)
    throw new Exception($"Anasko's elevator 023DDC has floors {string.Join(", ", anaskoChain.Select(f => levels[levelOf[f.FormKey]].Name))}, not the Palace Level and Pinnacle Park");
var anaskoFronts = new List<IPlacedObjectGetter>();
foreach (var f in anaskoChain)
{
    foreach (var l in f.LinkedReferences) retiredParts.Add(l.Reference.FormKey);   // lobby doors, panels
    var fr = allSrcObjs.Where(o => levelOf[o.FormKey] == levelOf[f.FormKey] && Dist2D(o.Position, f.Position) < 0.5 && Math.Abs(o.Position.Z - f.Position.Z) < 0.5
        && Ed(o.Base.FormKey).StartsWith("ElvGen_ExSm_DoorCombo")).ToList();
    if (fr.Count != 1) throw new Exception($"Anasko's elevator floor {f.FormKey.ID:X6} has {fr.Count} front doors, not 1");
    retiredFronts.Add(fr[0].FormKey);
    anaskoFronts.Add(fr[0]);
}
R($"Retired Anasko's elevator: manager 023DDC, floors {string.Join(" / ", anaskoChain.Select(f => $"{f.FormKey.ID:X6} on {levels[levelOf[f.FormKey]].Name.Replace("Scaled Citadel - ", "")}"))}; fronts {string.Join(", ", anaskoFronts.Select(f => $"{f.FormKey.ID:X6} at ({f.Position.X:0.0}, {f.Position.Y:0.0}, {f.Position.Z:0.0})"))} become Citadel Lift doors.");
// 0.6.1 (user, 2026-12-08: "elevators in the mod that were not our own DID work"; 0.6.0 retired them by mistake).
// The six Grand Foyer managers have no floor link in the game's data. Each sits on its Main Level floor marker (z 4,
// inside the Foyer's floor; the fronts above it at z 12 are Citadel Lifts). Since 0.0.10 the copy links each manager to
// the floor after that one (the Palace Level), so these elevators run between the Palace Level and Pinnacle Park. The
// Main floor was then in no chain: nothing links to it, so LoadElevatorFloorScript.OnLoad found no manager behind it,
// and every 0.0.24-0.0.31 log shows each of these five floors failing at lines 69, 70 and 98 on every load (setupData
// None). From 0.6.1 these floors are left out with their own parts (lobby door, buttons, triggers, car pieces under the
// floor); everything the working chains use stays. The build stops if a kept floor has no manager behind it.
var managerFirstFloor = new Dictionary<FormKey, FormKey>();   // source manager -> its first reachable floor (the Palace one)
var orphanParts = new HashSet<FormKey>();
var orphanFloors = new List<IPlacedObjectGetter>();
foreach (var m in allSrcObjs.Where(o => Ed(o.Base.FormKey) == "LoadElevator_ManagerMarker" && !retiredParts.Contains(o.FormKey) && NextFloor(o) == null).OrderBy(o => o.FormKey.ID).ToList())
{
    var at = allSrcObjs.Where(o => o.Base.FormKey == floorMarkerBase && levelOf[o.FormKey] == levelOf[m.FormKey]
        && Dist2D(o.Position, m.Position) < 0.5 && Math.Abs(o.Position.Z - m.Position.Z) < 0.5).ToList();
    if (at.Count != 1) throw new Exception($"elevator manager {m.FormKey.ID:X6} has no floor link and {at.Count} floor markers at its spot");
    var mainFloor = at[0];
    managerFirstFloor[m.FormKey] = NextFloor(mainFloor) ?? throw new Exception($"Main Level floor {mainFloor.FormKey.ID:X6} under manager {m.FormKey.ID:X6} links to no next floor");
    orphanFloors.Add(mainFloor);
    orphanParts.Add(mainFloor.FormKey);
    foreach (var l in mainFloor.LinkedReferences.Where(l => !l.KeywordOrReference.IsNull)) orphanParts.Add(l.Reference.FormKey);   // its lobby door and buttons
}
if (orphanFloors.Count != 5) throw new Exception($"expected the five Grand Foyer managers without a floor link, found {orphanFloors.Count}");
// Their own parts: anything linked into them with a LoadElevator keyword, and the far side of their lobby doors.
var floorAndManagerBases = new HashSet<FormKey> { floorMarkerBase, V<IActivatorGetter>(sf, "LoadElevator_ManagerMarker").FormKey };
for (var grew = true; grew;)
{
    grew = false;
    foreach (var o in allSrcObjs)
    {
        if (orphanParts.Contains(o.FormKey) || retiredFronts.Contains(o.FormKey) || !IsElevatorPart(o)) continue;
        var linked = o.LinkedReferences.Any(l => orphanParts.Contains(l.Reference.FormKey));
        var teleport = o.TeleportDestination is { } td0 && orphanParts.Contains(td0.Door.FormKey);
        if (!linked && !teleport) continue;
        if (floorAndManagerBases.Contains(o.Base.FormKey)) throw new Exception($"{o.FormKey.ID:X6} ({Ed(o.Base.FormKey)}) links into an unreachable Main floor: it would go too");
        grew |= orphanParts.Add(o.FormKey);
    }
    foreach (var fk in orphanParts.ToList())
        if (srcById.GetValueOrDefault(fk) is IPlacedObjectGetter d && d.TeleportDestination is { } td1 && srcById.GetValueOrDefault(td1.Door.FormKey) is IPlacedObjectGetter far && IsElevatorPart(far))
            grew |= orphanParts.Add(far.FormKey);
}
if (orphanParts.FirstOrDefault(fk => srcById.GetValueOrDefault(fk) is IPlacedObjectGetter o && o.Base.FormKey != floorMarkerBase && floorAndManagerBases.Contains(o.Base.FormKey)) is { } badOrphan && !badOrphan.IsNull)
    throw new Exception($"{badOrphan.ID:X6} is a manager but would be left out with an unreachable floor");
if (orphanParts.Any(fk => managerFirstFloor.ContainsValue(fk))) throw new Exception("a working Palace floor would be left out with an unreachable Main floor");
R($"Grand Foyer elevators (0.6.1): {managerFirstFloor.Count} managers with no floor link get their Palace floor as the first floor in the copy; their unreachable Main Level floors {string.Join(", ", orphanFloors.Select(f => f.FormKey.ID.ToString("X6")))} are left out with {orphanParts.Count - orphanFloors.Count} parts of their own.");
// Anything else linked into a retired elevator (its triggers, call buttons) goes with it, on any level.
foreach (var o in allSrcObjs)
    if (!retiredFronts.Contains(o.FormKey) && o.LinkedReferences.Any(l => retiredParts.Contains(l.Reference.FormKey)) && IsElevatorPart(o)) retiredParts.Add(o.FormKey);
retiredParts.ExceptWith(retiredFronts);
// 0.0.12 (user's 0.0.11 test: a blue wall hurt them and threw them back, cutting the Research Level's lift off): the
// game's Vortex walls are scripted activators on ordinary layers, not on the VortexFields layers 0.0.8 dropped.
bool IsVortexWall(IPlacedObjectGetter o) => Ed(o.Base.FormKey) is var e
    && (e.Contains("VortexShape_Static_", StringComparison.OrdinalIgnoreCase) || e.Contains("VortexWall_", StringComparison.OrdinalIgnoreCase)
        || cache.TryResolve<IActivatorGetter>(o.Base.FormKey, out var va) && va.ForcedLocations?.Any(f => Ed(f.FormKey) == "SFBGS001_VortexWallBlobRefType") == true);
var drops = new Dictionary<string, int>[levels.Length];
var kept = new List<IPlacedObjectGetter>[levels.Length];
var liftPlugsDropped = new List<FormKey>();   // 0.0.25: wall plugs left out of Citadel Lift elevator doorways
// 0.0.17 (user, 2026-12-07: "Could we add a door to the unreachable areas?"): the Reactor
// Level's Vortex pod hall (three catwalk tiers behind the pod room's glass) gets an opening: the lower glass pane at
// (108.8, -21.0, -1.0), where the middle catwalk runs up to the glass 1 m below the pod room floor, is left out.
IPlacedObjectGetter? hallPane = null;
// 0.0.12: where the game's Vortex obstacles stood, with their reach (half the base's widest side, times the scale).
// The game's navmesh is cut around them; with them gone the player walks there, so the connectivity check joins
// the navmesh across these spots.
// 0.0.18 (user, 2026-12-07: "in the pod room, it's really dark. Could there be a light switch in the control room that
// illuminates the pod room?"; the user chose the pod room and the hall): the game has a lit and a dark version of the
// pod room and of the pod hall's near, middle and far parts. Each part's lit set hangs under
// SFBGS001LC06_PodRoomLightingEnableMarker_0N_Ref (disabled at the start), its dark set under
// SFBGS001LC06_PodRoomLightingDisableMarker_0N_Ref, and the game's quest swaps them (PlayPodRoomStateChange). The copy
// keeps both sets and hangs them on four markers of our own, which the Pod Room Lights lever switches.
var podLightOn = new Dictionary<FormKey, int>(); var podLightOff = new Dictionary<FormKey, int>();
var podLightSrc = new IPlacedObjectGetter[4];
for (var n = 1; n <= 4; n++)
{
    var on = (IPlacedObjectGetter)srcRefs.Single(r => r.EditorID == $"SFBGS001LC06_PodRoomLightingEnableMarker_0{n}_Ref");
    var off = srcRefs.Single(r => r.EditorID == $"SFBGS001LC06_PodRoomLightingDisableMarker_0{n}_Ref");
    podLightOn[on.FormKey] = n - 1; podLightOff[off.FormKey] = n - 1; podLightSrc[n - 1] = on;
}
var vortexSpots = Enumerable.Range(0, levels.Length).Select(_ => new List<(P3Float Pos, double Reach, double Top)>()).ToArray();
var ascentMarker = srcRefs.Single(r => r.EditorID == "SFBGS001LC06_01_Ascent_EnableMarkerRef").FormKey;
var ascentFill = new HashSet<FormKey>(); var ascentFilled = 0;
const string ascentFillLayer = "SFBGS001LC06_Ascent_EnabledGeo";   // the layer all 14 fill pieces sit on (0.7.1)
{
    static string Spot(IPlacedObjectGetter o) => $"{o.Base.FormKey}|{o.Position.X:0.0}|{o.Position.Y:0.0}|{o.Position.Z:0.0}";
    // What stands at the start and is kept: not on a dropped layer (the game's NavmeshGenOnly copies of these same
    // floors, 0C3FE9-0C3FF0, sit on such a layer and only shaped the navmesh).
    var standing = srcRefs.OfType<IPlacedObjectGetter>().Where(o => (o.EnableParent == null ? (o.MajorRecordFlagsRaw & 0x800) == 0 : o.EnableParent.Reference.FormKey == keepParent)
            && (o.Layer.IsNull || !DropLayer(Ed(o.Layer.FormKey))))
        .Select(Spot).ToHashSet();
    foreach (var o in srcRefs.OfType<IPlacedObjectGetter>())
        if (o.EnableParent?.Reference.FormKey == ascentMarker && (o.MajorRecordFlagsRaw & 0x800) == 0 && cache.TryResolve<IStaticGetter>(o.Base.FormKey, out _)
            && Ed(o.Base.FormKey) is var e && (e.Contains("Floor") || e.Contains("Ceiling")) && !standing.Contains(Spot(o)))
            ascentFill.Add(o.FormKey);
}
for (var li = 0; li < levels.Length; li++)
{
    var dl = drops[li] = new Dictionary<string, int>();
    void Drop(string why) => dl[why] = dl.GetValueOrDefault(why) + 1;
    var kl = kept[li] = new List<IPlacedObjectGetter>();
foreach (var r in srcCells[li].Persistent.Concat(srcCells[li].Temporary))
{
    if (r is not IPlacedObjectGetter o) { Drop($"{r.GetType().Name.Replace("BinaryOverlay", "")} (all actors)"); continue; }
    if (IsVortexWall(o) && !Ed(o.Base.FormKey).Contains("NoObstacle", StringComparison.OrdinalIgnoreCase)
        && cache.TryResolve<IActivatorGetter>(o.Base.FormKey, out var vwb) && vwb.ObjectBounds is { } vbo)
    {
        var vsc = o.Scale ?? 1f;
        var vreach = new[] { vbo.First.X, vbo.Second.X, vbo.First.Y, vbo.Second.Y }.Max(v => Math.Abs((double)v)) * vsc;
        vortexSpots[li].Add((o.Position, vreach, vbo.Second.Z * vsc));
    }
    if (o.FormKey == frontDoorKey) { Drop("front load door (replaced by BejVSC_ExitDoorRef)"); continue; }
    if (li == 2 && Ed(o.Base.FormKey) == "Neon_Ext_Glass_01" && Math.Abs(o.Position.X - 108.76) < 0.2 && Math.Abs(o.Position.Y + 21.05) < 0.2 && Math.Abs(o.Position.Z + 1.0) < 0.2)
    { hallPane = o; Drop("the glass pane where the opening into the Vortex pod hall is (0.0.17)"); continue; }
    var baseType = cache.TryResolve<IStarfieldMajorRecordGetter>(o.Base.FormKey, out var b) ? b.GetType().Name.Replace("BinaryOverlay", "") : "?";
    var layer = o.Layer.IsNull ? "" : Ed(o.Layer.FormKey);
    if (o.EnableParent is { } ep)
    {
        var pk = ep.Reference.FormKey;
        if (li == 2 && (podLightOn.ContainsKey(pk) || podLightOff.ContainsKey(pk))) { }   // 0.0.18: both sets kept (the lights)
        else if (phaseMarkers.Contains(pk))
        {
            // 0.0.23 (user's 0.0.22 test, 2026-12-07 21:03, beyond door 00270D in the Crusader's Hall: "an area with a
            // missing floor"): the game leaves a hole in the floor at the start (the Descent drops the player through
            // it) and fills it with floor pieces that only the Ascent's marker shows. Those Ascent floors and ceilings
            // are kept, where no kept piece of the same kind already stands.
            if (pk == ascentMarker && ascentFill.Contains(o.FormKey)) { ascentFilled++; }
            else if (pk != keepParent) { Drop($"enable parent {Ed(pk)}"); continue; }
        }
        else if (StartsEnabled(pk) == ((ep.Flags & EnableParent.Flag.SetEnableStateToOppositeOfParent) != 0))
        { Drop($"hidden at the start by enable parent {Ed(pk)}"); continue; }
    }
    else if ((o.MajorRecordFlagsRaw & 0x800) != 0) { Drop("initially disabled"); continue; }
    if (phaseMarkers.Contains(o.FormKey)) { Drop("quest enable markers"); continue; }
    // 0.0.10 (user, 2026-12-06): no card opens these (no card set, no link), so they only promise a broken elevator.
    if (Ed(o.Base.FormKey) == "SFBGS001LC06_UnusableElevatorIDCardReader") { Drop("unusable elevator ID card readers (the Citadel Lift replaces them)"); continue; }
    if (retiredParts.Contains(o.FormKey)) { Drop("parts of retired elevators (the two Research ones to the never-built Acolytes' Gate; the Palace-Pinnacle one that is now the Citadel Lift; Anasko's elevator from the Speaker's Gardens)"); continue; }
    if (orphanParts.Contains(o.FormKey)) { Drop("unreachable Main Level floors of the Grand Foyer elevators, with their own parts (0.6.1; no manager reaches them)"); continue; }
    if (retiredFronts.Contains(o.FormKey)) { kl.Add(o); continue; }   // 0.0.12: Citadel Lift doors (below)
    if (IsVortexWall(o)) { Drop("Vortex walls (they hurt and throw the player back)"); continue; }
    if (IsElevatorPart(o)) { kl.Add(o); continue; }   // 0.0.9: the elevators work in the copy (checked below)
    // 0.7.1 (a Nexus user's screenshot, 2026-12-10: the Crusader's Hall hole was still open): the Ascent fill pieces sit
    // on layer SFBGS001LC06_Ascent_EnabledGeo, which the layer filter dropped right after 0.0.23 counted them as kept, so
    // no release had them. Only that layer is let through (0.7.1 review): a fill piece on any other dropped layer, such
    // as a NavmeshGenOnly helper, stays out, and the fill check below then stops the build.
    if (layer != "" && DropLayer(layer) && !(ascentFill.Contains(o.FormKey) && layer == ascentFillLayer)) { Drop($"layer {layer}"); continue; }
    if (baseType is "LeveledItem" or "IdleMarker") { Drop($"{baseType} (random loot / combat markers)"); continue; }
    // 0.0.5 (user, 2026-12-03): no CredStiks. They are harvested like plants and grow back, so a copy you can visit
    // forever would be a credit farm.
    if (Ed(o.Base.FormKey).StartsWith("Loot_CredStick", StringComparison.OrdinalIgnoreCase)) { Drop("CredStiks (they grow back)"); continue; }
    // 0.0.5: the Loot_Storage_ pack-ins (7 MedKit boxes) spawn unlocked and refill their First Aid, so they are dropped.
    // The Loot_Display_ mannequins stay: displayed armor is stealable, like the helmets.
    if (Ed(o.Base.FormKey).StartsWith("Loot_Storage_MedKit", StringComparison.OrdinalIgnoreCase)) { Drop("Loot_Storage_MedKit pack-ins (refilling First Aid boxes)"); continue; }
    // 0.6.0 (user, 2026-12-08, audit finding 5): the copies reset like any interior, so these came back on every visit.
    if (IsDigipick(o.Base.FormKey)) { Drop("Digipicks (they come back when the cells reset)"); digipicksDropped++; continue; }
    if (o.Base.FormKey == memorialHelmet) { Drop("Va'ruun Memorial Helmets (they come back when the cells reset)"); helmetsDropped++; continue; }
    if (o.VirtualMachineAdapter != null && baseType != "Door") { Drop($"scripted {baseType} (triggers, elevator parts)"); continue; }
    if (o.LinkedReferences.Any(l => Ed(l.KeywordOrReference.FormKey).StartsWith("LoadElevator")) && baseType != "Door") { Drop("elevator parts"); continue; }
    if (o.LocationRefTypes?.Count > 0 && baseType is "Static" or "Activator" && Ed(o.Base.FormKey).Contains("Marker")) { Drop("quest markers"); continue; }
    // 0.0.25 (the user's 0.0.24 test, 2026-12-07: the ride to Pinnacle Park still ended inside the car, getpos -39.90,
    // 4.69, 0.85): in the game the retired elevator's doorway is sealed by a wall plug (ComIntRmSmWallMid_PlugA00, at
    // -40, 8 in Pinnacle Park, 4 m out along the front's facing; the sealed elevator beside it has one too, with
    // "Unusable Elevator ID Card Reader" panels). Kept, it shut the shaft off from the lobby, so the arrival spot was
    // against solid wall and the game pushed the player back into the car. The plug in front of a Citadel Lift front goes.
    // 0.0.31: the trap turned out to be the test save's old position for the arrival marker (below), not this plug or
    // the block; both stay out because the user proved the arrival spot with them out (0.0.26 test).
    if (Ed(o.Base.FormKey) == "ComIntRmSmWallMid_PlugA00" && pinFronts.Any(f => levelOf[f.FormKey] == li && Math.Abs(o.Position.Z - f.Position.Z) < 0.5
            && Math.Abs(o.Position.X - (f.Position.X + 4 * Math.Sin(f.Rotation.Z))) < 0.5 && Math.Abs(o.Position.Y - (f.Position.Y + 4 * Math.Cos(f.Rotation.Z))) < 0.5))
    { Drop("the wall plug sealing a Citadel Lift elevator's doorway (0.0.25)"); liftPlugsDropped.Add(o.FormKey); continue; }
    // 0.0.26 (the user's 0.0.25 test, 2026-12-07, screenshot 22:10: still shut in the car; "Could it be this empty display
    // case?", prid 15041679): the game also blocks that elevator with a pack-in, ComIntSegSmWallMidMid01 007F23 at
    // (-40, 8, 0), a low block 4 m out in front of its doors, right where the arrival is. It goes too (Pinnacle Park only).
    if (li == 4 && Ed(o.Base.FormKey) == "ComIntSegSmWallMidMid01" && pinFronts.Any(f => levelOf[f.FormKey] == li && Math.Abs(o.Position.Z - f.Position.Z) < 1.5
            && Math.Abs(o.Position.X - (f.Position.X + 4 * Math.Sin(f.Rotation.Z))) < 0.5 && Math.Abs(o.Position.Y - (f.Position.Y + 4 * Math.Cos(f.Rotation.Z))) < 0.5))
    { Drop("the block in front of the Pinnacle Park Citadel Lift (0.0.26)"); liftPlugsDropped.Add(o.FormKey); continue; }
    kl.Add(o);
}
    var sc = srcCells[li];
    R($"\nSource {sc.EditorID}: {sc.Persistent.Count + sc.Temporary.Count} references, {sc.NavigationMeshes.Count} navmeshes. Kept {kl.Count}.");
    foreach (var (why, n) in dl.OrderByDescending(x => x.Value)) R($"  dropped {n,6}  {why}");
}
var keptAll = kept.SelectMany(k => k).ToList();
if (keptAll.FirstOrDefault(o => IsDigipick(o.Base.FormKey) || o.Base.FormKey == memorialHelmet) is { } loot)
    throw new Exception($"{loot.FormKey} ({Ed(loot.Base.FormKey)}) is still in the copy: no Digipick or Va'ruun Memorial Helmet may be kept (0.6.0)");
R($"\nLoot left out (0.6.0): {digipicksDropped} Digipicks and {helmetsDropped} Va'ruun Memorial Helmets. Check: none is left in the copy.");
if (liftPlugsDropped.Count(k => levelOf[k] == 4) != 2) throw new Exception("Pinnacle Park: expected the wall plug and the block in front of the Citadel Lift to be left out (0.0.26)");
if (!liftPlugsDropped.Any(k => levelOf[k] == 4)) throw new Exception("Pinnacle Park: no wall plug found in the Citadel Lift elevator's doorway (the 0.0.24 test was shut in the car by one)");
R($"Lift doorways (0.0.25, 0.0.26): wall plugs and blocks left out at {string.Join(", ", liftPlugsDropped.Select(k => $"{k.ID:X6} on {levels[levelOf[k]].Name.Replace("Scaled Citadel - ", "")}"))}.");
if (hallPane == null) throw new Exception("Reactor Level: the glass pane for the pod hall opening (Neon_Ext_Glass_01 at 108.8, -21.0, -1.0) isn't in the source");
// 0.0.12: what stays of the Vortex: props (pods, modulators, lights, animated blobs in the labs). None may be a wall.
if (keptAll.FirstOrDefault(IsVortexWall) is { } vw) throw new Exception($"Vortex wall {vw.FormKey} ({Ed(vw.Base.FormKey)}) is still in the copy");
R("\nVortex objects kept (props; their base scripts):");
foreach (var g in keptAll.Where(o => Ed(o.Base.FormKey).Contains("Vortex", StringComparison.OrdinalIgnoreCase)).GroupBy(o => o.Base.FormKey).OrderBy(g => Ed(g.Key)))
{
    var scripts = cache.TryResolve<IStarfieldMajorRecordGetter>(g.Key, out var vb) && vb is IHaveVirtualMachineAdapterGetter hv && hv.VirtualMachineAdapter is { } vm
        ? string.Join(", ", vm.Scripts.Select(s => s.Name)) : "none";
    R($"  {g.Count(),3}  {Ed(g.Key)} ({string.Join(", ", g.GroupBy(o => levelOf[o.FormKey]).Select(x => $"{x.Count()} on level {x.Key + 1}"))}): {scripts}");
}

// ---- copied bases with scripts (0.6.0) ------------------------------------------------------------------------
// Audit 2026-12-08, finding 1: ten copied Shattered Space computers kept their menus' script fragments, and one
// ("Override Lockdown" on the Research Level's facilities computer, menu 025347) sets The Descent's stage 450, which
// sets The Scaled Citadel's. Copied references never keep a script of their own (the copy pass clears them), but a
// base's scripts and its terminal menus' fragments come with the base. So:
//   - every copied terminal whose base or any menu reachable from it has a script gets a terminal of ours with the
//     same look, body texts and reading entries, no scripts at all, and no menu item that ran a fragment; a terminal
//     with nothing left to read becomes a static of ours with its model;
//   - the Vortex pods (SFBGS001LC06PodRoomPodScript: it waits for the real quest's PodRoomStartup event to play its
//     opening; nothing else) get a script-free base of ours;
//   - after the copy, the build stops if any copied reference's base, or a terminal menu reachable from it, carries a
//     script fragment or a script property that points at a quest (the check below lists what it allows and why).
var ownBaseFor = new Dictionary<FormKey, FormKey>();
var ownBasesPlaced = new Dictionary<FormKey, int>();
IAVirtualMachineAdapterGetter? VmOf(FormKey fk) => cache.TryResolve<IStarfieldMajorRecordGetter>(fk, out var r) && r is IHaveVirtualMachineAdapterGetter hv ? hv.VirtualMachineAdapter : null;
bool HasFragments(IAVirtualMachineAdapterGetter? vm) => vm is IVirtualMachineAdapterIndexedGetter vi && vi.ScriptFragments is { } fr && fr.Fragments.Count > 0;
bool PointsAtQuest(IAVirtualMachineAdapterGetter? vm) => vm != null && vm.EnumerateFormLinks().Any(l => cache.TryResolve<IQuestGetter>(l.FormKey, out _));
// Every terminal menu reachable from a terminal's desktop menu (submenus), each once.
List<ITerminalMenuGetter> MenuTree(FormKey first)
{
    var seen = new List<ITerminalMenuGetter>(); var todo = new Stack<FormKey>(); todo.Push(first);
    while (todo.Count > 0)
    {
        var k = todo.Pop();
        if (k.IsNull || seen.Any(x => x.FormKey == k) || !cache.TryResolve<ITerminalMenuGetter>(k, out var tm)) continue;
        seen.Add(tm);
        foreach (var it in tm.MenuItems ?? []) if (it.Target is ITerminalMenuItemSubmenuGetter sm && !sm.Submenu.IsNull) todo.Push(sm.Submenu.FormKey);
    }
    return seen;
}
string Short(string? edid) => (edid ?? "").Replace("SFBGS001LC06_", "").Replace("SFBGS001_", "");
var termNext = 0xA00u; var menuNext = 0xA40u;
var menuCopies = new Dictionary<FormKey, TerminalMenu>();
var termNotes = new List<string>();
FormKey CopyMenu(FormKey srcKey, List<string> dropped)
{
    if (menuCopies.TryGetValue(srcKey, out var done)) return done.FormKey;
    var src = cache.Resolve<ITerminalMenuGetter>(srcKey);
    var m = Own((TerminalMenu)src.Duplicate(FK(menuNext++)), "BejVSC_TermMenu_" + Short(src.EditorID));
    menuCopies[srcKey] = m;
    var fragIds = (src.VirtualMachineAdapter?.ScriptFragments?.Fragments ?? []).Select(f => (int)f.FragmentIndex).ToHashSet();
    m.VirtualMachineAdapter = null;
    mod.TerminalMenus.Add(m);
    foreach (var it in (m.MenuItems ?? []).ToList())
    {
        if (fragIds.Remove(it.ID)) { m.MenuItems!.Remove(it); dropped.Add($"\"{it.Text?.String}\" in {src.EditorID}"); continue; }
        if (it.Target is TerminalMenuItemSubmenu sm && !sm.Submenu.IsNull) sm.Submenu.SetTo(CopyMenu(sm.Submenu.FormKey, dropped));
    }
    if (fragIds.Count > 0) throw new Exception($"{src.EditorID}: script fragments for menu items {string.Join(", ", fragIds)} match no item");
    return m.FormKey;
}
foreach (var tb in keptAll.Select(o => o.Base.FormKey).Distinct().Where(k => cache.TryResolve<ITerminalGetter>(k, out _)).OrderBy(k => k.ID))
{
    var t = cache.Resolve<ITerminalGetter>(tb);
    var tree = MenuTree(t.Menu.FormKey);
    if (t.VirtualMachineAdapter == null && tree.All(m => m.VirtualMachineAdapter == null)) { termNotes.Add($"{t.EditorID}: no scripts, kept as it is"); continue; }
    var readable = tree.Sum(m => (m.BodyTexts?.Count ?? 0) + (m.MenuItems ?? []).Count(i => i.Target is ITerminalMenuItemDisplayTextGetter or ITerminalMenuItemDataslateGetter));
    var count = keptAll.Count(o => o.Base.FormKey == tb);
    if (readable == 0)
    {
        var st = Own(new Static(FK(termNext++), StarfieldRelease.Starfield), "BejVSC_TermProp_" + Short(t.EditorID));
        st.Model = t.Model?.DeepCopy(); st.ObjectBounds = t.ObjectBounds.DeepCopy();
        mod.Statics.Add(st);
        ownBaseFor[tb] = st.FormKey;
        termNotes.Add($"{t.EditorID} [{tb.ID:X6}] x{count}: nothing to read ({tree.Count} menus), now the static {st.EditorID} [{st.FormKey.ID:X}]");
        continue;
    }
    var dropped = new List<string>();
    var nt = Own((Terminal)t.Duplicate(FK(termNext++)), "BejVSC_Term_" + Short(t.EditorID));
    nt.VirtualMachineAdapter = null;
    nt.Menu.SetTo(CopyMenu(t.Menu.FormKey, dropped));
    mod.Terminals.Add(nt);
    ownBaseFor[tb] = nt.FormKey;
    termNotes.Add($"{t.EditorID} [{tb.ID:X6}] x{count} -> {nt.EditorID} [{nt.FormKey.ID:X}]: {tree.Count} menus, {readable} texts to read; scripts gone ({string.Join(", ", (t.VirtualMachineAdapter?.Scripts ?? []).Select(s => s.Name).DefaultIfEmpty("none on the base"))}); " +
        $"items that ran a fragment, left out: {(dropped.Count == 0 ? "none" : string.Join("; ", dropped))}");
}
if (termNext > 0xA40 || menuNext > 0xB00) throw new Exception("the own terminal or menu IDs overflow their ranges");
// The Vortex pods: the game's pod with its model, animation graph and effects, without the pod room script.
var vortexPodSrc = V<IActivatorGetter>(ss, "SFBGS001_MQ06_VortexPod01_Opti01_Activator");
if (VmOf(vortexPodSrc.FormKey)?.Scripts.Select(s => s.Name).SingleOrDefault() is not { } podScript || !podScript.Equals("DLC001:SFBGS001LC06PodRoomPodScript", StringComparison.OrdinalIgnoreCase))
    throw new Exception("the Vortex pod's base no longer carries exactly the pod room script; check what its scripts do before copying it");
var podProp = Own((Activator)vortexPodSrc.Duplicate(FK(0x940)), "BejVSC_VortexPodProp");
podProp.VirtualMachineAdapter = null;
mod.Activators.Add(podProp);
ownBaseFor[vortexPodSrc.FormKey] = podProp.FormKey;
R($"\nCopied bases with scripts (0.6.0): {keptAll.Count(o => o.Base.FormKey == vortexPodSrc.FormKey)} Vortex pods -> {podProp.EditorID} [{podProp.FormKey.ID:X}] (no script; soldier pods and the lower-tier device get theirs below). Terminals:");
foreach (var n in termNotes) R($"  {n}");

// ---- own records ----------------------------------------------------------------------------------------------
var controller = Own(new Quest(FK(0x800), StarfieldRelease.Starfield), "BejVSC_Quest");
controller.UnusedConditions = new(); controller.Aliases = new();
controller.Data = new QuestData { Flags = Quest.Flag.StartGameEnabled | Quest.Flag.StartsEnabled, Priority = 50 };
controller.Aliases.Add(new QuestReferenceAlias { ID = 0, Name = "Player", ForcedReference = new FormLinkNullable<IPlacedGetter>(player), ALFG = 0, VoiceTypes = nullVoice });
// 0.0.15 (2026-12-07: an auto-loot mod took the note off the wayshrine 86 s after it was placed, unread, so the
// quest never started): the note lies in a quest-object alias until it is picked up or read. Auto-looters skip quest
// items (IsQuestItem, "a quest holds it"); the script clears the alias once the note is in a pocket.
controller.Aliases.Add(new QuestReferenceAlias { ID = 1, Name = "PilgrimsNote", Flags = AQuestAlias.Flag.Optional | AQuestAlias.Flag.QuestObject, ALFG = 0, VoiceTypes = nullVoice });
mod.Quests.Add(controller);

var passage = Own(new Quest(FK(0x801), StarfieldRelease.Starfield), "BejVSC_PassageQuest");
passage.Name = "The Hidden Passage";
passage.UnusedConditions = new(); passage.Aliases = new();
passage.Data = new QuestData { Flags = 0, Priority = 50 };
passage.QuestType.SetTo(V<IKeywordGetter>(sf, "QuestTypeSideQuest"));
passage.Aliases.Add(new QuestReferenceAlias { ID = 0, Name = "HiddenDoor", Flags = AQuestAlias.Flag.Optional, ALFG = 0, VoiceTypes = nullVoice });
QuestStage Stage(ushort i, string? log, QuestLogEntry.Flag flags = 0) => new() { Index = i, LogEntries = { new QuestLogEntry { Entry = log, Flags = flags } } };
passage.Stages.Add(Stage(10, "A pilgrim's note speaks of a forgotten service passage into the Scaled Citadel: a hatch hidden in the ground among the rocks outside Dazra's city wall."));
// 0.0.13 (user, 2026-12-07): say that leaving finishes the visit.
passage.Stages.Add(Stage(20, "I found the hidden passage. The Scaled Citadel is quiet. I can explore it at my own pace. Leaving by the door named Dazra ends this visit, but the passage stays open, so I can come back."));
// 0.0.6: The Gateway Endures. 30 = the pop-up near the door after the Citadel fell; 110 = back out after such a visit.
passage.Stages.Add(Stage(30, "The Scaled Citadel was destroyed, yet the hidden door still stands. Something lies beyond it."));
// 0.0.5: the Citadel was destroyed before the player went in (the controller sets 90 then, 100 only after a visit).
passage.Stages.Add(Stage(90, "The Scaled Citadel is gone, and the hidden passage with it.", QuestLogEntry.Flag.CompleteQuest));
passage.Stages.Add(Stage(100, "I walked the halls of the Scaled Citadel while it still stood.", QuestLogEntry.Flag.CompleteQuest));
passage.Stages.Add(Stage(110, "I passed through the gateway and walked the halls of a Scaled Citadel that should no longer exist.", QuestLogEntry.Flag.CompleteQuest));
passage.Objectives.Add(new QuestObjective { Index = 10, DisplayText = "Find the hidden passage to the Scaled Citadel", Targets = { new QuestObjectiveTarget { AliasID = 0 } } });
passage.Objectives.Add(new QuestObjective { Index = 20, DisplayText = "Explore the Scaled Citadel, then leave by the door named Dazra" });
mod.Quests.Add(passage);

// 0.0.8 (user, 2026-12-06, "NEED A WAY OUT"): an activity the controller starts on every visit and stops on the way
// out. Its marker is on the exit door (BejVSC_ExitDoorRef 0x808, persistent), so it leads there from any level.
var exitQuest = Own(new Quest(FK(0x81F), StarfieldRelease.Starfield), "BejVSC_ExitQuest");
exitQuest.Name = "Exit the Scaled Citadel";
exitQuest.UnusedConditions = new(); exitQuest.Aliases = new();
exitQuest.Data = new QuestData { Flags = 0, Priority = 50 };
exitQuest.QuestType.SetTo(V<IKeywordGetter>(sf, "QuestTypeActivities"));
// 0.0.11 (user, 2026-12-07): the alias is ExitWay. It starts on the exit door, and on the other levels the controller
// moves it to that level's Citadel Lift, whose menu names the exit, so the marker never points at a plain elevator.
exitQuest.Aliases.Add(new QuestReferenceAlias { ID = 0, Name = "ExitWay", ForcedReference = new FormLinkNullable<IPlacedGetter>(FK(0x808)), ALFG = 0, VoiceTypes = nullVoice });
exitQuest.Stages.Add(Stage(10, "Take the Citadel Lift to the Grand Foyer on the Main Level, then leave by the door named Dazra."));
exitQuest.Objectives.Add(new QuestObjective { Index = 10, DisplayText = "Exit the Scaled Citadel", Targets = { new QuestObjectiveTarget { AliasID = 0 } } });
mod.Quests.Add(exitQuest);
// 0.6.0 (user, 2026-12-08, audit finding 3: after the first visit nothing marked the hatch, about 340 m from the
// wayshrine): an activity the controller runs while the player is outside the copy, the passage is open and the hatch
// stands, once The Hidden Passage is done. Its alias is filled with the hatch by the script (the hatch is placed at run time).
var returnQuest = Own(new Quest(FK(0x930), StarfieldRelease.Starfield), "BejVSC_ReturnQuest");
returnQuest.Name = "Return to the Scaled Citadel";
returnQuest.UnusedConditions = new(); returnQuest.Aliases = new();
returnQuest.Data = new QuestData { Flags = 0, Priority = 40 };
returnQuest.QuestType.SetTo(V<IKeywordGetter>(sf, "QuestTypeActivities"));
returnQuest.Aliases.Add(new QuestReferenceAlias { ID = 0, Name = "ReturnWay", Flags = AQuestAlias.Flag.Optional, ALFG = 0, VoiceTypes = nullVoice });
returnQuest.Stages.Add(Stage(10, "The hidden passage into the Scaled Citadel is still open: a hatch in the ground among the rocks outside Dazra's city wall, to the southwest."));
returnQuest.Objectives.Add(new QuestObjective { Index = 10, DisplayText = "Return to the hidden passage outside Dazra's wall", Targets = { new QuestObjectiveTarget { AliasID = 0 } } });
mod.Quests.Add(returnQuest);

// 0.0.5: a Text slate (the first DataSlate01 book was an audio slate with a news-interview header), with no headers.
var slateTemplate = sf.Books.FirstOrDefault(b => b.Model?.File.GivenPath == @"Items\DataSlate\DataSlate01.nif" && b.ObjectBounds != null
    && b.VirtualMachineAdapter == null && b.DataSlateType == Book.DataSlateTypeEnum.Text) ?? throw new Exception("Starfield.esm has no plain Text slate with the DataSlate01 model");
R($"slate template: {slateTemplate.EditorID} {slateTemplate.FormKey}");
var slate = Own((Book)slateTemplate.Duplicate(FK(0x802)), "BejVSC_Slate");
slate.Name = "Pilgrim's Note";
slate.DataSlateType = Book.DataSlateTypeEnum.Text;
slate.DataSlateHeaderLeft = null; slate.DataSlateHeaderRight = null;
slate.Text = ("To whoever finds this,\n\nI came to Dazra to see the Scaled Citadel with my own eyes, and they told me no one walks its halls but the House and its zealots.\n\n" +
    "But the old service passages are not all sealed. Outside the city wall to the southwest, a hatch lies in the ground at the foot of an outcrop of rock. The guards walk past it every day without a second look. " +
    "It leads up into the Citadel itself.\n\nI walked the Crusader's Hall alone. I read every plaque. I sat in the Speaker's Hall and listened to the quiet.\n\n" +
    "Go while you can. Places like this do not last.\n\n- A pilgrim").Replace("\n", "\r\n");   // CRLF, as vanilla book text
slate.Description = null; slate.FeaturedItemMessage.Clear(); slate.Scene.Clear(); slate.Value = 0; slate.Weight = 0;
mod.Books.Add(slate);

var vanillaDoor = V<IDoorGetter>(ss, "CitadelIntRmSmWallMid_DoorA00b_Load");
Activator DoorActivator(uint id, string edid, string name)
{
    var a = Own(new Activator(FK(id), StarfieldRelease.Starfield), edid);
    a.Name = name;
    a.Model = vanillaDoor.Model?.DeepCopy() ?? throw new Exception("the Citadel door has no model");
    a.ObjectBounds = vanillaDoor.ObjectBounds?.DeepCopy();
    a.ActivateTextOverride = "Enter";
    mod.Activators.Add(a);
    return a;
}
var hiddenDoor = DoorActivator(0x803, "BejVSC_HiddenDoor", "Hidden Passage");
hiddenDoor.Model = hatchBase.Model?.DeepCopy() ?? throw new Exception("GenHatch_Door01 has no model");   // 0.0.19: a hatch on the ground
hiddenDoor.ObjectBounds = new ObjectBounds { First = new P3Float(-(float)hatchHalf, -(float)hatchHalf, -0.5f), Second = new P3Float((float)hatchHalf, (float)hatchHalf, 0.5f) };
hiddenDoor.ActivateTextOverride = "Open";
var exitDoor = DoorActivator(0x804, "BejVSC_ExitDoor", "Dazra");   // reads "Open Dazra", like the game's own load doors
exitDoor.ActivateTextOverride = "Open";

// 0.0.8: one location for the whole copy (the script's "inside" test is IsInLocation on it), one child per level.
var location = Own(new Location(FK(0x806), StarfieldRelease.Starfield), "BejVSC_CitadelLocation");
location.Name = "Scaled Citadel (Hidden Passage)";
// 0.6.0 (audit 2026-12-08, finding 2): a child of Va'ruun'kai, not of Dazra, so nothing in the game takes the copy for
// Dazra (with Early Access the player can be inside before the story reaches the city).
location.ParentLocation.SetTo(V<ILocationGetter>(ss, "SKavnyk_PKavnykI_MVaruunKai"));
mod.Locations.Add(location);

// The cells: each source's own fields (lighting, image space, acoustics, music, traversals), our location, no refs
// yet. Interior cells group by the last digit of the FormID (block) and the one before it (sub-block).
var cells = new Cell[levels.Length];
for (var li = 0; li < levels.Length; li++)
{
    var l = levels[li];
    var loc = Own(new Location(FK(l.LocId), StarfieldRelease.Starfield), $"BejVSC_Citadel0{li + 1}Location");
    loc.Name = l.Name;
    loc.ParentLocation.SetTo(location);
    mod.Locations.Add(loc);
    var c = cells[li] = (Cell)srcCells[li].Duplicate(FK(l.CellId));
    c.EditorID = $"BejVSC_Citadel0{li + 1}";
    c.FormVersion = Plugin.CkFormVersion;
    c.Persistent.Clear(); c.Temporary.Clear(); c.NavigationMeshes.Clear();
    c.Location.SetTo(loc);
    c.Name = l.Name;
    var blockNo = (int)(l.CellId % 10); var subNo = (int)((l.CellId / 10) % 10);
    var block = mod.Cells.Records.FirstOrDefault(b => b.BlockNumber == blockNo);
    if (block == null) { block = new CellBlock { BlockNumber = blockNo, GroupType = GroupTypeEnum.InteriorCellBlock }; mod.Cells.Records.Add(block); }
    var sub = block.SubBlocks.FirstOrDefault(s => s.BlockNumber == subNo);
    if (sub == null) { sub = new CellSubBlock { BlockNumber = subNo, GroupType = GroupTypeEnum.InteriorCellSubBlock }; block.SubBlocks.Add(sub); }
    sub.Cells.Add(c);
}
var cell = cells[0];   // the Main Level: the entry marker and the exit door

// 0.0.4: both refs carry the Persistent flag (0x400). Mutagen writes the cell's Persistent list into the persistent
// group but never sets the flag; without it the game doesn't load the ref at startup, so the script property bound to
// it is None ("cannot be bound because <nullptr form> (10000807)", Papyrus log 2026-11-16) and MoveTo fails. Every
// vanilla ref in a persistent group has the flag (Starfield.esm + ShatteredSpace.esm: 56,324 of 56,324).
const int PersistentFlag = 0x400;
var xmarker = V<IStaticGetter>(sf, "XMarkerHeading");
var entry = Own(new PlacedObject(FK(0x807), StarfieldRelease.Starfield), "BejVSC_EntryMarkerRef");
entry.Base.SetTo(xmarker.FormKey); entry.Position = arrival.Position; entry.Rotation = arrival.Rotation;
entry.MajorRecordFlagsRaw |= PersistentFlag;
cell.Persistent.Add(entry);
var exitRef = Own(new PlacedObject(FK(0x808), StarfieldRelease.Starfield), "BejVSC_ExitDoorRef");
exitRef.MajorRecordFlagsRaw |= PersistentFlag;   // like the vanilla front door 00D6C8 it replaces
exitRef.Base.SetTo(exitDoor.FormKey); exitRef.Position = frontDoorGetter is IPlacedObjectGetter fd ? fd.Position : throw new Exception("front door is not an object");
exitRef.Rotation = fd.Rotation; exitRef.Scale = fd.Scale;
cell.Persistent.Add(exitRef);

// 0.0.2: early access and the failsafe. Fixed keys, so the debug option and the group keep 0x810/0x811.
var optEarly = GameplayOptions.Bool(mod, "BejVSC_Option_EarlyAccess", "Early Access to Va'ruun'kai",
    "Shows the Kavnyk system on the star map before \"What Remains\" reveals it, opens the hidden passage to the Scaled Citadel " +
    "at once, and gives the Pilgrim's Token. You can land on Va'ruun'kai, but Dazra's gate stays shut until \"The Promised, Broken\". " +
    "Turning it off hides Kavnyk again unless a quest has revealed it.", false, FK(0x809));
var optGive = GameplayOptions.Bool(mod, "BejVSC_Option_GiveFailsafe", "Give the Pilgrim's Token",
    "Gives the Pilgrim's Token, a failsafe Aid item. Used on Va'ruun'kai, it starts \"The Promised, Broken\" if Shattered Space's " +
    "story hasn't reached Dazra, skipping the Oracle station in \"What Remains\".", false, FK(0x80A));
// 0.0.6 (user, 2026-12-06): The Gateway Endures, with a fixed key after the locked IDs (0x812-0x81C are messages).
var optGateway = GameplayOptions.Bool(mod, "BejVSC_Option_Gateway", "The Gateway Endures",
    "The hidden door outside Dazra still opens onto the Scaled Citadel after it is destroyed in Shattered Space, including when " +
    "another mod finishes the story for you. Turned on after the end, it reopens the passage. Turning it off closes it again.", true, FK(0x81D));   // 0.6.2 (user, 2026-12-08): on by default, so a save past the ending still finds the passage
var optDebug = GameplayOptions.Debug(mod, "BejVSC_Option_Debug", "Visit the Scaled Citadel's log lines on screen: the passage opening and closing, each trip in and out, early access, the gateway and the Pilgrim's Token");
// 0.0.9 (user, 2026-12-06): the Citadel Residents setting. One choice, so the two groups can't both be on and fight.
var optResidents = GameplayOptions.Choice(mod, "BejVSC_Option_Residents", "Citadel Residents",
    "Who you meet in your copy of the Scaled Citadel. The change takes effect at once, also while you are inside.",
    [("None", "The Citadel stands empty."),
     ("Friendly", "Va'ruun citizens, scientists, healers, pilgrims and wardens go about their day. Before Shattered Space's story ends they greet you with suspicion, and after it they greet you as a friend."),
     ("Hostile", "Zealots, Vortex Phantoms and the Citadel's robots attack you. Like any dungeon, they come back when the Citadel resets.")],
    1, FK(0x829));   // 0.0.12 (user, 2026-12-07): Friendly by default
// 0.6.2 (user, 2026-12-08): for slower PCs, a switch that leaves out most of the residents (see "residents" below).
var optFewer = GameplayOptions.Bool(mod, "BejVSC_Option_FewerResidents", "Fewer Residents",
    "For slower PCs. Leaves out about two-thirds of the residents walking around and about half of the prayer groups and " +
    "seated residents, so no level has more than about 50, in both Friendly and Hostile. The change takes effect at once, also while you are inside.", false, FK(0x931));
GameplayOptions.Group(mod, "BejVSC_Options", "Visit the Scaled Citadel", [optEarly, optGive, optGateway, optResidents, optFewer, optDebug]);

// Each group hangs on its own enable marker in the Main Level; both start disabled, and the controller turns on the
// chosen one. Enable parents work across cells when the parent is persistent (the game's own Citadel markers do it).
PlacedObject GroupMarker(uint id, string edid, float dx)
{
    var m = Own(new PlacedObject(FK(id), StarfieldRelease.Starfield), edid);
    m.Base.SetTo(V<IStaticGetter>(sf, "XMarker").FormKey);
    m.Position = new P3Float(arrival.Position.X + dx, arrival.Position.Y, arrival.Position.Z);
    m.MajorRecordFlagsRaw |= PersistentFlag | 0x800;     // persistent, initially disabled
    cell.Persistent.Add(m);
    return m;
}
var friendlyMarker = GroupMarker(0x82A, "BejVSC_FriendlyEnableRef", 1f);
var hostileMarker = GroupMarker(0x82B, "BejVSC_HostileEnableRef", -1f);
// 0.6.2: the residents Fewer Residents leaves out hang on a second marker per group; the controller turns it on with
// its group only while the switch is off.
var friendlyExtraMarker = GroupMarker(0x933, "BejVSC_FriendlyExtraEnableRef", 2f);
var hostileExtraMarker = GroupMarker(0x934, "BejVSC_HostileExtraEnableRef", -2f);

// Friendly residents are our copies of Dazra's generic NPCs: the same faces, voices and DazraGeneric factions (so the
// game's Dazra greetings pick suspicious or friendly lines by the story's state), with one change: their packages
// point at Dazra's own furniture and patrols, so the copies sandbox where they stand (DefaultSandboxEditorLocation).
var sandboxPkg = V<IPackageGetter>(sf, "DefaultSandboxEditorLocation").FormKey;
string[] friendlyNames =
{
    "GenericDazraCitizen_Female01", "GenericDazraCitizen_Female02", "GenericDazraCitizen_Female03", "GenericDazraCitizen_Female04",
    "GenericDazraCitizen_Female05", "GenericDazraCitizen_Female06", "GenericDazraCitizen_Female07", "GenericDazraCitizen_Female08",
    "GenericDazraCitizen_Male01", "GenericDazraCitizen_Male02", "GenericDazraCitizen_Male03", "GenericDazraCitizen_Male04",
    "GenericDazraCitizen_Male05", "GenericDazraCitizen_Male06", "GenericDazraCitizen_Male07", "GenericDazraCitizen_Male08",
    "GenericDazraFemaleChild", "GenericDazraMaleChild",
    "GenericMourningDeviceScientist_Female02", "GenericMourningDeviceScientist_Female04", "GenericMourningDeviceScientist_Female06",
    "GenericMourningDeviceScientist_Male03", "GenericMourningDeviceScientist_Male05", "GenericMourningDeviceScientist_Male07",
    "GenericMedicalStaff_Female02", "GenericMedicalStaff_Female05", "GenericMedicalStaff_Female06", "GenericMedicalStaff_Male05", "GenericMedicalStaff_Male08",
    "GenericPilgrim_WNPC_Female01", "GenericPilgrim_WNPC_Female05", "GenericPilgrim_WNPC_Male05", "GenericPilgrim_WNPC_Male07",
    "GenericPilgrim_Shrine_Female01", "GenericPilgrim_Shrine_Female05", "GenericPilgrim_Shrine_Male05", "GenericPilgrim_Shrine_Male07",
    "GenericSoldier_Female02", "GenericSoldier_Female04", "GenericSoldier_Female07", "GenericSoldier_Male02", "GenericSoldier_Male04",
    "GenericSoldier_Male06", "GenericSoldier_Male07",
};
var dazraFactions = ss.Factions.Where(f => f.EditorID?.StartsWith("SFBGS001_DazraGeneric") == true).Select(f => f.FormKey).ToHashSet();
var friendlyBases = new List<FormKey>();
for (var i = 0; i < friendlyNames.Length; i++)
{
    var src0 = V<INpcGetter>(ss, "SFBGS001_" + friendlyNames[i]);
    if (src0.VirtualMachineAdapter != null) throw new Exception($"{src0.EditorID} has scripts; check them before copying it");
    if (!src0.Factions.Any(f => dazraFactions.Contains(f.Faction.FormKey))) throw new Exception($"{src0.EditorID} is in no DazraGeneric faction, so it wouldn't get Dazra's greetings");
    var n = Own((Npc)src0.Duplicate(FK(0x830 + (uint)i)), "BejVSC_Res_" + friendlyNames[i].Replace("Generic", ""));
    n.Packages.Clear();
    n.Packages.Add(new FormLink<IPackageGetter>(sandboxPkg));
    mod.Npcs.Add(n);
    friendlyBases.Add(n.FormKey);
}
// 0.0.11 (user, 2026-12-07: "More generic NPCs?"): Dazra's laborers and the MS01 scientist. A kind that fails the same
// checks is skipped and named in the report rather than stopping the build.
string[] moreFriendly = { "GenericLaborer_Female04", "GenericLaborer_Female06", "GenericLaborer_Male04", "GenericLaborer_Male08", "MS01_VaruunCitizen_Scientist" };
var scientistBases = new List<FormKey>();
for (var i = 0; i < moreFriendly.Length; i++)
{
    var src0 = ss.Npcs.FirstOrDefault(n => n.EditorID == "SFBGS001_" + moreFriendly[i]);
    var why = src0 == null ? "not in ShatteredSpace.esm" : src0.VirtualMachineAdapter != null ? "has scripts"
        : !src0.Factions.Any(f => dazraFactions.Contains(f.Faction.FormKey)) ? "in no DazraGeneric faction (no Dazra greetings)" : null;
    if (why != null) { R($"friendly kind SFBGS001_{moreFriendly[i]} skipped: {why}"); continue; }
    var n = Own((Npc)src0!.Duplicate(FK(0x8A0 + (uint)i)), "BejVSC_Res_" + moreFriendly[i].Replace("Generic", ""));
    n.Packages.Clear();
    n.Packages.Add(new FormLink<IPackageGetter>(sandboxPkg));
    mod.Npcs.Add(n);
    friendlyBases.Add(n.FormKey);
}
// The Reactor Level's residents: scientists and healers.
foreach (var n in mod.Npcs.Where(n => n.EditorID!.StartsWith("BejVSC_Res_") && (n.EditorID.Contains("Scientist") || n.EditorID.Contains("MedicalStaff")))) scientistBases.Add(n.FormKey);
// 0.0.11 (user, 2026-12-07: "groups of worshippers in prayer"): Dazra's shrines use the Va'ruun prayer furniture
// markers, kneeling and standing. Each worshipper is a copy of a Penitent Citizen or pilgrim whose one package sits it
// in the furniture its reference links to (DefaultSitLinkedRefAllowHellos, so it still greets you).
var sitLinkedPkg = V<IPackageGetter>(sf, "DefaultSitLinkedRefAllowHellos").FormKey;
string[] worshipperNames = { "GenericPilgrim_Shrine_Female01", "GenericPilgrim_Shrine_Male07", "GenericPilgrim_Shrine_Female05", "GenericPilgrim_Shrine_Male05",
    "GenericPilgrim_WNPC_Female01", "GenericPilgrim_WNPC_Male05", "GenericPilgrim_WNPC_Female05", "GenericPilgrim_WNPC_Male07" };
var worshipperBases = new List<FormKey>();
for (var i = 0; i < worshipperNames.Length; i++)
{
    var src0 = V<INpcGetter>(ss, "SFBGS001_" + worshipperNames[i]);
    if (src0.VirtualMachineAdapter != null) throw new Exception($"{src0.EditorID} has scripts; check them before copying it");
    if (!src0.Factions.Any(f => dazraFactions.Contains(f.Faction.FormKey))) throw new Exception($"{src0.EditorID} is in no DazraGeneric faction, so it wouldn't get Dazra's greetings");
    var n = Own((Npc)src0.Duplicate(FK(0x8B0 + (uint)i)), "BejVSC_Worshipper_" + worshipperNames[i].Replace("GenericPilgrim_", ""));
    n.Packages.Clear();
    n.Packages.Add(new FormLink<IPackageGetter>(sitLinkedPkg));
    mod.Npcs.Add(n);
    worshipperBases.Add(n.FormKey);
}
// 0.0.14 (user, 2026-12-07: "more sitting NPCs to the very large open spaces that have many open benches and chairs",
// such as the Speaker's Hall's amphitheater): copies of Dazra's citizens whose one package sits them in the furniture
// their reference links to, like the worshippers.
string[] sitterNames = { "GenericDazraCitizen_Female01", "GenericDazraCitizen_Male02", "GenericDazraCitizen_Female03", "GenericDazraCitizen_Male04",
    "GenericDazraCitizen_Female05", "GenericDazraCitizen_Male06", "GenericDazraCitizen_Female07", "GenericDazraCitizen_Male08" };
var sitterBases = new List<FormKey>();
for (var i = 0; i < sitterNames.Length; i++)
{
    var src0 = V<INpcGetter>(ss, "SFBGS001_" + sitterNames[i]);
    var n = Own((Npc)src0.Duplicate(FK(0x8C0 + (uint)i)), "BejVSC_Sitter_" + sitterNames[i].Replace("GenericDazra", ""));
    n.Packages.Clear();
    n.Packages.Add(new FormLink<IPackageGetter>(sitLinkedPkg));
    mod.Npcs.Add(n);
    sitterBases.Add(n.FormKey);
}
var seatKeywords = new[] { "AnimFurnChair", "AnimFurnBench" }.Select(k => V<IKeywordGetter>(sf, k).FormKey).ToHashSet();
var kneelMarker = V<IFurnitureGetter>(ss, "SFBGS001_Kneeling_Varuun_Prayer_FurnitureMarker").FormKey;
var standMarker = V<IFurnitureGetter>(ss, "SFBGS001_Standing_Varuun_Prayer_FurnitureMarker").FormKey;
// Hostile residents use the game's enemies unchanged. Left out: the Ambush versions (they wait for the battle's ambush
// markers) and the Redeemed (its script makes every one legendary, a loot farm in a Citadel that resets).
var hostileBases = new[] { "SFBGS001_LvlVortexPhantom_Assault_Aggro", "SFBGS001_LvlVortexPhantom_Charger_Aggro", "SFBGS001_LvlVortexPhantom_Sniper_Aggro",
        "SFBGS001_LvlVortexPhantom_Heavy_Aggro", "SFBGS001_LvlVaruunZealot_Aggro", "SFBGS001_LvlVaruunZealot_Charger_Aggro",
        "SFBGS001_LvlVaruunZealot_Sniper_Aggro", "SFBGS001_LvlVaruunZealot_Heavy_Aggro",
        "SFBGS001LC06_LvlRobotModelA_VaruunCitadel_Aggro", "SFBGS001LC06_LvlRobotModelS_Melee_VaruunCitadel" }
    .Select(e => V<INpcGetter>(ss, e).FormKey).ToList();
if (optDebug.FormKey.ID != 0x810) throw new Exception($"BejVSC_Option_Debug moved to {optDebug.FormKey.ID:X}");

// 0.0.5: on-screen text as Message records (Debug.Notification and Debug.MessageBox show nothing on Xbox and
// PlayStation). The script property of each has the message's EditorID. Messages can't fill in text, so each
// refusal of the Pilgrim's Token has its own.
const string ResultLog = "The Pilgrim's Token has been returned. On PC, the Papyrus log has the details (lines starting with VSC:).";
var messages = new List<Message>
{
    Messages.Hud(mod, "BejVSC_Msg_WhatRemainsSkipped", "\"What Remains\" was skipped: you already reached Va'ruun'kai.", 4),
    Messages.Box(mod, "BejVSC_Msg_RefuseStoryOver", "Shattered Space's story is already over, so the Pilgrim's Token has nothing to do."),
    Messages.Box(mod, "BejVSC_Msg_RefuseStarted", "\"The Promised, Broken\" has already begun, so the Pilgrim's Token has nothing to do."),
    Messages.Box(mod, "BejVSC_Msg_RefuseWrongPlace", "Use the Pilgrim's Token on Va'ruun'kai, in the Kavnyk system. To see Kavnyk on the star map, turn on Early Access to Va'ruun'kai in Gameplay Options."),
    Messages.Box(mod, "BejVSC_Msg_RefuseCombat", "The Pilgrim's Token can't be used during combat."),
    Messages.Box(mod, "BejVSC_Msg_RefuseOracle", "The Pilgrim's Token can't be used aboard the Oracle station."),
    Messages.Box(mod, "BejVSC_Msg_WhatRemainsFailed", "\"What Remains\" did not complete. " + ResultLog),
    Messages.Box(mod, "BejVSC_Msg_StartFailed", "\"The Promised, Broken\" did not start. " + ResultLog),
    Messages.Box(mod, "BejVSC_Msg_Started", "\"The Promised, Broken\" has begun. Go to the landing pad outside Dazra's gate."),
    Messages.Hud(mod, "BejVSC_Msg_NoteCollapsed", "The passage this note describes has collapsed.", 4),
    Messages.Hud(mod, "BejVSC_Msg_PassageCollapsed", "The passage has collapsed.", 4),
    // 0.0.6: the user's text, word for word (2026-12-06).
    Messages.Box(mod, "BejVSC_Msg_Gateway", "Was the Scaled Citadel truly destroyed? Could an interdimensional gateway still bind this world to it? " +
        "Only by passing through this door can you determine its fate.", key: FK(0x81E)),
    // 0.0.11: a Sealed Door says so when used.
    Messages.Hud(mod, "BejVSC_Msg_Sealed", "This door is sealed.", 3, key: FK(0x884)),
    // 0.0.12: shown once on reaching Dazra; the note waits on a wayshrine beside the hidden door.
    Messages.Hud(mod, "BejVSC_Msg_NoteHint", "A pilgrim has left a note on a wayshrine at the edge of Dazra's landing pad.", 6, key: FK(0x887)),
    // 0.6.2: shown once when the controller first finds the Citadel already fallen, with the gateway on, before any visit.
    Messages.Hud(mod, "BejVSC_Msg_FallenNotice", "The Scaled Citadel has fallen, but a hidden passage outside Dazra's wall may still lead to it. (Gameplay Options: The Gateway Endures.)", 8, key: FK(0x932)),
};

// 0.0.11 (user, 2026-12-07: the menu didn't say which floor has the exit): one lift menu per level. Its text says where
// you are, its buttons are the other levels in order, then Stay here, and the Grand Foyer's button names the exit.
// LiftDestinations[level * 5 + button] is the level that button goes to (-1 = stay); the script reads it.
const string reactorBack = "Stay in the Reactor Level";   // the Reactor menu's last button (0.0.17; wording 0.0.22, the user's)
// 0.0.24: the places of the "Visit" activities (below, with their markers). They are defined here so the lift menus can name them.
var places = new (string Key, string Name, int Level, double X, double Y, double Z, bool Floor)[]
{
    ("SpeakersHall", "the Speaker's Hall", 0, 80.8, 43.1, 6.0, true),            // the hall's seating (its benches' middle)
    ("CrusadersHall", "the Crusader's Hall", 0, 97.3, -2.0, 24.0, false),        // between its signs 04572E and 0A6AD3
    ("HallOfMonuments", "the Hall of Monuments", 0, 131.5, 16.6, 21.8, false),  // its sign 10B507
    ("VortexResearchLab", "the Vortex Research Lab", 1, 23.1, 18.7, -6.0, true), // its terminal
    ("VortexPodRoom", "the Vortex Pod Room", 2, 104.0, -17.3, -2.5, true),        // SFBGS001LC06_03_AnaskoWaitInsidePodRoomMarkerRef
    ("HighCouncilChamber", "the High Council Chamber", 3, 69.2, 27.3, 32.8, false), // between its two signs
    ("AudienceHall", "the Audience Hall", 3, 157.5, -28.4, 42.8, false),          // its sign
    ("AnaskosOffice", "Anasko's Office", 3, 170.1, -0.4, 48.2, true),             // SFBGS001LC06_04_Ascent_AnaskosOfficeComputerRef
    ("AnaskosElevator", "Anasko's Private Elevator", 3, 0, 0, 0, true),           // in front of its door (below)
    ("VortexGate", "the Vortex Gate", 4, -20.7, 24.6, 4.0, true),                 // SFBGS001LC06_05_AnaskoWaitAtVortexGateMarkerRef001
};
string[] levelPhrase = { "on the Main Level", "on the Research Level", "on the Reactor Level", "on the Palace Level", "in Pinnacle Park" };
// 0.0.24 (the user's 0.0.24 test, 2026-12-07: the activities "often lead me to an elevator, and I don't know what floor to take"):
// each lift button names the places of the Visit activities on that level.
string[] liftBase = { "Grand Foyer (Main Level): exit to Dazra", "Research Level", "Reactor Level", "Palace Level", "Pinnacle Park" };
// 0.0.26 (the user's 0.0.25 test: "Long line was turned into small text"): shorter names on the buttons, the user's wording.
var liftShort = new Dictionary<string, string> { ["HighCouncilChamber"] = "High Council", ["AnaskosOffice"] = "Anasko Office", ["AnaskosElevator"] = "Anasko Elevator" };
string[] liftLabels = liftBase.Select((t, d) => t + (d == 0 ? ", " : ": ") + string.Join(", ", places.Where(x => x.Level == d)
    .Select(x => liftShort.TryGetValue(x.Key, out var sh) ? sh : x.Name.StartsWith("the ") ? x.Name[4..] : x.Name))).ToArray();
if (Enumerable.Range(0, liftBase.Length).Any(d => !places.Any(x => x.Level == d))) throw new Exception("a level has no Visit place for its lift button");
string[] liftHere = { "You are in the Grand Foyer on the Main Level, where the door to Dazra is.", "You are on the Research Level.",
    "You are on the Reactor Level.", "You are on the Palace Level.", "You are in Pinnacle Park." };
var liftMenus = new Message[levels.Length];
var liftDestinations = new List<int>();
for (var li = 0; li < levels.Length; li++)
{
    var dests = Enumerable.Range(0, levels.Length).Where(d => d != li).ToList();
    liftMenus[li] = Messages.Box(mod, $"BejVSC_Msg_Lift0{li + 1}", liftHere[li] + " Where do you want to go?", "Citadel Lift",
        dests.Select(d => liftLabels[d]).Append(li == 2 ? reactorBack : "Stay here"), key: FK(li == 0 ? 0x85Cu : 0x880u + (uint)li - 1));
    liftDestinations.AddRange(dests.Append(li == 2 ? 2 : -1));
    if (liftMenus[li].MenuButtons.Count != 5) throw new Exception($"lift menu {li + 1} has {liftMenus[li].MenuButtons.Count} buttons, not 5");
}
// 0.0.11: names for the game's elevators that run between the Palace Level and Pinnacle Park (their floor-name
// Messages show the title as the button text). The six Grand Foyer elevators had only a three-floor FloorNames message
// with no text, and 0.0.10 cut them to two floors, so their buttons had no names.
Message FloorName(uint id, string edid, string text)
{
    var m = Messages.Hud(mod, edid, "", 2, key: FK(id));
    m.Name = text;
    return m;
}
var floorNameOf = new Dictionary<int, Message>
{
    [3] = FloorName(0x885, "BejVSC_Msg_FloorPalace", "Scaled Citadel - Palace Level (Citadel Lift to the exit)"),
    [4] = FloorName(0x886, "BejVSC_Msg_FloorPinnacle", "Scaled Citadel - Pinnacle Park"),
};

// 0.0.10 (user, 2026-12-06): the Citadel Lift. Around the Grand Foyer the game has six ornate doors
// (CitadelIntRmSmWallMid_DoorA00b_Load) and six elevator fronts (ElvGen_..., at z 12) that lead nowhere: no teleport,
// no link. The working elevator parts for those fronts sit 8 m lower, inside the floor. In the copy each dead door
// becomes the lift: an activator with the door's own model whose menu moves the player to the chosen level.
// Every other level gets one lift too: its dead door nearest to its arrival spot.
const int InaccessibleFlag = 0x100;
bool IsDoor(IPlacedObjectGetter o) => cache.TryResolve<IDoorGetter>(o.Base.FormKey, out _);
bool IsFoyerLiftKind(IPlacedObjectGetter o) => o.TeleportDestination == null && !IsElevatorPart(o) && IsDoor(o)
    && (Ed(o.Base.FormKey) == "CitadelIntRmSmWallMid_DoorA00b_Load" || Ed(o.Base.FormKey).StartsWith("ElvGen_", StringComparison.OrdinalIgnoreCase));
// A dead door: the game's Inaccessible flag on the reference (0x100), no teleport, no name, so it shows nothing.
bool IsDeadDoor(IPlacedObjectGetter o) => (o.MajorRecordFlagsRaw & InaccessibleFlag) != 0 && o.TeleportDestination == null && !IsElevatorPart(o) && IsDoor(o);
// 0.0.11 (user, 2026-12-07: "trying to return the way he came might be confusing or broken"): every level has one lift
// of its own, and the lift puts you right in front of it, so the lift behind you takes you back.
//   Main Level: the Foyer lift door nearest the entry marker (the other eleven Foyer lifts work too).
//   Research and Palace: their dead door nearest the spot the door into the level puts you (as in 0.0.10).
//   Reactor and Pinnacle Park have no dead door: 0.0.13 uses a Vortex pod and a retired elevator's front (below).
// The arrival is 1.5 m in front of the lift, on the navmesh with room around it, facing away from the lift.
var keptSet = keptAll.Select(o => o.FormKey).ToHashSet();
var liftRefs = keptAll.Where(o => levelOf[o.FormKey] == 0 && IsFoyerLiftKind(o)).Select(o => o.FormKey).ToHashSet();
var levelLift = new IPlacedObjectGetter?[levels.Length];          // the copied dead door that is the level's own lift
levelLift[0] = keptAll.Where(o => liftRefs.Contains(o.FormKey) && Ed(o.Base.FormKey) == "CitadelIntRmSmWallMid_DoorA00b_Load")
    .OrderBy(o => Dist2D(o.Position, entry.Position) + Math.Abs(o.Position.Z - entry.Position.Z)).First();
var intoSpot = new (P3Float Pos, P3Float Door)[levels.Length];  // where the first door into the level puts you, and that door
for (var li = 1; li < levels.Length; li++)
{
    var lvl = li;
    var into = keptAll.Where(o => o.TeleportDestination is { } t && o.FormKey != frontDoorKey && keptSet.Contains(t.Door.FormKey)
            && levelOf[t.Door.FormKey] == lvl && levelOf[o.FormKey] != lvl && !Ed(o.Base.FormKey).Contains("LoadElevator", StringComparison.OrdinalIgnoreCase))
        .OrderBy(o => levelOf[o.FormKey]).ThenBy(o => o.FormKey.ID).FirstOrDefault()
        ?? throw new Exception($"no door leads into {levels[li].Name}, so its lift has no spot");
    var td = into.TeleportDestination!;
    intoSpot[li] = (td.Position, srcById[td.Door.FormKey] is IPlacedObjectGetter dd ? dd.Position : throw new Exception($"{td.Door.FormKey} is not an object"));
    var p = td.Position;
    var near = keptAll.Where(o => levelOf[o.FormKey] == lvl && IsDeadDoor(o))
        .OrderBy(o => Math.Pow(o.Position.X - p.X, 2) + Math.Pow(o.Position.Y - p.Y, 2) + Math.Pow(o.Position.Z - p.Z, 2)).FirstOrDefault();
    if (near != null) { liftRefs.Add(near.FormKey); levelLift[li] = near; }
}
liftRefs.UnionWith(retiredFronts);   // 0.0.12: the two Research elevator fronts; 0.0.13: the Palace and Pinnacle fronts
// 0.0.13 (user, 2026-12-07): Pinnacle Park's lift is the front of the retired elevator, out in the park.
if (levelLift[4] != null) throw new Exception("Pinnacle Park has a dead door now; check whether it should be the lift");
levelLift[4] = pinFronts[1];
// 0.0.13 (user, 2026-12-07: the Reactor Level's lift was a mission-board console in the middle of a room; the level has
// no unused door or elevator): an "Experimental Vortex Teleport Device", a Vortex pod of our own with its back to a
// wall in the rooms the door from the Research Level leads into. The game's own pods all stand on gallery floors
// (tiers at z -7, -3 and 5) that the game's navmesh doesn't join to those rooms (first build, 2026-12-07), so the user
// chose our own pod by a wall over a game pod you couldn't walk to (2026-12-07).
// The pod model (Shattered Space's SFBGS001_MQ06_VortexPod01_Opti01_Activator) opens toward its local -X: the game's
// gallery pods have their walkway on that side. Its footprint runs X -0.96..0.61, Y -1.38..2.02. The spot: on the
// entrance's walkable piece, 3 to 25 m from where the door puts you, not in the walkway out of that door; three
// points across its front half on the navmesh at the floor's height; three points 0.15 m behind its back off the
// navmesh within 1 m of its height (a wall; interior walls are thin, so a point farther back can land in the next
// room); no other object standing in its front part (below); and 1.5 m in front of its opening walkable with 0.4 m of
// room. A 0.5 m grid, nearest to the door's arrival first. The test plan asks for a screenshot.
var podSrc = V<IActivatorGetter>(ss, "SFBGS001_MQ06_VortexPod01_Opti01_Activator");
var podBounds = podSrc.ObjectBounds ?? throw new Exception("the Vortex pod has no bounds");
var reactorPieces = NavPieces(2, new());   // the copy's locked doors aren't known yet; the connectivity check tests again with them
int? ReactorPiece(double x, double y, double z) => reactorPieces.TriAt(new P3Float((float)x, (float)y, (float)z)) is { } rt ? reactorPieces.Root(rt) : null;
var entrancePiece = ReactorPiece(intoSpot[2].Pos.X, intoSpot[2].Pos.Y, intoSpot[2].Pos.Z) ?? throw new Exception("the Reactor Level's entrance arrival is not on the navmesh");
// What could stand in the pod's way: every kept reference on the level but the room kit's walls, floors, ceilings and
// plugs, lights, markers, decals and pack-in pivots. Only its front part counts (up to 0.25 m short of its back), so
// panels and greebles on the wall it backs onto don't.
var reactorClutter = kept[2].Where(o => Ed(o.Base.FormKey) is var e && !e.Contains("Marker", StringComparison.OrdinalIgnoreCase)
    && !e.StartsWith("proj_Decal", StringComparison.OrdinalIgnoreCase) && e != "PrefabPackinPivotDummy"
    && !new[] { "Wall", "Floor", "Ceiling", "Plug" }.Any(w => e.Contains(w, StringComparison.OrdinalIgnoreCase))
    && !cache.TryResolve<ILightGetter>(o.Base.FormKey, out _)).ToList();
(double X, double Y, float Z, double Rz, double Dist)? podSpot = null;
{
    var (a, d) = intoSpot[2];
    double ux = a.X - d.X, uy = a.Y - d.Y, ul = Math.Sqrt(ux * ux + uy * uy);
    ux /= ul; uy /= ul;
    var spotsTried = 0; int failFront = 0, failWall = 0, failClutter = 0, failArrival = 0; var clutterSeen = new Dictionary<string, int>();
    // Every point of a 0.5 m grid on the entrance's piece, 3 to 25 m from the door's arrival, nearest first.
    var grid = new List<(double X, double Y, float Z, double Dist)>();
    for (var gx = Math.Floor(a.X - 25); gx <= a.X + 25; gx += 0.5)
        for (var gy = Math.Floor(a.Y - 25); gy <= a.Y + 25; gy += 0.5)
        {
            var gd = Math.Sqrt((gx - a.X) * (gx - a.X) + (gy - a.Y) * (gy - a.Y));
            if (gd < 3 || gd > 25) continue;
            var along = (gx - a.X) * ux + (gy - a.Y) * uy; var side = Math.Abs((gx - a.X) * uy - (gy - a.Y) * ux);
            if (along >= -1 && along <= 8 && side < 2.5) continue;   // the walkway out of the door
            if (FloorZ(2, gx, gy, a.Z, 4.0) is { } gz && ReactorPiece(gx, gy, gz) == entrancePiece) grid.Add((gx, gy, gz, gd));
        }
    foreach (var (x, y, z, dist) in grid.OrderBy(g => g.Dist))
    {
        {
            for (var h = 0; h < 16; h++)
            {
                spotsTried++;
                var rz = h * Math.PI / 8;
                double rx = Math.Cos(rz), ry = -Math.Sin(rz), fx = Math.Sin(rz), fy = Math.Cos(rz);   // local +X and +Y in the world
                (double, double) At(double lx, double ly) => (x + rx * lx + fx * ly, y + ry * lx + fy * ly);
                var ys = new[] { podBounds.First.Y + 0.3, (podBounds.First.Y + podBounds.Second.Y) / 2, podBounds.Second.Y - 0.3 };
                if (!ys.All(ly => At(-0.5, ly) is var (px, py) && FloorZ(2, px, py, z, 0.3) != null)) { failFront++; continue; }
                if (!ys.All(ly => At(podBounds.Second.X + 0.15, ly) is var (bx, by) && FloorZ(2, bx, by, z, 1.0) == null)) { failWall++; continue; }
                // Nothing else stands in the pod's footprint (plus 0.3 m) up to its height: the navmesh isn't cut around
                // chairs and small clutter (first build, 2026-12-07: a tech chair, a shelf and an ammo case).
                var inWay = reactorClutter.Where(o => o.Position.Z > z - 0.5 && o.Position.Z < z + podBounds.Second.Z
                    && (o.Position.X - x) * rx + (o.Position.Y - y) * ry is var lx && lx > podBounds.First.X - 0.3 && lx < podBounds.Second.X - 0.25
                    && (o.Position.X - x) * fx + (o.Position.Y - y) * fy is var ly && ly > podBounds.First.Y - 0.3 && ly < podBounds.Second.Y + 0.3).ToList();
                if (inWay.Count > 0) { failClutter++; foreach (var o in inWay) clutterSeen[Ed(o.Base.FormKey)] = clutterSeen.GetValueOrDefault(Ed(o.Base.FormKey)) + 1; continue; }
                var (ox, oy) = At(-1.5, 0);   // where the lift's arrival goes (1.5 m out from the pod's origin, as for every lift)
                if (FloorZ(2, ox, oy, z, 0.5) is not { } oz || !Clear(2, ox, oy, oz, 0.4) || ReactorPiece(ox, oy, oz) != entrancePiece) { failArrival++; continue; }
                podSpot = (x, y, z, rz, dist);
                break;
            }
        }
        if (podSpot != null) break;
    }
    if (podSpot == null) throw new Exception($"Reactor Level: no wall spot for the Vortex pod device within 25 m of the entrance arrival {a} ({spotsTried} spots and headings tried; front not on the floor {failFront}, no wall behind {failWall}, clutter in the way {failClutter}, no room in front {failArrival}; in the way: {string.Join(", ", clutterSeen.OrderByDescending(c => c.Value).Take(25).Select(c => $"{c.Key} {c.Value}"))})");
}
var podRef = Own(new PlacedObject(FK(0x88B), StarfieldRelease.Starfield), "BejVSC_LiftPod03Ref");
podRef.Base.SetTo(FK(0x88A));
podRef.Position = new P3Float((float)podSpot.Value.X, (float)podSpot.Value.Y, podSpot.Value.Z);
podRef.Rotation = new P3Float(0, 0, (float)podSpot.Value.Rz);
podRef.MajorRecordFlagsRaw |= PersistentFlag;
cells[2].Persistent.Add(podRef);
if (levelLift[2] != null) throw new Exception("the Reactor Level has a dead door now; check whether it should be the lift");
bool IsLiftDoor(IPlacedObjectGetter o) => liftRefs.Contains(o.FormKey);
var liftBases = new Dictionary<FormKey, Activator>();
var liftId = 0x862u;
foreach (var b in keptAll.Where(o => IsLiftDoor(o) && IsDoor(o)).Select(o => o.Base.FormKey).Distinct().OrderBy(k => Ed(k)))
{
    var vd = cache.Resolve<IDoorGetter>(b);
    var a = Own(new Activator(FK(liftId++), StarfieldRelease.Starfield), "BejVSC_Lift_" + Ed(b));
    a.Name = "Citadel Lift";
    a.Model = vd.Model?.DeepCopy() ?? throw new Exception($"{Ed(b)} has no model");
    a.ObjectBounds = vd.ObjectBounds?.DeepCopy();
    a.ActivateTextOverride = "Use";
    mod.Activators.Add(a);
    liftBases[b] = a;
}
if (liftId > 0x870) throw new Exception($"{liftBases.Count} lift kinds overflow their ID range");
// The Vortex pod device: the pod's model only (none of its scripts, keywords or animation graph come along).
var podLift = Own(new Activator(FK(0x88A), StarfieldRelease.Starfield), "BejVSC_Lift_VortexPod");   // placed as BejVSC_LiftPod03Ref above
podLift.Name = "Experimental Vortex Teleport Device";
podLift.Model = podSrc.Model?.DeepCopy() ?? throw new Exception("the Vortex pod has no model");
podLift.ObjectBounds = podSrc.ObjectBounds?.DeepCopy();
podLift.ActivateTextOverride = "Use";
mod.Activators.Add(podLift);

// 0.0.18: the Pod Room Lights. Four markers of our own (persistent, initially disabled) at the game's markers' spots;
// each part's lit set follows its marker and its dark set the opposite (in the copy pass below).
var podLightMarkers = new PlacedObject[4];
for (var n = 0; n < 4; n++)
{
    var m = Own(new PlacedObject(FK(0x892 + (uint)n), StarfieldRelease.Starfield), $"BejVSC_PodLights0{n + 1}Ref");
    m.Base.SetTo(podLightSrc[n].Base.FormKey);
    m.Position = podLightSrc[n].Position;
    m.Rotation = podLightSrc[n].Rotation;
    m.MajorRecordFlagsRaw |= PersistentFlag | 0x800;
    cells[2].Persistent.Add(m);
    podLightMarkers[n] = m;
}
// The lever: the game's own pod room lever (SFBGS001LC06_PodControlSwitch, "Vortex Crusade Protocol", left out of the
// copy because it carries a script), as our own base with our script in place of the game's, at the game lever's spot.
var leverSrc = V<IActivatorGetter>(ss, "SFBGS001LC06_PodControlSwitch");
var podLever = Own((Activator)leverSrc.Duplicate(FK(0x88D)), "BejVSC_PodLightsLever");
podLever.Name = "Pod Room Lights";
podLever.VirtualMachineAdapter = null;
mod.Activators.Add(podLever);
var leverSrcRef = srcCells[2].Persistent.Concat(srcCells[2].Temporary).OfType<IPlacedObjectGetter>().Single(r => r.Base.FormKey == leverSrc.FormKey);
var podLeverRef = Own(new PlacedObject(FK(0x88E), StarfieldRelease.Starfield), "BejVSC_PodLightsLeverRef");
podLeverRef.Base.SetTo(podLever.FormKey);
podLeverRef.Position = leverSrcRef.Position;
podLeverRef.Rotation = leverSrcRef.Rotation;
cells[2].Temporary.Add(podLeverRef);
// 0.0.18 (user, 2026-12-07: "Is it possible to open them and disturb the creature and make it fight the player?"): the
// soldier pods. The game pod with its model, animation graph and effects, but our script; the soldier figure and the
// sleeping Phantom are linked from each pod with these keywords.
var soldierPod = Own((Activator)podSrc.Duplicate(FK(0x88F)), "BejVSC_SoldierPod");
soldierPod.Name = "Vortex Pod";
soldierPod.ActivateTextOverride = "Open";
soldierPod.VirtualMachineAdapter = null;
mod.Activators.Add(soldierPod);
var linkPodFigure = Own(new Keyword(FK(0x890), StarfieldRelease.Starfield), "BejVSC_LinkPodFigure");
var linkPodPhantom = Own(new Keyword(FK(0x891), StarfieldRelease.Starfield), "BejVSC_LinkPodPhantom");
mod.Keywords.Add(linkPodFigure);
mod.Keywords.Add(linkPodPhantom);

// 0.0.17: the opening into the pod hall. Which side of the dropped pane is the pod room (the entrance's piece, z about
// -1.9) and which the middle catwalk (another piece, z about -2.9): the pane's face normal is its local +X.
var hallStepBase = V<IStaticGetter>(sf, "CatIndWalkSmStairA_SmBot01");
var hallStepBounds = hallStepBase.ObjectBounds ?? throw new Exception("the catwalk stair has no bounds");
var paneRz = (double)hallPane.Rotation.Z;
double paneNx = Math.Cos(paneRz), paneNy = -Math.Sin(paneRz), paneWx = Math.Sin(paneRz), paneWy = Math.Cos(paneRz);
var paneSide = 0; float roomZ = 0, walkZ = 0; int? walkPiece = null;
foreach (var s in new[] { 1, -1 })
{
    var room = new[] { 0.6, 0.9, 1.2, 1.5 }.Select(d => (X: hallPane.Position.X + s * paneNx * d, Y: hallPane.Position.Y + s * paneNy * d))
        .Select(q => FloorZ(2, q.X, q.Y, -1.9, 0.4) is { } z && ReactorPiece(q.X, q.Y, z) == entrancePiece ? z : (float?)null).FirstOrDefault(z => z != null);
    var walk = new[] { 0.6, 0.9, 1.2, 1.5 }.Select(d => (X: hallPane.Position.X - s * paneNx * d, Y: hallPane.Position.Y - s * paneNy * d))
        .Select(q => FloorZ(2, q.X, q.Y, -2.9, 0.4) is { } z && ReactorPiece(q.X, q.Y, z) is { } wp && wp != entrancePiece ? (z, wp) : ((float, int)?)null).FirstOrDefault(z => z != null);
    if (room is { } rz0 && walk is { } w0) { paneSide = s; roomZ = rz0; (walkZ, var wpc) = w0; walkPiece = wpc; break; }
}
if (paneSide == 0) throw new Exception($"Reactor Level: no pod room floor on one side and catwalk on the other of the pane at {hallPane.Position}");
double catX = -paneSide * paneNx, catY = -paneSide * paneNy;   // from the glass toward the catwalk
// Which way the game's catwalk stair rises: the Reactor Level's own CatIndWalkSmStairA_SmBot01 pieces, floor sampled
// 0.3 m before their low end and 0.3 m past their high end along local +Y.
int risesPlusY = 0, risesMinusY = 0;
foreach (var o in kept[2].Where(o => o.Base.FormKey == hallStepBase.FormKey))
{
    double sy = Math.Sin(o.Rotation.Z), cy = Math.Cos(o.Rotation.Z), depth = hallStepBounds.Second.Y;
    var lo = FloorZ(2, o.Position.X - sy * 0.3, o.Position.Y - cy * 0.3, o.Position.Z, 1.5);
    var hi = FloorZ(2, o.Position.X + sy * (depth + 0.3), o.Position.Y + cy * (depth + 0.3), o.Position.Z + 1, 1.5);
    if (lo is { } a1 && hi is { } b1) { if (b1 - a1 > 0.6) risesPlusY++; else if (a1 - b1 > 0.6) risesMinusY++; }
}
if (risesPlusY == 0 || risesMinusY > 0) throw new Exception($"the Reactor Level's catwalk stairs don't all rise along local +Y ({risesPlusY} do, {risesMinusY} the other way)");
// The stair's low end stands on the catwalk, its high end meets the glass line: origin 1 stair depth out from the
// pane, local +Y toward the pod room.
var stairDepth = (double)hallStepBounds.Second.Y;
double stepX = hallPane.Position.X + catX * (stairDepth + 0.02), stepY = hallPane.Position.Y + catY * (stairDepth + 0.02);
var stepZ = FloorZ(2, stepX, stepY, walkZ, 0.3) ?? throw new Exception("Reactor Level: no catwalk floor where the pod hall step goes");
foreach (var w in new[] { -0.8, 0.8 })
    if (FloorZ(2, stepX + paneWx * w, stepY + paneWy * w, walkZ, 0.3) == null) throw new Exception($"Reactor Level: the catwalk is narrower than the step at {w:0.0} m");
var stepRz = Math.Atan2(-catX, -catY); if (stepRz < 0) stepRz += 2 * Math.PI;
var hallStep = Own(new PlacedObject(FK(0x88C), StarfieldRelease.Starfield), "BejVSC_PodHallStepRef");
hallStep.Base.SetTo(hallStepBase.FormKey);
hallStep.Position = new P3Float((float)stepX, (float)stepY, stepZ);
hallStep.Rotation = new P3Float(0, 0, (float)stepRz);
cells[2].Temporary.Add(hallStep);
R($"\nVortex pod hall (0.0.17): dropped glass pane {hallPane.FormKey.ID:X6} at ({hallPane.Position.X:0.00}, {hallPane.Position.Y:0.00}, {hallPane.Position.Z:0.00}); " +
  $"pod room floor {roomZ:0.00}, middle catwalk {walkZ:0.00} on the other side. Step {hallStepBase.EditorID} (rises along +Y in all {risesPlusY} of the level's own) " +
  $"at ({stepX:0.00}, {stepY:0.00}, {stepZ:0.00}) heading {stepRz * 180 / Math.PI:0}.");
// A way out of the lower tier: the game pod (SFBGS001_MQ06_VortexPod01_Opti01_Activator) on the lower tier nearest
// the step, with walkable room 1.5 m in front of its opening (local -X) and no soldier pod in it, becomes a second
// Experimental Vortex Teleport Device. Its script (SFBGS001LC06PodRoomPodScript) only answers the game quest's
// pod-room event, which the copy never sends, so the pods in the hall do nothing when used.
var soldierPods = kept[2].Where(o => Ed(o.Base.FormKey).StartsWith("SFBGS001_MQ06_VortexPod_VaruunSoldier")).Select(o => o.Position).ToList();
var hallPod = kept[2].Where(o => o.Base.FormKey == podSrc.FormKey)
    .Select(o => (o, Ax: o.Position.X - Math.Cos(o.Rotation.Z) * 1.5, Ay: o.Position.Y + Math.Sin(o.Rotation.Z) * 1.5))
    .Where(c => c.o.Position.Z < -5 && !soldierPods.Any(sp => Dist2D(sp, c.o.Position) < 0.5)
        && FloorZ(2, c.Ax, c.Ay, c.o.Position.Z, 0.5) is { } az && az < -5 && Clear(2, c.Ax, c.Ay, az, 0.4)
        && ReactorPiece(c.Ax, c.Ay, az) is { } lp && lp != entrancePiece && lp != walkPiece)
    .OrderBy(c => Math.Sqrt((c.Ax - stepX) * (c.Ax - stepX) + (c.Ay - stepY) * (c.Ay - stepY))).Select(c => c.o).FirstOrDefault()
    ?? throw new Exception("Reactor Level: no game pod on the pod hall's lower tier with room in front of it");
R($"  lower-tier teleport device: game pod {hallPod.FormKey.ID:X6} at ({hallPod.Position.X:0.0}, {hallPod.Position.Y:0.0}, {hallPod.Position.Z:0.0}), " +
  $"{Dist2D(hallPod.Position, new P3Float((float)stepX, (float)stepY, 0)):0.0} m from the step; its menu's last button: {reactorBack}.");

// The spot in front of a lift: 1.5 m out along its facing, or behind it, or to either side, whichever is first on the
// navmesh with room around it (a dead door's other side is usually the level's blank shell, with no navmesh).
(P3Float Pos, P3Float Rot, string Side)? FrontOf(int li, P3Float p, float rz, double dist = 1.5)
{
    var dirs = new (double X, double Y, string Side)[] { (Math.Sin(rz), Math.Cos(rz), "front"), (-Math.Sin(rz), -Math.Cos(rz), "back"),
        (Math.Cos(rz), -Math.Sin(rz), "right"), (-Math.Cos(rz), Math.Sin(rz), "left") };
    foreach (var (dx, dy, side) in dirs)
    {
        double x = p.X + dx * dist, y = p.Y + dy * dist;
        if (FloorZ(li, x, y, p.Z, 1.0) is { } z && Clear(li, x, y, z, 0.4))
            return (new P3Float((float)x, (float)y, z), new P3Float(0, 0, HeadingOf(dx, dy)), side);
    }
    return null;
}
var liftArrivals = new PlacedObject[levels.Length];
var liftPositions = new P3Float[levels.Length];
var arrivalNotes = new string[levels.Length];
for (var li = 0; li < levels.Length; li++)
{
    P3Float liftPos; float liftRz; string what;
    if (li == 2)
    {
        // The pod opens toward its local -X, so FrontOf's "front" is turned a quarter left.
        liftPos = podRef.Position; liftRz = (float)(podRef.Rotation.Z - Math.PI / 2);
        what = $"Vortex pod device {podRef.FormKey.ID:X} at ({liftPos.X:0.0}, {liftPos.Y:0.0}, {liftPos.Z:0.0}) heading {podRef.Rotation.Z * 180 / Math.PI:0}, back to a wall, {Dist2D(liftPos, intoSpot[2].Pos):0.0} m from the level's entrance arrival";
    }
    else
    {
        var door = levelLift[li] ?? throw new Exception($"{levels[li].Name} has no Citadel Lift");
        liftPos = door.Position; liftRz = door.Rotation.Z;
        what = $"lift door (game {door.FormKey.ID:X6}, {Ed(door.Base.FormKey)})";
    }
    liftPositions[li] = liftPos;
    // Pinnacle Park's lift is the retired elevator's front, whose reference sits at the car's pivot; the car's floor runs
    // to about 2.5 m out, so its arrival goes 3.2 m out, in the lobby. The user stood there with collision on in the 0.0.26
    // test (-40.55, 7.18), and setpos to (-40.0, 7.2) put them in the lobby.
    // 0.0.31: from 0.0.21 to 0.0.29 the ride still ended in the car (or, once 0.0.29 dropped the car's front, at its
    // doorway) wherever the build put the arrival, though the script saw the player on it. The test save kept its own
    // position for marker 0x861 from the first builds (0.0.30's fresh marker by the Vortex device worked at once; card
    // starfield-save-keeps-ref-position). So the arrival gets a FormID no test save has seen: 0x89A.
    var arrivalDist = li == 4 ? 3.2 : 1.5;
    var front = FrontOf(li, liftPos, liftRz, arrivalDist) ?? throw new Exception($"{levels[li].Name}: no navmesh in front of, behind or beside its {what}");
    if (li == 4 && front.Side != "front")
        throw new Exception($"{levels[li].Name}: the arrival must be outside the elevator car, in front of its doors, not on its {front.Side}");
    var m = li == 4 ? Own(new PlacedObject(FK(0x89A), StarfieldRelease.Starfield), "BejVSC_LiftArrival05LobbyRef")
        : Own(new PlacedObject(FK(li == 0 ? 0x85Du : 0x85Eu + (uint)li - 1), StarfieldRelease.Starfield), $"BejVSC_LiftArrival0{li + 1}Ref");
    m.Base.SetTo(xmarker.FormKey);
    m.Position = front.Pos;
    m.Rotation = front.Rot;
    m.MajorRecordFlagsRaw |= PersistentFlag;
    cells[li].Persistent.Add(m);
    liftArrivals[li] = m;
    arrivalNotes[li] = $"{what}; arrival on its {front.Side} at ({m.Position.X:0.0}, {m.Position.Y:0.0}, {m.Position.Z:0.0}), {Dist2D(m.Position, liftPos):0.0} m from it"
        + (li == 0 ? $", {Dist2D(m.Position, entry.Position):0.0} m from the entry marker by the exit door" : "");
}

// 0.0.11: the game's other dead doors become "Sealed Door" activators with the door's own model. 0.0.10 used named
// door copies with an Inaccessible lock and cleared the reference's 0x100 flag so the name showed, and a plain door
// opens anyway (onto the level's blank shell). An activator can't open; using it says the door is sealed.
bool IsSealedDoor(IPlacedObjectGetter o) => IsDeadDoor(o) && !IsLiftDoor(o);
var sealedBases = new Dictionary<FormKey, FormKey>();
var sealedActivators = new List<Activator>();
var sealedId = 0x870u;
foreach (var b in keptAll.Where(IsSealedDoor).Select(o => o.Base.FormKey).Distinct().OrderBy(k => Ed(k)))
{
    var vd = cache.Resolve<IDoorGetter>(b);
    var a = Own(new Activator(FK(sealedId++), StarfieldRelease.Starfield), "BejVSC_Sealed_" + Ed(b));
    a.Name = "Sealed Door";
    a.Model = vd.Model?.DeepCopy() ?? throw new Exception($"{Ed(b)} has no model");
    a.ObjectBounds = vd.ObjectBounds?.DeepCopy();
    a.ActivateTextOverride = "Open";
    mod.Activators.Add(a);
    sealedActivators.Add(a);
    sealedBases[b] = a.FormKey;
}
if (sealedId > 0x880) throw new Exception($"{sealedBases.Count} sealed door kinds overflow their ID range");

// 0.0.12 (user's 0.0.11 test, 2026-12-07: six red "Secure Access" doors on the Research Level never open): their base
// can't be opened by hand (NoDirectActivation); in the game the Facilities Lockdown Computer opens them through a
// location ref type our copies don't carry. Every such door in the copy uses the game's ordinary door of the same kit
// (GenIntRmSmWallMid_DoorA00: same size and opening animation, opens by hand), so it looks like a plain door. A copy
// of the security base would carry its model, which names a glass material the game doesn't have (DMMDeps PROBLEM,
// first build 2026-12-07). The computer stays as a prop.
bool IsTerminalOnlyDoor(IPlacedObjectGetter o) => o.TeleportDestination == null && !IsElevatorPart(o) && !IsDeadDoor(o) && !IsLiftDoor(o)
    && cache.TryResolve<IDoorGetter>(o.Base.FormKey, out var d) && d.Flags.HasFlag(Door.Flag.NoDirectActivation);
var plainDoor = V<IDoorGetter>(sf, "GenIntRmSmWallMid_DoorA00");
if (plainDoor.Flags.HasFlag(Door.Flag.NoDirectActivation)) throw new Exception("GenIntRmSmWallMid_DoorA00 can't be opened by hand");
var openBases = keptAll.Where(IsTerminalOnlyDoor).Select(o => o.Base.FormKey).Distinct().ToDictionary(b => b, _ => plainDoor.FormKey);
foreach (var b in openBases.Keys)
    if (!Ed(b).StartsWith("GenIntRmSmWallMid_", StringComparison.OrdinalIgnoreCase))
        throw new Exception($"terminal-only door {Ed(b)} isn't from the GenIntRmSmWallMid kit; pick an ordinary door that fits it");
// 0.0.12 (same test: a vent jammed shut with bars by the pods): a jammed-door pack-in becomes the ordinary door it
// stands for (the same name without "_Jammed..."; same pivot, rotation and opening size, checked 2026-12-07).
bool IsJammed(IPlacedObjectGetter o) => Ed(o.Base.FormKey).Contains("_Jammed", StringComparison.OrdinalIgnoreCase);
var jammedDoor = keptAll.Where(IsJammed).Select(o => o.Base.FormKey).Distinct().ToDictionary(b => b, b =>
{
    var name = Ed(b)[..Ed(b).IndexOf("_Jammed", StringComparison.OrdinalIgnoreCase)];
    return new[] { sf, ss }.SelectMany(m => m.Doors).FirstOrDefault(d => d.EditorID == name)?.FormKey
        ?? throw new Exception($"jammed pack-in {Ed(b)} has no ordinary door named {name}");
});

// The Pilgrim's Token (Aid, weightless), same pattern as Pressure's probe: a script magic effect on an Aid item
// copied from the Emergency Kit, keeping its effect entry (EFIT, EFIF, MUID).
var effectTemplate = sf.MagicEffects.First(m => m.Archetype is { Type: MagicEffectArchetype.TypeEnum.Script }
    && m.CastType == CastType.FireAndForget && m.VirtualMachineAdapter != null);
var failEffect = Own((MagicEffect)effectTemplate.Duplicate(FK(0x80B)), "BejVSC_FailsafeEffect");
failEffect.Name = "Pilgrim's Token"; failEffect.Description = ""; failEffect.Keywords = null; failEffect.Conditions.Clear();
failEffect.Flags = MagicEffect.Flag.HideInUI | MagicEffect.Flag.NoDuration | MagicEffect.Flag.NoMagnitude | MagicEffect.Flag.NoArea | MagicEffect.Flag.Painless;
mod.MagicEffects.Add(failEffect);
var failItem = Own((Ingestible)V<IIngestibleGetter>(sf, "Aid_EmergencyKit").Duplicate(FK(0x80C)), "BejVSC_Failsafe");
failItem.Name = "Pilgrim's Token";
failItem.Description = "A failsafe for Shattered Space. Use it on Va'ruun'kai to begin \"The Promised, Broken\" if the story hasn't brought you to Dazra. It comes back if it can't help.";
failItem.Model = new Model { File = slate.Model!.File.GivenPath };
failItem.ObjectBounds = slate.ObjectBounds?.DeepCopy();
failItem.Transforms = null;
failItem.Keywords = new ExtendedList<IFormLinkGetter<IKeywordGetter>> { V<IKeywordGetter>(sf, "ObjectTypeAid").ToLink() };
failItem.Value = 0; failItem.Weight = 0f;
failItem.Flags &= ~Ingestible.Flag.Medicine;   // copied from the Emergency Kit; the token is no medicine (NoAutoCalc stays)
var kitEffect = failItem.Effects[0];
kitEffect.BaseEffect.SetTo(failEffect); kitEffect.Conditions.Clear(); kitEffect.Duration.Clear();
failItem.Effects.Clear(); failItem.Effects.Add(kitEffect);
mod.Ingestibles.Add(failItem);

// Aliases of the Shattered Space quests the controller uses (looked up by name, so a game update that renumbers them fails loudly).
short AliasOf(string questEdid, string aliasName)
{
    var q = V<IQuestGetter>(ss, questEdid);
    var a = q.Aliases.OfType<IQuestReferenceAliasGetter>().SingleOrDefault(x => x.Name == aliasName)
        ?? throw new Exception($"{questEdid} has no reference alias {aliasName}");
    return (short)a.ID;
}

// 0.0.12, a function since 0.0.13: the level's navmesh cut into walkable pieces (union-find), leaving out the
// triangles within 1 m of the given impassable doors. Returns the piece of a triangle, the triangle under a spot,
// which triangles were left out, and where dropped Vortex obstacles joined pieces.
(Func<int, int> Root, Func<P3Float, int?> TriAt, bool[] Blocked, List<string> JoinedBy) NavPieces(int li, List<P3Float> blk)
{
    var tris = navTris[li];
    var parent = Enumerable.Range(0, tris.Count).ToArray();
    int Root(int i) { while (parent[i] != i) i = parent[i] = parent[parent[i]]; return i; }
    (long, long, long) Key(P3Float p) => ((long)Math.Round(p.X * 10), (long)Math.Round(p.Y * 10), (long)Math.Round(p.Z * 10));
    var blocked = new bool[tris.Count];
    for (var t = 0; t < tris.Count; t++)
    {
        var ct = new P3Float((tris[t].A.X + tris[t].B.X + tris[t].C.X) / 3, (tris[t].A.Y + tris[t].B.Y + tris[t].C.Y) / 3, (tris[t].A.Z + tris[t].B.Z + tris[t].C.Z) / 3);
        blocked[t] = blk.Any(b => Dist2D(b, ct) < 1.0 && Math.Abs(b.Z - ct.Z) < 2);
    }
    var edgeOwner = new Dictionary<((long, long, long), (long, long, long)), int>();
    for (var t = 0; t < tris.Count; t++)
    {
        if (blocked[t]) continue;
        var k = new[] { Key(tris[t].A), Key(tris[t].B), Key(tris[t].C) };
        foreach (var (p, q) in new[] { (k[0], k[1]), (k[1], k[2]), (k[2], k[0]) })
        {
            var e = p.CompareTo(q) < 0 ? (p, q) : (q, p);
            if (edgeOwner.TryGetValue(e, out var o)) parent[Root(t)] = Root(o); else edgeOwner[e] = t;
        }
    }
    // The level's navmesh records also meet corner to corner, where one record's edge has more vertices than its
    // neighbor's: triangles with a corner within 5 cm of each other join too (first build, 2026-12-07: the Main
    // Level's backstage piece touched the rest within 0.01 m without sharing an edge).
    var corners = new Dictionary<(long, long, long), List<(P3Float P, int T)>>();
    for (var t = 0; t < tris.Count; t++)
    {
        if (blocked[t]) continue;
        foreach (var p in new[] { tris[t].A, tris[t].B, tris[t].C })
        {
            var gc = ((long)Math.Floor(p.X / 0.1), (long)Math.Floor(p.Y / 0.1), (long)Math.Floor(p.Z / 0.1));
            for (var dx = -1; dx <= 1; dx++) for (var dy = -1; dy <= 1; dy++) for (var dz = -1; dz <= 1; dz++)
                if (corners.TryGetValue((gc.Item1 + dx, gc.Item2 + dy, gc.Item3 + dz), out var near))
                    foreach (var (q, u) in near)
                        if (Math.Abs(p.X - q.X) < 0.05 && Math.Abs(p.Y - q.Y) < 0.05 && Math.Abs(p.Z - q.Z) < 0.05) parent[Root(t)] = Root(u);
            (corners.TryGetValue(gc, out var list) ? list : corners[gc] = new()).Add((p, t));
        }
    }
    // Join every triangle with a corner inside a dropped Vortex obstacle's reach (from 1 m below its base to 3 m above
    // its top): the player now walks through there (first build, 2026-12-07: Pinnacle Park's lift room was cut off
    // from the park by the navmesh gap the two BlobB01 shapes left).
    var joinedBy = new List<string>();
    foreach (var (vp, vr, vtop) in vortexSpots[li].Where(s => s.Reach <= 8))   // the giant discs hang in the sky or below the floor
    {
        var inside = Enumerable.Range(0, tris.Count).Where(t => !blocked[t] && new[] { tris[t].A, tris[t].B, tris[t].C }
            .Any(v => Dist2D(v, vp) <= vr && v.Z >= vp.Z - 1 && v.Z <= vp.Z + vtop + 3)).ToList();
        var before = inside.Select(Root).Distinct().Count();
        foreach (var t in inside.Skip(1)) parent[Root(t)] = Root(inside[0]);
        if (before > 1) joinedBy.Add($"({vp.X:0.0}, {vp.Y:0.0}, {vp.Z:0.0}) joined {before} pieces");
    }
    int? TriAt(P3Float p)
    {
        int? best = null; var bestD = double.MaxValue;
        for (var t = 0; t < tris.Count; t++)
        {
            var tr = tris[t];
            if (blocked[t] || p.X < tr.MinX - 0.3 || p.X > tr.MaxX + 0.3 || p.Y < tr.MinY - 0.3 || p.Y > tr.MaxY + 0.3) continue;
            var cz = (tr.A.Z + tr.B.Z + tr.C.Z) / 3;
            var d = Dist2D(p, new P3Float((tr.A.X + tr.B.X + tr.C.X) / 3, (tr.A.Y + tr.B.Y + tr.C.Y) / 3, cz)) + Math.Abs(p.Z - cz);
            if (Math.Abs(p.Z - cz) < 2 && d < bestD) { bestD = d; best = t; }
        }
        return best;
    }
    return (Root, TriAt, blocked, joinedBy);
}

// ---- scripts --------------------------------------------------------------------------------------------------
ScriptObjectProperty P(string name, FormKey fk, short alias = -1) => new() { Name = name, Object = new FormLink<IStarfieldMajorRecordGetter>(fk), Alias = alias };
ScriptObjectListProperty Objs(string name, IEnumerable<FormKey> fks)
{
    var p = new ScriptObjectListProperty { Name = name };
    foreach (var fk in fks) p.Objects.Add(new ScriptObjectProperty { Object = new FormLink<IStarfieldMajorRecordGetter>(fk), Alias = -1 });
    return p;
}
// Where the exit marker points on each level: the exit door on the Main Level, the level's own lift elsewhere. The
// copied lift doors get their FormKeys in the copy below, so the list is filled after it.
var wayOutProp = new ScriptObjectListProperty { Name = "BejVSC_WayOutRefs" };
var ctlScript = new ScriptEntry { Name = "VSC:ControllerScript", Flags = ScriptEntry.Flag.Local };
ctlScript.Properties.AddRange(new ScriptProperty[]
{
    new ScriptStringProperty { Name = "ModVersion", Data = version },
    P("SFBGS001DazraCityLocation", V<ILocationGetter>(ss, "SFBGS001DazraCityLocation").FormKey),
    P("DoorAnchor", anchor.FormKey),
    P("PilgrimsNoteAlias", controller.FormKey, 1),
    new ScriptFloatProperty { Name = "DoorPosX", Data = doorX },
    new ScriptFloatProperty { Name = "DoorPosY", Data = doorY },
    new ScriptFloatProperty { Name = "DoorPosZ", Data = doorZ },
    new ScriptFloatProperty { Name = "DoorAngleZ", Data = doorAngle },
    // 0.0.12: the wayshrine beside the hidden door and the note on it.
    P("SFBGS001_Wayshrine_Base_01", shrineBase.FormKey),
    new ScriptFloatProperty { Name = "ShrinePosX", Data = (float)shrineX },
    new ScriptFloatProperty { Name = "ShrinePosY", Data = (float)shrineY },
    new ScriptFloatProperty { Name = "ShrinePosZ", Data = shrineZ },
    new ScriptFloatProperty { Name = "ShrineAngleZ", Data = shrineAngle },
    new ScriptFloatProperty { Name = "NotePosX", Data = noteX },
    new ScriptFloatProperty { Name = "NotePosY", Data = noteY },
    new ScriptFloatProperty { Name = "NotePosZ", Data = noteZ },
    P("HiddenDoorAlias", passage.FormKey, 0),
    P("SFBGS001_MQ02", V<IQuestGetter>(ss, "SFBGS001_MQ02").FormKey),
    P("SFBGS001_MQ06", V<IQuestGetter>(ss, "SFBGS001_MQ06").FormKey),
    P("BejVSC_CitadelLocation", location.FormKey),
    P("BejVSC_ExitQuest", exitQuest.FormKey),
    P("BejVSC_ReturnQuest", returnQuest.FormKey),
    P("ReturnWayAlias", returnQuest.FormKey, 0),
    P("BejVSC_EntryMarkerRef", entry.FormKey),
    // 0.0.11: the lift and the exit marker, one entry per level (index 0 = Main Level ... 4 = Pinnacle Park).
    Objs("BejVSC_LiftArrivals", liftArrivals.Select(m => m.FormKey)),
    Objs("BejVSC_LiftMenus", liftMenus.Select(m => m.FormKey)),
    Objs("BejVSC_LevelLocations", levels.Select(l => FK(l.LocId))),
    new ScriptIntListProperty { Name = "LiftDestinations", Data = new(liftDestinations) },
    wayOutProp,
    P("ExitWayAlias", exitQuest.FormKey, 0),
    P("BejVSC_HiddenDoor", hiddenDoor.FormKey),
    P("BejVSC_Option_Debug", optDebug.FormKey),
    P("BejVSC_PassageQuest", passage.FormKey),
    P("BejVSC_Slate", slate.FormKey),
    P("BejVSC_Option_EarlyAccess", optEarly.FormKey),
    P("BejVSC_Option_GiveFailsafe", optGive.FormKey),
    P("BejVSC_Option_Gateway", optGateway.FormKey),
    P("BejVSC_Option_Residents", optResidents.FormKey),
    P("BejVSC_FriendlyEnableRef", friendlyMarker.FormKey),
    P("BejVSC_HostileEnableRef", hostileMarker.FormKey),
    P("BejVSC_Option_FewerResidents", optFewer.FormKey),
    P("BejVSC_FriendlyExtraEnableRef", friendlyExtraMarker.FormKey),
    P("BejVSC_HostileExtraEnableRef", hostileExtraMarker.FormKey),
    P("BejVSC_Failsafe", failItem.FormKey),
    P("SFBGS001MasterQuest", V<IQuestGetter>(ss, "SFBGS001MasterQuest").FormKey),
    P("SFBGS001_MQ01", V<IQuestGetter>(ss, "SFBGS001_MQ01").FormKey),
    P("SFBGS001_LC01", V<IQuestGetter>(ss, "SFBGS001_LC01").FormKey),
    P("SKavnyk", V<ILocationGetter>(ss, "SKavnyk").FormKey),
    P("SKavnyk_PKavnykI_MVaruunKai", V<ILocationGetter>(ss, "SKavnyk_PKavnykI_MVaruunKai").FormKey),
    P("SFBGS001LC01TheOracleLocation", V<ILocationGetter>(ss, "SFBGS001LC01TheOracleLocation").FormKey),
    P("SFBGS001LC01InitialSpaceCellLocation", V<ILocationGetter>(ss, "SFBGS001LC01InitialSpaceCellLocation").FormKey),
    P("LocTypeHiddenSystem", game.Get<IKeywordGetter>("LocTypeHiddenSystem").FormKey),
    P("MQ01_TheOracleShipAlias", V<IQuestGetter>(ss, "SFBGS001_MQ01").FormKey, AliasOf("SFBGS001_MQ01", "TheOracleShip")),
    P("MQ01_StationFinalMarkerAlias", V<IQuestGetter>(ss, "SFBGS001_MQ01").FormKey, AliasOf("SFBGS001_MQ01", "StationFinalMarker")),
    P("MQ02_LandingPadTriggerAlias", V<IQuestGetter>(ss, "SFBGS001_MQ02").FormKey, AliasOf("SFBGS001_MQ02", "LandingPadTrigger")),
});
ctlScript.Properties.AddRange(messages.Select(m => P(m.EditorID!, m.FormKey)));
// 0.0.19 (user, 2026-12-07: "if I start fighting the pod soldiers, that should make the nearby NPCs enemies"; within
// 40 m, until you leave the level): a link keyword that ties every Friendly resident to the Friendly marker (0.0.20:
// 0.0.19 searched for the residents by NPC record with a form list and found none in the user's test, 2026-12-07 16:52,
// "0 of 0", because the game swaps a templated actor onto a temporary copy of its record), a faction that is Enemy to
// the player, and the residents' factions that are Friend or Ally to the player (followed through their faction
// templates), which the script takes away while they fight and gives back after.
var linkResident = Own(new Keyword(FK(0x896), StarfieldRelease.Starfield), "BejVSC_LinkResident");
mod.Keywords.Add(linkResident);
var residentKinds = friendlyBases.Concat(scientistBases).Concat(worshipperBases).Concat(sitterBases).Distinct().ToList();
var playerFaction = V<IFactionGetter>(sf, "PlayerFaction");
var alarmFaction = Own((Faction)V<IFactionGetter>(sf, "HumanHostileFaction").Duplicate(FK(0x897)), "BejVSC_PodAlarmFaction");
alarmFaction.Name = "Citadel residents (alarmed)";
alarmFaction.Relations.Clear();
alarmFaction.Relations.Add(new Relation { Target = new FormLink<IRelatableGetter>(playerFaction.FormKey), Reaction = CombatReaction.Enemy });
mod.Factions.Add(alarmFaction);
List<FormKey> FactionsOf(INpcGetter n, int depth)
{
    if (depth > 6) return [];
    if ((Convert.ToInt64(n.UseTemplateActors) & 0x4) != 0 && n.TemplateActors?.FactionsTemplate is { IsNull: false } ft)
    {
        if (cache.TryResolve<INpcGetter>(ft.FormKey, out var tn)) return FactionsOf(tn, depth + 1);
        if (cache.TryResolve<ILeveledNpcGetter>(ft.FormKey, out var ln))
            return (ln.Entries ?? []).SelectMany(e => cache.TryResolve<INpcGetter>(e.Reference.FormKey, out var en) ? FactionsOf(en, depth + 1) : []).Distinct().ToList();
    }
    return n.Factions.Select(f => f.Faction.FormKey).ToList();
}
bool Friendly(CombatReaction r) => r is CombatReaction.Friend or CombatReaction.Ally;
var residentFactions = residentKinds.SelectMany(k => FactionsOf(mod.Npcs.TryGetValue(k, out var own) ? own : cache.Resolve<INpcGetter>(k), 0)).Distinct().ToList();
var friendFactions = residentFactions.Where(fk => cache.TryResolve<IFactionGetter>(fk, out var fg)
    && (fg.Relations.Any(r => r.Target.FormKey == playerFaction.FormKey && Friendly(r.Reaction)) || playerFaction.Relations.Any(r => r.Target.FormKey == fk && Friendly(r.Reaction)))).ToList();
R($"Pod alarm (0.0.19): {residentKinds.Count} resident kinds; their {residentFactions.Count} factions; Friend or Ally to the player: " +
  $"{(friendFactions.Count == 0 ? "none" : string.Join(", ", friendFactions.Select(Ed)))}.");
ctlScript.Properties.AddRange(new ScriptProperty[]
{
    P("BejVSC_LinkResident", linkResident.FormKey), P("BejVSC_PodAlarmFaction", alarmFaction.FormKey),
    P("Aggression", new FormKey(sf.ModKey, 0x0002BC)),   // Aggression is engine-defined, with no record in Starfield.esm (as in EnemiesRaidYourShip)
    new ScriptFloatProperty { Name = "ReturnDistance", Data = returnDistance },
});
// 0.0.22: an empty list (no resident faction is Friend or Ally to the player) is left out: the game logged "The type of
// property FriendFactions ... does not match" at every start (0.0.21 log, 20:01:38), and the script reads None as none.
if (friendFactions.Count > 0) ctlScript.Properties.Add(Objs("FriendFactions", friendFactions));
ctlScript.Properties.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase));
failEffect.VirtualMachineAdapter = new VirtualMachineAdapter { Version = 6, ObjectFormat = 2,
    Scripts = { new ScriptEntry { Name = "VSC:FailsafeEffectScript", Flags = ScriptEntry.Flag.Local,
        Properties = { P("BejVSC_Failsafe", failItem.FormKey), P("BejVSC_Quest", controller.FormKey) } } } };
controller.VirtualMachineAdapter = new QuestAdapter
{
    Version = 6, ObjectFormat = 2, Scripts = { ctlScript },
    Aliases = { new QuestFragmentAlias { Version = 6, ObjectFormat = 2, Property = P("", controller.FormKey, 0),
        Scripts = { new ScriptEntry { Name = "VSC:PlayerAliasScript", Flags = ScriptEntry.Flag.Local } } } },
};
ScriptEntry DoorScript(bool isExit, bool isLift = false, bool isSealed = false)
{
    var s = new ScriptEntry { Name = "VSC:PassageDoorScript", Flags = ScriptEntry.Flag.Local };
    if (isExit) s.Properties.Add(new ScriptBoolProperty { Name = "IsExit", Data = true });
    if (isLift) s.Properties.Add(new ScriptBoolProperty { Name = "IsLift", Data = true });
    if (isSealed) s.Properties.Add(new ScriptBoolProperty { Name = "IsSealed", Data = true });
    s.Properties.Add(P("BejVSC_Quest", controller.FormKey));
    return s;
}
hiddenDoor.VirtualMachineAdapter = new VirtualMachineAdapter { Version = 6, ObjectFormat = 2, Scripts = { DoorScript(false) } };
foreach (var a in liftBases.Values.Append(podLift)) a.VirtualMachineAdapter = new VirtualMachineAdapter { Version = 6, ObjectFormat = 2, Scripts = { DoorScript(false, true) } };   // 0.0.15: the pod too
foreach (var a in sealedActivators) a.VirtualMachineAdapter = new VirtualMachineAdapter { Version = 6, ObjectFormat = 2, Scripts = { DoorScript(false, false, true) } };
exitDoor.VirtualMachineAdapter = new VirtualMachineAdapter { Version = 6, ObjectFormat = 2, Scripts = { DoorScript(true) } };
// 0.0.18: the game's sounds (WWED records, which Mutagen 0.54.4 can't read; IDs checked with sf-mod-check on 2026-12-07):
// SFBGS001_WwiseEvent_QST_LC06_VortexPods_PowerRoom_On, ..._LightsOn_01/02/03_NoOcc, ..._InitiateCursade_PodSingle_NoOcc.
var podLightSounds = new uint[] { 0x169967, 0x03E2E0, 0x03E2E6, 0x03E2ED }.Select(id => new FormKey(ss.ModKey, id)).ToList();
var podOpenSound = new FormKey(ss.ModKey, 0x03E2D9);
podLever.VirtualMachineAdapter = new VirtualMachineAdapter { Version = 6, ObjectFormat = 2,
    Scripts = { new ScriptEntry { Name = "VSC:PodLightsScript", Flags = ScriptEntry.Flag.Local, Properties = { P("BejVSC_Quest", controller.FormKey),
        Objs("LightMarkers", podLightMarkers.Select(m => m.FormKey)), Objs("LightSounds", podLightSounds) } } } };
soldierPod.VirtualMachineAdapter = new VirtualMachineAdapter { Version = 6, ObjectFormat = 2,
    Scripts = { new ScriptEntry { Name = "VSC:SoldierPodScript", Flags = ScriptEntry.Flag.Local, Properties = { P("BejVSC_Quest", controller.FormKey),
        P("BejVSC_LinkPodFigure", linkPodFigure.FormKey), P("BejVSC_LinkPodPhantom", linkPodPhantom.FormKey), P("OpenSound", podOpenSound) } } } };
slate.VirtualMachineAdapter = new VirtualMachineAdapter { Version = 6, ObjectFormat = 2,
    Scripts = { new ScriptEntry { Name = "VSC:SlateScript", Flags = ScriptEntry.Flag.Local, Properties = { P("BejVSC_Quest", controller.FormKey) } } } };
// 0.0.24 (user, 2026-12-07: "I had trouble finding my way back to the other locations"; "Activities first, use your list
// of places, including whatever was special to Anasko"; "Add an activity for Anasko's private elevator"): ten
// activities, "Visit <place>" (0x900+ QUST BejVSC_Place_*, 0x910+ REFR BejVSC_PlaceMarker_*Ref, 0x920+ MESG
// BejVSC_Msg_Reached*). Each has a marker of ours on walkable floor at its place. The controller points each one's Way
// alias at its marker on the place's level and at that level's Citadel Lift on every other level (BejVSC_LevelLifts:
// the lift on the Main Level too, not the exit door; the Vortex teleport device on the Reactor Level). Spots come from
// the game's own signs, terminals and Anasko's scene markers in the source cells.
// Floor = the spot's height is a floor (a terminal or scene marker); otherwise it is a wall sign, with the floor below.
var levelLiftsProp = new ScriptObjectListProperty { Name = "BejVSC_LevelLifts" };
// The nearest walkable spot with room around it, within 6 m across of the given spot.
(P3Float Pos, double Off)? PlaceSpot(int li, double x, double y, double z, bool floor)
{
    (double X, double Y, double Z, double Score, double H)? best = null;
    for (var dx = -6.0; dx <= 6.0; dx += 0.5)
        for (var dy = -6.0; dy <= 6.0; dy += 0.5)
        {
            var h = Math.Sqrt(dx * dx + dy * dy);
            if (h > 6.0) continue;
            double px = x + dx, py = y + dy;
            var fz = floor ? FloorZ(li, px, py, z, 2.0) : FloorZ(li, px, py, z - 5, 7.0);
            if (fz == null || !Clear(li, px, py, fz.Value, 0.6)) continue;
            var score = h + (floor ? Math.Abs(fz.Value - z) : 0.5 * Math.Abs(fz.Value - (z - 3)));
            if (best == null || score < best.Value.Score) best = (px, py, fz.Value, score, h);
        }
    return best == null ? null : (new P3Float((float)best.Value.X, (float)best.Value.Y, (float)best.Value.Z), best.Value.H);
}
var anaskoLift = srcRefs.OfType<IPlacedObjectGetter>().Single(r => r.EditorID == "SFBGS001LC06_04_Ascent_AnaskosElevatorDoorRef");
if (levelOf[anaskoLift.FormKey] != 3) throw new Exception("Anasko's elevator door is not on the Palace Level");
var placeQuests = new List<Quest>(); var placeMarkers = new List<PlacedObject>(); var placeMsgs = new List<Message>();
R("\nPlace activities (0.0.24):");
for (var i = 0; i < places.Length; i++)
{
    var pl = places[i];
    P3Float pos; P3Float rot = new(0, 0, 0); string how;
    if (pl.Key == "AnaskosElevator")
    {
        var f = FrontOf(3, anaskoLift.Position, anaskoLift.Rotation.Z, 1.5) ?? throw new Exception("no floor in front of Anasko's elevator");
        (pos, rot, how) = (f.Pos, f.Rot, $"on the {f.Side} of its door {anaskoLift.FormKey.ID:X6} (a Citadel Lift in the copy, checked below)");
    }
    else
    {
        var s = PlaceSpot(pl.Level, pl.X, pl.Y, pl.Z, pl.Floor) ?? throw new Exception($"{pl.Name}: no walkable floor within 6 m of ({pl.X}, {pl.Y}, {pl.Z})");
        (pos, how) = (s.Pos, $"{s.Off:0.0} m across from the game's spot ({pl.X}, {pl.Y}, {pl.Z})");
    }
    var m = Own(new PlacedObject(FK(0x910 + (uint)i), StarfieldRelease.Starfield), $"BejVSC_PlaceMarker_{pl.Key}Ref");
    m.Base.SetTo(xmarker.FormKey);
    m.Position = pos; m.Rotation = rot;
    m.MajorRecordFlagsRaw |= PersistentFlag;
    cells[pl.Level].Persistent.Add(m);
    placeMarkers.Add(m);
    var title = "Visit " + pl.Name;
    var q = Own(new Quest(FK(0x900 + (uint)i), StarfieldRelease.Starfield), $"BejVSC_Place_{pl.Key}");
    q.Name = title;
    q.UnusedConditions = new(); q.Aliases = new();
    q.Data = new QuestData { Flags = 0, Priority = 40 };
    q.QuestType.SetTo(V<IKeywordGetter>(sf, "QuestTypeActivities"));
    q.Aliases.Add(new QuestReferenceAlias { ID = 0, Name = "Way", ForcedReference = new FormLinkNullable<IPlacedGetter>(m.FormKey), ALFG = 0, VoiceTypes = nullVoice });
    var where = char.ToUpper(pl.Name[0]) + pl.Name[1..] + " is " + levelPhrase[pl.Level] + ".";
    q.Stages.Add(Stage(10, where + " On any other level the marker leads to that level's Citadel Lift, whose menu names every level."));
    q.Objectives.Add(new QuestObjective { Index = 10, DisplayText = $"Go to {pl.Name} {levelPhrase[pl.Level]}", Targets = { new QuestObjectiveTarget { AliasID = 0 } } });
    mod.Quests.Add(q);
    placeQuests.Add(q);
    placeMsgs.Add(Messages.Hud(mod, $"BejVSC_Msg_Reached{pl.Key}", $"You've reached {pl.Name}.", 4, key: FK(0x920 + (uint)i)));
    R($"  {q.EditorID} \"{title}\": marker {m.FormKey.ID:X} at ({pos.X:0.0}, {pos.Y:0.0}, {pos.Z:0.0}) {levelPhrase[pl.Level]}, {how}");
}
if (placeQuests.Select(q => q.Name?.String).Distinct().Count() != places.Length) throw new Exception("two place activities have the same name");
ctlScript.Properties.AddRange(new ScriptProperty[]
{
    Objs("BejVSC_PlaceQuests", placeQuests.Select(q => q.FormKey)),
    Objs("BejVSC_PlaceMarkers", placeMarkers.Select(m => m.FormKey)),
    Objs("BejVSC_PlaceMessages", placeMsgs.Select(m => m.FormKey)),
    levelLiftsProp,   // filled after the copy, like BejVSC_WayOutRefs
    new ScriptIntListProperty { Name = "PlaceLevels", Data = new(places.Select(p => p.Level)) },
    new ScriptStringListProperty { Name = "PlaceNames", Data = new(places.Select(p => p.Key)) },
});

// Every Mandatory property in the .psc files must be filled above.
var filled = new Dictionary<string, IEnumerable<string>>
{
    ["ControllerScript"] = ctlScript.Properties.Select(p => p.Name), ["PlayerAliasScript"] = [],
    ["SlateScript"] = ["BejVSC_Quest"], ["PassageDoorScript"] = ["BejVSC_Quest"],
    ["FailsafeEffectScript"] = ["BejVSC_Quest", "BejVSC_Failsafe"],
    ["PodLightsScript"] = ["BejVSC_Quest", "LightMarkers", "LightSounds"],
    ["SoldierPodScript"] = ["BejVSC_Quest", "BejVSC_LinkPodFigure", "BejVSC_LinkPodPhantom", "OpenSound"],
};
foreach (var (file, names) in filled)
    foreach (var line in File.ReadLines(Path.Combine(scriptDir, "VSC", file + ".psc")).Where(l => l.Contains("Mandatory")))
    {
        var name = line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[2];
        if (!names.Contains(name)) throw new Exception($"{file}.{name} is Mandatory but not filled by the builder");
    }

// ---- lock own IDs, then copy ----------------------------------------------------------------------------------
R(IdLock.Apply(mod, Path.Combine(projectDir, "ids.lock.json")).ToString());

// Own records stay below CopyFirst; the copies fill CopyFirst up. Each copy's number is CopyFirst + the level's stride
// + the original's rank among every reference and navmesh of its source level (ordered by FormID), dropped ones
// included, so it is the same in every build and doesn't move when the copy filter changes. 0.0.8: a full plugin,
// one 0x10000 stride per level (the Main Level keeps 0x1000 + rank, as in 0.0.5-0.0.7).
const uint CopyFirst = 0x1000, LevelStride = 0x10000;
var (_, lastId) = Plugin.IdRange(Plugin.StyleOf(mod));
var ownTooHigh = mod.EnumerateMajorRecords().Where(r => r.FormKey.ModKey == modKey && r.FormKey.ID >= CopyFirst).Select(r => $"{r.EditorID} {r.FormKey.ID:X}").ToList();
if (ownTooHigh.Count > 0) throw new Exception($"own records must stay below {CopyFirst:X}: {string.Join(", ", ownTooHigh)}");
var copyKey = new Dictionary<FormKey, FormKey>();
for (var li = 0; li < levels.Length; li++)
{
    var sc = srcCells[li];
    var order = sc.Persistent.Concat(sc.Temporary).Select(r => r.FormKey).Concat(sc.NavigationMeshes.Select(n => n.FormKey)).ToList();
    if (order.Any(k => k.ModKey != ss.ModKey)) throw new Exception($"{sc.EditorID} holds records of another plugin: {order.First(k => k.ModKey != ss.ModKey)}");
    if (order.Count >= LevelStride - CopyFirst) throw new Exception($"{sc.EditorID} has {order.Count} records, more than one level's stride");
    var i = 0u;
    foreach (var k in order.OrderBy(k => k.ID)) copyKey[k] = FK(CopyFirst + (uint)li * LevelStride + i++);
}
if (copyKey.Values.Max(k => k.ID) > lastId) throw new Exception($"the copies don't fit the plugin's ID range (last {lastId:X})");
// Links to the front door now point at our exit door; links to a source cell at our copy of it.
var remap = new Dictionary<FormKey, FormKey> { [frontDoorKey] = exitRef.FormKey };
for (var li = 0; li < levels.Length; li++) remap[srcCells[li].FormKey] = cells[li].FormKey;
foreach (var o in keptAll) remap[o.FormKey] = copyKey[o.FormKey];
foreach (var n in srcCells.SelectMany(c => c.NavigationMeshes)) remap[n.FormKey] = copyKey[n.FormKey];
var keptKeys = keptAll.Select(o => o.FormKey).ToHashSet();
var droppedKeys = srcById.Keys.Where(k => !keptKeys.Contains(k)).ToHashSet();
// 0.0.8: a load door keeps its teleport when it is a plain door (not a load-elevator invisible door) whose
// destination door is copied too; every other load door is locked, as before.
bool LinksLevels(IPlacedObjectGetter o) => o.TeleportDestination is { } t && keptKeys.Contains(t.Door.FormKey) && o.FormKey != frontDoorKey
    && !Ed(o.Base.FormKey).Contains("LoadElevator", StringComparison.OrdinalIgnoreCase)
    && srcById.TryGetValue(t.Door.FormKey, out var d) && d is IPlacedObjectGetter dd && !Ed(dd.Base.FormKey).Contains("LoadElevator", StringComparison.OrdinalIgnoreCase);
// 0.0.13 (0.0.12 test, 2026-12-07: an auto-loot mod emptied copied containers it skips when the game says they're
// locked): every lock with a level in the game's data also has the LeveledLock flag (a one-off probe of the locks: 1,942 locked
// references in Starfield.esm and 435 in ShatteredSpace.esm; the only locks without it are key-only, level None). Up
// to 0.0.12 ours had Level Inaccessible with no flags, which the game read as unlocked. Our locks now match the game's.
LockData InaccessibleLock() => new() { Level = LockLevel.Inaccessible, Flags = LockData.Flag.LeveledLock };
var navDoorsCut = 0;
var podLitKept = new int[4]; var podDarkKept = new int[4];
var loadDoors = 0; var levelDoors = new List<(int From, int To, FormKey Door)>(); var owned = 0; var linksCut = 0; var containersLocked = 0;
var liftDoorsPlaced = new int[levels.Length]; var sealedDoorsPlaced = 0;
var openedDoors = new int[levels.Length]; var jammedReplaced = new int[levels.Length];
var openedList = new List<string>();
var elevatorParts = 0; var elevatorDoors = 0; var elevatorUnlocked = 0; var managersOn = 0; var elevatorLinksLost = new List<string>();
var elevatorKept = new HashSet<FormKey>();
for (var li = 0; li < levels.Length; li++)
{
    foreach (var o in kept[li])
    {
        var c = (PlacedObject)o.Duplicate(remap[o.FormKey]);
        c.FormVersion = o.FormVersion;
        c.EditorID = null;                    // vanilla names stay with the real Citadel (the console finds refs by name)
        c.EnableParent = null;
        c.LocationRefTypes = null;
        // 0.0.18: the lights. A lit-set ref follows our marker as it followed the game's enable marker; a dark-set ref
        // followed the game's disable marker, which is on while the lights are off, so it follows ours the opposite way.
        if (li == 2 && o.EnableParent is { } oep)
        {
            var srcOpposite = (oep.Flags & EnableParent.Flag.SetEnableStateToOppositeOfParent) != 0;
            if (podLightOn.TryGetValue(oep.Reference.FormKey, out var ln))
            {
                c.EnableParent = new EnableParent { Reference = new FormLink<IPlacedGetter>(podLightMarkers[ln].FormKey), Flags = srcOpposite ? EnableParent.Flag.SetEnableStateToOppositeOfParent : 0 };
                podLitKept[ln]++;
            }
            else if (podLightOff.TryGetValue(oep.Reference.FormKey, out var dn))
            {
                c.EnableParent = new EnableParent { Reference = new FormLink<IPlacedGetter>(podLightMarkers[dn].FormKey), Flags = srcOpposite ? 0 : EnableParent.Flag.SetEnableStateToOppositeOfParent };
                podDarkKept[dn]++;
            }
        }
        var baseType = cache.TryResolve<IStarfieldMajorRecordGetter>(o.Base.FormKey, out var b) ? b.GetType().Name.Replace("BinaryOverlay", "") : "?";
        var elevator = IsElevatorPart(o) && !retiredFronts.Contains(o.FormKey);
        if (elevator)
        {
            // 0.0.9: an elevator keeps its scripts and links. The manager's IsOperational is False in the game's data
            // (the Citadel's elevators are out of service); in the copy every manager is switched on.
            elevatorParts++;
            elevatorKept.Add(c.FormKey);
            foreach (var p in c.VirtualMachineAdapter?.Scripts.SelectMany(s => s.Properties).OfType<ScriptBoolProperty>().Where(p => p.Name == "IsOperational") ?? [])
                if (!p.Data) { p.Data = true; managersOn++; }
            foreach (var l in c.LinkedReferences.Where(l => droppedKeys.Contains(l.Reference.FormKey)))
                elevatorLinksLost.Add($"{o.FormKey.ID:X6} {Ed(o.Base.FormKey)} -> {Ed(l.KeywordOrReference.FormKey)} {l.Reference.FormKey.ID:X6} {Ed(srcById[l.Reference.FormKey] is IPlacedObjectGetter lp ? lp.Base.FormKey : FormKey.Null)}");
            // A locked elevator door (lock level Inaccessible) reads as an inaccessible floor, so none stays locked.
            if (o.Lock != null && baseType == "Door") { c.Lock = null; elevatorUnlocked++; }
        }
        else c.VirtualMachineAdapter = null;
        // 0.6.0 (audit finding 1): a base with the game's scripts gets a script-free base of ours where one is made
        // (the Shattered Space computers, the Vortex pods; see "Copied bases with scripts" in the report).
        if (ownBaseFor.TryGetValue(o.Base.FormKey, out var obk))
        {
            c.Base.SetTo(obk);
            ownBasesPlaced[obk] = ownBasesPlaced.GetValueOrDefault(obk) + 1;
            if (mod.Statics.ContainsKey(obk)) c.Lock = null;   // a computer that became a static has nothing to hack
        }
        // 0.0.10: dead doors become the Citadel Lift or a "Sealed Door". The reference's Inaccessible flag goes, so
        // the game shows the name and the prompt (the lift's script is on its base).
        if (liftBases.TryGetValue(o.Base.FormKey, out var lb) && IsLiftDoor(o))
        {
            c.Base.SetTo(lb.FormKey);
            c.MajorRecordFlagsRaw &= ~InaccessibleFlag;
            c.Lock = null;
            liftDoorsPlaced[li]++;
        }
        else if (sealedBases.TryGetValue(o.Base.FormKey, out var sb) && IsSealedDoor(o))
        {
            // 0.0.11: an activator, so it can't open; the 0x100 flag goes so the name and prompt show.
            c.Base.SetTo(sb);
            c.MajorRecordFlagsRaw &= ~InaccessibleFlag;
            c.Lock = null;
            sealedDoorsPlaced++;
        }
        else if (openBases.TryGetValue(o.Base.FormKey, out var ob) && IsTerminalOnlyDoor(o))
        {
            c.Base.SetTo(ob);   // 0.0.12: opens by hand
            openedDoors[li]++;
            openedList.Add($"{c.FormKey.ID:X6} ({Ed(o.Base.FormKey)}) on {levels[li].Name} at ({o.Position.X:0.0}, {o.Position.Y:0.0}, {o.Position.Z:0.0})");
        }
        else if (jammedDoor.TryGetValue(o.Base.FormKey, out var jd))
        {
            c.Base.SetTo(jd);   // 0.0.12: the ordinary door instead of the bars
            jammedReplaced[li]++;
        }
        linksCut += c.LinkedReferences.RemoveAll(l => droppedKeys.Contains(l.KeywordOrReference.FormKey) || droppedKeys.Contains(l.Reference.FormKey)
            || !elevator && Ed(l.KeywordOrReference.FormKey).StartsWith("LoadElevator"));
        // 0.0.8: two Pinnacle Park refs are attached to a dropped battle marker (SFBGS001LC06_Battle_05_WallMarker03).
        if (!c.AttachRef.IsNull && droppedKeys.Contains(c.AttachRef.FormKey)) { c.AttachRef.Clear(); linksCut++; }
        // Elevator parts keep the game's Persistent flag: floors, managers and cars find each other across cells.
        var persistent = elevator && (o.MajorRecordFlagsRaw & PersistentFlag) != 0;
        // 0.0.11: a level's own lift is a script property and the exit marker's alias target.
        if (levelLift.Any(l => l?.FormKey == o.FormKey)) persistent = true;
        if (c.TeleportDestination != null && elevator && keptKeys.Contains(o.TeleportDestination!.Door.FormKey))
        {
            persistent = true;
            elevatorDoors++;
        }
        else if (c.TeleportDestination != null)
        {
            if (elevator) elevatorLinksLost.Add($"{o.FormKey.ID:X6} {Ed(o.Base.FormKey)} teleport -> {o.TeleportDestination!.Door.FormKey.ID:X6} (not copied)");
            if (LinksLevels(o))
            {
                // A teleport's destination door must be persistent, or the game can't find it from another cell.
                persistent = true;
                levelDoors.Add((li, levelOf[o.TeleportDestination!.Door.FormKey], c.FormKey));
            }
            else
            {
                c.TeleportDestination = null;
                c.Lock = InaccessibleLock();
                loadDoors++;
            }
        }
        if (persistent) c.MajorRecordFlagsRaw |= PersistentFlag;
        else c.MajorRecordFlagsRaw &= ~PersistentFlag;      // not persistent: nothing scripts these
        if (takeable.Contains(baseType))
        {
            c.Ownership = new Ownership { Owner = new FormLink<IOwnerGetter>(owner.FormKey) };
            owned++;
        }
        // 0.0.5 (user, 2026-12-03): every container is locked Inaccessible. Their bases respawn, so in a copy you can
        // visit forever they would be a loot farm; locked, they keep their look and display cases still show their gear.
        if (baseType == "Container")
        {
            c.Lock = InaccessibleLock();
            containersLocked++;
        }
        (persistent ? cells[li].Persistent : cells[li].Temporary).Add(c);
    }
    foreach (var n in srcCells[li].NavigationMeshes)
    {
        var nm = (NavigationMesh)n.Duplicate(remap[n.FormKey]);
        // 0.0.12: the navmesh's door entries for the retired elevators' invisible doors go with them (0.6.0: every door left out).
        if (nm.NavmeshGeometry?.DoorTriangles is { } dts) navDoorsCut += dts.RemoveAll(d => d.Door.FormKey != frontDoorKey && droppedKeys.Contains(d.Door.FormKey));
        cells[li].NavigationMeshes.Add(nm);
    }
}
R($"Navmesh: {navDoorsCut} door entries for doors left out of the copy removed.");
// 0.7.1: 0.0.23 reported the pieces that passed the enable-parent step as kept ("14 of 14") while the layer filter
// dropped every one later in the loop. The report and the check now count what reached the copied cells, and the set
// itself must stay the 14 pieces of the two holes (8 in the Crusader's Hall rooms, 6 in the Palace maintenance room),
// so a game update or a filter change that shrinks it stops the build too.
var keptFill = keptAll.Count(o => ascentFill.Contains(o.FormKey));
R($"Ascent floor fill (0.0.23, checked since 0.7.1): {keptFill} of {ascentFill.Count} floor and ceiling pieces under the Ascent's marker are in the copied cells (where the game's start leaves a hole; {ascentFilled} passed the enable-parent step): " + string.Join(", ", ascentFill.Select(fk => srcById[fk] is IPlacedObjectGetter o ? $"{fk.ID:X6} {Ed(o.Base.FormKey)} on {levels[levelOf[fk]].Name.Replace("Scaled Citadel - ", "")} at ({o.Position.X:0.0}, {o.Position.Y:0.0}, {o.Position.Z:0.0})" : fk.ID.ToString("X6"))) + ".");
var fillPerLevel = ascentFill.GroupBy(fk => levelOf[fk]).ToDictionary(g => g.Key, g => g.Count());
if (ascentFill.Count != 14 || fillPerLevel.GetValueOrDefault(0) != 8 || fillPerLevel.GetValueOrDefault(3) != 6)
    throw new Exception($"expected 14 Ascent fill pieces (8 on the Main Level, 6 on the Palace Level), found {ascentFill.Count}: " +
        string.Join(", ", fillPerLevel.Select(kv => $"{kv.Value} on {levels[kv.Key].Name}")));
if (keptFill != ascentFill.Count)
    throw new Exception($"only {keptFill} of the {ascentFill.Count} Ascent floor and ceiling pieces reached the copy: the Crusader's Hall and Palace maintenance-room holes stay open");
if (podLitKept.Any(n => n == 0) || podDarkKept.Any(n => n == 0)) throw new Exception($"Pod Room Lights: a part has no lit or no dark set (lit {string.Join("/", podLitKept)}, dark {string.Join("/", podDarkKept)})");
R($"Pod Room Lights (0.0.18): lever {podLeverRef.EditorID} at ({podLeverRef.Position.X:0.0}, {podLeverRef.Position.Y:0.0}, {podLeverRef.Position.Z:0.0}); lit sets kept {string.Join(" / ", podLitKept)} ({podLitKept.Sum()}) and " +
  $"dark sets {string.Join(" / ", podDarkKept)} ({podDarkKept.Sum()}) for the pod room and the hall's near, middle and far parts, on BejVSC_PodLights01Ref-04Ref.");
mod.RemapLinks(remap);
mod.ModHeader.Stats.NextFormID = mod.EnumerateMajorRecords().Where(r => r.FormKey.ModKey == modKey).Max(r => r.FormKey.ID) + 1;
R($"\nCopied {keptAll.Count} references ({levelDoors.Count} load doors joining the levels, {loadDoors} other load doors locked as Inaccessible, {containersLocked} containers locked as Inaccessible, " +
  $"{owned} takeable items owned by {owner.EditorID}, {linksCut} linked refs cut) and {srcCells.Sum(c => c.NavigationMeshes.Count)} navmeshes.");
for (var li = 0; li < levels.Length; li++)
    R($"  {cells[li].EditorID} ({levels[li].Name}): {cells[li].Persistent.Count + cells[li].Temporary.Count} references, {cells[li].NavigationMeshes.Count} navmeshes, IDs {CopyFirst + (uint)li * LevelStride:X}-{cells[li].Temporary.Concat(cells[li].Persistent).Where(r => r.FormKey.ID >= CopyFirst).Select(r => r.FormKey.ID).DefaultIfEmpty().Max():X}");
foreach (var (from, to, door) in levelDoors) R($"  level door {door.ID:X}: {levels[from].Name} -> {levels[to].Name}");

var copyRefs = cells.SelectMany(c => c.Persistent.Concat(c.Temporary)).OfType<PlacedObject>().ToDictionary(r => r.FormKey);
var cellOfCopy = cells.SelectMany((c, i) => c.Persistent.Concat(c.Temporary).Select(r => (r.FormKey, i))).ToDictionary(x => x.FormKey, x => x.i);
// 0.0.9: the elevators. A manager's unkeyworded link chain lists its floors (LoadElevatorManagerScript.GetLoadElevatorFloors);
// each floor's LoadElevatorLobbyDoor link is the invisible door the manager activates to send the player there.
R($"\nElevators: {elevatorParts} parts kept, {managersOn} managers switched on, {elevatorDoors} elevator doors keep their teleports, {elevatorUnlocked} elevator doors unlocked.");
var lobbyKw = V<IKeywordGetter>(sf, "LoadElevatorLobbyDoor").FormKey;
var managerBase = V<IActivatorGetter>(sf, "LoadElevator_ManagerMarker").FormKey;
// The Grand Foyer managers (no floor link in the game's data) are linked to their Palace floor; 0.6.1: their Main floor
// is not in the copy (see "Grand Foyer elevators" above).
var managersLinked = 0;
foreach (var (srcM, firstFloor) in managerFirstFloor)
{
    var m = copyRefs[remap[srcM]];
    if (m.LinkedReferences.Any(l => l.KeywordOrReference.IsNull)) throw new Exception($"elevator manager {m.FormKey.ID:X} already has a floor link");
    m.LinkedReferences.Add(new LinkedReferences { KeywordOrReference = new FormLink<IKeywordLinkedReferenceGetter>(FormKey.Null), Reference = new FormLink<IPlacedGetter>(remap[firstFloor]) });
    managersLinked++;
}
R($"  {managersLinked} managers linked to the floor after their unreachable Main Level floor (no floor link in the game's data).");
var elevatorCount = 0; var elevatorsNamed = 0;
var floorSpots = new List<(int Level, P3Float Pos)>();
var chainTable = new List<string>();
var floorsInChains = new HashSet<FormKey>();
foreach (var m in copyRefs.Values.Where(r => r.Base.FormKey == managerBase).OrderBy(r => r.FormKey.ID))
{
    var floors = new List<string>();
    var floorLevels = new List<int>();
    var floorIds = new List<string>();
    var next = m.LinkedReferences.FirstOrDefault(l => l.KeywordOrReference.IsNull)?.Reference.FormKey ?? FormKey.Null;
    for (var guard = 0; !next.IsNull && guard < 20; guard++)
    {
        if (!copyRefs.TryGetValue(next, out var f)) { elevatorLinksLost.Add($"manager {m.FormKey.ID:X} floor link -> {next} is not in the copy"); break; }
        floorsInChains.Add(f.FormKey);
        floorIds.Add(f.FormKey.ID.ToString("X"));
        var lobby = f.LinkedReferences.FirstOrDefault(l => l.KeywordOrReference.FormKey == lobbyKw)?.Reference.FormKey ?? FormKey.Null;
        if (!copyRefs.TryGetValue(lobby, out var ld) || ld.TeleportDestination is not { } td || !copyRefs.ContainsKey(td.Door.FormKey))
            elevatorLinksLost.Add($"manager {m.FormKey.ID:X} floor {f.FormKey.ID:X}: lobby door {lobby} has no working teleport");
        else
        {
            floors.Add(levels[cellOfCopy[td.Door.FormKey]].Name.Replace("Scaled Citadel - ", ""));
            floorLevels.Add(cellOfCopy[td.Door.FormKey]);
        }
        next = f.LinkedReferences.FirstOrDefault(l => l.KeywordOrReference.IsNull)?.Reference.FormKey ?? FormKey.Null;
        // 0.0.12: a floor must open onto the level, not onto gray space (the Research elevators' Acolytes' Gate had
        // only its car): walkable navmesh 3 to 8 m from the car, at about the car's height.
        var fl = cellOfCopy[f.FormKey];
        var around = navTris[fl].Count(t => (t.A.X + t.B.X + t.C.X) / 3 is var cx && (t.A.Y + t.B.Y + t.C.Y) / 3 is var cy
            && Math.Sqrt(Math.Pow(cx - f.Position.X, 2) + Math.Pow(cy - f.Position.Y, 2)) is >= 3 and <= 8 && Math.Abs((t.A.Z + t.B.Z + t.C.Z) / 3 - f.Position.Z) < 2);
        if (around < 5) elevatorLinksLost.Add($"manager {m.FormKey.ID:X} floor {f.FormKey.ID:X} on {levels[fl].Name}: only {around} navmesh triangles 3 to 8 m from its car (no level around it)");
        floorSpots.Add((fl, f.Position));
    }
    elevatorCount++;
    // 0.0.11: a two-floor elevator between the Palace Level and Pinnacle Park gets our floor names. The game's
    // two-floor button shows the other floor's name (FirstFloorName / SecondFloorName); FloorNames is for three or more.
    var named = "";
    if (floorLevels.Count == 2 && floorLevels.Distinct().Count() == 2 && floorLevels.All(floorNameOf.ContainsKey))
    {
        var props = m.VirtualMachineAdapter?.Scripts.Single(s => s.Properties.Any(p => p.Name is "IsOperational" or "FloorNames" or "FirstFloorName" or "SecondFloorName")).Properties
            ?? throw new Exception($"elevator manager {m.FormKey.ID:X} has no LoadElevatorManagerScript");
        props.RemoveAll(p => p.Name is "FloorNames" or "FirstFloorName" or "SecondFloorName");
        props.Add(P("FirstFloorName", floorNameOf[floorLevels[0]].FormKey));
        props.Add(P("SecondFloorName", floorNameOf[floorLevels[1]].FormKey));
        elevatorsNamed++;
        named = " (our floor names)";
    }
    R($"  elevator {m.FormKey.ID:X} in {levels[cellOfCopy[m.FormKey]].Name}: floors {string.Join(" / ", floors)}{named}");
    chainTable.Add($"{m.FormKey.ID:X}: manager in the copy yes; floors {string.Join(", ", floorIds)} ({string.Join(" / ", floors)}) kept");
}
if (elevatorsNamed != 5) throw new Exception($"{elevatorsNamed} Palace/Pinnacle elevators got floor names, not 5 (0.0.13: one of the seven is the Citadel Lift; 0.0.22: Anasko's is too)");
if (elevatorLinksLost.Count > 0)
{
    File.WriteAllLines(reportPath, report.Concat(elevatorLinksLost.Select(b => "ELEVATOR " + b)));
    throw new Exception($"{elevatorLinksLost.Count} elevator links are broken in the copy (first: {elevatorLinksLost[0]}); see {reportPath}");
}
R($"Check: all {elevatorCount} elevators have every floor, and each floor's door leads into the copy.");
// 0.6.1: the chains 0.0.31 had working (its copy report, 2026-12-08: elevators 309B, 30A5, 30AF, 30B9 and 30C3 on the
// Main Level, each Palace Level / Pinnacle Park, our floor names) must all be here, and no other.
var chains0031 = new[] { 0x309Bu, 0x30A5u, 0x30AFu, 0x30B9u, 0x30C3u };
var chainsNow = copyRefs.Values.Where(r => r.Base.FormKey == managerBase).Select(r => r.FormKey.ID).OrderBy(x => x).ToList();
if (!chainsNow.SequenceEqual(chains0031)) throw new Exception($"the copy's elevators are {string.Join(", ", chainsNow.Select(x => x.ToString("X")))}, not 0.0.31's working five {string.Join(", ", chains0031.Select(x => x.ToString("X")))}");
// 0.6.1: every kept floor marker must reach a manager the way LoadElevatorFloorScript does (back along the refs
// linked to it without a keyword), or it fails on every load as the Main floors did.
var linkedToMe = copyRefs.Values.SelectMany(r => r.LinkedReferences.Where(l => l.KeywordOrReference.IsNull).Select(l => (From: r, To: l.Reference.FormKey)))
    .ToLookup(x => x.To, x => x.From);
var floorBaseKey = V<IActivatorGetter>(sf, "LoadElevator_FloorMarker").FormKey;
foreach (var f in copyRefs.Values.Where(r => r.Base.FormKey == floorBaseKey))
{
    var cur = f; var hops = 0;
    while (cur.Base.FormKey != managerBase && hops++ < 10)
    {
        var backRefs = linkedToMe[cur.FormKey].ToList();
        if (backRefs.Count == 0) throw new Exception($"kept elevator floor {f.FormKey.ID:X} on {levels[cellOfCopy[f.FormKey]].Name} has no manager behind it (nothing links to {cur.FormKey.ID:X})");
        cur = backRefs[0];
    }
    if (cur.Base.FormKey != managerBase || !floorsInChains.Contains(f.FormKey)) throw new Exception($"kept elevator floor {f.FormKey.ID:X} is in no manager's chain");
}
R($"Check (0.6.1): the five elevators 0.0.31 had working are all here, and every kept floor marker reaches its manager.");
R("Elevator chains (0.6.1):");
foreach (var t in chainTable) R($"  {t}");
foreach (var f in orphanFloors) R($"  Main Level floor {f.FormKey.ID:X6} (game): no manager links to it; left out");
// 0.6.0 (audit finding 1): no copied reference may carry a script of its own, and no base of a copied reference from
// the game (or terminal menu reachable from one) may carry a script fragment or a script property pointing at a quest.
// Allowed, with the reason: the Citadel's reactors (DLC001:SFBGS001LC06ReactorScript) hold the real quest only to
// listen for its ReactorStateChange event, which the quest sends to the reactors it registered (the real ones); on
// load the script spins the reactor (its Active state), and it never sets a stage. Without it they would stand still.
var allowedQuestScripts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    ["DLC001:SFBGS001LC06ReactorScript"] = "holds the quest only to listen for its event; spins the reactor on load; sets no stage",
};
var scriptBad = new List<string>(); var scriptAllowed = new Dictionary<string, int>(); var scriptedVanilla = new Dictionary<string, int>();
foreach (var r in copyRefs.Values)
{
    if (r.VirtualMachineAdapter is { } rvm && r.FormKey.ID >= CopyFirst)
    {
        // 0.6.1: the game's elevator parts keep their own scripts (as in 0.0.9-0.0.31); nothing else may.
        if (!elevatorKept.Contains(r.FormKey) || HasFragments(rvm) || PointsAtQuest(rvm)) scriptBad.Add($"{r.FormKey.ID:X} carries its own scripts");
        else { var en = "elevator part: " + string.Join(", ", rvm.Scripts.Select(s => s.Name)); scriptedVanilla[en] = scriptedVanilla.GetValueOrDefault(en) + 1; }
    }
    var bk = r.Base.FormKey;
    if (bk.ModKey == modKey) continue;   // our own bases: our scripts; our terminals and menus are checked below
    var vm = VmOf(bk);
    if (cache.TryResolve<ITerminalGetter>(bk, out var tg))
        foreach (var m in MenuTree(tg.Menu.FormKey).Where(m => HasFragments(m.VirtualMachineAdapter) || PointsAtQuest(m.VirtualMachineAdapter)))
            scriptBad.Add($"{r.FormKey.ID:X} ({Ed(bk)}): terminal menu {m.EditorID} has script fragments or a quest property");
    if (vm == null) continue;
    var names = string.Join(", ", vm.Scripts.Select(s => s.Name));
    if (HasFragments(vm)) scriptBad.Add($"{r.FormKey.ID:X} ({Ed(bk)}): its base has script fragments");
    else if (PointsAtQuest(vm))
    {
        var key = $"{Ed(bk)}: {names} ({string.Join("; ", vm.Scripts.Select(s => allowedQuestScripts.GetValueOrDefault(s.Name, "?")).Distinct())})";
        if (vm.Scripts.All(s => allowedQuestScripts.ContainsKey(s.Name))) scriptAllowed[key] = scriptAllowed.GetValueOrDefault(key) + 1;
        else scriptBad.Add($"{r.FormKey.ID:X} ({Ed(bk)}): its base's script points at a quest ({names})");
    }
    else scriptedVanilla[$"{Ed(bk)}: {names}"] = scriptedVanilla.GetValueOrDefault($"{Ed(bk)}: {names}") + 1;
}
// Our terminals and their menus: no scripts at all, and every submenu they lead to is ours.
foreach (var t in mod.Terminals) if (t.VirtualMachineAdapter != null) scriptBad.Add($"our terminal {t.EditorID} has a script");
foreach (var m in mod.TerminalMenus)
{
    if (m.VirtualMachineAdapter != null) scriptBad.Add($"our terminal menu {m.EditorID} has a script");
    foreach (var it in m.MenuItems ?? []) if (it.Target is TerminalMenuItemSubmenu sm && !sm.Submenu.IsNull && sm.Submenu.FormKey.ModKey != modKey)
        scriptBad.Add($"our terminal menu {m.EditorID} leads to the game's menu {Ed(sm.Submenu.FormKey)}");
}
if (scriptBad.Count > 0)
{
    File.WriteAllLines(reportPath, report.Concat(scriptBad.Select(b => "SCRIPT " + b)));
    throw new Exception($"{scriptBad.Count} copied references bring a game script that can reach a quest (first: {scriptBad[0]}); see {reportPath}");
}
R($"Check: no copied reference brings a script fragment or a quest property (0.6.0). Own bases placed by the copy (the soldier pods and the lower-tier device then take theirs): {string.Join(", ", ownBasesPlaced.Select(kv => $"{mod.EnumerateMajorRecords().First(x => x.FormKey == kv.Key).EditorID} x{kv.Value}"))}.");
foreach (var (k, n) in scriptAllowed) R($"  allowed (points at a quest): {n,4}  {k}");
foreach (var (k, n) in scriptedVanilla.OrderBy(x => x.Key)) R($"  game base scripts kept (no quest, no fragments): {n,4}  {k}");

// 0.0.11: the Citadel Lift. Every level has its own lift, and its arrival spot is on the navmesh within 2 m of it.
var wayOut = new FormKey[levels.Length];
liftDoorsPlaced[2]++;   // the Vortex pod device
// 0.0.17: the pod hall's lower-tier pod is the Reactor Level's second lift.
var hallPodCopy = copyRefs[remap[hallPod.FormKey]];
hallPodCopy.Base.SetTo(podLift.FormKey);
liftDoorsPlaced[2]++;
// 0.0.18: the soldier pods (user: all reachable ones, a fight in both Friendly and Hostile modes). Every soldier figure on
// the middle catwalk or the lowest tier (z below 0; the others sit in the upper pods of two-high stacks, out of reach) stands in a game pod at its spot; that
// pod becomes BejVSC_SoldierPod and a Vortex Phantom waits, disabled, 1.5 m in front of its opening (local -X), or on
// the nearest clear floor within 3 m, never on the pod room's side of the glass. No Friendly/Hostile enable parent.
const uint PodPhantomFirst = 0xF000 + 2 * 0x10000 + 0xF00;   // the end of the Reactor Level's resident range
var soldierFigureBase = V<IActivatorGetter>(ss, "SFBGS001_MQ06_VortexPod_VaruunSoldier_ActivatorOn").FormKey;
var podPhantomBases = hostileBases.Where(k => Ed(k).Contains("VortexPhantom")).ToList();
if (podPhantomBases.Count != 4) throw new Exception($"expected 4 Vortex Phantom kinds, found {podPhantomBases.Count}");
var podPhantoms = new HashSet<FormKey>();
var soldierPodSpots = new List<P3Float>();
var sealedSoldierPods = new List<string>();
var soldierPodTiers = new int[2];
var podPhantomNext = PodPhantomFirst;
var stackedFigures = kept[2].Count(o => o.Base.FormKey == soldierFigureBase && o.Position.Z >= 0);   // in the upper pods of the stacks, about 4 m over the catwalk
foreach (var fig in kept[2].Where(o => o.Base.FormKey == soldierFigureBase && o.Position.Z < 0).OrderBy(o => o.FormKey.ID))
{
    var pods = kept[2].Where(o => o.Base.FormKey == podSrc.FormKey && Math.Abs(o.Position.X - fig.Position.X) < 0.1
        && Math.Abs(o.Position.Y - fig.Position.Y) < 0.1 && Math.Abs(o.Position.Z - fig.Position.Z) < 0.1).ToList();
    if (pods.Count != 1) throw new Exception($"soldier figure {fig.FormKey.ID:X6} at {fig.Position} stands in {pods.Count} game pods");
    var pod = pods[0];
    if (pod.FormKey == hallPod.FormKey) throw new Exception("the lower-tier teleport device holds a soldier figure");
    double prz = pod.Rotation.Z;
    var tries = new List<(double Dx, double Dy)> { (-Math.Cos(prz) * 1.5, Math.Sin(prz) * 1.5) };
    foreach (var d in new[] { 1.0, 1.5, 2.0, 2.5, 3.0 })
        for (var k = 0; k < 12; k++) tries.Add((Math.Cos(k * Math.PI / 6) * d, Math.Sin(k * Math.PI / 6) * d));
    (double X, double Y, float Z)? pspot = null;
    foreach (var (dx, dy) in tries)
    {
        double x = pod.Position.X + dx, y = pod.Position.Y + dy;
        if (FloorZ(2, x, y, pod.Position.Z, 1.0) is { } z && Clear(2, x, y, z, 0.4) && ReactorPiece(x, y, z) is { } pc && pc != entrancePiece) { pspot = (x, y, z); break; }
    }
    if (pspot is not { } ps) { sealedSoldierPods.Add($"{pod.FormKey.ID:X6} at ({pod.Position.X:0.0}, {pod.Position.Y:0.0}, {pod.Position.Z:0.0})"); continue; }
    var podCopy = copyRefs[remap[pod.FormKey]];
    podCopy.Base.SetTo(soldierPod.FormKey);
    var ph = new PlacedNpc(FK(podPhantomNext++), StarfieldRelease.Starfield) { FormVersion = Plugin.CkFormVersion,
        Position = new P3Float((float)ps.X, (float)ps.Y, ps.Z), Rotation = new P3Float(0, 0, HeadingOf(ps.X - pod.Position.X, ps.Y - pod.Position.Y)) };
    ph.Base.SetTo(podPhantomBases[podPhantoms.Count % podPhantomBases.Count]);
    ph.MajorRecordFlagsRaw |= 0x800;   // initially disabled: the pod's script enables it
    cells[2].Temporary.Add(ph);
    podPhantoms.Add(ph.FormKey);
    podCopy.LinkedReferences.Add(new LinkedReferences { KeywordOrReference = new FormLink<IKeywordLinkedReferenceGetter>(linkPodFigure.FormKey), Reference = new FormLink<IPlacedGetter>(remap[fig.FormKey]) });
    podCopy.LinkedReferences.Add(new LinkedReferences { KeywordOrReference = new FormLink<IKeywordLinkedReferenceGetter>(linkPodPhantom.FormKey), Reference = new FormLink<IPlacedGetter>(ph.FormKey) });
    soldierPodSpots.Add(pod.Position);
    soldierPodTiers[pod.Position.Z < -5 ? 0 : 1]++;
}
if (podPhantoms.Count == 0) throw new Exception("no soldier pod could be opened");
R($"Soldier pods (0.0.18): {podPhantoms.Count} open to wake a Vortex Phantom ({soldierPodTiers[0]} on the lowest tier, {soldierPodTiers[1]} on the middle catwalk; " +
  $"Phantoms {string.Join(", ", podPhantomBases.Select(Ed))} in turn, IDs {PodPhantomFirst:X}-{podPhantomNext - 1:X}); " +
  $"{stackedFigures} more in upper pods of the stacks, out of reach; sealed (no clear floor within 3 m): {(sealedSoldierPods.Count == 0 ? "none" : string.Join("; ", sealedSoldierPods))}.");
wayOut[0] = exitRef.FormKey;
for (var li = 1; li < levels.Length; li++)
    wayOut[li] = li == 2 ? podRef.FormKey : remap[levelLift[li]!.FormKey];
for (var li = 0; li < levels.Length; li++)
{
    if (liftDoorsPlaced[li] == 0) throw new Exception($"{levels[li].Name} has no Citadel Lift");
    // Pinnacle Park's arrival stands outside the elevator car, 2.6 m from the front's pivot (0.0.23).
    var arrivalMax = li == 4 ? 3.5 : 2.0;
    if (Dist2D(liftArrivals[li].Position, liftPositions[li]) > arrivalMax) throw new Exception($"the lift arrival on {levels[li].Name} is more than {arrivalMax} m from its lift");
    if (li > 0 && !copyRefs.TryGetValue(wayOut[li], out _)) throw new Exception($"the exit marker target on {levels[li].Name} is not in the copy");
}
// 0.0.15 (user, 2026-12-07: "the activator does not work"): 0.0.13 built the Reactor Level's pod device without the
// lift script, because only the door lifts' bases got it. Every Citadel Lift in the copy (the copied lift doors and
// elevator fronts, and the pod) must stand on a base of ours that carries VSC:PassageDoorScript with IsLift.
bool HasLiftScript(FormKey baseKey) => mod.Activators.FirstOrDefault(x => x.FormKey == baseKey) is { } act
    && act.VirtualMachineAdapter?.Scripts.Any(s => s.Name == "VSC:PassageDoorScript" && s.Properties.OfType<ScriptBoolProperty>().Any(p => p.Name == "IsLift" && p.Data)) == true;
var liftCopies = liftRefs.Where(remap.ContainsKey).Select(k => remap[k]).Append(podRef.FormKey).Append(hallPodCopy.FormKey).Where(copyRefs.ContainsKey).ToList();
var unscriptedLifts = liftCopies.Where(k => !HasLiftScript(copyRefs[k].Base.FormKey)).ToList();
if (unscriptedLifts.Count > 0)
    throw new Exception($"{unscriptedLifts.Count} Citadel Lifts have a base without the lift script: " + string.Join(", ", unscriptedLifts.Select(k => $"{k.ID:X} (base {Ed(copyRefs[k].Base.FormKey)})")));
if (liftCopies.Count != liftDoorsPlaced.Sum()) throw new Exception($"{liftCopies.Count} lift references in the copy, but {liftDoorsPlaced.Sum()} lifts counted");
R($"Check: all {liftCopies.Count} Citadel Lifts stand on a base with the lift script ({string.Join(", ", liftCopies.Select(k => copyRefs[k].Base.FormKey).Distinct().Select(b => mod.Activators.First(x => x.FormKey == b).EditorID))}).");
foreach (var fk in wayOut) wayOutProp.Objects.Add(new ScriptObjectProperty { Object = new FormLink<IStarfieldMajorRecordGetter>(fk), Alias = -1 });
R($"\nCitadel Lift: {liftDoorsPlaced.Sum()} lifts ({string.Join(", ", Enumerable.Range(0, levels.Length).Select(i => $"{liftDoorsPlaced[i]} on {levels[i].Name}"))}); " +
  $"{sealedDoorsPlaced} dead doors are Sealed Door activators; {elevatorsNamed} game elevators got our floor names.");
for (var li = 0; li < levels.Length; li++)
    R($"  {levels[li].Name}: {arrivalNotes[li]}; exit marker -> {wayOut[li].ID:X}");
// 0.0.24: where the place markers point on the levels other than their own: each level's Citadel Lift. Anasko's
// elevator, one place, must be a Citadel Lift in the copy.
if (!remap.TryGetValue(anaskoLift.FormKey, out var anaskoLiftCopy) || !copyRefs.TryGetValue(anaskoLiftCopy, out var anaskoLiftRef) || !HasLiftScript(anaskoLiftRef.Base.FormKey))
    throw new Exception("Anasko's elevator door (012EAF) is not a Citadel Lift in the copy");
var levelLifts = Enumerable.Range(0, levels.Length).Select(li => li == 2 ? podRef.FormKey : remap[levelLift[li]!.FormKey]).ToList();
foreach (var fk in levelLifts) levelLiftsProp.Objects.Add(new ScriptObjectProperty { Object = new FormLink<IStarfieldMajorRecordGetter>(fk), Alias = -1 });
R($"  Place activities: Anasko's elevator door 012EAF is Citadel Lift {anaskoLiftCopy.ID:X}; on other levels the place markers lead to each level's lift: "
  + string.Join(", ", levelLifts.Select((k, li) => $"{levels[li].Name.Replace("Scaled Citadel - ", "")} {k.ID:X}")) + ".");

for (var li = 0; li < levels.Length; li++)
    R($"  menu {liftMenus[li].EditorID}: " + string.Join(" | ", liftMenus[li].MenuButtons.Select((b, i) => $"{b.Text?.String} -> {(liftDestinations[li * 5 + i] < 0 ? "stay" : (liftDestinations[li * 5 + i] + 1).ToString())}")));
// The menu table must match the buttons: each button that names a level goes to that level.
for (var li = 0; li < levels.Length; li++)
    for (var b = 0; b < 5; b++)
    {
        var dest = liftDestinations[li * 5 + b];
        var text = liftMenus[li].MenuButtons[b].Text?.String ?? "";
        if (dest < 0 ? text != "Stay here" : dest == li ? !(li == 2 && text == reactorBack) : text != liftLabels[dest]) throw new Exception($"lift menu {li + 1} button {b} '{text}' doesn't match its destination {dest}");
    }
R("Check: every lift menu's buttons match the levels they go to, and no menu offers the level you're on.");
R($"Doors: {openedDoors.Sum()} terminal-only doors open by hand ({string.Join(", ", Enumerable.Range(0, levels.Length).Where(i => openedDoors[i] > 0).Select(i => $"{openedDoors[i]} on {levels[i].Name}"))}; " +
  $"bases {string.Join(", ", openBases.Keys.Select(Ed))}, now {plainDoor.EditorID}); {jammedReplaced.Sum()} jammed doorways are ordinary doors ({string.Join(", ", jammedDoor.Select(j => $"{Ed(j.Key)} -> {Ed(j.Value)}"))}).");

// 0.0.12 (user's 0.0.11 test: a Vortex wall, six terminal-only doors and a jammed vent cut the Research Level apart):
// on each level, every place the player arrives (the lift, each level door, each elevator floor, the entry marker)
// must be on one connected piece of navmesh. Triangles that share an edge join (vertices rounded to 0.1 m, so the
// level's separate navmesh records join too). Triangles within 1 m of anything the player still can't pass (a door
// locked Inaccessible with no teleport) count as walls.
var blockers = cells.Select(c => c.Persistent.Concat(c.Temporary).OfType<PlacedObject>()
    .Where(r => r.TeleportDestination == null && r.Lock?.Level == LockLevel.Inaccessible && cache.TryResolve<IDoorGetter>(r.Base.FormKey, out _))
    .Select(r => r.Position).ToList()).ToList();
for (var li = 0; li < levels.Length; li++)
{
    var tris = navTris[li];
    var (Root, TriAt, blocked, joinedBy) = NavPieces(li, blockers[li]);
    if (joinedBy.Count > 0) R($"  {levels[li].Name}: navmesh joined where Vortex obstacles stood: {string.Join("; ", joinedBy)}");
    var spots = new List<(string What, P3Float Pos)> { ("lift arrival", liftArrivals[li].Position) };
    if (li == 0) spots.Add(("entry marker by the exit door", entry.Position));
    foreach (var (from, to, door) in levelDoors.Where(d => d.To == li))
        spots.Add(($"arrival through level door {door.ID:X} from {levels[from].Name}", copyRefs[door].TeleportDestination!.Position));
    foreach (var (fl, pos) in floorSpots.Where(f => f.Level == li)) spots.Add(($"elevator floor at ({pos.X:0.0}, {pos.Y:0.0}, {pos.Z:0.0})", pos));
    var roots = spots.Select(s => (s.What, Tri: TriAt(s.Pos))).ToList();
    if (roots.FirstOrDefault(r => r.Tri == null) is { What: not null } off) throw new Exception($"{levels[li].Name}: the {off.What} is not on the navmesh");
    var groups = roots.GroupBy(r => Root(r.Tri!.Value)).ToList();
    // A side room is fine: a piece apart from the lift's whose only arrivals come through level doors. Its arrival
    // stands at the partner door, which leads back out, so no one is stranded (first build, 2026-12-07: the Palace
    // Level's maintenance room at z 104 is reached only from Pinnacle Park, in the game too).
    var mainRoot = Root(roots[0].Tri!.Value);
    // 0.0.13: the spot the level's first door puts you (its main entrance) must be on the lift's piece; a side room
    // may only be some other level door's arrival.
    if (li > 0 && (TriAt(intoSpot[li].Pos) is not { } it || Root(it) != mainRoot))
        throw new Exception($"{levels[li].Name}: its main entrance at {intoSpot[li].Pos} is not on the same walkable floor as its lift");
    var sideRooms = groups.Where(g => g.Key != mainRoot && g.All(r => r.What.StartsWith("arrival through level door"))).ToList();
    foreach (var g in sideRooms)
        R($"  {levels[li].Name}: side room apart from the lift, reached and left only through its own door: {string.Join(", ", g.Select(r => r.What))}");
    groups = groups.Except(sideRooms).ToList();
    if (groups.Count > 1)
    {
        // Diagnostics: each piece's size, and how close the smallest piece comes to the biggest one.
        var size = new Dictionary<int, int>();
        for (var t = 0; t < tris.Count; t++) if (!blocked[t]) size[Root(t)] = size.GetValueOrDefault(Root(t)) + 1;
        var ordered = groups.OrderBy(g => size[g.Key]).ToList();
        var small = ordered[0].Key; var big = ordered[^1].Key;
        var sv = Enumerable.Range(0, tris.Count).Where(t => !blocked[t] && Root(t) == small).SelectMany(t => new[] { tris[t].A, tris[t].B, tris[t].C }).ToList();
        var bv = Enumerable.Range(0, tris.Count).Where(t => !blocked[t] && Root(t) == big).SelectMany(t => new[] { tris[t].A, tris[t].B, tris[t].C }).ToList();
        var gap = sv.SelectMany(a => bv.Select(b => (a, b, d: Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2))))).MinBy(x => x.d);
        var nearBlock = Enumerable.Range(0, tris.Count).Where(t => blocked[t]).Count(t => sv.Any(v => Dist2D(v, tris[t].A) < 1.5));
        R($"  {levels[li].Name}: pieces " + string.Join(" | ", ordered.Select(g => $"{size[g.Key]} triangles: {string.Join(", ", g.Select(r => r.What))}")) +
          $"; smallest piece comes within {gap.d:0.00} m of the biggest at ({gap.a.X:0.0}, {gap.a.Y:0.0}, {gap.a.Z:0.0}) and ({gap.b.X:0.0}, {gap.b.Y:0.0}, {gap.b.Z:0.0}); {nearBlock} left-out triangles touch it; smallest piece spans x {sv.Min(v => v.X):0.0}..{sv.Max(v => v.X):0.0}, y {sv.Min(v => v.Y):0.0}..{sv.Max(v => v.Y):0.0}, z {sv.Min(v => v.Z):0.0}..{sv.Max(v => v.Z):0.0}");
        File.WriteAllLines(reportPath, report);
        throw new Exception($"{levels[li].Name} is cut into {groups.Count} pieces: " + string.Join(" | ", groups.Select(g => string.Join(", ", g.Select(r => r.What)))));
    }
    R($"  {levels[li].Name}: {spots.Count - sideRooms.Sum(g => g.Count())} arrival spots on one walkable piece ({tris.Count} navmesh triangles, {blocked.Count(b => b)} by {blockers[li].Count} impassable doors left out)");
}
R("Check: on every level, the lift, the level doors and the elevator floors are joined by walkable floor.");
foreach (var d in openedList) R($"  opens by hand: {d}");

// ---- residents (0.0.9; 0.0.11 doubled, with prayer groups) -------------------------------------------------------
// Spots: where the original's people stood (all dropped from the copy, since they belong to the final battle) and, on
// the Main Level, the game's sandbox teleport markers. Spots closer than 1.5 to a kept one are skipped. Both groups use
// the same spots, since only one group is ever on. Each level's residents take IDs from 0xF000 in its stride.
// 0.0.11 (user, 2026-12-07: "We need more friendly NPCs, at least double"; "The hostile count seemed appropriate"):
// friendly 30/10/0/20/15 -> 60/20/8/40/30, hostile unchanged. The Reactor Level had no spots: its residents (scientists
// and healers) stand on navmesh spots at least 5 m apart. Six prayer groups come on top of that.   // the Research Level has no shrine or statue (a lab), so its group went to the Main Level
const uint ResidentFirst = 0xF000;
var residentTargets = new (int Friendly, int Hostile)[] { (60, 40), (20, 15), (8, 0), (40, 25), (30, 20) };
var prayerTargets = new[] { 3, 0, 0, 2, 1 };
// 0.0.14 (user, 2026-12-07: "more groups of praying NPCs to the very large open spaces where prayer would make sense"):
// a second pass adds groups only in open floor (12 of 16 points 4 m around the worshippers are walkable), at any shrine,
// statue, wayshrine or ceremonial brazier up to 10 m across.
var openPrayerTargets = new[] { 4, 0, 0, 3, 2 };
string[] openFocalWords = { "ShrineA01", "Statue_Jinan", "Foyer_Statue", "SnakeStatue", "Wayshrine_Part_02", "HangingSnake", "AbstractStatue", "Wayshrine_PartSm", "CeremonialBrazier" };
// 0.0.14: sitters fill every third seat of each large seating area (24 or more seats, each within 6 m of the next), or
// every fourth or sparser where the level's cap would otherwise run out before its last area.
var sitterCaps = new[] { 60, 0, 0, 40, 20 };
var sitterCount = 0;
var seatReport = new List<string>();
// 0.0.16 (user, 2026-12-07: "generate a map like that for each level"): marks for the level maps (tools\level_maps.py).
var mapMarks = new List<(int Level, string Kind, double X, double Y, double Z, string Label)>();
// Focal objects, best first: the Citadel's shrines and statues.
string[] focalWords = { "ShrineA01", "Statue_Jinan", "Foyer_Statue", "SnakeStatue", "Wayshrine_Part_02", "HangingSnake", "AbstractStatue" };
var friendlyCount = 0; var hostileCount = 0; var worshipperCount = 0;
var prayerReport = new List<string>();
// 0.6.2: Fewer Residents. Per level: every third walker is core (the rest extra), the odd-numbered prayer groups are
// core (a group stays whole), and sitters are core, spread evenly through the level's seats, up to half of them and
// so that the level's core stays at about 50. The extras hang on the extra markers.
const int FewerCap = 50;
var fewerReport = new List<string>();
void SetParent(IPlaced r, FormKey parent)
{
    var ep = new EnableParent { Reference = new FormLink<IPlacedGetter>(parent) };
    switch (r) { case PlacedNpc n: n.EnableParent = ep; break; case PlacedObject o: o.EnableParent = ep; break; default: throw new Exception($"{r.FormKey} can't take an enable parent"); }
}
for (var li = 0; li < levels.Length; li++)
{
    var next = ResidentFirst + (uint)li * LevelStride;
    if (copyKey.Values.Any(k => k.ID >= next && k.ID < next + 0x1000)) throw new Exception($"{levels[li].Name}: the copies reach the residents' IDs at {next:X}");

    // Prayer groups: a standing leader 1.3 m in front of the focal object and four kneeling worshippers in an arc
    // 2.8 m out, all facing it, all on the navmesh with room, at least 15 m from another group and 3 m from a lift
    // arrival. The side tried first is the one the object faces.
    var groups = new List<(P3Float Center, List<(P3Float Pos, bool Lead)> Spots, string Focal)>();
    var avoid = new List<P3Float> { liftArrivals[li].Position, liftPositions[li] };
    if (li == 0) avoid.Add(entry.Position); else avoid.Add(intoSpot[li].Pos);
    void FindGroups(string[] words, int want, double maxReach, double openRadius, string pass)
    {
    var target = groups.Count + want;
    var focals = keptAll.Where(o => levelOf[o.FormKey] == li)
        .Select(o => (o, Rank: Array.FindIndex(words, w => Ed(o.Base.FormKey).Contains(w, StringComparison.OrdinalIgnoreCase))))
        .Where(x => x.Rank >= 0).OrderBy(x => x.Rank).ThenBy(x => x.o.FormKey.ID).Select(x => x.o).ToList();
    foreach (var f in focals)
    {
        if (groups.Count >= target) break;
        var fp = f.Position;
        if (groups.Any(g => Dist2D(g.Center, fp) < 15)) continue;
        var bounds = cache.TryResolve<IObjectBoundedGetter>(f.Base.FormKey, out var ob) ? ob.ObjectBounds : null;
        var fr = bounds == null ? 0.5 : new[] { bounds.First.X, bounds.First.Y, bounds.Second.X, bounds.Second.Y }.Max(v => Math.Abs((double)v)) * (f.Scale ?? 1f);
        if (fr > maxReach) continue;
        var faces = f.Rotation.Z;
        foreach (var step in Enumerable.Range(0, 16).OrderBy(s => Math.Min(s, 16 - s)))
        {
            var th = faces + step * Math.PI / 8;
            (double X, double Y) At(double ang, double r) => (fp.X + Math.Sin(ang) * r, fp.Y + Math.Cos(ang) * r);
            var lead = At(th, fr + 1.3);
            if (FloorZ(li, lead.X, lead.Y, fp.Z, 2.5) is not { } z0) continue;
            if (openRadius > 0)
            {
                // 0.0.14: a large open space. Around the middle of the kneelers' arc, at least 12 of 16 points on a
                // ring of openRadius are walkable floor at about the same height (the statue's own side may miss).
                var mid = At(th, fr + 2.8);
                var onFloor = Enumerable.Range(0, 16).Count(k => FloorZ(li, mid.X + openRadius * Math.Cos(k * Math.PI / 8), mid.Y + openRadius * Math.Sin(k * Math.PI / 8), z0, 1.0) != null);
                if (onFloor < 12) continue;
            }
            var pts = new List<(double X, double Y, bool Lead)> { (lead.X, lead.Y, true) };
            foreach (var deg in new[] { -30.0, -10.0, 10.0, 30.0 }) { var k = At(th + deg * Math.PI / 180, fr + 2.8); pts.Add((k.X, k.Y, false)); }
            var placed = new List<(P3Float Pos, bool Lead)>();
            foreach (var (x, y, isLead) in pts)
            {
                if (FloorZ(li, x, y, z0, 0.6) is not { } z || !Clear(li, x, y, z, 0.45)) break;
                var pos = new P3Float((float)x, (float)y, z);
                if (avoid.Any(a => Dist2D(a, pos) < 3)) break;
                placed.Add((pos, isLead));
            }
            if (placed.Count != pts.Count) continue;
            groups.Add((fp, placed, $"{Ed(f.Base.FormKey)} (game {f.FormKey.ID:X6}){pass}"));
            break;
        }
    }
    if (groups.Count < target) R($"  WARNING {levels[li].Name}: room for {want - (target - groups.Count)} of {want} prayer groups{pass}");
    }
    FindGroups(focalWords, prayerTargets[li], 5, 0, "");
    FindGroups(openFocalWords, openPrayerTargets[li], 10, 4.0, " [0.0.14, open floor]");
    var prayerSpots = new List<P3Float>();
    var prayerRefs = new List<(int Group, IPlaced R)>();
    var groupIndex = 0;
    foreach (var (center, gspots, focal) in groups)
    {
        foreach (var (pos, lead) in gspots)
        {
            var rot = new P3Float(0, 0, HeadingOf(center.X - pos.X, center.Y - pos.Y));
            var mk = new PlacedObject(FK(next++), StarfieldRelease.Starfield) { FormVersion = Plugin.CkFormVersion, Position = pos, Rotation = rot };
            mk.Base.SetTo(lead ? standMarker : kneelMarker);
            mk.EnableParent = new EnableParent { Reference = new FormLink<IPlacedGetter>(friendlyMarker.FormKey) };
            cells[li].Temporary.Add(mk);
            prayerRefs.Add((groupIndex, mk));
            var a = new PlacedNpc(FK(next++), StarfieldRelease.Starfield) { FormVersion = Plugin.CkFormVersion, Position = pos, Rotation = rot };
            prayerRefs.Add((groupIndex, a));
            a.Base.SetTo(worshipperBases[worshipperCount % worshipperBases.Count]);
            a.EnableParent = new EnableParent { Reference = new FormLink<IPlacedGetter>(friendlyMarker.FormKey) };
            a.LinkedReferences.Add(new LinkedReferences { KeywordOrReference = new FormLink<IKeywordLinkedReferenceGetter>(FormKey.Null), Reference = new FormLink<IPlacedGetter>(mk.FormKey) });
            cells[li].Temporary.Add(a);
            worshipperCount++;
            prayerSpots.Add(pos);
        }
        mapMarks.Add((li, "prayer", center.X, center.Y, center.Z, "prayer group"));
        groupIndex++;
        prayerReport.Add($"  prayer group on {levels[li].Name}: facing {focal} at ({center.X:0.0}, {center.Y:0.0}, {center.Z:0.0}); leader at ({gspots[0].Pos.X:0.0}, {gspots[0].Pos.Y:0.0}, {gspots[0].Pos.Z:0.0})");
    }

    var refs = srcCells[li].Persistent.Concat(srcCells[li].Temporary).OrderBy(r => r.FormKey.ID).ToList();
    var spots = new List<(P3Float Pos, P3Float Rot)>();
    foreach (var r in refs)
    {
        (P3Float, P3Float)? at = r switch
        {
            IPlacedNpcGetter a => (a.Position, a.Rotation),
            IPlacedObjectGetter o when !o.Layer.IsNull && Ed(o.Layer.FormKey) == "SFBGS001LC06_General_SandboxTeleportMarkers" => (o.Position, o.Rotation),
            _ => null,
        };
        if (at is not { } s) continue;
        if (spots.Any(k => Math.Abs(k.Pos.X - s.Item1.X) < 1.5 && Math.Abs(k.Pos.Y - s.Item1.Y) < 1.5 && Math.Abs(k.Pos.Z - s.Item1.Z) < 1.5)) continue;
        if (prayerSpots.Any(p => Dist2D(p, s.Item1) < 2.5 && Math.Abs(p.Z - s.Item1.Z) < 2)) continue;   // leave the prayer groups room
        spots.Add(s);
    }
    var (wantF, wantH) = residentTargets[li];
    var fromNavmesh = 0;
    if (spots.Count < Math.Max(wantF, wantH))
    {
        // Every 7th navmesh triangle's center, at least 5 m from the other spots and the lift, with 0.6 m of room.
        var tris = navTris[li];
        for (var t = 0; t < tris.Count && spots.Count < Math.Max(wantF, wantH); t += 7)
        {
            var c = new P3Float((tris[t].A.X + tris[t].B.X + tris[t].C.X) / 3, (tris[t].A.Y + tris[t].B.Y + tris[t].C.Y) / 3, (tris[t].A.Z + tris[t].B.Z + tris[t].C.Z) / 3);
            if (spots.Any(k => Dist2D(k.Pos, c) < 5 && Math.Abs(k.Pos.Z - c.Z) < 3) || avoid.Any(a => Dist2D(a, c) < 3)) continue;
            if (!Clear(li, c.X, c.Y, c.Z, 0.6)) continue;
            spots.Add((c, new P3Float(0, 0, 0)));
            fromNavmesh++;
        }
    }
    if (spots.Count < Math.Max(wantF, wantH)) throw new Exception($"{levels[li].Name}: {spots.Count} spots for {wantF} friendly and {wantH} hostile residents");
    var walkersF = new List<PlacedNpc>(); var walkersH = new List<PlacedNpc>(); var sittersHere = new List<PlacedNpc>();
    void Place(int want, IReadOnlyList<FormKey> bases, PlacedObject marker, ref int count, List<PlacedNpc> into)
    {
        for (var i = 0; i < want; i++)
        {
            var (pos, rot) = spots[i * spots.Count / want];
            var a = new PlacedNpc(FK(next++), StarfieldRelease.Starfield) { FormVersion = Plugin.CkFormVersion, Position = pos, Rotation = rot };
            a.Base.SetTo(bases[(li * 7 + i) % bases.Count]);
            a.EnableParent = new EnableParent { Reference = new FormLink<IPlacedGetter>(marker.FormKey) };
            cells[li].Temporary.Add(a);
            into.Add(a);
            mapMarks.Add((li, marker == friendlyMarker ? "friendly" : "hostile", pos.X, pos.Y, pos.Z, Ed(bases[(li * 7 + i) % bases.Count])));
            count++;
        }
    }
    var f0 = friendlyCount; var h0 = hostileCount;
    Place(wantF, li == 2 ? scientistBases : friendlyBases, friendlyMarker, ref friendlyCount, walkersF);
    Place(wantH, hostileBases, hostileMarker, ref hostileCount, walkersH);
    // 0.0.14: sitters. Seats are kept furniture with a sit marker and the chair or bench animation keyword (bench end
    // caps have no marker). Seats within 6 m and 3 m of height of each other form an area (so the Speaker's Hall tiers join); an area of 24 or more seats is a large
    // seating area, and every third (or sparser) seat in it (in FormID order) gets a sitter, up to the level's cap, skipping seats
    // within 3 m of a lift, the entrance or a prayer group.
    if (sitterCaps[li] > 0)
    {
        var ownedSeats = 0; var badSeats = 0;
        // 0.0.22 (the user's 0.0.21 test, 2026-12-07, screenshots 20:22 and 20:24): a sitter on SFBGS001_BenchAKit_1Way02
        // 03F066 sat with her hips below the bench's top, so the bench cut through her body, and one on the same piece
        // 0355FE (rotation 1.26, 1.57, 2.83: tipped on its side, a ledge, not a seat) sat in the air. That bench-kit
        // piece gets no sitter, and neither does any furniture that isn't upright. They still count toward a seating
        // area, so the Palace Level's halls (mostly bench-kit pieces) still form theirs.
        // 0.0.23 (the 0.0.22 test, screenshot 21:15): a sitter on SFBGS001_BenchAKit_1Way01 042D2C in Pinnacle Park sat
        // through its top the same way, so no bench-kit piece is a seat (both use the generic BenchNeutral marker,
        // which doesn't fit these low glass benches). The game's own chairs, couches and Speaker's Hall benches stay seats.
        bool GoodSeat(IPlacedObjectGetter o) =>
            !Ed(o.Base.FormKey).StartsWith("SFBGS001_BenchAKit_") && Math.Abs(Math.Sin(o.Rotation.X)) < 0.05 && Math.Abs(Math.Sin(o.Rotation.Y)) < 0.05
            && Math.Cos(o.Rotation.X) > 0 && Math.Cos(o.Rotation.Y) > 0;
        var seats = kept[li].Where(o => cache.TryResolve<IFurnitureGetter>(o.Base.FormKey, out var fb) && fb.MarkerParameters?.Count > 0 && (o.Ownership == null || ownedSeats++ < 0)
            && fb.Keywords?.Any(k => seatKeywords.Contains(k.FormKey)) == true).OrderBy(o => o.FormKey.ID).ToList();
        var sp = Enumerable.Range(0, seats.Count).ToArray();
        int SRoot(int i) { while (sp[i] != i) i = sp[i] = sp[sp[i]]; return i; }
        for (var i = 0; i < seats.Count; i++)
            for (var j = i + 1; j < seats.Count; j++)
                if (Dist2D(seats[i].Position, seats[j].Position) < 6 && Math.Abs(seats[i].Position.Z - seats[j].Position.Z) < 3) sp[SRoot(j)] = SRoot(i);
        var areas = Enumerable.Range(0, seats.Count).GroupBy(SRoot).Where(g => g.Count() >= 24).OrderByDescending(g => g.Count()).ToList();
        var placedHere = 0;
        badSeats = areas.Sum(g => g.Count(i => !GoodSeat(seats[i])));
        var stride = Math.Max(3, (int)Math.Ceiling(areas.Sum(g => g.Count(i => GoodSeat(seats[i]))) / (double)sitterCaps[li]));
        foreach (var area in areas)
        {
            var inArea = area.Select(i => seats[i]).ToList();
            var goodInArea = inArea.Where(GoodSeat).ToList();
            var before = placedHere;
            for (var k = 0; k < goodInArea.Count && placedHere < sitterCaps[li]; k += stride)
            {
                var seat = goodInArea[k];
                if (avoid.Any(a => Dist2D(a, seat.Position) < 3) || prayerSpots.Any(q => Dist2D(q, seat.Position) < 3)) continue;
                var a = new PlacedNpc(FK(next++), StarfieldRelease.Starfield) { FormVersion = Plugin.CkFormVersion, Position = seat.Position, Rotation = seat.Rotation };
                a.Base.SetTo(sitterBases[sitterCount % sitterBases.Count]);
                a.EnableParent = new EnableParent { Reference = new FormLink<IPlacedGetter>(friendlyMarker.FormKey) };
                a.LinkedReferences.Add(new LinkedReferences { KeywordOrReference = new FormLink<IKeywordLinkedReferenceGetter>(FormKey.Null), Reference = new FormLink<IPlacedGetter>(remap[seat.FormKey]) });
                cells[li].Temporary.Add(a);
                sittersHere.Add(a);
                sitterCount++; placedHere++;
            }
            var cx = inArea.Average(o => o.Position.X); var cy = inArea.Average(o => o.Position.Y); var cz = inArea.Average(o => o.Position.Z);
            mapMarks.Add((li, "seats", cx, cy, cz, $"{placedHere - before} seated"));
            seatReport.Add($"  seating area on {levels[li].Name}: {inArea.Count} seats around ({cx:0.0}, {cy:0.0}, {cz:0.0}) ({string.Join(", ", inArea.GroupBy(o => Ed(o.Base.FormKey)).OrderByDescending(g => g.Count()).Take(3).Select(g => $"{g.Count()} {g.Key}"))}); {placedHere - before} sitters");
        }
        R($"  sitters in {levels[li].Name}: {placedHere} in {areas.Count} large seating areas, every {(stride == 3 ? "third" : stride == 4 ? "fourth" : $"{stride}th")} seat ({seats.Count} unowned seats on the level, {ownedSeats} owned ones left empty, {badSeats} bench-kit pieces or tilted seats in the areas left empty)");
    }
    // 0.6.2: Fewer Residents (see FewerCap above).
    var coreWalkF = 0; var coreWalkH = 0;
    for (var i = 0; i < walkersF.Count; i++) if (i % 3 == 0) coreWalkF++; else SetParent(walkersF[i], friendlyExtraMarker.FormKey);
    for (var i = 0; i < walkersH.Count; i++) if (i % 3 == 0) coreWalkH++; else SetParent(walkersH[i], hostileExtraMarker.FormKey);
    var coreGroups = Enumerable.Range(0, groups.Count).Count(g => g % 2 == 1);
    foreach (var (g, r) in prayerRefs) if (g % 2 == 0) SetParent(r, friendlyExtraMarker.FormKey);
    var coreSitN = Math.Min((sittersHere.Count + 1) / 2, Math.Max(0, FewerCap - coreWalkF - 5 * coreGroups));
    var coreSit = Enumerable.Range(0, coreSitN).Select(k => k * sittersHere.Count / coreSitN).ToHashSet();
    for (var i = 0; i < sittersHere.Count; i++) if (!coreSit.Contains(i)) SetParent(sittersHere[i], friendlyExtraMarker.FormKey);
    var allF = walkersF.Count + 5 * groups.Count + sittersHere.Count; var coreF = coreWalkF + 5 * coreGroups + coreSitN;
    if (coreF > FewerCap + 5 || coreWalkH > FewerCap) throw new Exception($"{levels[li].Name}: Fewer Residents still leaves {coreF} friendly and {coreWalkH} hostile");
    if (prayerRefs.Count != 10 * groups.Count) throw new Exception($"{levels[li].Name}: {prayerRefs.Count} prayer markers and worshippers for {groups.Count} groups");
    fewerReport.Add($"  {levels[li].Name}: Friendly {allF} -> {coreF} (walking {walkersF.Count} -> {coreWalkF}, prayer groups {groups.Count} -> {coreGroups}, sitters {sittersHere.Count} -> {coreSitN}); Hostile {walkersH.Count} -> {coreWalkH}");
    if (next > ResidentFirst + (uint)li * LevelStride + (li == 2 ? 0xF00u : 0x1000u)) throw new Exception($"{levels[li].Name}: residents overflow their ID range");
    R($"  residents in {levels[li].Name}: {friendlyCount - f0} friendly, {hostileCount - h0} hostile, {groups.Count} prayer groups ({spots.Count} spots, {fromNavmesh} from the navmesh)");
}
foreach (var line in prayerReport) R(line);
foreach (var line in seatReport) R(line);
R("Fewer Residents (0.6.2): actors per level with the switch off -> on:");
foreach (var line in fewerReport) R(line);

// 0.0.16: the level maps' data, next to the report: each level's walkable floor (the source navmesh the builder places
// on) and its lift, level doors, exit, entrance, prayer groups and seating areas. tools\level_maps.py draws them.
{
    for (var li = 0; li < levels.Length; li++)
    {
        mapMarks.Add((li, "lift", liftPositions[li].X, liftPositions[li].Y, liftPositions[li].Z, li == 2 ? "Experimental Vortex Teleport Device" : "Citadel Lift"));
        if (li > 0) mapMarks.Add((li, "entry", intoSpot[li].Pos.X, intoSpot[li].Pos.Y, intoSpot[li].Pos.Z, "you arrive here by the stairs or doors"));
    }
    mapMarks.Add((0, "exit", exitRef.Position.X, exitRef.Position.Y, exitRef.Position.Z, "Dazra (the way out)"));
    mapMarks.Add((2, "door", hallPane.Position.X, hallPane.Position.Y, roomZ, "opening into the Vortex pod hall (middle catwalk)"));
    mapMarks.Add((2, "lift", hallPod.Position.X, hallPod.Position.Y, hallPod.Position.Z, "teleport device (lower tier): back to the entrance rooms"));
    mapMarks.Add((2, "switch", podLeverRef.Position.X, podLeverRef.Position.Y, podLeverRef.Position.Z, "Pod Room Lights lever"));
    foreach (var sp in soldierPodSpots) mapMarks.Add((2, "pod", sp.X, sp.Y, sp.Z, "soldier pod"));
    // Room names, only from the game's own data: a wall sign (SFBGS001_WallSign_SC_<Name>01) names its room when it
    // stands alone, and is part of a signpost when an arrow sign stands within 1.5 m; a terminal names the room it's in.
    static string Words(string s) => System.Text.RegularExpressions.Regex.Replace(s, "(?<=[a-z])(?=[A-Z])", " ");
    for (var li = 0; li < levels.Length; li++)
    {
        var mine = keptAll.Where(o => levelOf[o.FormKey] == li).Select(o => (o, E: Ed(o.Base.FormKey))).ToList();
        var arrows = mine.Where(x => x.E.Contains("WallSign_SC_Arrow")).Select(x => x.o.Position).ToList();
        var signs = mine.Where(x => x.E.StartsWith("SFBGS001_WallSign_SC_") && !x.E.Contains("Arrow")).ToList();
        var posts = new List<(P3Float At, List<string> Names)>();
        foreach (var (o, e) in signs)
        {
            var name = e.Substring("SFBGS001_WallSign_SC_".Length);
            name = System.Text.RegularExpressions.Regex.Replace(name, "0\\d(_0\\d)?$", "");
            if (name.Length <= 3 || name.StartsWith("Labs") && name.Length > 4) name = "Lab " + name.Replace("Labs", "").Replace("_", "-");   // the lab letter signs (J01, K02, LabsA_G01)
            name = Words(name.Replace("Unique_", "")).Replace(" Of ", " of ").Replace("Speakers", "Speaker's").Replace("_", "-").Replace("  ", " ").Trim();
            if (name == "Elevators") continue;
            if (arrows.Any(a => Dist2D(a, o.Position) < 1.5 && Math.Abs(a.Z - o.Position.Z) < 1.5))
            {
                var post = posts.FindIndex(q => Dist2D(q.At, o.Position) < 1.5);
                if (post < 0) posts.Add((o.Position, new List<string> { name })); else if (!posts[post].Names.Contains(name)) posts[post].Names.Add(name);
            }
            else if (!mapMarks.Any(m => m.Level == li && m.Kind == "room" && m.Label == name + " (sign)" && Math.Abs(m.X - o.Position.X) < 14 && Math.Abs(m.Y - o.Position.Y) < 14))
                mapMarks.Add((li, "room", o.Position.X, o.Position.Y, o.Position.Z, name + " (sign)"));
        }
        foreach (var (at, names) in posts) mapMarks.Add((li, "signpost", at.X, at.Y, at.Z, "signs: " + string.Join(", ", names)));
        foreach (var (o, e) in mine.Where(x => System.Text.RegularExpressions.Regex.IsMatch(x.E, "^SFBGS001LC06_0\\d_[A-Za-z]+_[A-Za-z]+Computer$")))
        {
            var room = Words(System.Text.RegularExpressions.Regex.Match(e, "_([A-Za-z]+)Computer$").Groups[1].Value).Replace("Anaskos", "Anasko's");
            mapMarks.Add((li, "room", o.Position.X, o.Position.Y, o.Position.Z, room + " (terminal)"));
        }
        var hall = mine.Where(x => x.E.EndsWith("_SpeakersHall")).Select(x => x.o.Position).ToList();
        if (hall.Count > 0) mapMarks.Add((li, "room", hall.Average(p => p.X), hall.Average(p => p.Y), hall.Average(p => p.Z), "Speaker's Hall seating"));
        foreach (var (o, e) in mine.Where(x => x.E == "SFBGS001_VortexGateStableState"))
            mapMarks.Add((li, "room", o.Position.X, o.Position.Y, o.Position.Z, "the Vortex Gate"));
    }
    foreach (var (from, to, door) in levelDoors)
        if (copyRefs.TryGetValue(door, out var dr))
            mapMarks.Add((from, "door", dr.Position.X, dr.Position.Y, dr.Position.Z, "door to the " + levels[to].Name.Replace("Scaled Citadel - ", "")));
    static string F(double v) => v.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
    var sb = new System.Text.StringBuilder("{\"levels\": [\n");
    for (var li = 0; li < levels.Length; li++)
    {
        sb.Append($"{{\"name\": \"{levels[li].Name}\", \"tris\": [");
        sb.Append(string.Join(",", navTris[li].Select(n => $"[{F(n.A.X)},{F(n.A.Y)},{F(n.A.Z)},{F(n.B.X)},{F(n.B.Y)},{F(n.B.Z)},{F(n.C.X)},{F(n.C.Y)},{F(n.C.Z)}]")));
        sb.Append("], \"marks\": [");
        sb.Append(string.Join(",", mapMarks.Where(m => m.Level == li).Select(m => $"{{\"kind\": \"{m.Kind}\", \"x\": {F(m.X)}, \"y\": {F(m.Y)}, \"z\": {F(m.Z)}, \"label\": \"{m.Label.Replace("\"", "'")}\"}}")));
        sb.Append(li == levels.Length - 1 ? "]}\n" : "]},\n");
    }
    sb.Append("]}\n");
    var mapPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(reportPath))!, "level-maps.json");
    File.WriteAllText(mapPath, sb.ToString());
    R($"Level maps' data: {mapPath} ({mapMarks.Count} marks).");
}
mod.ModHeader.Stats.NextFormID = mod.EnumerateMajorRecords().Where(r => r.FormKey.ModKey == modKey).Max(r => r.FormKey.ID) + 1;
R($"Residents: {friendlyCount} friendly ({friendlyBases.Count} kinds, copies of Dazra's generic NPCs), {worshipperCount} worshippers in {prayerReport.Count} prayer groups ({worshipperBases.Count} kinds), " +
  $"{sitterCount} sitters in large seating areas ({sitterBases.Count} kinds), and {hostileCount} hostile ({hostileBases.Count} kinds).");
if (friendlyCount < 150) throw new Exception($"only {friendlyCount} friendly residents; 0.0.11 doubles them to at least 150");

// ---- checks ---------------------------------------------------------------------------------------------------
foreach (var r in mod.EnumerateMajorRecords())
    if (r.FormKey.ModKey != modKey) throw new Exception($"{r.FormKey} overrides a master record");
// 0.0.8: every level can be reached from the Main Level through the level doors, both ways.
var reach = new HashSet<int> { 0 };
for (var grew = true; grew;)
{
    grew = false;
    foreach (var (from, to, _) in levelDoors)
        if (reach.Contains(from) && reach.Add(to)) grew = true;
}
var back = new HashSet<int> { 0 };
for (var grew = true; grew;)
{
    grew = false;
    foreach (var (from, to, _) in levelDoors)
        if (back.Contains(to) && back.Add(from)) grew = true;
}
var cutOff = Enumerable.Range(0, levels.Length).Where(i => !reach.Contains(i) || !back.Contains(i)).Select(i => levels[i].Name).ToList();
if (cutOff.Count > 0) throw new Exception($"levels not joined to the Main Level both ways: {string.Join(", ", cutOff)}");
R("Check: every level can be reached from the Main Level and has a way back to it.");
var srcAll = srcById.Keys.Concat(srcCells.SelectMany(c => c.NavigationMeshes).Select(n => n.FormKey)).Concat(srcCells.Select(c => c.FormKey)).ToHashSet();
var bad = new List<string>();
foreach (var r in mod.EnumerateMajorRecords())
    foreach (var l in r.EnumerateFormLinks())
        if (srcAll.Contains(l.FormKey)) bad.Add($"{r.FormKey} -> {l.FormKey} {Ed(l.FormKey)}");
var forbidden = new[] { "SFBGS001LC06", "SFBGS001_MQ06LC06" };
// 0.6.0: our copies of the game's terminal menus keep their conditions, which read the real quests' stages to pick a
// body text or show an entry (for example "Status: ***LOCKDOWN***" or "***NORMAL***"). A condition only reads; the
// menus carry no script (checked above), so they are allowed here and listed.
var menuReads = mod.TerminalMenus.SelectMany(m => m.EnumerateFormLinks()).Where(l => !l.IsNull && cache.TryResolve<IQuestGetter>(l.FormKey, out _))
    .GroupBy(l => Ed(l.FormKey)).Select(g => $"{g.Key} x{g.Count()}").ToList();
R($"Terminal menus of ours whose conditions read a quest's stage (read only, no scripts): {(menuReads.Count == 0 ? "none" : string.Join(", ", menuReads))}.");
foreach (var r in mod.EnumerateMajorRecords().Where(r => r.FormKey != controller.FormKey && r is not TerminalMenu))
    foreach (var l in r.EnumerateFormLinks())
        if (!l.IsNull && l.FormKey.ModKey == ss.ModKey && cache.TryResolve<IStarfieldMajorRecordGetter>(l.FormKey, out var t)
            && t is IQuestGetter or ILocationGetter or ILocationReferenceTypeGetter && forbidden.Any(f => t.EditorID?.StartsWith(f) == true))
            bad.Add($"{r.FormKey} -> quest/location {t.EditorID}");
if (bad.Count > 0)
{
    File.WriteAllLines(reportPath, report.Concat(bad.Select(b => "LEFTOVER " + b)));
    throw new Exception($"{bad.Count} links still point at the real Citadel (first: {bad[0]}); see {reportPath}");
}
R("Check: no link points at the real Citadel's cells, their references, their navmeshes, or the LC06/MQ06 quests and locations.");
// Every ref in a persistent group, and every ref a script property or alias points at, must have the Persistent flag.
var allRefs = cells.SelectMany(c => c.Persistent.Concat(c.Temporary)).ToList();
var notPersistent = cells.SelectMany(c => c.Persistent).Where(r => (r.MajorRecordFlagsRaw & PersistentFlag) == 0).Select(r => r.FormKey).ToList();
var refKeys = allRefs.ToDictionary(r => r.FormKey);
foreach (var vm in new[] { controller.VirtualMachineAdapter?.Scripts, hiddenDoor.VirtualMachineAdapter?.Scripts, exitDoor.VirtualMachineAdapter?.Scripts,
             slate.VirtualMachineAdapter?.Scripts, failEffect.VirtualMachineAdapter?.Scripts }.Where(s => s != null).SelectMany(s => s!))
    foreach (var p in vm.Properties.OfType<ScriptObjectProperty>().Concat(vm.Properties.OfType<ScriptObjectListProperty>().SelectMany(l => l.Objects)))
        if (refKeys.TryGetValue(p.Object.FormKey, out var pr) && (pr.MajorRecordFlagsRaw & PersistentFlag) == 0) notPersistent.Add(pr.FormKey);
// 0.0.11: every exit marker target and lift arrival is a reference in the copy (lists are filled after the copy).
if (wayOutProp.Objects.Count != levels.Length || wayOutProp.Objects.Any(o => !refKeys.ContainsKey(o.Object.FormKey)))
    throw new Exception("the exit marker targets are not all references in the copy");
foreach (var a in exitQuest.Aliases.OfType<QuestReferenceAlias>())
    if (a.ForcedReference is { IsNull: false } f && (!refKeys.TryGetValue(f.FormKey, out var ar) || (ar.MajorRecordFlagsRaw & PersistentFlag) == 0)) notPersistent.Add(f.FormKey);
foreach (var (_, _, door) in levelDoors)
    if (refKeys[door] is PlacedObject d && d.TeleportDestination is { } t && (!refKeys.TryGetValue(t.Door.FormKey, out var td) || (td.MajorRecordFlagsRaw & PersistentFlag) == 0))
        notPersistent.Add(t.Door.FormKey);
if (notPersistent.Count > 0) throw new Exception($"refs without the Persistent flag (script properties, aliases or teleports would miss them): {string.Join(", ", notPersistent.Distinct())}");
R("Check: every persistent, script-bound, alias or teleport-target reference has the Persistent flag.");
// 0.0.20: every Friendly resident links to the Friendly marker with BejVSC_LinkResident, so the pod alarm can find them
// (GetRefsLinkedToMe); the Reactor Level's must all have it.
// 0.6.2: the Friendly extras (Fewer Residents) link to the Friendly marker too; the pod alarm skips disabled ones.
var linkedResidents = allRefs.OfType<PlacedNpc>().Where(a => a.EnableParent?.Reference.FormKey == friendlyMarker.FormKey || a.EnableParent?.Reference.FormKey == friendlyExtraMarker.FormKey).ToList();
foreach (var a in linkedResidents)
    a.LinkedReferences.Add(new LinkedReferences { KeywordOrReference = new FormLink<IKeywordLinkedReferenceGetter>(linkResident.FormKey), Reference = new FormLink<IPlacedGetter>(friendlyMarker.FormKey) });
var reactorLinked = linkedResidents.Count(a => cells[2].Temporary.Concat(cells[2].Persistent).Contains(a));
if (reactorLinked == 0) throw new Exception("no Friendly resident on the Reactor Level to link for the pod alarm");
R($"Check: {linkedResidents.Count} Friendly residents link to {friendlyMarker.EditorID} with {linkResident.EditorID} ({reactorLinked} on the Reactor Level).");
// 0.0.9: the only actors are the residents, each under one of the two group markers.
var npcs = allRefs.Count(r => r is not PlacedObject && !podPhantoms.Contains(r.FormKey) && !(r is PlacedNpc a && (a.EnableParent?.Reference.FormKey is { } ep && (ep == friendlyMarker.FormKey || ep == hostileMarker.FormKey || ep == friendlyExtraMarker.FormKey || ep == hostileExtraMarker.FormKey))));
if (npcs != 0) throw new Exception($"{npcs} actors in the copy outside the two resident groups and the soldier pods' Phantoms");
R($"Check: every actor in the copy is a resident under the Friendly or Hostile marker, or one of the {podPhantoms.Count} soldier pods' Phantoms.");
// The loot decision (user, 2026-12-03): no CredStiks, and every container locked.
var copies = allRefs.OfType<PlacedObject>().ToList();
var credStiks = copies.Count(r => Ed(r.Base.FormKey).StartsWith("Loot_CredStick", StringComparison.OrdinalIgnoreCase));
var openContainers = copies.Count(r => cache.TryResolve<IContainerGetter>(r.Base.FormKey, out _) && (r.Lock?.Level != LockLevel.Inaccessible || !r.Lock.Flags.HasFlag(LockData.Flag.LeveledLock)));
var lootStorage = copies.Count(r => Ed(r.Base.FormKey).StartsWith("Loot_Storage_MedKit", StringComparison.OrdinalIgnoreCase));
if (credStiks != 0 || openContainers != 0 || lootStorage != 0) throw new Exception($"loot check: {credStiks} CredStiks, {lootStorage} Loot_Storage_MedKit pack-ins and {openContainers} unlocked containers in the copy");
R($"Check: no CredStiks; no Loot_Storage_MedKit pack-ins; all {containersLocked} containers locked Inaccessible with the game's LeveledLock flag; {copies.Count(r => r.Lock is { Level: not LockLevel.None } l && !l.Flags.HasFlag(LockData.Flag.LeveledLock))} locks with a level lack it.");

// ---- moved references (0.6.0) -----------------------------------------------------------------------------------
// A save keeps the position of every persistent reference of ours it has seen, even if the player never went in
// (proven with a test save: our lift references kept their spots from an older build), so an update that moves one
// under the same FormID leaves old saves with the old spot. refs.lock.json (committed) holds the cell, position and
// rotation of every persistent reference in our cells (our own and the persistent copies). Every build lists the ones
// that moved more than 0.05 m, turned more than 0.5 degrees or changed cell since the lock. A release build (builder
// argument --release, added to sfmod.json's builder args only for the release) stops on any move when the lock is a
// release baseline, and otherwise writes refs.lock.json as the new release baseline; a test build rewrites the lock
// only while it isn't a release baseline. A moved reference must go back to its released spot, or, for one of our own
// records, get a new FormID (drop its ids.lock.json entry and give it a new EditorID).
var refsLockPath = Path.Combine(projectDir, "refs.lock.json");
var refsNow = new SortedDictionary<string, System.Text.Json.Nodes.JsonObject>(StringComparer.Ordinal);
for (var li = 0; li < cells.Length; li++)
    foreach (var pr in cells[li].Persistent)
    {
        var (pos, rot) = pr switch
        {
            PlacedObject po => (po.Position, po.Rotation),
            PlacedNpc pn => (pn.Position, pn.Rotation),
            _ => throw new Exception($"persistent {pr.FormKey} is neither an object nor an NPC"),
        };
        static double Deg(float r) => Math.Round(r * 180.0 / Math.PI, 3);
        refsNow[pr.FormKey.ID.ToString("X")] = new System.Text.Json.Nodes.JsonObject
        {
            ["edid"] = pr.EditorID ?? "", ["cell"] = cells[li].FormKey.ID.ToString("X"),
            ["pos"] = new System.Text.Json.Nodes.JsonArray(Math.Round(pos.X, 4), Math.Round(pos.Y, 4), Math.Round(pos.Z, 4)),
            ["rot"] = new System.Text.Json.Nodes.JsonArray(Deg(rot.X), Deg(rot.Y), Deg(rot.Z)),
        };
    }
var refsOld = File.Exists(refsLockPath) ? System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(refsLockPath))!.AsObject() : null;
var oldIsRelease = refsOld?["release"]?.GetValue<bool>() == true;
var moved = new List<string>(); var refsGone = 0; var refsNew = 0;
if (refsOld != null)
{
    var oldRefs = refsOld["refs"]!.AsObject();
    foreach (var (id, nowRef) in refsNow)
    {
        if (oldRefs[id] is not System.Text.Json.Nodes.JsonObject o) { refsNew++; continue; }
        double[] A(System.Text.Json.Nodes.JsonNode? n) => n!.AsArray().Select(v => v!.GetValue<double>()).ToArray();
        var (p0, p1, r0, r1) = (A(o["pos"]), A(nowRef["pos"]), A(o["rot"]), A(nowRef["rot"]));
        var dist = Math.Sqrt(Enumerable.Range(0, 3).Sum(k => Math.Pow(p1[k] - p0[k], 2)));
        var turn = Enumerable.Range(0, 3).Max(k => Math.Abs(((r1[k] - r0[k]) % 360 + 540) % 360 - 180));
        var cellChanged = o["cell"]!.GetValue<string>() != nowRef["cell"]!.GetValue<string>();
        if (dist > 0.05 || turn > 0.5 || cellChanged)
            moved.Add($"{id} {nowRef["edid"]}: {(cellChanged ? $"cell {o["cell"]} -> {nowRef["cell"]}, " : "")}moved {dist:0.00} m, turned {turn:0.0} degrees");
    }
    refsGone = oldRefs.Count(kv => !refsNow.ContainsKey(kv.Key));
}
var lockWhat = refsOld == null ? "no refs.lock.json yet: this build writes the first baseline, so there is nothing to compare"
    : $"compared with {(oldIsRelease ? "release" : "test build")} {refsOld["baseline"]}: {moved.Count} moved, {refsNew} new, {refsGone} gone";
R($"\nMoved references (0.6.0): {refsNow.Count} persistent references; {lockWhat}{(release ? " (release build)" : "")}.");
foreach (var mv in moved) R($"  MOVED {mv}");
if (release && oldIsRelease && moved.Count > 0)
{
    File.WriteAllLines(reportPath, report);
    throw new Exception($"{moved.Count} persistent references moved since release {refsOld!["baseline"]} (first: {moved[0]}): saves keep the old spot. Put each back where it was released, or give one of the mod's own records a new FormID (drop its ids.lock.json entry, new EditorID), then build again.");
}
if (release || !oldIsRelease)
{
    var lockJson = new System.Text.Json.Nodes.JsonObject { ["baseline"] = version, ["release"] = release, ["refs"] = new System.Text.Json.Nodes.JsonObject(refsNow.Select(kv => KeyValuePair.Create(kv.Key, (System.Text.Json.Nodes.JsonNode?)kv.Value))) };
    var text = lockJson.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }) + "\n";
    if (!File.Exists(refsLockPath) || File.ReadAllText(refsLockPath) != text) File.WriteAllText(refsLockPath, text);
    R($"  refs.lock.json written as the {(release ? "release" : "test build")} baseline {version}.");
}
else R("  refs.lock.json kept: it is a release baseline, and only a release build replaces it.");

// ---- write ----------------------------------------------------------------------------------------------------
var outPath = PluginWriter.Write(mod, outDir, game);
R($"Wrote {outPath} ({new FileInfo(outPath).Length:N0} bytes): {mod.EnumerateMajorRecords().Count():N0} records");
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(reportPath))!);
File.WriteAllLines(reportPath, report);
return 0;

// 0.0.11: one navmesh triangle with its XY box, for FloorZ.
sealed class NavTri
{
    public readonly P3Float A, B, C;
    public readonly float MinX, MaxX, MinY, MaxY;
    public NavTri(P3Float a, P3Float b, P3Float c)
    {
        (A, B, C) = (a, b, c);
        MinX = Math.Min(a.X, Math.Min(b.X, c.X)); MaxX = Math.Max(a.X, Math.Max(b.X, c.X));
        MinY = Math.Min(a.Y, Math.Min(b.Y, c.Y)); MaxY = Math.Max(a.Y, Math.Max(b.Y, c.Y));
    }
}
