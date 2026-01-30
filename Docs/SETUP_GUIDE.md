# Interaction System - Kurulum ve Sahne Ayarı

Bu doküman, case gereksinimlerine uygun sahne kurulumu ve Inspector ayarlarını adım adım açıklar.

---

## 1) Proje Klasörleri

Zorunlu yapı:
```
Assets/InteractionSystem/
├── Materials/
├── Prefabs/
│   ├── Interactables/
│   ├── Player/
│   └── UI/
├── Scenes/
├── ScriptableObjects/
│   └── Items/
└── Scripts/
    └── Runtime/
```

---

## 2) ScriptableObjects (Key)

`Assets/InteractionSystem/ScriptableObjects/Items` altında:

1. `KeyDefinition` oluştur (Create > InteractionSystem > Items > Key)
2. En az 2 key tanımı yap:
   - `KeyDefinition_Red` (ItemId: `Key_Red`, DisplayName: `Red Key`)
   - `KeyDefinition_Blue` (ItemId: `Key_Blue`, DisplayName: `Blue Key`)

> ItemId boş olamaz. Door ve KeyPickup bu id’yi kullanır.

---

## 3) UI Kurulumu (Prompt + Hold Progress)

### Sahneye Canvas ekle:
```
@UI
└── Canvas
    ├── InteractionPromptRoot
    │   ├── PromptText (Text)
    │   └── HoldProgress (Image, Fill)
    └── InventoryPanel
        └── InventoryText (Text)
```

**HoldProgress ayarı:**
- Image Type: Filled
- Fill Method: Horizontal
- Fill Amount: 0

### Script ekle:
- `InteractionPromptUI` -> `InteractionPromptRoot` objesine
  - Root: `InteractionPromptRoot`
  - Prompt Text: `PromptText`
  - Hold Progress Image: `HoldProgress`

- `InventoryUI` -> `InventoryPanel` objesine
  - Inventory: Player’daki Inventory component
  - List Text: `InventoryText`

---

## 4) Player Kurulumu

### Player hiyerarşisi:
```
Gameplay
└── Player
    ├── Camera
    └── Inventory, InteractionDetector
```

### Player component listesi:
- `Inventory`
- `InteractionDetector`

`InteractionDetector` Inspector:
| Alan | Değer |
|------|------|
| Player Camera | Player Camera |
| Interaction Range | 2.5 |
| Detection Range | 4 |
| Interactable Mask | Interactable layer |
| Interact Key | E |
| Inventory | Player Inventory |
| Prompt UI | InteractionPromptUI |

---

## 5) Interactable Prefab Kuralları

**Temel kural:** Root transform (0,0,0), scale (1,1,1).  

Önerilen prefab hiyerarşisi:
```
P_InteractableName (Root)
├── Visual
├── Colliders
└── VFX (opsiyonel)
```

Collider tercihi: Box > Capsule > Sphere > Mesh.

---

## 6) Door (Toggle + Locked)

Prefab: `P_Door`

Component:
- `DoorInteractable`

Inspector ayarları:
| Alan | Öneri |
|------|-------|
| Is Locked | true |
| Required Key | KeyDefinition_Red |
| Door Transform | Kapı mesh objesi |
| Open Rotation | (0, 90, 0) |
| Closed Rotation | (0, 0, 0) |
| Use Local Rotation | true |

> Kilitli kapı promptu için `Locked - Key Required` otomatik.

---

## 7) Key Pickup (Instant)

Prefab: `P_Key_Red`, `P_Key_Blue`

Component:
- `KeyPickupInteractable`

Inspector:
| Alan | Değer |
|------|-------|
| Key Definition | ilgili KeyDefinition |
| Pickup Prompt | "Press E to Pick Up" |

---

## 8) Switch / Lever (Toggle + Event)

Prefab: `P_Switch`

Component:
- `SwitchInteractable`

Inspector:
| Alan | Değer |
|------|-------|
| On Activated | DoorInteractable hedefi (Toggle) |
| On Deactivated | DoorInteractable hedefi (Toggle) |

> UnityEvent için kapıyı aç/kapat logic’i gerekiyorsa door’da public method eklenebilir.

---

## 9) Chest (Hold)

Prefab: `P_Chest`

Component:
- `ChestInteractable`

Inspector:
| Alan | Değer |
|------|-------|
| Contained Item | KeyDefinition_Blue |
| Open Prompt | "Hold E to Open" |

---

## 10) Scene Organizasyonu (Öneri)

```
@System
@UI
World
Gameplay
└── Interactables
```

---

## 11) Test Checklist

- [x] Player E ile interaction tetikliyor
- [x] En yakın interactable seçiliyor
- [x] Out-of-range text gösteriliyor
- [x] Hold progress bar doluyor ve resetleniyor
- [x] Key pickup inventory’ye ekleniyor
- [x] Locked door key gerektiriyor
- [x] Switch door’u tetikliyor
- [x] Chest yalnızca bir kez açılıyor
