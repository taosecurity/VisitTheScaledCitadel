ScriptName VSC:SoldierPodScript Extends ObjectReference
{Visit the Scaled Citadel 0.0.18: a Vortex pod in the Reactor Level's pod hall with a Va'ruun soldier inside. Opening it wakes a hostile Vortex Phantom, once.}

VSC:ControllerScript Property BejVSC_Quest Auto Const Mandatory
Keyword Property BejVSC_LinkPodFigure Auto Const Mandatory
{Links the pod to the soldier figure inside it.}
Keyword Property BejVSC_LinkPodPhantom Auto Const Mandatory
{Links the pod to its Phantom, placed by the build in front of the pod and disabled until the pod opens.}
WwiseEvent Property OpenSound Auto Const Mandatory

Bool Opened = False

Event OnActivate(ObjectReference akActionRef)
	Actor player = Game.GetPlayer()
	If akActionRef != player || Opened
		Return
	EndIf
	Opened = True
	BlockActivation(True, True)
	ObjectReference figure = GetLinkedRef(BejVSC_LinkPodFigure)
	Actor phantom = GetLinkedRef(BejVSC_LinkPodPhantom) as Actor
	OpenSound.Play(Self)
	; The game's own pod animation (SFBGS001LC06PodRoomPodScript plays it before the soldier vanishes).
	PlayAnimation("SequenceB03")
	Utility.Wait(0.5)
	If figure
		figure.DisableNoWait()
	EndIf
	If phantom
		phantom.Enable()
		phantom.StartCombat(player)
	EndIf
	BejVSC_Quest.Log("soldier pod " + Self + " opened: figure " + figure + " gone, Phantom " + phantom + " woken")
	; 0.0.19: the Friendly residents nearby join the fight until the player leaves the level.
	BejVSC_Quest.PodAlarm(Self)
EndEvent
