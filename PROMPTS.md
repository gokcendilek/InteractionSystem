# LLM Kullanım Dokümantasyonu

> Bu dosyayı case boyunca kullandığınız LLM (ChatGPT, Claude, Copilot vb.) etkileşimlerini belgelemek için kullanın.
> Dürüst ve detaylı dokümantasyon beklenmektedir.

## Özet

| Bilgi | Değer |
|-------|-------|
| Toplam prompt sayısı | 3 |
| Kullanılan araçlar | ChatGPT |
| En çok yardım alınan konular | Interaction system mimarisi, Unity kurulumu, dokümantasyon |
| Tahmini LLM ile kazanılan süre | 3-4 saat |

---

## Prompt 1: Doküman Analizi ve Gereksinim Özeti

**Araç:** ChatGPT  
**Tarih/Saat:** 2026-01-29 10:00

**Prompt:**
```
docs klasöründeki dokümanları incele ve gereksinimleri özetle
```

**Alınan Cevap (Özet):**
```
Dokümanlardaki zorunlu gereksinimler, teslim formatı ve standartlar kısa maddelerle özetlendi.
```

**Nasıl Kullandım:**
- [ ] Direkt kullandım (değişiklik yapmadan)
- [x] Adapte ettim (değişiklikler yaparak)
- [ ] Reddettim (kullanmadım)

**Açıklama:**
> Gereksinimleri hızlıca çıkarmak ve doğru scope belirlemek için kullandım.

**Yapılan Değişiklikler (adapte ettiyseniz):**
> Özet üzerinden teknik plan ve dosya yapısı netleştirildi.

---

## Prompt 2: Interaction System Mimari Tasarımı

**Araç:** ChatGPT  
**Tarih/Saat:** 2026-01-29 11:00

**Prompt:**
```
IInteractable, interaction type ayrımı ve detector yapısını nasıl kurmalıyım?
```

**Alınan Cevap (Özet):**
```
Core/Interactable/Player/UI katmanlarına ayrım önerildi, hold/toggle akışı netleşti.
```

**Nasıl Kullandım:**
- [ ] Direkt kullandım
- [x] Adapte ettim
- [ ] Reddettim

**Açıklama:**
> Base class + interface yaklaşımı benimsendi.

---

## Prompt 3: Unity Sahne Kurulumu ve Inspector Checklist

**Araç:** ChatGPT  
**Tarih/Saat:** 2026-01-29 12:00

**Prompt:**
```
Sahne kurulumu için adım adım checklist çıkar
```

**Alınan Cevap (Özet):**
```
Player, UI, interactable prefab ve layer ayarları sıralı şekilde listelendi.
```

**Nasıl Kullandım:**
- [ ] Direkt kullandım
- [x] Adapte ettim
- [ ] Reddettim

**Açıklama:**
> SETUP_GUIDE.md dokümanı bu çıktılarla hazırlandı.

---

## Genel Değerlendirme

### LLM'in En Çok Yardımcı Olduğu Alanlar
1. Case dokümanlarını hızlı gereksinim listesine dönüştürme
2. Interaction system mimarisini netleştirme
3. Sahne kurulum checklist'inin çıkarılması

### LLM'in Yetersiz Kaldığı Alanlar
1. Unity sahnesindeki gerçek davranışlar (node bağlantıları, inspector özel durumları)
2. Projeye özgü görsel/prefab kararları

### LLM Kullanımı Hakkında Düşüncelerim
> LLM’i hızlı planlama ve dokümantasyon için verimli kullandım; teknik kararların
> uygulanabilirliğini ise Unity içinde test ederek doğruladım. LLM olmadan tahmini
> 3-4 saat daha uzun sürecekti. Gelecekte, soruları daha küçük parçalara bölerek
> daha hedefli cevaplar almayı planlıyorum.

---

## Notlar

- Her önemli LLM etkileşimini kaydedin
- Copy-paste değil, anlayarak kullandığınızı gösterin
- LLM'in hatalı cevap verdiği durumları da belirtin
- Dürüst olun - LLM kullanımı teşvik edilmektedir

---
*Bu şablon Ludu Arts Unity Intern Case için hazırlanmıştır.*
