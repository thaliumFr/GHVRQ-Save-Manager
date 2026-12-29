# GHVRS Save Manager

GHVRS Save Manager is a tool that allows you to manage your save files for the game Green Hell VR on Quest and PCVR Extended Edition (so called "Standalone-Based"). It provides an easier to use interface to edit your save files.
Backing up save files will probably come later.

> [!CAUTION]
> This app allows you to edit your save files, but it is not responsible for any issues that may arise from using it, it is made to be extremely permissive and doesn't check for errors. Use at your own risk.

## Features

### Edit your saves settings

Manage and edit your save file settings after they've been created, finally allowing you to change your settings after the fact, both world and player settings can be changed.

| Player Status  | World |
| ------------- | ------------- |
| ![Player Status](https://github.com/thaliumFr/GHVRQ-Save-Manager/blob/master/GithubReadmeRessources/PlayerStatusPage.png?raw=true)  | ![World](https://github.com/thaliumFr/GHVRQ-Save-Manager/blob/master/GithubReadmeRessources/WorldPage.png?raw=true)  |

### Manage Items

| Manage Items  | Create new Items |
| ------------- | ------------- |
| ![Items](https://github.com/thaliumFr/GHVRQ-Save-Manager/blob/master/GithubReadmeRessources/ItemsPage.png?raw=true) | ![Items](https://github.com/thaliumFr/GHVRQ-Save-Manager/blob/master/GithubReadmeRessources/ItemsCreationPage.png?raw=true)  |

## Progress
Feature progess (at least towards a usable pre-release version)

- [x] Loading Save Files
- [x] Push changes back to the headset
- [x] Embedding ADB
- [x] Linking UI elements to the XML file -> UPS and UIFS
- [x] Adding tabs for each section of the save file
- [x] Items listing
- [x] Items Filtering
- [x] Items Editing
- [x] Items Creation
- [x] Items Deletion
- [x] Items Components Listing
- [x] Items Components Editing
- [ ] Items Components Creation
- [x] Items Components Deletion
- [x] Basic components (Consumable, Drinkable, Damagable)
- [x] Mixture Liquids Modification
- [x] Inventory Components (Backpack, Holster) -> merged into inventory management system
- [ ] Fauna/Flora Components (Plants, Animal Pens)
- [ ] Construction Ghosts Components
- [ ] Injuries Edition
- [ ] Injuries Deletion
- [ ] Injuries Creation
- [ ] Adding "are you sure?" popups for destructive actions
- [ ] Popups for errors and warnings
- [x] Popup for Items Creation
- [ ] Adding tooltips
- [ ] Making one popup selection system for all popups
- [ ] *Map viewer (Optional)*
- [ ] A LOT OF BUG FIXING

### PCVR Extended Edition Support
- [ ] PCVR Save files selection
- [ ] PCVR - Quest Save file Sync


## Development Dictionary
### UPS - Universal Path System
Reffers to the system that makes correspond a path to a location in the XML file, and vice versa.
ex: `playerStatus.STATS.health`

### UIFS - Universal Input Field System
Reffers to the system that makes any UI field (text box, checkbox, etc.) work with the XML file reader.

## Credits
- Base game and items/liquids enum - GHVR Quest Edition/Incuvo (please don't sue me xD)
- ObservableCollectionRange - Malcolm Smith