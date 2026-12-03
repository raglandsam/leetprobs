public class Solution {
    public int RemoveDuplicates(int[] nums) {
        int count=1;
        int length= nums.Length;
        if (length==1) {
            return 1;
        }
        int i = 0;
        while (i < (length-1)) {
            while(i<(length-1) && nums[i]==nums[i+1] ) {
                i+=1;
            }
            if ( i< length-1) {
                nums[count]=nums[i+1];
                count+=1;
            }
            i+=1;
        }
        return count;
    }
}