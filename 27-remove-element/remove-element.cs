public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int length= nums.Length;
        int k=0;
        if (length==0) {
            return 0;
        }
        for(int i=0; i<length; i++) {
            if (nums[i]!=val) {
                nums[k]=nums[i];
                k+=1;
            } else {
                continue;
            }
        }
        return k;
       
    }
}