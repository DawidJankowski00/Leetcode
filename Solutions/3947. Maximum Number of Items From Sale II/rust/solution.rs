impl Solution {
    pub fn maximum_sale_items(items: Vec<Vec<i32>>, budget: i32) -> i32 {
        let n = items.len();

        let mut freq = vec![0usize; n + 1];
        let mut min_price = i64::MAX;
        for item in &items {
            freq[item[0] as usize] += 1;
            let p = item[1] as i64;
            if p < min_price {
                min_price = p;
            }
        }

        let mut mult_count = vec![0usize; n + 1];
        for f in 1..=n {
            if freq[f] > 0 {
                let mut multiple = f;
                while multiple <= n {
                    mult_count[f] += freq[multiple];
                    multiple += f;
                }
            }
        }

        let limit = 2i64.saturating_mul(min_price);
        let mut bundles: Vec<(i64, i64)> = Vec::new();
        for item in &items {
            let price = item[1] as i64;
            let max_free = (mult_count[item[0] as usize] as i64) - 1;
            if max_free > 0 && price < limit {
                bundles.push((price, max_free));
            }
        }

        bundles.sort_by_key(|b| b.0);

        let mut total_items: i64 = 0;
        let mut rem_budget = budget as i64;

        for (price, max_free) in bundles {
            if rem_budget < price {
                break;
            }
            let take = max_free.min(rem_budget / price);
            rem_budget -= take * price;
            total_items += take * 2;
        }

        total_items += rem_budget / min_price;
        total_items as i32
    }
}