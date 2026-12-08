# Visit the Scaled Citadel

Version: 0.7.0
Category: Locations
Also fits: Gameplay
Why: Shattered Space only lets you see the Scaled Citadel while fighting through it, and it is gone afterwards.

## Short description

Visit the Scaled Citadel makes it possible to enjoy the beauty and the danger of this underrated Shattered Space location. With this mod, you can visit this palace of the Va'ruun, before or after Shattered Space. Choose to populate it with non-hostile citizens, or hostile enemies. The Shattered Space DLC is required.

## Full description

### Introduction

After playing the Shattered Space DLC, I realized I did not get a chance to enjoy all the beauty and danger of the Scaled Citadel. Bethesda clearly devoted a significant amount of work to designing and implementing the location. Unfortunately, most of the time I was trying to survive the boss fight with Anasko and his minions.

Visit the Scaled Citadel changes this situation. The only requirement is that you own Shattered Space. I recommend either visiting the location before starting the DLC, or after finishing it.

Visit the Scaled Citadel is a copy of the original POI. This mod essentially creates a duplicate of the Scaled Citadel, allowing players to visit it while it is standing in the game, or after it is destroyed at the end of Shattered Space. I have taken care to disable functionality that might interfere with Shattered Space quests, especially unstarted quests. Creating this mod required modifying a fair amount of the stock location, in order to make it accessible and functional beyond its original appearance. Gameplay settings control how the mod works, as described below.

### How it works

This is a complicated location, but I have added components to make it easier for the player to enjoy it.

- **A note points the way.** A **Pilgrim's Note** lies on a small wayshrine at the edge of Dazra's landing pad. It appears once "The Promised, Broken" has begun, or as soon as you turn on Early Access to Va'ruun'kai.
- **The note starts a quest.** Reading the note starts **The Hidden Passage**, with a marker on the hidden door. The door is a hatch in the ground at the foot of a rock outcrop, outside Dazra's city wall to the southwest.
- **The hatch leads into a copy of the Citadel.** You arrive on the **Main Level**. It has no Vortex fields, no Vortex walls and no battle.
- **Citadel Lifts connect the levels.** In the game, the six elevators and six ornate doors around the Grand Foyer lead nowhere. In the copy, each of them is a **Citadel Lift**. Every other level has a Citadel Lift too. On the Research Level and the Palace Level it is a door. Near the entrance to the Reactor Level it is an **Experimental Vortex Teleport Device**, a Vortex pod against a wall. In Pinnacle Park it is an elevator.
- **Dead-end doors are marked.** The game's other doors that lead nowhere now read **Sealed Door**. Using one tells you that it's sealed, and it never opens. The ID card readers that no card could open are gone.
- **You can enter the Vortex pod hall.** On the Reactor Level, one pane of the pod room's glass wall is gone. You can walk through the gap onto the hall's middle catwalk, and a short stair takes you back up. On the lowest tier, a second Experimental Vortex Teleport Device takes you back to the entrance rooms.
- **The pod room has a light switch.** A yellow and white **Pod Room Lights** panel lights the pod room and then the hall, as in the game. Press it again to turn the lights off.
- **The pods hold Vortex Phantoms.** A Va'ruun soldier sleeps in 48 of the hall's pods. Open one, and a hostile Vortex Phantom wakes and attacks. This happens with Friendly and Hostile residents alike. Each pod opens only once. With Friendly residents, the residents within about 40 meters of the pod turn on you as well. They are friendly again after you leave the Reactor Level and come back.
- **The way out is always marked.** While you are inside, the activity **Exit the Scaled Citadel** marks the door named **Dazra** on the Main Level. On any other level, the marker points at that level's Citadel Lift, whose menu names the exit. The game's elevators between the Palace Level and Pinnacle Park name their floors too.
- **It's a museum, not a treasure room.** The items on display belong to House Va'ruun, so taking them is stealing. The safes, cabinets, coolers, ammo cases and display cases are sealed. You can look at what they hold, but you can't open them. There are no CredStiks, Digipicks or Va'ruun Memorial Helmets to pick up. Without these limits, the copy would refill its containers forever.
- **The computers only read.** The Citadel's computers show the same entries as in the game. The commands that would end a lockdown or shut down the pod room are left out. The security consoles with nothing to read are just scenery.
- **Leaving is easy.** The front door, named Dazra, takes you back outside in front of the hidden door. The Exit the Scaled Citadel activity then ends. If you leave by fast travel instead, The Hidden Passage is completed in the same way.
- **You can come back any time.** The passage stays open, so you can return as often as you like. While you are outside, the activity **Return to the Scaled Citadel** marks the hidden door.
- **The ending can close the passage.** The Gateway Endures is on by default, so the passage stays open after the ending. If you turn it off, the passage collapses when the Citadel is destroyed. The hidden door crumbles away, and The Hidden Passage ends with a line in your quest log. If you are inside at that moment, you are moved back to Dazra. The same happens if you later load a save made inside.

