class Solution {
    public long maxProduct(int[] nums) {
        long n1 = 0, n2 = 0;
        for (int v : nums) {
            long x = v < 0 ? -(long) v : v;
            if (x > n1) {
                n2 = n1;
                n1 = x;
            } else if (x > n2) {
                n2 = x;
            }
        }
        return n1 * n2 * 100_000L;
    }
}