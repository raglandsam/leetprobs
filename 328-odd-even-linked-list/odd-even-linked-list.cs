/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode OddEvenList(ListNode head) {
        if (head==null) {
            return null;
        }
        
        ListNode odd= head;
        
        ListNode even = head.next;
        ListNode evenStart = even ;
        
        while (even!=null && even.next!=null) {
            odd.next=odd.next.next;
            odd=odd.next;

            even.next=even.next.next;
            even=even.next;           

           
        }
        
        odd.next=evenStart;
        return head;
        
    }
}