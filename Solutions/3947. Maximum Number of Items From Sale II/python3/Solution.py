from typing import List


class Solution:
    def maximumSaleItems(self, items: List[List[int]], budget: int) -> int:
        n = len(items)

        freq = [0] * (n + 1)
        for factor, _ in items:
            freq[factor] += 1

        mult_count = [0] * (n + 1)
        for f in range(1, n + 1):
            if freq[f] > 0:
                for multiple in range(f, n + 1, f):
                    mult_count[f] += freq[multiple]

        min_price = min(price for _, price in items)
        limit = 2 * min_price

        bundles = []
        for factor, price in items:
            max_free = mult_count[factor] - 1
            if max_free > 0 and price < limit:
                bundles.append((price, max_free))

        bundles.sort()

        total_items = 0
        rem_budget = budget

        for price, max_free in bundles:
            if rem_budget < price:
                break
            take = min(max_free, rem_budget // price)
            rem_budget -= take * price
            total_items += take * 2

        total_items += rem_budget // min_price
        return total_items