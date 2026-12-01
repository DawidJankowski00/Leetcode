public class Solution {
    public int NthUglyNumber(int n, int a, int b, int c) {
        long ab = Lcm(a, b);
        long bc = Lcm(b, c);
        long ac = Lcm(a, c);
        long abc = Lcm(ab, c);

        long Count(long x) => x / a + x / b + x / c - x / ab - x / bc - x / ac + x / abc;

        long left = 1, right = 2_000_000_000;
        while (left < right) {
            long mid = left + (right - left) / 2;
            if (Count(mid) >= n) {
                right = mid;
            } else {
                left = mid + 1;
            }
        }

        return (int)left;
    }

    private long Gcd(long x, long y) {
        while (y != 0) {
            (x, y) = (y, x % y);
        }
        return x;
    }

    private long Lcm(long x, long y) => x / Gcd(x, y) * y;
}