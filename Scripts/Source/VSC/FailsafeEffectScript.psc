ScriptName VSC:FailsafeEffectScript Extends ActiveMagicEffect
{Visit the Scaled Citadel: the Pilgrim's Token (Aid). Used on Va'ruun'kai, it starts "The Promised, Broken"
(completing or bypassing "What Remains"). The item comes back unless that worked.}

VSC:ControllerScript Property BejVSC_Quest Auto Const Mandatory
Potion Property BejVSC_Failsafe Auto Const Mandatory

Event OnEffectStart(ObjectReference akTarget, Actor akCaster, MagicEffect akBaseEffect, Float afMagnitude, Float afDuration)
	If akTarget != Game.GetPlayer()
		Return
	EndIf
	If !BejVSC_Quest.UseFailsafe()
		Game.GetPlayer().AddItem(BejVSC_Failsafe, 1, True)
	EndIf
EndEvent
