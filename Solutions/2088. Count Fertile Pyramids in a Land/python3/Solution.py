class Solution:
    def countPyramids(self, grid: list[list[int]]) -> int:
        def count(g: list[list[int]]) -> int:
            m, n = len(g), len(g[0])
            dp = g[-1][:]
            total = 0

            for r in range(m - 2, -1, -1):
                new_dp = g[r][:]
                for c in range(1, n - 1):
                    if new_dp[c] == 1:
                        new_dp[c] = 1 + min(dp[c - 1], dp[c], dp[c + 1])
                        total += new_dp[c] - 1
                dp = new_dp

            return total

        return count(grid) + count(grid[::-1])