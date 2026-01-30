# Inspector Checklist - Interaction System

Bu checklist, sahne kurulumu sırasında Inspector’da doğru değerlerin girildiğini hızlıca kontrol etmek içindir.

---

## Player

### Inventory
- [x] Starting Keys list boş veya test için dolduruldu

### InteractionDetector
- [x] Player Camera: Player Camera referansı
- [x] Interaction Range: 2.5
- [x] Detection Range: 4
- [x] Interactable Mask: Interactable layer
- [x] Interact Key: E
- [x] Inventory: Player Inventory referansı
- [x] Prompt UI: InteractionPromptUI referansı

---

## UI

### InteractionPromptUI
- [x] Root: InteractionPromptRoot
- [x] Prompt Text: PromptText (Text)
- [x] Hold Progress Image: HoldProgress (Image - Filled)
- [x] Out Of Range Text: "Out of range"
- [x] Disabled Color: Red

### InventoryUI
- [x] Inventory: Player Inventory
- [x] List Text: InventoryText (Text)
- [x] Empty Text: "No items"

---

## Door (P_Door)

- [x] DoorInteractable component eklendi
- [x] Is Locked: true (ilk test için)
- [x] Required Key: KeyDefinition_Red
- [x] Door Transform: kapı mesh objesi
- [x] Open Rotation: (0, 90, 0)
- [x] Closed Rotation: (0, 0, 0)
- [x] Use Local Rotation: true
- [x] Collider var ve Interactable layer’da

---

## Key Pickup (P_Key_Red / P_Key_Blue)

- [x] KeyPickupInteractable component eklendi
- [x] Key Definition: ilgili key asset
- [x] Pickup Prompt: "Press E to Pick Up"
- [x] Collider var ve Interactable layer’da

---

## Switch (P_Switch)

- [x] SwitchInteractable component eklendi
- [x] On Activated: DoorInteractable.Toggle()
- [x] On Deactivated: DoorInteractable.Toggle()
- [x] Collider var ve Interactable layer’da

---

## Chest (P_Chest)

- [x] ChestInteractable component eklendi
- [x] Contained Item: KeyDefinition_Blue
- [x] Open Prompt: "Hold E to Open"
- [x] Collider var ve Interactable layer’da

---

## Scene Organizasyonu

- [x] @System root objesi var
- [x] @UI root objesi var
- [x] World root objesi var
- [x] Gameplay root objesi var
- [x] Gameplay/Interactables altında tüm interactable objeler

