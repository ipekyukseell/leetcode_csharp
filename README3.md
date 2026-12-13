# 3. Valid Parentheses

**Zorluk:** Easy · **Konu:** Stack, String · [LeetCode 20](https://leetcode.com/problems/valid-parentheses/)

Yalnızca `( ) [ ] { }` karakterlerinden oluşan `s` dizisi veriliyor. Her açılan parantez aynı türle ve doğru sırayla kapanıyorsa `true`, kapanmıyorsa `false` döndürülür.

## Çözüm 1: Stack (`Stack.cs`)

**Neden bu veri yapısı?**

Parantezlerde en son açılan, ilk kapanmak zorundadır. Örneğin `{ [ ( ) ] }` dizisinde önce `(`, sonra `[`, en son `{` kapanır. Bu davranışa **LIFO** (Last In, First Out: son giren ilk çıkar) denir ve Stack tam olarak böyle çalışır.

- Açılan parantez gelince yığının üstüne konur (`Push`).
- Kapanan parantez gelince en üstteki alınır (`Pop`) ve aynı türden mi diye bakılır.
- Sonda yığın boşsa her parantez kapanmıştır.

Kapanan bir parantez geldiğinde sadece en son açılmış ve henüz kapanmamış olana bakmamız gerekir; Stack bunu O(1) sürede verir.

Diğer yapılar neden uygun değil?

- **Queue (FIFO):** İlk gireni verir. Bize ise son açılan lazım, yani tam ters çalışır.
- **Sayaç (`int`):** Türleri ve sırayı tutamaz. `([)]` dizisinde sayılar tutar ama dizi geçersizdir.

**Avantajlar**
- Kod, problemin mantığını birebir yansıtır ve kolay okunur.
- `Push`, `Pop` ve `Count` hazır geldiği için hata yapma ihtimali düşüktür.
- Hızlıdır: O(n).

**Dezavantajlar**
- Ek bellek kullanır: O(n).
- Dolunca kendini büyütür; bu küçük bir ek maliyettir.
- Sadece en üstteki elemana erişilebilir.

**Karmaşıklık:** Zaman O(n), Bellek O(n)

## Çözüm 2: Char Array ile elle yığın (`CharArray.cs`)

**Neden bu veri yapısı?**

Mantık yine LIFO, ama hazır `Stack` sınıfı yerine bir `char[]` dizisi ve `top` adında bir sayaç kullanılır:

- **Push:** `expected[top] = değer; top++;`
- **Pop:** `top--;`
- **En üstteki eleman:** `expected[top - 1]`

İki ek fikir var:

1. **Açılış yerine beklenen kapanış saklanır.** `(` gelince diziye `)` yazılır. Böylece kapanış gelince tek bir karşılaştırma yeterli olur: `expected[top - 1] == c`.
2. **Dizi boyutu `s.Length / 2`'dir.** Dengeli bir dizide açılışlar en fazla yarı yarıya olabilir. Daha fazla açılış varsa dizi zaten dengelenemez ve erkenden `false` dönülür.

**Avantajlar**
- Stack'in içeride nasıl çalıştığını gösterir.
- Bellek tek seferde ayrılır, büyütme maliyeti yoktur.
- Fazla açılış olduğunda erken çıkar.

**Dezavantajlar**
- `top` indeksini elle yönetmek hataya açıktır (bir eksik ya da bir fazla hatası kolay yapılır).
- Dizinin boyutu baştan bilinmelidir.
- Okunması Stack çözümüne göre daha zordur.

**Karmaşıklık:** Zaman O(n), Bellek O(n)

## Karşılaştırma

| | Stack | Char Array |
|---|---|---|
| Zaman | O(n) | O(n) |
| Bellek | O(n), gerekirse büyür | O(n), tek seferde ayrılır |
| Okunabilirlik | Kolay | Orta |
| Hata riski | Düşük | Biraz daha yüksek |
| Ne zaman tercih edilir? | Varsayılan seçim | Performans önemliyse ya da yığının iç yapısını öğrenmek için |

## Adım adım örnek: `"{[]}"`

| Karakter | Stack | Char Array (`expected`, `top`) |
|---|---|---|
| `{` | Push `{` → `{` | `}` yazıldı → `[ } ]`, top = 1 |
| `[` | Push `[` → `{ [` | `]` yazıldı → `[ } ] ]`, top = 2 |
| `]` | Pop `[`, eşleşti → `{` | En üstte `]`, eşleşti → top = 1 |
| `}` | Pop `{`, eşleşti → boş | En üstte `}`, eşleşti → top = 0 |
| Sonuç | Yığın boş → **true** | top = 0 → **true** |

## Test senaryoları

| Girdi | Beklenen | Açıklama |
|---|---|---|
| `()` | true | Basit eşleşme |
| `()[]{}` | true | Yan yana farklı türler |
| `(]` | false | Tür uyuşmuyor |
| `([)]` | false | Sıra yanlış |
| `{[]}` | true | İç içe |
| `""` | true | Boş string |
| `(` | false | Tek açılış |
| `)` | false | Tek kapanış, yığın boş |
| `)(` | false | Kapanışla başlıyor |
| `(()` | false | Tek uzunluk |
| `((((` | false | Tekrarlı açılış, hiç kapanmamış |
| `))))` | false | Tekrarlı kapanış |
| `(((]` | false | Yarıdan fazla açılış |
| `((()))` | true | Aynı tür iç içe |
| 5000 `(` + 5000 `)` | true | En büyük girdi (10⁴ karakter) |

## Notlar

- LINQ kullanılmadı.
- Tek uzunluk kontrolü (`s.Length % 2 == 1`) zorunlu değildir, ama gereksiz işi baştan önleyen ucuz bir kısa yoldur.