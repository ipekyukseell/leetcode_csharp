# 2. Contains Duplicate

## Soru
Bir tam sayı dizisinde herhangi bir değer en az iki kez geçiyorsa
true, tüm elemanlar birbirinden farklıysa false döndür.

## Çözüm 1: Dizi + İç İçe Döngü (Brute Force)

**Neden bu veri yapısı?**
Soru bize zaten bir dizi veriyor. Ekstra bir yapı kurmadan,
her elemanı kendisinden sonra gelen tüm elemanlarla karşılaştırmak
en basit yöntem.

**Avantajlar**
- Anlaması ve yazması çok kolay.
- Ekstra bellek kullanmaz (Alan karmaşıklığı: O(1)).
- Orijinal dizinin sırasını bozmaz.

**Dezavantajlar**
- Çok yavaştır (Zaman karmaşıklığı: O(n²)).
- Büyük girdilerde LeetCode'da "Time Limit Exceeded" hatası verebilir.

## Çözüm 2: Sıralama (Array.Sort)

**Neden bu yöntem?**
Dizi sıralandığında aynı değerler yan yana gelir.
Böylece her elemanı sadece bir önceki elemanla karşılaştırmak yeterli olur.
Array.Sort, LINQ değil, C#'ın kendi dizi metodudur.

**Avantajlar**
- Brute Force'a göre çok daha hızlıdır (Zaman karmaşıklığı: O(n log n)).
- Ekstra bir veri yapısına ihtiyaç duymaz, bellek kullanımı düşüktür.

**Dezavantajlar**
- Orijinal dizinin sırasını bozar.
- Sıralama işlemi zaman aldığı için, tek geçişte çözen yöntemler kadar hızlı değildir.

## Karşılaştırma

| | Brute Force | Sıralama |
|---|---|---|
| Zaman | O(n²) | O(n log n) |
| Bellek | O(1) | O(1)* |
| Dizinin sırası | Korunur | Bozulur |

*Sıralama algoritmasına göre küçük ek bellek kullanılabilir.

**Sonuç:** Sıralama yöntemi, fazla bellek kullanmadan Brute Force'a göre
çok daha hızlı bir çözüm sunar.

## Test Edilen Durumlar
- Tekrar var: [1,2,3,1] → true
- Tekrar yok: [1,2,3,4] → false
- Çok sayıda tekrar: [1,1,1,3,3,4,3,2,4,2] → true
- Tek eleman: [5] → false
- Negatif sayılar: [-1,-1] → true