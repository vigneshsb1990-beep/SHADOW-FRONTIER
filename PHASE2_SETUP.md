# SHADOW FRONTIER - Phase 2

## Main Menu Scene
Scene name: MainMenu

Create buttons:
- Offline Play -> MainMenuController.PlayOffline()
- Online Play -> MainMenuController.PlayOnline()
- Quit -> MainMenuController.QuitGame()

## World Selection Scene
Scene name: WorldSelect

Create buttons:
- Fantasy -> WorldSelection.LoadFantasy()
- Military -> WorldSelection.LoadMilitary()
- Survival -> WorldSelection.LoadSurvival()
- City -> WorldSelection.LoadCity()
- Back -> WorldSelectNavigation.BackToMainMenu()

## Required world scenes
- FantasyWorld
- MilitaryWorld
- SurvivalWorld
- CityWorld

## Unity setup
Add all six scenes to File > Build Profiles > Scene List.
Attach the corresponding scripts to GameObjects.
Connect each UI Button's OnClick event to the listed public method.

Online multiplayer is not implemented in Phase 2.
