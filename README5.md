# 349. Intersection of Two Arrays



İki tam sayı dizisi (`nums1`, `nums2`) veriliyor. İki dizide de bulunan elemanları döndürmemiz gerekiyor. Sonuçtaki her eleman **benzersiz** olmalı, sıra önemli değil.

```
Input:  nums1 = [1,2,2,1], nums2 = [2,2]
Output: [2]

Input:  nums1 = [4,9,5], nums2 = [9,4,9,8,4]
Output: [9,4]
```

---

## Çözüm 1: HashSet (`HashSet.cs`)

### Fikir
1. `nums1`'in elemanlarını bir `HashSet<int>`'e ekle.
2. `nums2`'yi gez. Sayı set'te varsa sonuca ekle ve set'ten sil.
3. Silme işlemi, aynı sayının ikinci kez eklenmesini engeller.
4. `List<int>` olan sonucu `ToArray()` ile `int[]`'e çevirip döndür.

### Neden HashSet?
- "Bu sayı var mı?" sorusuna ortalama **O(1)** sürede cevap veriyor.
- Tekrarlı elemanları kendisi engelliyor, bu da problemin "benzersiz" şartına uyuyor.

### Avantajlar
- Hızlı: toplam **O(n + m)** zaman
- Kodu kısa ve okunabilir
- Girdi dizilerini değiştirmiyor

### Dezavantajlar
- Ek bellek kullanıyor: **O(n)**
- Elemanların sırasını korumuyor (bu problemde sorun değil)

---

## Çözüm 2: Sıralama + İki İşaretçi (`TwoPointers.cs`)

### Fikir
1. İki diziyi `Array.Sort` ile sırala.
2. `i` ve `j` işaretçileriyle iki dizinin başından ilerle:
   - `nums1[i] < nums2[j]` ise `i++`
   - `nums1[i] > nums2[j]` ise `j++`
   - Eşitse ve son eklenen sayıdan farklıysa sonuca ekle, sonra iki işaretçiyi de ilerlet.

### Neden bu yöntem?
- Sıralanmış dizilerde eşit elemanlar yan yana gelir, bu yüzden tekrarı kontrol etmek kolaylaşır.
- Hash yapısına gerek kalmaz.

### Avantajlar
- Ek bellek neredeyse yok: sonuç listesi hariç **O(1)** (sıralamanın kendi kullandığı bellek hariç)
- Diziler zaten sıralıysa çok verimli: **O(n + m)**

### Dezavantajlar
- Sıralama maliyeti var: **O(n log n + m log m)**
- Girdi dizilerini değiştiriyor (yerinde sıralama)
- Kod biraz daha uzun, işaretçi hatası yapmaya daha açık

---

## Karşılaştırma

| Özellik | HashSet | Sıralama + İki İşaretçi |
|---|---|---|
| Zaman karmaşıklığı | O(n + m) | O(n log n + m log m) |
| Ek bellek | O(n) | O(1)* |
| Girdiyi değiştirir mi? | Hayır | Evet |
| Tekrar kontrolü | Set'ten silme | Son eklenenle karşılaştırma |
| Ne zaman tercih edilir? | Hız önemliyse | Bellek kısıtlıysa veya diziler zaten sıralıysa |

\* Sonuç listesi ve sıralamanın kendi kullandığı bellek hariç.

---

## Test Senaryoları

| Senaryo | nums1 | nums2 | Beklenen |
|---|---|---|---|
| Örnek 1 | `[1,2,2,1]` | `[2,2]` | `[2]` |
| Örnek 2 | `[4,9,5]` | `[9,4,9,8,4]` | `[9,4]` |
| Ortak eleman yok | `[1,2]` | `[3,4]` | `[]` |
| Hepsi tekrarlı | `[2,2,2]` | `[2,2]` | `[2]` |
| Sınır değerler | `[0,1000]` | `[1000,0]` | `[0,1000]` |
| Tek eleman | `[5]` | `[5]` | `[5]` |