### Settings

The settings are in Settings > Gameplay Options > Visit the Scaled Citadel.

- **Early Access to Va'ruun'kai.** This option is off by default. It shows Kavnyk on the star map before "What Remains", opens the passage at once and gives you the Pilgrim's Token.
- **Give the Pilgrim's Token.** This option is off by default. It gives you only the failsafe item.
- **The Gateway Endures.** This option is on by default. It keeps the hidden door open after the Citadel is destroyed, or reopens it if you turn it on later.
- **Citadel Residents.** This setting is Friendly by default. It fills the Citadel with friendly or hostile Va'ruun, or leaves it empty.
- **Fewer Residents.** This option is off by default. It helps slower PCs by showing only about a third of the residents.
- **Show Debug Messages (PC only).** This option is off by default. It shows the mod's log lines on screen.

### Finding your way around

While you're inside, the Activities list has ten "Visit" activities besides Exit the Scaled Citadel. Track one, and its marker leads to that place. On another level, the marker points to that level's Citadel Lift. Each button in the lift's menu names the places on its level. A message tells you when you arrive. The activity stays in the list so you can find your way back. All of them leave the list when you leave the Citadel. The ten places are on these levels.

- **Main Level.** You can visit the Speaker's Hall, the Crusader's Hall and the Hall of Monuments.
- **Research Level.** You can visit the Vortex Research Lab.
- **Reactor Level.** You can visit the Vortex Pod Room.
- **Palace Level.** You can visit the High Council Chamber, the Audience Hall, Anasko's Office and Anasko's Private Elevator.
- **Pinnacle Park.** You can visit the Vortex Gate.

### What it doesn't touch

The real Citadel's cells, their objects and the final quest stay exactly as they are. The copy uses five cells of its own, one for each level. They are built from the game's data, and every link back to the real Citadel is cut. The mod adds only new records and edits no vanilla record. It is a full plugin, because the five levels need about 68,000 records. A medium plugin holds at most 65,536.

### After the Citadel falls (optional)

**The Gateway Endures** keeps the hidden door working after the Citadel is destroyed. It works however the story ended, even when another mod finished it for you. The option is on by default, so a game that is already past the ending still finds the passage. With the option off, such a game sees nothing of the mod.

- **A game past the ending gets a message.** If the Citadel fell before you installed the mod and you have never been inside, a message shows once. It reads "The Scaled Citadel has fallen, but a hidden passage outside Dazra's wall may still lead to it." The hidden door, the wayshrine, the Pilgrim's Note and the hint about the note follow as in any game.
- **The passage survives the ending.** If the option is on when the Citadel falls, the passage doesn't collapse. The door stays, and The Hidden Passage stays open.
- **You can reopen the passage later.** Turn the option on at any time after the ending, and the passage opens again. The door and the wayshrine come back. If you never took the Pilgrim's Note, it lies on the wayshrine again. If The Hidden Passage had already ended, it starts again with its marker on the door.
- **A message greets you at the door.** The first time you come near the door after the Citadel's fall, a message asks "Was the Scaled Citadel truly destroyed? Could an interdimensional gateway still bind this world to it? Only by passing through this door can you determine its fate." If you reach the door some other way, the message shows when you use the door.
- **The copy is the same inside.** You find the same peaceful copy of the Citadel. When you come back out, The Hidden Passage ends with its own line in your quest log.
- **Turning the option off closes the passage.** Turning the option off after the ending closes the passage as usual. If you are inside, you are moved back to Dazra. Turn the option on again to reopen the passage, and the message shows once more.

