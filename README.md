# Interaction System - Gökçen Dilek Alak
> Ludu Arts Unity Developer Intern Case

## Proje Bilgileri

| Bilgi | Değer |
|-------|-------|
| Unity Versiyonu | 6000.0.58f2 |
| Render Pipeline | URP |
| Case Süresi | 12 saat |
| Tamamlanma Oranı | %70 |

---

## Kurulum

1. Repository'yi klonlayın:
```bash
git clone https://github.com/gokcendilekalak/InteractionSystem.git
```

2. Unity Hub'da projeyi açın
3. `Assets/InteractionSystem/Scenes/TestScene.unity` sahnesini açın
4. Play tuşuna basın

---

## Nasıl Test Edilir

### Kontroller
| Tuş | Aksiyon |
|-----|---------|
| E | Etkileşim |
| - | Hareket kontrolü yok (player controller eklenmedi) |

### Test Senaryoları
1. **Door Test:**
   - Kapıya yaklaşın (player controller yoksa objeyi yaklaştırın)
   - "Press E to Open" mesajını görün
   - E'ye basın, kapı açılsın
   - Tekrar basın, kapı kapansın

2. **Key + Locked Door Test:**
   - Kilitli kapıya yaklaşın (gerekirse objeleri yaklaştırın)
   - "Locked - Key Required" mesajını görün
   - Anahtarı bulun ve toplayın
   - Kilitli kapıya geri dönün, şimdi açılabilir olmalı

3. **Switch Test:**
   - Switch'e yaklaşın ve aktive edin
   - Bağlı nesnenin (kapı/ışık vb.) tetiklendiğini görün

4. **Chest Test:**
   - Sandığa yaklaşın (gerekirse objeleri yaklaştırın)
   - E'ye basılı tutun, progress bar dolsun
   - Sandık açılsın ve içindeki item alınsın

---

## Mimari Kararlar

### Interaction System Yapısı
Temel yapı:
- `InteractionDetector` en yakın interactable’ı seçer
- `IInteractable` + `Instant/Hold/Toggle` tipleri ile davranış ayrışır
- UI feedback `InteractionPromptUI` üzerinden yönetilir
- Inventory sistemi `Inventory` + `InventoryUI` ile ayrıştırılmıştır

**Neden bu yapıyı seçtim:**
> Modülerlik ve genişletilebilirlik için core + interactable tipleri ayrıldı.

**Alternatifler:**
> Trigger tabanlı detection düşünüldü ancak raycast/range kontrollü seçim daha öngörülebilir bulundu.

**Trade-off'lar:**
> Daha fazla component yönetimi gerektirir fakat test edilebilirlik ve bakım kolaylığı sağlar.

### Kullanılan Design Patterns
| Pattern | Kullanım Yeri | Neden |
|---------|---------------|-------|
| Observer | Inventory UI güncellemeleri | Event ile UI otomatik güncellenir |
| State | Door toggle state | Açık/kapalı durumu yönetilir |

---

## Ludu Arts Standartlarına Uyum

### C# Coding Conventions
| Kural | Uygulandı | Notlar |
|-------|-----------|--------|
| m_ prefix (private fields) | [x] | Uygulandı |
| s_ prefix (private static) | [x] | Uygulandı |
| k_ prefix (private const) | [x] | Uygulandı |
| Region kullanımı | [x] | Uygulandı |
| Region sırası doğru | [x] | Uygulandı |
| XML documentation | [x] | Public API dokümante |
| Silent bypass yok | [x] | Log/validation var |
| Explicit interface impl. | [x] | Tercih edildi |

### Naming Convention
| Kural | Uygulandı | Örnekler |
|-------|-----------|----------|
| P_ prefix (Prefab) | [x] | P_Door, P_Chest |
| M_ prefix (Material) | [x] | M_Door_Wood |
| T_ prefix (Texture) | [x] | T_Door_Wood_BC |
| SO isimlendirme | [x] | KeyDefinition_* |

