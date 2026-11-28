using System;
using System.Collections.Generic;

public class Solution {
    public int MaximumSaleItems(int[][] items, int budget) {
        int n = items.Length;

        int[] freq = new int[n + 1];
        long minPrice = long.MaxValue;
        foreach (var item in items) {
            freq[item[0]]++;
            if (item[1] < minPrice) {
                minPrice = item[1];
            }
        }

        int[] multCount = new int[n + 1];
        for (int f = 1; f <= n; f++) {
            if (freq[f] > 0) {
                for (int multiple = f; multiple <= n; multiple += f) {
                    multCount[f] += freq[multiple];
                }
            }
        }

        long limit = 2L * minPrice;
        var bundles = new List<(long price, long maxFree)>();
        foreach (var item in items) {
            long price = item[1];
            int maxFree = multCount[item[0]] - 1;
            if (maxFree > 0 && price < limit) {
                bundles.Add((price, maxFree));
            }
        }

        bundles.Sort((a, b) => a.price.CompareTo(b.price));

        long totalItems = 0;
        long remBudget = budget;

        foreach (var (price, maxFree) in bundles) {
            if (remBudget < price) {
                break;
            }
            long take = Math.Min(maxFree, remBudget / price);
            remBudget -= take * price;
            totalItems += take * 2L;
        }

        totalItems += remBudget / minPrice;
        return (int) totalItems;
    }
}