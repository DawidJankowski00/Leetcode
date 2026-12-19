class Solution:
    def isPrefixString(self, s: str, words: list[str]) -> bool:
        i = 0
        while s and i < len(words):
            v = words[i]
            n = len(v)
            if s[:n] == v:
                s = s[n:]
                i += 1
            else:
                return False
        return len(s) == 0