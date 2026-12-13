public class Solution {
    public string ReplaceDigits(string s) {
        int n = s.Length;
        StringBuilder result = new StringBuilder(n);
        
        for (int i = 0; i < n; i++) {
            if (i % 2 == 0) {
                result.Append(s[i]);
                continue;
            }
            result.Append(Shift(s[i - 1], s[i] - '0'));
        }
        
        return result.ToString();
    }

    private char Shift(char c, int x) {
        return (char)(c + x);
    }
}