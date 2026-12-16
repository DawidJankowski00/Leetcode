public class Solution {
    public int LongestSubarray(int[] nums) {
        int n = nums.Length;
        if (n <= 2) {
            return n;
        }

        int[] left = new int[n];
        int[] right = new int[n];
        int ans = 1;

        left[0] = 1;
        for (int i = 1; i < n; i++) {
            left[i] = nums[i] >= nums[i - 1] ? left[i - 1] + 1 : 1;
            ans = Math.Max(ans, left[i]);
        }

        right[n - 1] = 1;
        for (int i = n - 2; i >= 0; i--) {
            right[i] = nums[i] <= nums[i + 1] ? right[i + 1] + 1 : 1;
        }

        for (int i = 0; i < n; i++) {
            if (i > 0) {
                ans = Math.Max(ans, left[i - 1] + 1);
            }
            if (i < n - 1) {
                ans = Math.Max(ans, right[i + 1] + 1);
            }
            if (i > 0 && i < n - 1 && nums[i - 1] <= nums[i + 1]) {
                ans = Math.Max(ans, left[i - 1] + 1 + right[i + 1]);
            }
        }

        return ans;
    }
}