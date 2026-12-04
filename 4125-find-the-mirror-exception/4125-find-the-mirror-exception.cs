public class Solution {
    public int FindMirrorException(int[] nums) {
        int n= nums.Length;
        int res=-1;
        foreach(int num in nums) {
            if (nums.Contains(numReverse(num))) {
                continue;
            }else{
                res= num;
            }
        }
        return res;        
    }

    public int numReverse(int k) {
            int num=0;
            while(k>0) {
                num=(num*10+(k%10));
                k/=10;
            }
            return num;
        }
}