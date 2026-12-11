class Solution:
    def canMakeSubsequence(self, s: str, t: str) -> bool:
        n, m = len(s), len(t)
        if n > m:
            return False

        pref = [m + 1] * (n + 1)
        pref[0] = 0
        j = 0
        for i in range(n):
            while j < m and t[j] != s[i]:
                j += 1
            if j < m:
                j += 1
                pref[i + 1] = j
            else:
                break

        r = m
        for i in range(n - 1, -1, -1):
            if pref[i] < r:
                return True

            r -= 1
            while r >= 0 and t[r] != s[i]:
                r -= 1
            if r < 0:
                break

        return False