impl Solution {
    pub fn max_product(nums: Vec<i32>) -> i64 {
        let (mut n1, mut n2) = (0u32, 0u32);
        for v in nums {
            let x = v.unsigned_abs();
            if x > n1 {
                n2 = n1;
                n1 = x;
            } else if x > n2 {
                n2 = x;
            }
        }
        (n1 as i64) * (n2 as i64) * 100_000
    }
}