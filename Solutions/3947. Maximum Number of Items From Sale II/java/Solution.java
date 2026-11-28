import java.util.*;

class Solution {
    public int maximumSaleItems(int[][] items, int budget) {
        int n = items.length;

        int[] freq = new int[n + 1];
        long minPrice = Long.MAX_VALUE;
        for (int[] item : items) {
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
        List<long[]> bundles = new ArrayList<>();
        for (int[] item : items) {
            long price = item[1];
            int maxFree = multCount[item[0]] - 1;
            if (maxFree > 0 && price < limit) {
                bundles.add(new long[]{price, maxFree});
            }
        }

        bundles.sort(Comparator.comparingLong(a -> a[0]));

        long totalItems = 0;
        long remBudget = budget;

        for (long[] bundle : bundles) {
            long price = bundle[0];
            long maxFree = bundle[1];
            if (remBudget < price) {
                break;
            }
            long take = Math.min(maxFree, remBudget / price);
            remBudget -= take * price;
            totalItems += take * 2L;
        }

        totalItems += remBudget / minPrice;
        return (int) totalItems;
    }
}