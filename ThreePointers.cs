public class Solution {                              // public = herkese açık, class = sınıf
    public ListNode ReverseList(ListNode head) {     // ReverseList = listeyi ters çevir, head = baş (ilk düğüm)

        ListNode prev = null;                        // prev (previous) = önceki, null = boş
        ListNode curr = head;                        // curr (current) = şimdiki → baştan başla

        while (curr != null) {                       // while = ... olduğu sürece
                                                     // "şimdiki boş değilken" dön

            ListNode next = curr.next;               // next = sonraki
                                                     // "şimdikinin sonrakini" yedekle

            curr.next = prev;                        // "şimdikinin oku" artık "öncekini" göstersin
                                                     // (oku geriye çevir)

            prev = curr;                             // "önceki" artık "şimdiki" olsun
                                                     // (bir adım ilerle)

            curr = next;                             // "şimdiki" artık yedeklediğimiz "sonraki" olsun
                                                     // (bir adım ilerle)
        }

        return prev;                                 // return = geri döndür
                                                     // "önceki" = ters listenin yeni başı
    }
}