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
    public bool IsPalindrome(ListNode head) {
        if(head.next==null) {
            return true;
        }

        ListNode slow = head;
        ListNode fast = head;
        while (fast.next!=null && fast.next.next!=null) {
            slow=slow.next;
            fast=fast.next.next;
        }
        //half point found
        ListNode prev=null;
        ListNode curr= slow;
        
        while (curr!=null){
            ListNode next_node = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next_node;
        }
        //reversal of second half in place
        ListNode left = head;
        ListNode right = prev;

        while(left!=null && head!=null){
            if (left.val!=right.val){
                return false;
            }
            else{
                left=left.next;
                right=right.next;
            }
            
        }     
        return true;
    }   

}