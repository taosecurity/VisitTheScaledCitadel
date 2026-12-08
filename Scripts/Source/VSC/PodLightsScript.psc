ScriptName VSC:PodLightsScript Extends ObjectReference
{Visit the Scaled Citadel 0.0.18 (0.0.20: the lever's light): the Pod Room Lights lever on the Reactor Level. Pulled, it lights the pod room and then the Vortex pod hall's three parts, in the game's own order, timing and sounds; pulled again, it puts them out.}

VSC:ControllerScript Property BejVSC_Quest Auto Const Mandatory
ObjectReference[] Property LightMarkers Auto Const Mandatory
{The four enable markers, in order: the pod room, then the hall's near, middle and far parts. Each one shows its lit set and hides its dark set.}
WwiseEvent[] Property LightSounds Auto Const Mandatory
{The game's sound for each marker, in the same order.}

Bool Busy = False

; 0.0.20 (log 2026-12-07 16:08-16:52): the lever's light graph starts dark and refuses to switch to the state it is
; already in, so OnLoad lights it only when the lights are on, and a pull switches it to the state the pull asked for
; (reading IsEnabled right after DisableNoWait still said "on", so the light stayed lit after an off pull).
Event OnLoad()
	If LightsOn()
		ShowState(True)
	EndIf
EndEvent

Bool Function LightsOn()
	Return LightMarkers[0].IsEnabled()
EndFunction

; The lever's own light: on when the lights are on.
Function ShowState(Bool abOn)
	If abOn
		PlayAnimation("TurnOnFull")
	Else
		PlayAnimation("TurnOffFull")
	EndIf
EndFunction

Event OnActivate(ObjectReference akActionRef)
	If akActionRef != Game.GetPlayer() || Busy
		Return
	EndIf
	Busy = True
	Int i = 0
	Bool wantOn = !LightsOn()
	If !wantOn
		BejVSC_Quest.Log("Pod Room Lights: off")
		i = LightMarkers.Length - 1
		While i >= 0
			LightMarkers[i].DisableNoWait()
			i -= 1
		EndWhile
	Else
		BejVSC_Quest.Log("Pod Room Lights: on")
		; As the game does it: the pod room, then 2 seconds, then each part of the hall 0.75 seconds apart.
		While i < LightMarkers.Length
			If i < LightSounds.Length && LightSounds[i]
				LightSounds[i].Play(Self)
			EndIf
			LightMarkers[i].EnableNoWait()
			If i == 0
				Utility.Wait(2.0)
			ElseIf i < LightMarkers.Length - 1
				Utility.Wait(0.75)
			EndIf
			i += 1
		EndWhile
	EndIf
	ShowState(wantOn)
	BejVSC_Quest.Log("Pod Room Lights: done, lights on " + wantOn)
	Busy = False
EndEvent
