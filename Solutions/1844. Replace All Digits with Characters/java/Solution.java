class Solution {
    public String replaceDigits(String s) {
        int n = s.length();
        StringBuilder result = new StringBuilder(n);
        
        for (int i = 0; i < n; i++) {
            if (i % 2 == 0) {
                result.append(s.charAt(i));
                continue;
            }
            result.append(shift(s.charAt(i - 1), s.charAt(i) - '0'));
        }
        
        return result.toString();
    }

    private char shift(char c, int x) {
        return (char) (c + x);
    }
}