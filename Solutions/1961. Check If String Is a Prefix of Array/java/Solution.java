class Solution {
    public boolean isPrefixString(String s, String[] words) {
        int i = 0;
        while (!s.isEmpty() && i < words.length) {
            String v = words[i];
            if (s.startsWith(v)) {
                s = s.substring(v.length());
                i++;
            } else {
                return false;
            }
        }
        return s.isEmpty();
    }
}