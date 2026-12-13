public class Solution {
    public ListNode ReverseList(ListNode head) {
        if (head == null) return null;

        Stack<ListNode> stack = new Stack<ListNode>();
        ListNode curr = head;
        while (curr != null) {
            stack.Push(curr);
            curr = curr.next;
        }

        ListNode newHead = stack.Pop();
        curr = newHead;
        while (stack.Count > 0) {
            curr.next = stack.Pop();
            curr = curr.next;
        }

        curr.next = null;
        return newHead;
    }
}