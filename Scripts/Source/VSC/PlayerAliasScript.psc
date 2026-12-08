ScriptName VSC:PlayerAliasScript Extends ReferenceAlias
{Visit the Scaled Citadel: passes the player's load and location events to VSC:ControllerScript.}

Event OnPlayerLoadGame()
	(GetOwningQuest() as VSC:ControllerScript).OnGameLoaded()
EndEvent

Event OnLocationChange(Location akOldLoc, Location akNewLoc)
	(GetOwningQuest() as VSC:ControllerScript).OnPlayerLocationChange(akOldLoc, akNewLoc)
EndEvent
