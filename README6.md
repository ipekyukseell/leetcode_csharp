# 206. Reverse Linked List


## Problem

Tek yönlü bağlı listenin başı (`head`) veriliyor. Listeyi ters çevirip yeni başı döndürmemiz gerekiyor.

```
Input:  head = [1,2,3,4,5]
Output: [5,4,3,2,1]

Input:  head = [1,2]
Output: [2,1]

Input:  head = []
Output: []
```

---

## Çözüm 1: Üç İşaretçi (`ThreePointers.cs`)

### Fikir
Listeyi baştan sona bir kez geziyoruz ve her düğümün `next` okunu bir önceki düğüme çeviriyoruz.

- `prev`: Ters çevrilmiş kısmın başı (başta `null`)
- `curr`: Şu an işlenen düğüm
- `next`: Ok çevrilmeden önce sonraki düğümü kaybetmemek için yedek

```
null <- 1    2 -> 3 -> null      (1'in oku çevrildi)
null <- 1 <- 2    3 -> null      (2'nin oku çevrildi)
null <- 1 <- 2 <- 3              (bitti, prev = 3 yeni baş)
```

### Neden bu yöntem?
- Bağlı listede düğümler zaten okla birbirine bağlı. Yeni bir yapı kurmak yerine sadece okların yönünü değiştirmek yetiyor.

### Avantajlar
- Zaman: **O(n)**, listeyi tek geçişte bitiriyor
- Ek bellek: **O(1)**, sadece 3 değişken kullanıyor
- Mülakatlarda beklenen standart çözüm

### Dezavantajlar
- İşaretçi sırası karışırsa liste kopuyor. `next` yedeği alınmazsa listenin geri kalanı kaybolur.
- İlk bakışta anlaşılması zor olabilir

---

## Çözüm 2: Stack (`StackSolution.cs`)

### Fikir
1. Bütün düğümleri sırayla bir `Stack<ListNode>`'a at.
2. Stack son giren ilk çıkar (LIFO) mantığıyla çalıştığı için düğümler ters sırada çıkar.
3. Çıkan düğümleri sırayla birbirine bağla.
4. Son düğümün `next`'ini `null` yap. Yapılmazsa listede döngü oluşur.

### Neden Stack?
- "Tersine çevirme" işi doğrudan LIFO mantığına uyuyor. Stack'e giren sıranın tersi çıkıyor.

### Avantajlar
- Mantığı anlaşılması kolay ve görsel
- İşaretçi karışıklığı riski daha az

### Dezavantajlar
- Ek bellek: **O(n)**, bütün düğümleri stack'te tutuyor
- İki geçiş yapıyor (doldurma + boşaltma)
- Son düğümün `next = null` yapılması unutulursa sonsuz döngü oluşur

---

## Karşılaştırma

| Özellik | Üç İşaretçi | Stack |
|---|---|---|
| Zaman karmaşıklığı | O(n) | O(n) |
| Ek bellek | O(1) | O(n) |
| Geçiş sayısı | 1 | 2 |
| Anlaşılırlık | Orta | Kolay |
| Riskli nokta | `next` yedeğini almayı unutmak | Son düğümün `next`'ini `null` yapmamak |
| Ne zaman tercih edilir? | Genelde her zaman (optimal) | Mantığı öğrenirken / okunabilirlik önemliyse |

---

## Test Senaryoları

| Senaryo | Girdi | Beklenen |
|---|---|---|
| Örnek 1 | `[1,2,3,4,5]` | `[5,4,3,2,1]` |
| Örnek 2 | `[1,2]` | `[2,1]` |
| Boş liste | `[]` | `[]` |
| Tek eleman | `[7]` | `[7]` |
| Tekrarlı elemanlar | `[1,1,2,2]` | `[2,2,1,1]` |
| Negatif / sınır değerler | `[-5000,0,5000]` | `[5000,0,-5000]` |

---

