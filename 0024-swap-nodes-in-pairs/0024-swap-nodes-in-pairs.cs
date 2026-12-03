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
    public ListNode SwapPairs(ListNode head) {
        if(head==null || head.next==null){
            return head;
        }
        ListNode curr= head;
        ListNode dummy = new ListNode(-1,head);
        ListNode prev= dummy;
        dummy.next=head;
        while(curr!=null && curr.next!=null){
            ListNode temp=curr.next;
            prev.next=temp;
            curr.next=temp.next;
            temp.next=curr;
            prev=curr;
            curr=curr.next;
        }
        return dummy.next;
        
    }
}