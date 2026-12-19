public class Solution {
    public bool IsPrefixString(string s, string[] words) {
        int i = 0;
        while (s.Length > 0 && i < words.Length) {
            string v = words[i];
            int n = v.Length;
            if (n <= s.Length && s.Substring(0, n) == v) {
                s = s.Substring(n);
                i++;
            } else {
                return false;
            }
        }
        return s.Length == 0;
    }
}