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
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        ListNode curr= head;
        if (head.next==null) {
            return head.next;
        }
        int tot=1;
        while (curr.next!=null){
            tot+=1;
            curr=curr.next;
        }
        curr= head;
        int j= tot-n;
        if (j==0) {
            return head.next;
        }
        while (j>1){
            curr=curr.next;
            j-=1;
        }
        curr.next= curr.next.next;
        return head;
    }
}