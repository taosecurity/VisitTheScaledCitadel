ScriptName VSC:PassageDoorScript Extends ObjectReference
{Visit the Scaled Citadel: on the hidden door in Dazra, on the exit door in the copy (IsExit) and on the Citadel Lift doors (IsLift).}

VSC:ControllerScript Property BejVSC_Quest Auto Const Mandatory
Bool Property IsExit = False Auto Const
Bool Property IsLift = False Auto Const
{0.0.10: on the Citadel Lift doors (0.0.11: and consoles); shows the lift menu.}
Bool Property IsSealed = False Auto Const
{0.0.11: on the Sealed Doors; says the door is sealed.}

; 0.0.18: the hidden door checks it stands where the build put it whenever it loads.
Event OnLoad()
	If !IsExit && !IsLift && !IsSealed
		BejVSC_Quest.CheckDoorSpot(Self, "loaded")
	EndIf
EndEvent

Event OnActivate(ObjectReference akActionRef)
	If akActionRef != Game.GetPlayer()
		Return
	EndIf
	If IsSealed
		BejVSC_Quest.SealedDoor(Self)
	ElseIf IsLift
		BejVSC_Quest.RideLift()
	ElseIf IsExit
		BejVSC_Quest.LeaveCitadel()
	Else
		BejVSC_Quest.EnterCitadel()
	EndIf
EndEvent
