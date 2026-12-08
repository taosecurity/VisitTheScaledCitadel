ScriptName VSC:SlateScript Extends ObjectReference
{Visit the Scaled Citadel: on the pilgrim's slate. Reading it starts "The Hidden Passage".}

VSC:ControllerScript Property BejVSC_Quest Auto Const Mandatory

Event OnRead()
	BejVSC_Quest.SlateRead()
EndEvent

; 0.0.15: once picked up (by the player, or by anyone), the controller lets the note go from its quest-object alias.
Event OnContainerChanged(ObjectReference akNewContainer, ObjectReference akOldContainer)
	If akNewContainer
		BejVSC_Quest.NotePickedUp(akNewContainer)
	EndIf
EndEvent

; 0.0.15: lying on the wayshrine, the note keeps still once it is drawn (the controller may place it before then).
Event OnLoad()
	If !GetContainer()
		SetMotionType(Motion_Keyframed, False)
	EndIf
EndEvent