### Citadel Residents (optional)

The **Citadel Residents** setting decides who you meet inside. A change takes effect at once, even while you are inside.

- **None.** The Citadel stands empty.
- **Friendly.** This is the default. About 160 Va'ruun go about their day on all five levels. They are Dazra's own people, such as citizens, children, laborers, scientists, healers, pilgrims and wardens.
- **Worshippers pray at the shrines.** Twelve groups of worshippers pray at the Citadel's shrines, serpent statues and braziers.
- **Residents fill the seats.** About seventy residents sit in the large seating areas. These are the tiers of the Speaker's Hall, the Palace Level's benches and lounges, and Pinnacle Park's lounges.
- **Friendly residents treat you as Dazra does.** Before Shattered Space's story ends, they greet you with the suspicion Dazra shows outsiders. After it ends, they greet you as a friend. Taking what's on display is still stealing, and they will see it.
- **Hostile.** About 100 enemies wait for you. They are Va'ruun Zealots, Vortex Phantoms and the Citadel's robots. Like any dungeon, the Citadel brings them back when it resets.
- **Fewer Residents.** This separate switch is for slower PCs. It leaves out about two-thirds of the residents who walk around and about half of the prayer groups and seated residents. No level then has more than about 50 residents. The switch works with Friendly and Hostile residents and takes effect at once.

### Early access to Va'ruun'kai (optional)

Shattered Space hides the Kavnyk system until "What Remains" reveals it. Turn on **Early Access to Va'ruun'kai** to see Kavnyk on the star map at once. You can fly there, land on Va'ruun'kai and its sister worlds, and explore outside Dazra. The hidden passage opens and the Pilgrim's Note appears on its wayshrine right away. Dazra's gate stays shut until "The Promised, Broken" begins. The hidden door stands outside the city wall, so you can still reach it.

### The Pilgrim's Token (failsafe)

The Pilgrim's Token is a weightless Aid item. You get it with early access or with the **Give the Pilgrim's Token** option. Use it on Va'ruun'kai to begin "The Promised, Broken" if Shattered Space's story hasn't brought you to Dazra. That can happen when "What Remains" never started or got stuck.

- **It finishes a running quest.** If "What Remains" is running, the token completes it without its station sequence.
- **It skips a quest that never started.** If "What Remains" never started, "The Promised, Broken" begins directly. If the game starts "What Remains" later, the mod completes it quietly, so the Oracle never calls.
- **It tells you when it can't help.** The token says why, such as the wrong place, combat, or a story already past that point. It then comes back to your inventory.
- **You can get a new one.** You get one token each time you turn one of its options on. If you sell, drop or store it, turn **Give the Pilgrim's Token** off and on again.

### Debug messages and logging

Turn on **Show Debug Messages (PC only)** to see the mod's log lines on screen. Xbox and PlayStation can't show them. For a full log, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini` and restart the game.

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`, and this mod's lines start with `VSC:`. The first line in a new game is `VSC: controller started (<version>)`. Every load writes `VSC: game loaded (<version>)`, so a log always names the version that wrote it. The log also notes each trip in and out, the passage opening and closing, the residents settings and every use of the Pilgrim's Token.

### Adding to or removing from a save

It is possible but best to avoid if you can.

- **Adding.** You can add the mod to a game in progress. If "The Promised, Broken" has already begun, the hidden door, the wayshrine and the note appear at your next location change or game load. The hint about the note shows once you are in Dazra. If the Citadel is already destroyed, the passage opens anyway. A message tells you so once.
- **Removing.** Leave the Citadel copy first. Then save the game, exit, and remove the mod.

### Updating

Updates work on an existing save. Leave the Citadel copy, save outside, and then install the new version.

### Known issues

I'm posting this first as version 0.7.0 to Nexus Mods, to encourage feedback. Please be kind. This is a complicated mod and I may have gone as far as I can with it. That said, there are a few known issues.