### Prefab Kuralları
| Kural | Uygulandı | Notlar |
|-------|-----------|--------|
| Transform (0,0,0) | [ ] | Sahne kurulumu sırasında |
| Pivot bottom-center | [ ] | Sahne kurulumu sırasında |
| Collider tercihi | [ ] | Sahne kurulumu sırasında |
| Hierarchy yapısı | [ ] | Sahne kurulumu sırasında |

### Zorlandığım Noktalar
> Prefab kurallarını (pivot, collider tercihi, hiyerarşi) birebir sahne üzerinde uygulamak için
> daha fazla zaman gerekiyordu; bu nedenle prefab/scene setup kısmını dökümantasyonla
> netleştirdim ve sahnede manuel kuruluma bıraktım.

---

## Tamamlanan Özellikler

### Zorunlu (Must Have)
- [x] Core Interaction System
  - [x] / [ ] IInteractable interface
  - [x] / [ ] InteractionDetector
  - [x] / [ ] Range kontrolü

- [x] Interaction Types
  - [x] / [ ] Instant
  - [x] / [ ] Hold
  - [x] / [ ] Toggle

- [x] Interactable Objects
  - [x] / [ ] Door (locked/unlocked)
  - [x] / [ ] Key Pickup
  - [x] / [ ] Switch/Lever
  - [x] / [ ] Chest/Container

- [x] UI Feedback
  - [x] / [ ] Interaction prompt
  - [x] / [ ] Dynamic text
  - [x] / [ ] Hold progress bar
  - [x] / [ ] Cannot interact feedback

- [x] Simple Inventory
  - [x] / [ ] Key toplama
  - [x] / [ ] UI listesi

### Bonus (Nice to Have)
- [ ] Animation entegrasyonu
- [ ] Sound effects
- [ ] Multiple keys / color-coded
- [ ] Interaction highlight
- [ ] Save/Load states
- [ ] Chained interactions

---

## Bilinen Limitasyonlar

### Tamamlanamayan Özellikler
1. Sahne ve prefab kurulumu - Unity tarafında manuel kurulum gerekiyor
2. Bonus özellikler - animasyon/ses/outline eklenmedi

### Bilinen Bug'lar
1. Unity 6 (6000.0.58f2) UIElements/TextCore editor bug'u nedeniyle konsolda
   zaman zaman font/render hatalari gorulebilir. Editor restart veya Library
   temizligi ile duzelir; proje koduyla ilgili degildir.

### İyileştirme Önerileri
1. Interaction highlight eklenebilir
2. Save/Load state sistemi eklenebilir

---

## Ekstra Özellikler

Zorunlu gereksinimlerin dışında eklediklerim:

1. **Ekstra özellik yok**
   - Süreyi core interaction ve dokümantasyon kalitesine ayırdım.

---

## Dosya Yapısı
```
Assets/
├── InteractionSystem/
│   ├── Scripts/
│   │   ├── Runtime/
│   │   │   ├── Core/
│   │   │   ├── Interactables/
│   │   │   ├── Player/
│   │   │   └── UI/
│   │   └── Editor/
│   ├── ScriptableObjects/
│   ├── Prefabs/
│   ├── Materials/
│   └── Scenes/
│       └── TestScene.unity
├── Docs/
│   ├── CSharp_Coding_Conventions.md
│   ├── Naming_Convention_Kilavuzu.md
│   └── Prefab_Asset_Kurallari.md
├── README.md
├── PROMPTS.md
└── .gitignore
```

---

## İletişim
| Bilgi | Değer |
|-------|-------|
| Ad Soyad | Gökçen Dilek Alak |
| E-posta | gokcendilekalak@gmail.com |
| LinkedIn | https://www.linkedin.com/in/g%C3%B6k%C3%A7en-dilek-alak-a8449b245/ |
| GitHub | https://github.com/gokcendilek |

---

