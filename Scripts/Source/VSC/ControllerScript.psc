ScriptName VSC:ControllerScript Extends Quest
{Visit the Scaled Citadel: opens the hidden passage and places the hidden door once The Promised, Broken starts
(or at once with early access), lays the pilgrim's note on a wayshrine (0.0.12; since 0.0.13 at the landing pad; a hint shows once on
reaching Dazra), and closes the passage
when the Citadel is destroyed (The Scaled Citadel stage 1350, 1400 or 2000, or the quest completed): the door is
removed and anyone inside is moved out. Never touches the real Citadel cells.
0.0.6: with the option "The Gateway Endures" on, the passage stays open after the Citadel is destroyed (also when it is
turned on afterwards, for example after another mod finished the story), and the first time the player
comes near the door after that, a message box asks whether the Citadel was truly destroyed.}

; ---- records (filled by the builder) -------------------------------------------------------------
String Property ModVersion Auto Const Mandatory
{The mod's version, filled by the builder from sfmod.json, so every log names the build that wrote it.}
Location Property SFBGS001DazraCityLocation Auto Const Mandatory
{Dazra, the city and the ground outside its gate. The note hint shows the first time the player is here.}
Quest Property SFBGS001_MQ02 Auto Const Mandatory
Quest Property SFBGS001_MQ06 Auto Const Mandatory
Quest Property BejVSC_PassageQuest Auto Const Mandatory
ReferenceAlias Property HiddenDoorAlias Auto Const Mandatory
{BejVSC_PassageQuest's HiddenDoor alias (objective 10 points at it).}
Book Property BejVSC_Slate Auto Const Mandatory
ReferenceAlias Property PilgrimsNoteAlias Auto Const Mandatory
{0.0.15: BejVSC_Quest's PilgrimsNote alias, a quest object. It holds the note while it lies on the wayshrine, so auto-looters
 (which skip quest items) leave it for the player; it lets go once the note is picked up or read.}
Activator Property BejVSC_HiddenDoor Auto Const Mandatory
ObjectReference Property DoorAnchor Auto Const Mandatory
{A persistent vanilla marker outside Dazra's main gate. The door is created there, then set to DoorPos below.}
ObjectReference Property BejVSC_EntryMarkerRef Auto Const Mandatory
{Where the player arrives in the copy of the Main Level.}
; 0.0.11: one entry per level, index 0 = Main Level, 1 = Research, 2 = Reactor, 3 = Palace, 4 = Pinnacle Park.
ObjectReference[] Property BejVSC_LiftArrivals Auto Const Mandatory
{Where the Citadel Lift puts the player on each level: right in front of that level's own lift.}
Message[] Property BejVSC_LiftMenus Auto Const Mandatory
{Each level's lift menu: it says where you are, then lists the other levels in order and Stay here.}
Int[] Property LiftDestinations Auto Const Mandatory
{LiftDestinations[level * 5 + button] = the level that button goes to, or -1 for Stay here.}
Location[] Property BejVSC_LevelLocations Auto Const Mandatory
{Each level's location (children of BejVSC_CitadelLocation).}
ObjectReference[] Property BejVSC_WayOutRefs Auto Const Mandatory
{Where the exit marker points on each level: the exit door on the Main Level, the level's own lift elsewhere.}
ReferenceAlias Property ExitWayAlias Auto Const Mandatory
{BejVSC_ExitQuest's ExitWay alias (objective 10 points at it).}
Message Property BejVSC_Msg_Sealed Auto Const Mandatory
{0.0.11: "This door is sealed."}
Location Property BejVSC_CitadelLocation Auto Const Mandatory
{0.0.8: the copy's location; each of the five copied levels has a child location under it.}
Quest Property BejVSC_ExitQuest Auto Const Mandatory
Quest Property BejVSC_ReturnQuest Auto Const Mandatory
{0.6.0: "Return to the Scaled Citadel", an activity that marks the hatch while the player is outside after the first visit.}
ReferenceAlias Property ReturnWayAlias Auto Const Mandatory
{0.0.8: the activity "Exit the Scaled Citadel", running while the player is inside; objective 10 points at the exit door.}
Quest[] Property BejVSC_PlaceQuests Auto Const Mandatory
{0.0.24: the "Visit <place>" activities, running while the player is inside; alias 0 (Way) is each one's marker target.}
ObjectReference[] Property BejVSC_PlaceMarkers Auto Const Mandatory
{0.0.24: each place's marker, on walkable floor at the place.}
Message[] Property BejVSC_PlaceMessages Auto Const Mandatory
{0.0.24: "You've reached <place>.", shown once per visit.}
Int[] Property PlaceLevels Auto Const Mandatory
{0.0.24: the level each place is on (0 = Main Level ... 4 = Pinnacle Park).}
String[] Property PlaceNames Auto Const Mandatory
{0.0.24: each place's short name, for the log.}
ObjectReference[] Property BejVSC_LevelLifts Auto Const Mandatory
{0.0.24: each level's own Citadel Lift (the Vortex teleport device on the Reactor Level), where a place's marker points on other levels.}
Float Property PlaceReachRadius = 8.0 Auto Const
{0.0.24: how close (meters) counts as reaching a place.}
GameplayOption Property BejVSC_Option_Debug Auto Const Mandatory

; ---- early access and the failsafe (0.0.2) ---------------------------------------------------------
GameplayOption Property BejVSC_Option_EarlyAccess Auto Const Mandatory
{On: Kavnyk shows on the star map before "What Remains" reveals it, and the passage opens early.}
GameplayOption Property BejVSC_Option_GiveFailsafe Auto Const Mandatory
{On: the player gets the failsafe Aid item (also given with early access).}
Potion Property BejVSC_Failsafe Auto Const Mandatory
Quest Property SFBGS001MasterQuest Auto Const Mandatory
{Stage 10 adds LocTypeHiddenSystem to Kavnyk when Shattered Space loads; early access waits for it.}
Quest Property SFBGS001_MQ01 Auto Const Mandatory
Quest Property SFBGS001_LC01 Auto Const Mandatory
{The Oracle's gravity controller (What Remains' SFBGS001_MQ01_Gravity).}
Location Property SKavnyk Auto Const Mandatory
Location Property SKavnyk_PKavnykI_MVaruunKai Auto Const Mandatory
Location Property SFBGS001LC01TheOracleLocation Auto Const Mandatory
Location Property SFBGS001LC01InitialSpaceCellLocation Auto Const Mandatory
Keyword Property LocTypeHiddenSystem Auto Const Mandatory
ReferenceAlias Property MQ01_TheOracleShipAlias Auto Const Mandatory
ReferenceAlias Property MQ01_StationFinalMarkerAlias Auto Const Mandatory
ReferenceAlias Property MQ02_LandingPadTriggerAlias Auto Const Mandatory
{The Promised, Broken's landing-pad trigger (sets stage 200). Initially disabled in the game data.}
Float Property LandingPadRadius = 30.0 Auto Const
{Within this distance of the landing-pad trigger, a failsafe start sets stage 200 itself if the trigger hasn't.}
Float Property StageWait = 0.2 Auto Const

; ---- door placement: world position in Dazra (0.0.7: a hatch on the ground outside the city wall) ----
; The builder fills these from a spot the user measured in game (2026-12-06): 1 m out from the outer wall, on open
; ground. The model lies flat, as a hatch. Reachable before "The Promised, Broken" opens the gate.
Float Property DoorPosX Auto Const Mandatory
Float Property DoorPosY Auto Const Mandatory
Float Property DoorPosZ Auto Const Mandatory
Float Property DoorAngleZ Auto Const Mandatory
{Degrees.}
; 0.0.12: the Pilgrim's Note waits on a small wayshrine (no longer given to the player); 0.0.13: at the landing pad.
Form Property SFBGS001_Wayshrine_Base_01 Auto Const Mandatory
Float Property ShrinePosX Auto Const Mandatory
Float Property ShrinePosY Auto Const Mandatory
Float Property ShrinePosZ Auto Const Mandatory
Float Property ShrineAngleZ Auto Const Mandatory
{Degrees; the shrine faces away from the wall.}
Float Property NotePosX Auto Const Mandatory
Float Property NotePosY Auto Const Mandatory
Float Property NotePosZ Auto Const Mandatory
{On top of the shrine.}
Message Property BejVSC_Msg_NoteHint Auto Const Mandatory
{Shown once, on reaching Dazra: where the note is.}
Float Property ReturnDistance = 1.5 Auto Const
{How far in front of the hidden door the player comes back out (0.0.19: the builder sets it past the hatch's edge).}
Keyword Property BejVSC_LinkResident Auto Const Mandatory
{0.0.20: every Friendly resident is linked to BejVSC_FriendlyEnableRef with this keyword, so an opened soldier pod can find the ones nearby. (0.0.19 searched by NPC record, which never matched: the game swaps a templated actor onto a temporary copy of its record.)}
Faction Property BejVSC_PodAlarmFaction Auto Const Mandatory
{0.0.19: Enemy to the player. Residents near an opened soldier pod join it until they unload.}
Faction[] Property FriendFactions Auto Const
{0.0.19: the residents' factions that are Friend or Ally to the player; taken away while they fight, given back after.}
ActorValue Property Aggression Auto Const Mandatory
Float Property PodAlarmRadius = 40.0 Auto Const
{0.0.19 (user, 2026-12-07): residents this close to an opened soldier pod turn on the player.}

; ---- on-screen messages (Message records, so they show on every platform; filled by the builder) ----
Message Property BejVSC_Msg_WhatRemainsSkipped Auto Const Mandatory
Message Property BejVSC_Msg_RefuseStoryOver Auto Const Mandatory
Message Property BejVSC_Msg_RefuseStarted Auto Const Mandatory
Message Property BejVSC_Msg_RefuseWrongPlace Auto Const Mandatory
Message Property BejVSC_Msg_RefuseCombat Auto Const Mandatory
Message Property BejVSC_Msg_RefuseOracle Auto Const Mandatory
Message Property BejVSC_Msg_WhatRemainsFailed Auto Const Mandatory
Message Property BejVSC_Msg_StartFailed Auto Const Mandatory
Message Property BejVSC_Msg_Started Auto Const Mandatory
Message Property BejVSC_Msg_NoteCollapsed Auto Const Mandatory
Message Property BejVSC_Msg_PassageCollapsed Auto Const Mandatory

; ---- the gateway (0.0.6) ---------------------------------------------------------------------------
GameplayOption Property BejVSC_Option_Gateway Auto Const Mandatory
{On: the passage stays open after the Citadel is destroyed.}
Message Property BejVSC_Msg_Gateway Auto Const Mandatory
{"Was the Scaled Citadel truly destroyed? ..." (a message box, shown once near the door after the Citadel fell).}
Float Property GatewayPopupRadius = 10.0 Auto Const
{The pop-up shows when the player comes this close to the hidden door (meters).}

; ---- residents (0.0.9) -----------------------------------------------------------------------------
GameplayOption Property BejVSC_Option_Residents Auto Const Mandatory
{Citadel Residents: 0 None, 1 Friendly, 2 Hostile.}
ObjectReference Property BejVSC_FriendlyEnableRef Auto Const Mandatory
{Enable parent of every friendly resident (all five levels); starts disabled.}
ObjectReference Property BejVSC_HostileEnableRef Auto Const Mandatory
{Enable parent of every hostile resident (all five levels); starts disabled.}
GameplayOption Property BejVSC_Option_FewerResidents Auto Const Mandatory
{0.6.2: Fewer Residents: on, only each group's core residents are shown (for slower PCs).}
ObjectReference Property BejVSC_FriendlyExtraEnableRef Auto Const Mandatory
{0.6.2: enable parent of the friendly residents Fewer Residents leaves out; starts disabled.}
ObjectReference Property BejVSC_HostileExtraEnableRef Auto Const Mandatory
{0.6.2: enable parent of the hostile residents Fewer Residents leaves out; starts disabled.}
Message Property BejVSC_Msg_FallenNotice Auto Const Mandatory
{0.6.2: shown once when the Citadel is found already fallen, with the gateway on, before any visit.}

; ---- stages of BejVSC_PassageQuest ------------------------------------------------------------------
Int Property StageFind = 10 Auto Const
Int Property StageExplore = 20 Auto Const
Int Property StageCollapsed = 90 Auto Const
{The Citadel was destroyed before the player went in (completes the quest with its own log line).}
Int Property StageDone = 100 Auto Const
Int Property StageGatewayFound = 30 Auto Const
{0.0.6: the pop-up was shown (the door still stands after the Citadel fell).}
Int Property StageGatewayDone = 110 Auto Const
{0.0.6: the player came back out after a visit through the gateway (completes the quest).}

; ---- state ---------------------------------------------------------------------------------------
Bool Opened = False
Bool HasCollapsed = False          ; the passage collapsed (Citadel gone, gateway off); undone if the gateway is turned on
Bool GatewayActive = False      ; the Citadel is gone and the gateway keeps the passage open (quest restarted if needed)
Bool GatewayPopupShown = False
Bool GatewayArmed = False       ; a distance event is registered for the current door
Bool HintShown = False         ; 0.0.12: the hint about the note was shown (once, on reaching Dazra)
Bool NoteTaken = False         ; 0.0.12: the player picked the note up or read it, so a reopened passage doesn't lay it again
ObjectReference ShrineRef      ; 0.0.12: the wayshrine beside the hidden door
ObjectReference NoteRef        ; 0.0.12: the note on it (or in the player's pocket once taken)
ObjectReference HiddenDoorRef
Bool PlacingDoor = False        ; a check is placing the door right now (two overlapping checks place only one)
Bool EarlyRevealed = False      ; Kavnyk revealed by early access (not by a quest)
Bool FailsafeGiven = False      ; the token was handed over since an option for it was last turned on
Bool FailsafeStartedMQ02 = False
Bool BypassedMQ01 = False       ; The Promised, Broken started without What Remains: complete it if it starts later
Bool CompletingMQ01 = False
Int TimerMQ01 = 1
Int TimerPlaces = 2            ; 0.0.24: checks every 2 s, while the player is inside, whether a place was reached
Bool[] PlaceReached            ; 0.0.24: places reached on this visit
Bool PlacesStarting = False    ; 0.0.28: set while the activities start (the 0.0.27 log had two calls start them at once)
Bool SeenInside = False        ; 0.6.0: the player was seen inside the copy since the visit began (so leaving can end it)
Int ResidentsShown = -1        ; 0.0.9: the Citadel Residents choice now shown (-1: not applied yet)
Int FewerShown = -1            ; 0.6.2: the Fewer Residents switch now applied (-1: not applied yet, 0 off, 1 on)
Bool FallenNoticeDone = False  ; 0.6.2: the fallen-Citadel message was shown, or isn't needed on this save
Actor[] AlarmedActors          ; 0.0.19: residents turned hostile by an opened soldier pod
Float[] AlarmedAggression      ; their Aggression before
Bool[] AlarmedFriend           ; for each, which FriendFactions they were in (actor index * factions + faction)

Event OnQuestInit()
	Log("controller started (" + ModVersion + ")")
	RegisterEvents()
	Check("init")
EndEvent

Function RegisterEvents()
	RegisterForRemoteEvent(SFBGS001_MQ01, "OnStageSet")
	RegisterForRemoteEvent(SFBGS001_MQ02, "OnStageSet")
	RegisterForRemoteEvent(SFBGS001_MQ06, "OnStageSet")
	RegisterForGameplayOptionChangedEvent()
EndFunction

; Called by VSC:PlayerAliasScript.
Function OnGameLoaded()
	Log("game loaded (" + ModVersion + ")")
	RegisterEvents()
	Check("game loaded")
EndFunction

; The options take effect at once, not at the next location change or load.
Event OnGameplayOptionChanged(GameplayOption[] aChangedOptions)
	Bool giveChanged = aChangedOptions.Find(BejVSC_Option_GiveFailsafe) >= 0
	Bool earlyChanged = aChangedOptions.Find(BejVSC_Option_EarlyAccess) >= 0
	Bool gatewayChanged = aChangedOptions.Find(BejVSC_Option_Gateway) >= 0
	Bool residentsChanged = aChangedOptions.Find(BejVSC_Option_Residents) >= 0 || aChangedOptions.Find(BejVSC_Option_FewerResidents) >= 0
	If gatewayChanged
		Log("The Gateway Endures turned " + GatewayOn())
	EndIf
	If !giveChanged && !earlyChanged && !gatewayChanged && !residentsChanged && aChangedOptions.Find(BejVSC_Option_Debug) < 0
		Return      ; another mod's option
	EndIf
	; Turning either token option on again hands over a new token if the player has none.
	If (giveChanged && BejVSC_Option_GiveFailsafe.GetValue() != 0.0) || (earlyChanged && EarlyAccessOn())
		FailsafeGiven = False
	EndIf
	Check("option changed")
EndEvent

Function OnPlayerLocationChange(Location akOldLoc, Location akNewLoc)
	Check("location change to " + akNewLoc)
EndFunction

Event Quest.OnStageSet(Quest akSender, Int auiStageID, Int auiItemID)
	If akSender == SFBGS001_MQ01 && BypassedMQ01 && !CompletingMQ01 && !SFBGS001_MQ01.IsCompleted()
		; The Story Manager started What Remains after the failsafe already began The Promised, Broken.
		; Finish it from a timer, not inside its own stage event.
		StartTimer(2.0, TimerMQ01)
	EndIf
	Check(akSender + " stage " + auiStageID)
EndEvent

Event OnTimer(Int aiTimerID)
	If aiTimerID == TimerPlaces
		CheckPlacesReached()
	ElseIf aiTimerID == TimerMQ01
		If SFBGS001_MQ01.IsRunning() && !SFBGS001_MQ01.IsCompleted()
			Log("What Remains started after the failsafe; completing it")
			If CompleteWhatRemains()
				Say(BejVSC_Msg_WhatRemainsSkipped)
			EndIf
		EndIf
	EndIf
EndEvent

; ---- the gate -------------------------------------------------------------------------------------
Bool Function CitadelGone()
	Return SFBGS001_MQ06.GetStageDone(1350) || SFBGS001_MQ06.GetStageDone(1400) || SFBGS001_MQ06.GetStageDone(2000) || SFBGS001_MQ06.IsCompleted()
EndFunction

; Which Scaled Citadel stage marked the fall, for the log (0 if the quest was only completed).
Int Function FallStage()
	If SFBGS001_MQ06.GetStageDone(1350)
		Return 1350
	ElseIf SFBGS001_MQ06.GetStageDone(1400)
		Return 1400
	ElseIf SFBGS001_MQ06.GetStageDone(2000)
		Return 2000
	EndIf
	Return 0
EndFunction

Bool Function GatewayOn()
	Return BejVSC_Option_Gateway.GetValue() != 0.0
EndFunction

; The passage is shut only when the Citadel is gone and the gateway option is off.
Bool Function PassageClosed()
	Return CitadelGone() && !GatewayOn()
EndFunction

Bool Function ReachedDazra()
	Return SFBGS001_MQ02.IsRunning() || SFBGS001_MQ02.IsCompleted()
EndFunction

Bool Function EarlyAccessOn()
	Return BejVSC_Option_EarlyAccess.GetValue() != 0.0
EndFunction

; The player has arrived in Dazra: they are in the city's location (the landing pad and the ground outside the
; gate count), or the guard has met them at the landing pad (The Promised, Broken stage 200).
Bool Function ArrivedInDazra()
	Return Game.GetPlayer().IsInLocation(SFBGS001DazraCityLocation) || SFBGS001_MQ02.GetStageDone(200) || SFBGS001_MQ02.IsCompleted()
EndFunction

Function Check(String asWhy)
	If PassageClosed()
		If HasCollapsed
			RescueIfInside(asWhy)
			RemoveDoor()
		Else
			Close(asWhy)
		EndIf
		Return
	EndIf
	If HasCollapsed
		Reopen(asWhy)       ; the Citadel is gone, but The Gateway Endures was turned on since the collapse
	EndIf
	If CitadelGone() && !GatewayActive
		ShowFallenNotice(asWhy)
		StartGateway(asWhy)
	EndIf
	CheckEarlyAccess(asWhy)
	CheckFailsafeItem()
	If BypassedMQ01 && !CompletingMQ01 && SFBGS001_MQ01.IsRunning() && !SFBGS001_MQ01.IsCompleted()
		StartTimer(2.0, TimerMQ01)
	EndIf
	CheckLandingPad()
	If !Opened && (ReachedDazra() || EarlyAccessOn())
		Open(asWhy)
	EndIf
	If Opened && !HiddenDoorRef
		PlaceDoor()
	EndIf
	; 0.0.12: the note waits on the wayshrine beside the door (laid with it, from The Promised, Broken stage 100, or at
	; once with early access). A hint says where, once, when the player first reaches Dazra.
	If Opened && HiddenDoorRef
		PlaceNote()
	EndIf
	If Opened && !HintShown && ArrivedInDazra()
		HintShown = True
		Log("note hint shown (" + asWhy + ")")
		Say(BejVSC_Msg_NoteHint)
	EndIf
	If GatewayActive
		ArmGatewayPopup()
	EndIf
	UpdateExitActivity(asWhy)
	ApplyResidents(asWhy)
EndFunction

; 0.6.2 (user, 2026-12-08): on a save past the ending (the mod added late, or the gateway on before the fall), one
; message says the passage may still lead to the Citadel, the first time the gateway keeps it open, unless the player
; has already been inside. The note, the wayshrine and the hint follow as on any save (Open, PlaceNote, the hint).
Function ShowFallenNotice(String asWhy)
	If FallenNoticeDone
		Return
	EndIf
	FallenNoticeDone = True
	If BejVSC_PassageQuest.GetStageDone(StageExplore) || BejVSC_PassageQuest.IsCompleted()
		Log("fallen-Citadel message not needed: the player has been inside (" + asWhy + ")")
		Return
	EndIf
	Log("fallen-Citadel message shown (" + asWhy + ", fall stage " + FallStage() + ")")
	Say(BejVSC_Msg_FallenNotice)
EndFunction

; ---- residents (0.0.9) -----------------------------------------------------------------------------
; Turns on the group the Citadel Residents setting names and turns the other one off. Runs on every check (game
; load, option change, location change), and changes something only when the setting differs from what is shown.
; 0.6.2: each group has a core and an extra part; the extra part shows only while Fewer Residents is off.
Function ApplyResidents(String asWhy)
	Int want = BejVSC_Option_Residents.GetValue() as Int
	Int fewer = 0
	If BejVSC_Option_FewerResidents.GetValue() != 0.0
		fewer = 1
	EndIf
	If want == ResidentsShown && fewer == FewerShown
		Return
	EndIf
	SetGroup(BejVSC_FriendlyEnableRef, want == 1)
	SetGroup(BejVSC_FriendlyExtraEnableRef, want == 1 && fewer == 0)
	SetGroup(BejVSC_HostileEnableRef, want == 2)
	SetGroup(BejVSC_HostileExtraEnableRef, want == 2 && fewer == 0)
	ResidentsShown = want
	FewerShown = fewer
	String name = "None"
	If want == 1
		name = "Friendly"
	ElseIf want == 2
		name = "Hostile"
	EndIf
	String fewerText = "off"
	If fewer == 1
		fewerText = "on"
	EndIf
	Log("residents: " + name + ", fewer " + fewerText + " (" + asWhy + ")")
EndFunction

Function SetGroup(ObjectReference akMarker, Bool abOn)
	If abOn
		akMarker.Enable()
	Else
		akMarker.Disable()
	EndIf
EndFunction

; ---- early access: Kavnyk on the star map before What Remains reveals it ---------------------------
Bool Function RevealedByQuest()
	Return SFBGS001_MQ01.GetStageDone(1920) || SFBGS001_MQ01.IsCompleted() || ReachedDazra()
EndFunction

Function CheckEarlyAccess(String asWhy)
	If !SFBGS001MasterQuest.GetStageDone(10)
		Return      ; Shattered Space hasn't hidden Kavnyk yet; revealing now would be undone
	EndIf
	If EarlyAccessOn()
		If SKavnyk.HasKeyword(LocTypeHiddenSystem)
			SKavnyk.RemoveKeyword(LocTypeHiddenSystem)
			EarlyRevealed = !RevealedByQuest()
			Log("early access on: Kavnyk revealed (" + asWhy + "), hidden now " + SKavnyk.HasKeyword(LocTypeHiddenSystem))
		EndIf
	ElseIf EarlyRevealed
		If RevealedByQuest()
			EarlyRevealed = False
			Log("early access off, but the quests have revealed Kavnyk since; it stays on the map")
		ElseIf Game.GetPlayer().IsInLocation(SKavnyk)
			Log("early access off: Kavnyk is hidden again once you leave the system")
		Else
			SKavnyk.AddKeyword(LocTypeHiddenSystem)
			EarlyRevealed = False
			Log("early access off: Kavnyk re-hidden (" + asWhy + ")")
		EndIf
	EndIf
EndFunction

; ---- the failsafe item ------------------------------------------------------------------------------
; The token is handed over once each time one of its options is turned on (OnGameplayOptionChanged), not again
; whenever the player has none, so storing it in the ship's cargo or selling it doesn't make copies. A token that
; can't help comes back by itself (VSC:FailsafeEffectScript).
Function CheckFailsafeItem()
	If FailsafeGiven || ReachedDazra() || !(EarlyAccessOn() || BejVSC_Option_GiveFailsafe.GetValue() != 0.0)
		Return
	EndIf
	FailsafeGiven = True
	Actor player = Game.GetPlayer()
	If player.GetItemCount(BejVSC_Failsafe) == 0
		player.AddItem(BejVSC_Failsafe, 1)
		Log("failsafe item given")
	EndIf
EndFunction

; Called by VSC:FailsafeEffectScript. Returns True when the item did its job (and is used up).
Bool Function UseFailsafe()
	Actor player = Game.GetPlayer()
	Message refusal = None
	String why = ""
	If CitadelGone()
		refusal = BejVSC_Msg_RefuseStoryOver
		why = "the story is over"
	ElseIf ReachedDazra()
		refusal = BejVSC_Msg_RefuseStarted
		why = "The Promised, Broken has already begun"
	ElseIf !player.IsInLocation(SKavnyk_PKavnykI_MVaruunKai)
		refusal = BejVSC_Msg_RefuseWrongPlace
		why = "not on Va'ruun'kai"
	ElseIf player.IsInCombat()
		refusal = BejVSC_Msg_RefuseCombat
		why = "in combat"
	ElseIf player.IsInLocation(SFBGS001LC01TheOracleLocation)
		refusal = BejVSC_Msg_RefuseOracle
		why = "aboard the Oracle"
	EndIf
	If refusal
		Log("failsafe refused: " + why)
		Say(refusal)
		Return False
	EndIf
	If SFBGS001_MQ01.IsRunning() && !SFBGS001_MQ01.IsCompleted()
		Log("failsafe: What Remains is running; completing it (this starts The Promised, Broken)")
		If !CompleteWhatRemains()
			Say(BejVSC_Msg_WhatRemainsFailed)
			Return False
		EndIf
	Else
		Log("failsafe: What Remains never started; starting The Promised, Broken directly")
		RevealKavnyk()
		BypassedMQ01 = !SFBGS001_MQ01.IsCompleted()
		SFBGS001_MQ02.SetStage(100)
	EndIf
	Int tries = 0
	While !SFBGS001_MQ02.IsRunning() && tries < 20
		Utility.Wait(0.25)
		tries += 1
	EndWhile
	If !SFBGS001_MQ02.IsRunning()
		Log("failsafe: The Promised, Broken did not start (stage 100 done " + SFBGS001_MQ02.GetStageDone(100) + ")")
		Say(BejVSC_Msg_StartFailed)
		Return False
	EndIf
	FailsafeStartedMQ02 = True
	ObjectReference pad = MQ02_LandingPadTriggerAlias.GetRef()
	If pad && pad.IsDisabled()
		pad.Enable()
		Log("failsafe: enabled the landing-pad trigger " + pad)
	EndIf
	Log("failsafe started The Promised, Broken (bypassed What Remains " + BypassedMQ01 + ")")
	Say(BejVSC_Msg_Started)
	CheckLandingPad()
	Return True
EndFunction

Function RevealKavnyk()
	If SKavnyk.HasKeyword(LocTypeHiddenSystem)
		SKavnyk.RemoveKeyword(LocTypeHiddenSystem)
	EndIf
	EarlyRevealed = False
	Log("Kavnyk revealed for the quest, hidden now " + SKavnyk.HasKeyword(LocTypeHiddenSystem))
EndFunction

; If the player was already past the landing pad when the failsafe started the quest, its trigger can't fire.
Function CheckLandingPad()
	If !FailsafeStartedMQ02 || !SFBGS001_MQ02.IsRunning() || SFBGS001_MQ02.GetStageDone(200)
		Return
	EndIf
	ObjectReference pad = MQ02_LandingPadTriggerAlias.GetRef()
	Actor player = Game.GetPlayer()
	If pad && player.GetWorldSpace() == pad.GetWorldSpace() && player.GetDistance(pad) < LandingPadRadius
		Log("player is at the landing pad (" + player.GetDistance(pad) + "); setting The Promised, Broken stage 200")
		SFBGS001_MQ02.SetStage(200)
	EndIf
EndFunction

; ---- What Remains, completed without the station encounter -----------------------------------------
; The QA chain to 1800,
; without 1900/1910/1920/2000 (they lock a station door, undock the ship, jump the station and dock the ship).
; Their lasting effects are done here: the Oracle moves to its final marker and Kavnyk is revealed. Stage 10000
; completes the quest (CompleteQuest flag) and itself sets The Promised, Broken stage 100.
Bool Function CompleteWhatRemains()
	If SFBGS001_MQ01.IsCompleted()
		Return True
	EndIf
	CompletingMQ01 = True
	Int[] chain = new Int[20]
	chain[0] = 100
	chain[1] = 200
	chain[2] = 300
	chain[3] = 400
	chain[4] = 500
	chain[5] = 600
	chain[6] = 700
	chain[7] = 800
	chain[8] = 900
	chain[9] = 1000
	chain[10] = 1100
	chain[11] = 1200
	chain[12] = 1300
	chain[13] = 1400
	chain[14] = 1500
	chain[15] = 1600
	chain[16] = 1610
	chain[17] = 1700
	chain[18] = 1710
	chain[19] = 1800
	Int i = 0
	While i < chain.Length
		Step(SFBGS001_MQ01, chain[i])
		i += 1
	EndWhile
	Step(SFBGS001_LC01, 200)
	SpaceshipReference home = Game.GetPlayerHomeSpaceShip()
	If home && home.IsInLocation(SFBGS001LC01InitialSpaceCellLocation)
		home.InstantUndock()
		Log("undocked the home ship from the Oracle before the jump")
	EndIf
	ObjectReference oracle = MQ01_TheOracleShipAlias.GetRef()
	ObjectReference finalMarker = MQ01_StationFinalMarkerAlias.GetRef()
	If oracle && finalMarker
		oracle.MoveTo(finalMarker)
		Log("moved the Oracle to its final position")
	Else
		Log("Oracle " + oracle + " or its final marker " + finalMarker + " missing; station not moved")
	EndIf
	RevealKavnyk()
	Step(SFBGS001_MQ01, 10000)
	CompletingMQ01 = False
	BypassedMQ01 = False
	Log("What Remains completed " + SFBGS001_MQ01.IsCompleted() + " (stage 10000 done " + SFBGS001_MQ01.GetStageDone(10000) + ")")
	Return SFBGS001_MQ01.GetStageDone(10000)
EndFunction

Function Step(Quest akQuest, Int aiStage)
	If !akQuest.GetStageDone(aiStage)
		akQuest.SetStage(aiStage)
		Utility.Wait(StageWait)
		Log(akQuest + " " + aiStage + " -> done " + akQuest.GetStageDone(aiStage))
	EndIf
EndFunction

Function Open(String asWhy)
	Opened = True
	Log("passage opens (" + asWhy + ")")
	PlaceDoor()
EndFunction

; 0.0.12 (user, 2026-12-07): the note no longer arrives in the inventory. The wayshrine and the note are made at the
; door's anchor, like the door, then moved to the builder's spot (0.0.13: at the edge of the landing pad). The note is held in place
; (keyframed), so it doesn't slide off. Each runs once; the note is laid again after a collapse only if the player
; never took or read it.
Function PlaceNote()
	If NoteRef && !NoteTaken && NoteRef.GetContainer()
		NotePickedUp(NoteRef.GetContainer())
	EndIf
	If !ShrineRef
		ShrineRef = DoorAnchor.PlaceAtMe(SFBGS001_Wayshrine_Base_01, 1, True)
		If !ShrineRef
			Return
		EndIf
		ShrineRef.SetAngle(0.0, 0.0, ShrineAngleZ)
		ShrineRef.SetPosition(ShrinePosX, ShrinePosY, ShrinePosZ)
		Log("wayshrine " + ShrineRef + " placed at " + ShrineRef.GetPositionX() + ", " + ShrineRef.GetPositionY() + ", " + ShrineRef.GetPositionZ())
	EndIf
	If NoteRef || NoteTaken
		Return
	EndIf
	NoteRef = DoorAnchor.PlaceAtMe(BejVSC_Slate, 1, True)
	If !NoteRef
		Return
	EndIf
	; 0.0.15: the note is usually placed far from the player, before its 3D exists, so SetMotionType failed with "has no
	; 3d"; the slate's own OnLoad keeps it still once it is drawn.
	If NoteRef.Is3DLoaded()
		NoteRef.SetMotionType(NoteRef.Motion_Keyframed, False)
	EndIf
	NoteRef.SetAngle(0.0, 0.0, ShrineAngleZ)
	NoteRef.SetPosition(NotePosX, NotePosY, NotePosZ)
	PilgrimsNoteAlias.ForceRefTo(NoteRef)
	Log("pilgrim's note placed at " + NoteRef.GetPositionX() + ", " + NoteRef.GetPositionY() + ", " + NoteRef.GetPositionZ() + " on the wayshrine (a quest object, so auto-looters leave it)")
EndFunction

; 0.0.15: called by the slate when it changes container, and by PlaceNote. Once the note is in someone's pocket it is an
; ordinary slate again: the alias lets go, so it can be dropped, stored or sold.
Function NotePickedUp(ObjectReference akContainer)
	PilgrimsNoteAlias.Clear()
	If !NoteTaken
		NoteTaken = True
		Log("pilgrim's note taken by " + akContainer)
	EndIf
EndFunction

; At the collapse the wayshrine goes with the door, and so does the note if it still lies there.
Function RemoveNote()
	PilgrimsNoteAlias.Clear()
	If NoteRef && NoteRef.GetContainer()
		NoteTaken = True
	ElseIf NoteRef
		NoteRef.Disable()
		NoteRef.Delete()
		Log("pilgrim's note removed")
	EndIf
	NoteRef = None
	If ShrineRef
		ShrineRef.Disable()
		ShrineRef.Delete()
		Log("wayshrine removed")
		ShrineRef = None
	EndIf
EndFunction

Function PlaceDoor()
	If HiddenDoorRef || PlacingDoor || HasCollapsed || PassageClosed() || !DoorAnchor
		Return
	EndIf
	PlacingDoor = True
	ObjectReference doorRef = DoorAnchor.PlaceAtMe(BejVSC_HiddenDoor, 1, True)
	If !doorRef
		PlacingDoor = False
		Log("could not place the hidden door yet (anchor " + DoorAnchor + " not ready); will retry")
		Return
	EndIf
	doorRef.SetAngle(0.0, 0.0, DoorAngleZ)
	doorRef.SetPosition(DoorPosX, DoorPosY, DoorPosZ)
	HiddenDoorRef = doorRef
	PlacingDoor = False
	Log("hidden door " + doorRef + " placed at " + doorRef.GetPositionX() + ", " + doorRef.GetPositionY() + ", " + doorRef.GetPositionZ() + ", angle " + doorRef.GetAngleZ())
	CheckDoorSpot(doorRef, "placed")
	If BejVSC_PassageQuest.IsRunning()
		HiddenDoorAlias.ForceRefTo(doorRef)
	EndIf
	PlaceNote()
EndFunction

; 0.0.18 (user, 2026-12-07: in 0.0.17 the door stood far from its spot): the hidden door must stand at DoorPos. Called
; after placing it and from the door's OnLoad; if it is more than 1 m off (or turned), it is put back and both spots logged.
Function CheckDoorSpot(ObjectReference akDoor, String asWhen)
	If !akDoor || akDoor != HiddenDoorRef
		Return
	EndIf
	Float dx = akDoor.GetPositionX() - DoorPosX
	Float dy = akDoor.GetPositionY() - DoorPosY
	Float dz = akDoor.GetPositionZ() - DoorPosZ
	Float off = Math.Sqrt(dx * dx + dy * dy + dz * dz)
	Float turn = Math.Abs(akDoor.GetAngleZ() - DoorAngleZ)
	If off <= 1.0 && (turn <= 1.0 || turn >= 359.0)
		Log("hidden door in place (" + asWhen + "): " + off + " m from its spot")
		Return
	EndIf
	Log("hidden door off its spot (" + asWhen + "): at " + akDoor.GetPositionX() + ", " + akDoor.GetPositionY() + ", " + akDoor.GetPositionZ() + ", angle " + akDoor.GetAngleZ() + ", " + off + " m away; moving it back")
	akDoor.SetAngle(0.0, 0.0, DoorAngleZ)
	akDoor.SetPosition(DoorPosX, DoorPosY, DoorPosZ)
	Log("hidden door now at " + akDoor.GetPositionX() + ", " + akDoor.GetPositionY() + ", " + akDoor.GetPositionZ() + ", angle " + akDoor.GetAngleZ())
EndFunction

; 0.0.19 (user, 2026-12-07: "if I start fighting the pod soldiers, that should make the nearby NPCs enemies"): the
; Friendly residents within PodAlarmRadius of an opened soldier pod turn on the player until they unload, which happens
; when the player leaves the level. A Citadel reset puts them back too (they are not persistent).
Function PodAlarm(ObjectReference akPod)
	Actor player = Game.GetPlayer()
	ObjectReference[] near = BejVSC_FriendlyEnableRef.GetRefsLinkedToMe(BejVSC_LinkResident)
	If !AlarmedActors
		AlarmedActors = new Actor[0]
		AlarmedAggression = new Float[0]
		AlarmedFriend = new Bool[0]
	EndIf
	Int nf = 0
	If FriendFactions
		nf = FriendFactions.Length
	EndIf
	Int turned = 0
	Int i = 0
	While i < near.Length
		Actor a = near[i] as Actor
		If a && !a.IsDead() && !a.IsDisabled() && a.GetDistance(akPod) <= PodAlarmRadius && AlarmedActors.Find(a) < 0
			; 0.0.21: calls on the actor let other events run (four OnUnloads at once broke the lists in the 0.0.20
			; test), so the values are read first and the three lists change together, with no call in between.
			Float oldAggression = a.GetValue(Aggression)
			Bool[] had = new Bool[0]
			Int f = 0
			While f < nf
				had.Add(a.IsInFaction(FriendFactions[f]))
				f += 1
			EndWhile
			AlarmedActors.Add(a)
			AlarmedAggression.Add(oldAggression)
			f = 0
			While f < nf
				AlarmedFriend.Add(had[f])
				f += 1
			EndWhile
			f = 0
			While f < nf
				If had[f]
					a.RemoveFromFaction(FriendFactions[f])
				EndIf
				f += 1
			EndWhile
			a.AddToFaction(BejVSC_PodAlarmFaction)
			a.SetValue(Aggression, 1.0)
			a.StartCombat(player)
			RegisterForRemoteEvent(a, "OnUnload")
			Log("pod alarm: " + a + " turns hostile, " + a.GetDistance(akPod) + " m from the pod")
			turned += 1
		EndIf
		i += 1
	EndWhile
	Log("pod alarm: " + turned + " resident(s) within " + PodAlarmRadius + " m of " + akPod + " turned hostile (" + near.Length + " Friendly resident(s) loaded)")
EndFunction

Event ObjectReference.OnUnload(ObjectReference akSender)
	PodAlarmOver(akSender as Actor)
EndEvent

Function PodAlarmOver(Actor akActor)
	If !akActor || !AlarmedActors
		Return
	EndIf
	; 0.0.21: the entry leaves the three lists before any call on the actor, which lets the other residents'
	; OnUnloads run (in the 0.0.20 test four came at once, and the old order read and removed stale indexes).
	Int k = AlarmedActors.Find(akActor)
	If k < 0
		Return
	EndIf
	Int nf = 0
	If FriendFactions
		nf = FriendFactions.Length
	EndIf
	Float oldAggression = AlarmedAggression[k]
	Bool[] had = new Bool[0]
	Int f = 0
	While f < nf
		had.Add(AlarmedFriend[k * nf + f])
		f += 1
	EndWhile
	AlarmedActors.Remove(k)
	AlarmedAggression.Remove(k)
	If nf > 0
		AlarmedFriend.Remove(k * nf, nf)
	EndIf
	UnregisterForRemoteEvent(akActor, "OnUnload")
	akActor.RemoveFromFaction(BejVSC_PodAlarmFaction)
	f = 0
	While f < nf
		If had[f]
			akActor.AddToFaction(FriendFactions[f])
		EndIf
		f += 1
	EndWhile
	akActor.SetValue(Aggression, oldAggression)
	akActor.StopCombat()
	akActor.StopCombatAlarm()
	Log("pod alarm over: " + akActor + " calm again")
EndFunction

Function Close(String asWhy)
	HasCollapsed = True
	Log("the Citadel is gone; passage collapses (" + asWhy + ", fall stage " + FallStage() + ", The Gateway Endures off)")
	If BejVSC_PassageQuest.IsRunning() && !BejVSC_PassageQuest.IsCompleted()
		If BejVSC_PassageQuest.GetStageDone(StageExplore)
			BejVSC_PassageQuest.SetObjectiveCompleted(StageExplore, True)
			If GatewayActive
				BejVSC_PassageQuest.SetStage(StageGatewayDone)
			Else
				BejVSC_PassageQuest.SetStage(StageDone)
			EndIf
		Else
			; The player read the note but never went in: the log says the passage collapsed, not that they visited.
			BejVSC_PassageQuest.SetObjectiveFailed(StageFind, True)
			BejVSC_PassageQuest.SetStage(StageCollapsed)
		EndIf
	EndIf
	RescueIfInside(asWhy)      ; uses the door's spot, so before the door goes
	RemoveDoor()
	; Turning the gateway on again later reopens the passage, restarts the quest and shows the pop-up once more.
	GatewayActive = False
	GatewayPopupShown = False
EndFunction

; ---- the gateway (0.0.6) ---------------------------------------------------------------------------
; The Citadel is gone, but The Gateway Endures was turned on after the passage collapsed.
Function Reopen(String asWhy)
	HasCollapsed = False
	Log("passage reopens through the gateway (" + asWhy + ")")
	If Opened
		PlaceDoor()
	EndIf
EndFunction

; The Citadel is gone and the gateway keeps the passage open. If The Hidden Passage already ended (the collapse, or a
; visit before the fall), it starts again, so its marker leads to the door. A quest that never started is left to the
; note, as before.
Function StartGateway(String asWhy)
	GatewayActive = True
	Log("gateway kept open after the Citadel fell (stage " + FallStage() + ", " + asWhy + ")")
	If BejVSC_PassageQuest.IsCompleted()
		RestartPassageQuest()
	EndIf
EndFunction

Function RestartPassageQuest()
	; Reset clears the stage list (CK docs); a quest still running after its CompleteQuest stage restarts, a stopped
	; one stays stopped, so Start it if needed.
	BejVSC_PassageQuest.Reset()
	Int tries = 0
	While !BejVSC_PassageQuest.IsRunning() && tries < 20
		If tries == 0
			BejVSC_PassageQuest.Start()
		EndIf
		Utility.Wait(StageWait)
		tries += 1
	EndWhile
	If !BejVSC_PassageQuest.IsRunning()
		Log("The Hidden Passage did not restart after Reset (completed " + BejVSC_PassageQuest.IsCompleted() + ")")
		Return
	EndIf
	BejVSC_PassageQuest.SetStage(StageFind)
	If HiddenDoorRef
		HiddenDoorAlias.ForceRefTo(HiddenDoorRef)
	EndIf
	BejVSC_PassageQuest.SetObjectiveDisplayed(StageFind, True)
	Log("The Hidden Passage restarted for the gateway (completed " + BejVSC_PassageQuest.IsCompleted() + ", door alias " + HiddenDoorAlias.GetReference() + ")")
EndFunction

; The pop-up shows the first time the player comes near the door after the fall: a distance event on the current door,
; or at once if they are already that close. Using the door first shows it too (EnterCitadel).
Function ArmGatewayPopup()
	If GatewayPopupShown || GatewayArmed || !HiddenDoorRef
		Return
	EndIf
	Actor player = Game.GetPlayer()
	If HiddenDoorRef.Is3DLoaded() && player.GetDistance(HiddenDoorRef) < GatewayPopupRadius
		ShowGatewayPopup("already near the door")
		Return
	EndIf
	GatewayArmed = True
	RegisterForDistanceLessThanEvent(player, HiddenDoorRef, GatewayPopupRadius)
	Log("gateway pop-up armed for door " + HiddenDoorRef)
EndFunction

Event OnDistanceLessThan(ObjectReference akObj1, ObjectReference akObj2, Float afDistance, Int aiEventID)
	GatewayArmed = False
	If !GatewayActive || PassageClosed() || !HiddenDoorRef
		Return
	EndIf
	; afDistance is 0 in the game's event (0.0.6 test), so the log names the registered radius instead.
	ShowGatewayPopup("came within " + GatewayPopupRadius + " m of the door")
EndEvent

Function ShowGatewayPopup(String asWhy)
	If GatewayPopupShown
		Return
	EndIf
	GatewayPopupShown = True
	Log("gateway pop-up shown (" + asWhy + ")")
	If BejVSC_PassageQuest.IsRunning() && !BejVSC_PassageQuest.GetStageDone(StageGatewayFound)
		BejVSC_PassageQuest.SetStage(StageGatewayFound)
	EndIf
	Say(BejVSC_Msg_Gateway)
EndFunction

; After the collapse the hidden door crumbles: it is disabled and deleted.
Function RemoveDoor()
	ObjectReference doorRef = HiddenDoorRef
	If !doorRef
		Return
	EndIf
	HiddenDoorRef = None
	If GatewayArmed
		UnregisterForDistanceEvents(Game.GetPlayer(), doorRef)
		GatewayArmed = False
	EndIf
	If BejVSC_PassageQuest.IsRunning()
		HiddenDoorAlias.Clear()
	EndIf
	doorRef.Disable()
	doorRef.Delete()
	Log("hidden door " + doorRef + " removed")
	RemoveNote()
EndFunction

Bool Function PlayerInside()
	Return Game.GetPlayer().IsInLocation(BejVSC_CitadelLocation)
EndFunction

Function RescueIfInside(String asWhy)
	If PlayerInside()
		Log("player was inside the copy after the passage closed; moving them out (" + asWhy + ")")
		ReturnToDazra()
	EndIf
	UpdateExitActivity(asWhy)
EndFunction

; ---- the way out (0.0.8): "Exit the Scaled Citadel" runs while the player is in any level of the copy -------------
Function UpdateExitActivity(String asWhy)
	Bool inside = PlayerInside()
	If inside && !BejVSC_ExitQuest.IsRunning()
		BejVSC_ExitQuest.Start()
		BejVSC_ExitQuest.SetStage(StageFind)
		BejVSC_ExitQuest.SetObjectiveDisplayed(StageFind, True)
		Log("exit activity started (" + asWhy + ")")
	ElseIf !inside && BejVSC_ExitQuest.IsRunning()
		BejVSC_ExitQuest.SetObjectiveCompleted(StageFind, True)
		BejVSC_ExitQuest.Stop()
		Log("exit activity stopped (" + asWhy + ")")
	EndIf
	If inside
		SeenInside = True
		UpdateExitWay()
	ElseIf SeenInside
		; 0.6.0 (audit finding 4): out of the copy some other way than the door named Dazra (fast travel): the visit ends
		; as it does by the door.
		SeenInside = False
		FinishVisit(asWhy)
	EndIf
	UpdatePlaceActivities(inside, asWhy)
	UpdateReturnActivity(inside, asWhy)
EndFunction

; 0.6.0: The Hidden Passage ends once the player has explored and is back out, by the door or by fast travel.
Function FinishVisit(String asWhy)
	If BejVSC_PassageQuest.IsRunning() && BejVSC_PassageQuest.GetStageDone(StageExplore) && !BejVSC_PassageQuest.IsCompleted()
		BejVSC_PassageQuest.SetObjectiveCompleted(StageExplore, True)
		If GatewayActive
			BejVSC_PassageQuest.SetStage(StageGatewayDone)
		Else
			BejVSC_PassageQuest.SetStage(StageDone)
		EndIf
		Log("The Hidden Passage completed (" + asWhy + ")")
	EndIf
EndFunction

; ---- the way back (0.6.0, user 2026-12-08: after the first visit nothing marked the hatch) ---------------------------
; "Return to the Scaled Citadel" runs while the player is outside the copy, the passage is open, the hatch stands and
; The Hidden Passage is done (its own marker is gone). It stops when any of these ends and starts again when they hold.
Function UpdateReturnActivity(Bool abInside, String asWhy)
	String whyNot = ""
	If abInside
		whyNot = "inside the copy"
	ElseIf PassageClosed()
		whyNot = "the passage is closed"
	ElseIf !HiddenDoorRef
		whyNot = "no hidden door"
	ElseIf !BejVSC_PassageQuest.IsCompleted()
		whyNot = "The Hidden Passage is not done"
	EndIf
	If whyNot == ""
		If !BejVSC_ReturnQuest.IsRunning()
			BejVSC_ReturnQuest.Start()
			ReturnWayAlias.ForceRefTo(HiddenDoorRef)
			BejVSC_ReturnQuest.SetStage(StageFind)
			BejVSC_ReturnQuest.SetObjectiveDisplayed(StageFind, True)
			Log("return activity started (" + asWhy + ", door " + HiddenDoorRef + ")")
		ElseIf ReturnWayAlias.GetReference() != HiddenDoorRef
			ReturnWayAlias.ForceRefTo(HiddenDoorRef)
			Log("return activity now points at door " + HiddenDoorRef + " (" + asWhy + ")")
		EndIf
	ElseIf BejVSC_ReturnQuest.IsRunning()
		BejVSC_ReturnQuest.Stop()
		Log("return activity stopped (" + whyNot + ", " + asWhy + ")")
	EndIf
EndFunction

; ---- the places (0.0.24, user 2026-12-07: "trouble finding my way back to the other locations") ----------------------
; Ten "Visit <place>" activities run while the player is inside. On a place's own level its marker points at the place;
; on any other level it points at that level's Citadel Lift. Reaching a place says so once per visit, and the activity
; stays in the list so the player can find the way back; untracking it is the player's choice.
Function UpdatePlaceActivities(Bool abInside, String asWhy)
	Int i = 0
	If abInside
		If PlacesStarting
			Return      ; another call is starting them; it points the markers when it's done
		EndIf
		PlacesStarting = True
		Int started = 0
		While i < BejVSC_PlaceQuests.Length
			Quest q = BejVSC_PlaceQuests[i]
			If !q.IsRunning()
				q.Start()
				q.SetStage(StageFind)
				q.SetObjectiveDisplayed(StageFind, True)
				started += 1
			EndIf
			i += 1
		EndWhile
		If started > 0 || PlaceReached == None || PlaceReached.Length != BejVSC_PlaceQuests.Length
			PlaceReached = new Bool[BejVSC_PlaceQuests.Length]
		EndIf
		If started > 0
			Log("place activities started (" + started + " of " + BejVSC_PlaceQuests.Length + ", " + asWhy + ")")
		EndIf
		PlacesStarting = False
		UpdatePlaceWays()
		StartTimer(2.0, TimerPlaces)
	Else
		Int stopped = 0
		While i < BejVSC_PlaceQuests.Length
			If BejVSC_PlaceQuests[i].IsRunning()
				BejVSC_PlaceQuests[i].Stop()
				stopped += 1
			EndIf
			i += 1
		EndWhile
		CancelTimer(TimerPlaces)
		If stopped > 0
			Log("place activities stopped (" + stopped + ", " + asWhy + ")")
		EndIf
	EndIf
EndFunction

Function UpdatePlaceWays()
	Int here = CurrentLevel()
	If here < 0
		Return
	EndIf
	Int moved = 0
	Int i = 0
	While i < BejVSC_PlaceQuests.Length
		ObjectReference target = BejVSC_LevelLifts[here]
		If PlaceLevels[i] == here
			target = BejVSC_PlaceMarkers[i]
		EndIf
		ReferenceAlias way = BejVSC_PlaceQuests[i].GetAlias(0) as ReferenceAlias
		If way == None
			Log("ERROR: place " + PlaceNames[i] + " has no Way alias")
		ElseIf way.GetReference() != target
			way.ForceRefTo(target)
			moved += 1
		EndIf
		i += 1
	EndWhile
	If moved > 0
		Log("place markers -> level " + (here + 1) + " (" + moved + " moved; places here point at themselves, the rest at " + BejVSC_LevelLifts[here] + ")")
	EndIf
EndFunction

Function CheckPlacesReached()
	If !PlayerInside() || !BejVSC_PlaceQuests[0].IsRunning()
		Return
	EndIf
	Int here = CurrentLevel()
	ObjectReference player = Game.GetPlayer()
	Int i = 0
	While i < BejVSC_PlaceQuests.Length
		If PlaceLevels[i] == here && !PlaceReached[i] && player.GetDistance(BejVSC_PlaceMarkers[i]) <= PlaceReachRadius
			PlaceReached[i] = True
			Log("reached " + PlaceNames[i] + " (level " + (here + 1) + ")")
			Say(BejVSC_PlaceMessages[i])
		EndIf
		i += 1
	EndWhile
	StartTimer(2.0, TimerPlaces)
EndFunction

; 0.0.11 (user, 2026-12-07): on the Main Level the exit marker points at the exit door; on any other level it points at
; that level's own Citadel Lift, whose menu names the exit, instead of whatever elevator the game routes through.
Function UpdateExitWay()
	Int here = CurrentLevel()
	If here < 0
		Return
	EndIf
	ObjectReference target = BejVSC_WayOutRefs[here]
	If ExitWayAlias.GetReference() != target
		ExitWayAlias.ForceRefTo(target)
		Log("exit marker -> level " + (here + 1) + " (" + target + ")")
	EndIf
EndFunction

; The level the player is on (0 = Main Level ... 4 = Pinnacle Park), or -1 outside the copy.
Int Function CurrentLevel()
	ObjectReference player = Game.GetPlayer()
	Int i = 0
	While i < BejVSC_LevelLocations.Length
		If player.IsInLocation(BejVSC_LevelLocations[i])
			Return i
		EndIf
		i += 1
	EndWhile
	Return -1
EndFunction

; ---- called by the slate and the two doors --------------------------------------------------------
Function SlateRead()
	Log("slate read")
	NoteTaken = True    ; 0.0.12: read where it lies or in the inventory; a reopened passage won't lay it again
	PilgrimsNoteAlias.Clear()
	If PassageClosed()
		Say(BejVSC_Msg_NoteCollapsed)
		Return
	EndIf
	StartPassageQuest()
EndFunction

Function StartPassageQuest()
	If BejVSC_PassageQuest.IsRunning() || BejVSC_PassageQuest.IsCompleted()
		Return
	EndIf
	BejVSC_PassageQuest.Start()
	BejVSC_PassageQuest.SetStage(StageFind)
	If HiddenDoorRef
		HiddenDoorAlias.ForceRefTo(HiddenDoorRef)
	EndIf
	BejVSC_PassageQuest.SetObjectiveDisplayed(StageFind, True)
	Log("passage quest started, door alias " + HiddenDoorAlias.GetReference())
EndFunction

Function EnterCitadel()
	If PassageClosed()
		If !HasCollapsed
			Close("door used after the Citadel was destroyed")
		EndIf
		Say(BejVSC_Msg_PassageCollapsed)
		Return
	EndIf
	If CitadelGone()
		If !GatewayActive
			StartGateway("door used")
		EndIf
		ShowGatewayPopup("door used before the pop-up")      ; does nothing if it was already shown
		Log("player enters the copy through the gateway (fall stage " + FallStage() + ")")
	Else
		Log("player enters the copy")
	EndIf
	If BejVSC_PassageQuest.IsRunning() && !BejVSC_PassageQuest.GetStageDone(StageExplore)
		BejVSC_PassageQuest.SetObjectiveCompleted(StageFind, True)
		BejVSC_PassageQuest.SetStage(StageExplore)
		BejVSC_PassageQuest.SetObjectiveDisplayed(StageExplore, True)
	EndIf
	Game.GetPlayer().MoveTo(BejVSC_EntryMarkerRef)
	UpdateExitActivity("entered")
EndFunction

; ---- the Citadel Lift (0.0.10; 0.0.11 one menu per level) ------------------------------------------------------
; Every level has its own lift (the Grand Foyer has twelve), and each ride ends right in front of the destination's
; lift, so the lift behind you takes you back. The menu of the level you're on lists the other levels, then Stay here.
Function RideLift()
	Int here = CurrentLevel()
	If here < 0
		Log("lift: used outside the copy's levels")
		Return
	EndIf
	Int choice = BejVSC_LiftMenus[here].Show()
	Int dest = -1
	If choice >= 0 && choice < 5
		dest = LiftDestinations[here * 5 + choice]
	EndIf
	If dest < 0
		Log("lift: level " + (here + 1) + ", stayed (button " + choice + ")")
		Return
	EndIf
	ObjectReference target = BejVSC_LiftArrivals[dest]
	Log("lift: level " + (here + 1) + " -> " + (dest + 1) + " at " + target)
	Actor player = Game.GetPlayer()
	player.MoveTo(target)
	; 0.0.29: no position corrections (0.0.27 and 0.0.28 tried them for the Pinnacle Park elevator, now a Vortex device).
	; Once the level has loaded, log how far from the arrival the player stands, for the test.
	Int tries = 0
	While tries < 40 && !(player.GetParentCell() == target.GetParentCell() && target.Is3DLoaded())
		Utility.Wait(0.25)
		tries += 1
	EndWhile
	Utility.Wait(2.0)
	Log("lift: arrived on level " + (dest + 1) + ", " + player.GetDistance(target) + " m from the arrival")
EndFunction

; 0.0.11: a Sealed Door (one of the game's dead doors) says so instead of opening.
Function SealedDoor(ObjectReference akDoor)
	Log("sealed door " + akDoor + " used")
	Say(BejVSC_Msg_Sealed)
EndFunction

Function LeaveCitadel()
	Log("player leaves the copy")
	SeenInside = False
	FinishVisit("left by the door")
	ReturnToDazra()
	UpdateExitActivity("left")
EndFunction

Function ReturnToDazra()
	Actor player = Game.GetPlayer()
	ObjectReference target = HiddenDoorRef
	Float a
	Float face
	If target
		; The door's front is its local -X (as on the Citadel's own front door 00D6C8): step out that way, and face
		; away from the door, toward the landing pad.
		a = target.GetAngleZ()
		player.MoveTo(target, -ReturnDistance * Math.Cos(a), ReturnDistance * Math.Sin(a), 0.0, False)
		face = a - 90.0
	Else
		; No door (the passage collapsed): the marker outside the gate, in front of it along its own facing.
		target = DoorAnchor
		a = target.GetAngleZ()
		player.MoveTo(target, ReturnDistance * Math.Sin(a), ReturnDistance * Math.Cos(a), 0.0, False)
		face = a
	EndIf
	If face < 0.0
		face += 360.0
	EndIf
	player.SetAngle(0.0, 0.0, face)
	Log("player returned to Dazra at " + target)
EndFunction

; ---- messages and logging ------------------------------------------------------------------------
; On-screen text the player must see: a Message record, which shows on every platform. Logged too.
Function Say(Message akMsg)
	Log("shown " + akMsg)
	akMsg.Show()
EndFunction

Function Log(String asText)
	Debug.Trace("VSC: " + asText)
	If BejVSC_Option_Debug.GetValue() != 0.0
		Debug.Notification("VSC: " + asText)
	EndIf
EndFunction
