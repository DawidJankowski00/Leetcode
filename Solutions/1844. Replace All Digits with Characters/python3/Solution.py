class Solution:
    def replaceDigits(self, s: str) -> str:
        n = len(s)
        result = ""
        for i in range(0, n):
            if i % 2 == 0:
                result += s[i]
                continue
            result += self.shift(s[i-1], int(s[i]))
        return result
    def shift(self, s: str, x: int) -> str:
        return chr(ord(s) + x)
