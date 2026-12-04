public class Solution {
    public int FirstMatchingIndex(string s) {
        int n=s.Length;
        int i=0;
        while(i<n){
            if(s[i]==s[n-i-1]) {
                return i ;
            }
            i+=1;
        }
        return -1;
        
    }
}