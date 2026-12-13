# 242. Valid Anagram

## Soru

İki string veriliyor: `s` ve `t`. `t`, `s` kelimesinin bir **anagramı** ise `true`, değilse `false` döndürülmeli.

**Anagram:** Aynı harflerin, her birinden aynı sayıda kullanılarak farklı bir sırayla dizilmesi.
Örnek: "kalem" → "melak"

| Girdi | Çıktı | Neden |
|---|---|---|
| s = "anagram", t = "nagaram" | `true` | Harfler ve harf sayıları aynı |
| s = "rat", t = "car" | `false` | "rat" kelimesinde **t**, "car" kelimesinde **c** var |

**Kısıtlar:**
- `1 <= s.length, t.length <= 5 * 10^4`
- `s` ve `t` sadece küçük İngilizce harflerden oluşur.

**Follow up:** Girdide Unicode karakterler olsaydı çözümü nasıl uyarlardın?

---

## Çözüm 1: Dizi ile sayma (int[26])

```csharp
public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;

        int[] count = new int[26];

        for (int i = 0; i < s.Length; i++) {
            count[s[i] - 'a']++;
            count[t[i] - 'a']--;
        }

        foreach (int c in count) {
            if (c != 0) return false;
        }

        return true;
    }
}
```

### Nasıl çalışır?
1. Uzunluklar farklıysa anagram olamazlar, hemen `false` döner.
2. Alfabedeki 26 harf için 26 kutulu bir dizi açılır (`count[0]` = a, `count[1]` = b, ...).
3. `s[i] - 'a'` işlemi harfi indekse çevirir (ör. `'c' - 'a' = 2`).
4. `s` kelimesindeki harfler sayacı **artırır**, `t` kelimesindeki harfler **azaltır**.
5. Sonunda bütün kutular 0 ise kelimeler anagramdır.

---

## Çözüm 2: Dictionary ile sayma (Unicode desteği)

```csharp
public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;

        var count = new Dictionary<char, int>();

        foreach (char c in s)
            count[c] = count.GetValueOrDefault(c) + 1;

        foreach (char c in t) {
            if (!count.ContainsKey(c) || count[c] == 0) return false;
            count[c]--;
        }

        return true;
    }
}
```

### Nasıl çalışır?
1. Uzunluklar farklıysa hemen `false` döner.
2. `Dictionary<char, int>` bir tablo gibi çalışır: **harf → kaç kez geçtiği**.
3. `s` kelimesinin her harfi için sayı 1 artırılır. `GetValueOrDefault(c)`, harf tabloda yoksa 0 verir.
4. `t` kelimesinin her harfi tablodan 1 düşülür. Düşmeden önce iki kontrol yapılır:
   - Harf tabloda hiç yoksa → `false`
   - Harfin sayısı zaten 0 ise → `false`
5. Hiç sorun çıkmazsa `true` döner.

---

## Karşılaştırma

| | Çözüm 1: Dizi | Çözüm 2: Dictionary |
|---|---|---|
| **Zaman karmaşıklığı** | O(n) | O(n) |
| **Alan karmaşıklığı** | O(1), her zaman 26 kutu | O(k), k = farklı karakter sayısı |
| **Hız** | Daha hızlı (doğrudan indeks erişimi) | Biraz daha yavaş (hash hesaplama) |
| **Desteklenen karakterler** | Sadece a–z | Her karakter (ç, ş, ğ, ü, Çince, semboller...) |
| **Kod sadeliği** | Çok basit | Basit |
| **Ne zaman kullanılır?** | Girdi sadece küçük İngilizce harfse | Girdide Unicode karakterler olabiliyorsa (Follow up) |

### Sonuç
- Bu sorunun kısıtlarına göre (sadece küçük harfler) **Çözüm 1 en iyi seçim**: hem en hızlısı hem de en az hafıza kullanan.
- **Follow up** sorusunun cevabı **Çözüm 2**: karakter aralığı bilinmediğinde sabit dizi yerine Dictionary kullanılır.

### Alternatif: Sıralama
İki kelimeyi sıralayıp karşılaştırmak da bir çözümdür, ama sıralama **O(n log n)** sürdüğü için sayma yöntemlerinden daha yavaştır.

```csharp
char[] a = s.ToCharArray();
char[] b = t.ToCharArray();
Array.Sort(a);
Array.Sort(b);
return new string(a) == new string(b);
```

---

## Not
Emoji gibi bazı karakterler C#'ta iki `char` ile tutulur. Bunların da doğru sayılması için `char` yerine `Rune` kullanılabilir (`s.EnumerateRunes()`).