- **The vent between the Palace Level and Pinnacle Park leads nowhere.** The vent door in the Palace Level's courtyard and the Access Duct door in Pinnacle Park lead to duct rooms with dead ends. Use the Citadel Lift to travel between those levels.
- **The Pod Room Lights panel can log an error.** The panel can write a harmless animation error to the Papyrus log when the pod room loads. Nothing shows in the game.
- **The elevators can log an error.** The elevators between the Palace Level and Pinnacle Park can write a harmless error about their call buttons to the Papyrus log. They still work.

### Compatibility

One of my design tenets is compatibility, but for best results it's best to use this with a player who has not yet visited Dazra.

- **It doesn't conflict with Dazra or quest mods.** The mod edits no vanilla record, so it doesn't conflict with mods that change Dazra, the Citadel or Shattered Space's quests.
- **Mods that reshape Dazra's ground can hide the door.** A mod that changes the ground near the southwest city wall or the landing pad can bury the hidden door or the wayshrine.
- **It uses a full plugin slot.** The mod is a full plugin, so it takes one of the full plugin slots in your load order.

### Building from source

The source is available at [github.com/taosecurity/VisitTheScaledCitadel](https://github.com/taosecurity/VisitTheScaledCitadel). `build.sh` builds the mod with sf-mod-build in Git Bash, using the project file `sfmod.json`. That file also holds the version. The build compiles the Papyrus scripts and runs the Mutagen builder in `Builder\` against the game's Data folder. The builder uses BuildKit. The build then packs `VisitTheScaledCitadel - Main.ba2`, writes the zip and runs the release and package checks. `README.md` must be an exact copy of `FEATURES-VisitTheScaledCitadel.md`, or the build stops.

The builder's copy report, `.build\copy-report.txt`, lists what was kept and dropped from the real levels and why. The mod's own records get fixed FormIDs from `ids.lock.json`. Each copied object is numbered by its place in the real level, so the numbers stay the same from build to build. `refs.lock.json` holds where each persistent object stands. Every build lists the objects that moved. A release build stops if one moved since the last release, because saves keep an object's old spot. The files `tools\inspect-cell.cs`, `tools\inspect-dazra.cs` and `tools\inspect-near.cs` are the read-only lookups behind the copy filter and the door's spot.

### Built with Public Modding Tools

Richard built this mod using his Public Modding Tools. Learn more about them at [taosecurity.github.io/starfield-pmt-guide](https://taosecurity.github.io/starfield-pmt-guide/), and see his other Starfield modding resources at [taosecurity.github.io](https://taosecurity.github.io/).

## Requirements

The mod needs Starfield with the **Shattered Space** expansion (`ShatteredSpace.esm`). It doesn't need SFSE.

## Tested game version

The mod was built for Starfield 1.16.244.

## Source code

The source holds the Papyrus scripts, the Mutagen builder and the build script.

## License

The mod uses the MIT License (`LICENSE-VisitTheScaledCitadel.txt` in the zip). You may use, change and share it, even in your own mods. You only need to keep the copyright notice.

## Credits and thank yous

Thank you to all who make modding possible.

- **Segvirion.** Segvirion wrote the [r/NoSodiumStarfield post](https://www.reddit.com/r/NoSodiumStarfield/comments/1xx2p8k/the_majestic_beauty_of_the_scaled_citadel/) that asked for a chance to explore the Citadel at a leisurely pace.
- **Nexus mod 11930.** [Nexus mod 11930](https://www.nexusmods.com/starfield/mods/11930) is an earlier copy of the Crusader's Hall for after the main quest. It's related work, and nothing of it is used here.
- **Mutagen.** The Mutagen team's [Mutagen](https://github.com/Mutagen-Modding/Mutagen) was used to build the plugin.
- **Bethesda Game Studios.** Bethesda Game Studios made [Starfield](https://bethesda.net/en/game/starfield), Shattered Space and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/). The Creation Kit's Papyrus compiler built the scripts.
- **Claude.** [Claude Opus 5.5](https://www.anthropic.com/claude), Anthropic's AI model, helped program and test the mod in [Claude Code](https://claude.com/claude-code).
