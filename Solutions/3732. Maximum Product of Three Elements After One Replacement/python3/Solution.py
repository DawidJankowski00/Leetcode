class Solution:
    def maxProduct(self, nums: List[int]) -> int:
        n1 = 0
        n2 = 0
        for v in nums:
            x = abs(v)
            if x > n1:
                n2 = n1
                n1 = x
            elif x > n2:
                n2 = x
        return n1 * n2 * 100_000