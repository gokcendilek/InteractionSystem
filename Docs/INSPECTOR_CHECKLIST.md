# Inspector Checklist - Interaction System

Bu checklist, sahne kurulumu sırasında Inspector’da doğru değerlerin girildiğini hızlıca kontrol etmek içindir.

---

## Player

### Inventory
- [ ] Starting Keys list boş veya test için dolduruldu

### InteractionDetector
- [ ] Player Camera: Player Camera referansı
- [ ] Interaction Range: 2.5
- [ ] Detection Range: 4
- [ ] Interactable Mask: Interactable layer
- [ ] Interact Key: E
- [ ] Inventory: Player Inventory referansı
- [ ] Prompt UI: InteractionPromptUI referansı

---

## UI

### InteractionPromptUI
- [ ] Root: InteractionPromptRoot
- [ ] Prompt Text: PromptText (Text)
- [ ] Hold Progress Image: HoldProgress (Image - Filled)
- [ ] Out Of Range Text: "Out of range"
- [ ] Disabled Color: Red

### InventoryUI
- [ ] Inventory: Player Inventory
- [ ] List Text: InventoryText (Text)
- [ ] Empty Text: "No items"

---

## Door (P_Door)

- [ ] DoorInteractable component eklendi
- [ ] Is Locked: true (ilk test için)
- [ ] Required Key: KeyDefinition_Red
- [ ] Door Transform: kapı mesh objesi
- [ ] Open Rotation: (0, 90, 0)
- [ ] Closed Rotation: (0, 0, 0)
- [ ] Use Local Rotation: true
- [ ] Collider var ve Interactable layer’da

---

## Key Pickup (P_Key_Red / P_Key_Blue)

- [ ] KeyPickupInteractable component eklendi
- [ ] Key Definition: ilgili key asset
- [ ] Pickup Prompt: "Press E to Pick Up"
- [ ] Collider var ve Interactable layer’da

---

## Switch (P_Switch)

- [ ] SwitchInteractable component eklendi
- [ ] On Activated: DoorInteractable.Toggle()
- [ ] On Deactivated: DoorInteractable.Toggle()
- [ ] Collider var ve Interactable layer’da

---

## Chest (P_Chest)

- [ ] ChestInteractable component eklendi
- [ ] Contained Item: KeyDefinition_Blue
- [ ] Open Prompt: "Hold E to Open"
- [ ] Collider var ve Interactable layer’da

---

## Scene Organizasyonu

- [ ] @System root objesi var
- [ ] @UI root objesi var
- [ ] World root objesi var
- [ ] Gameplay root objesi var
- [ ] Gameplay/Interactables altında tüm interactable objeler

