impl Solution {
    pub fn nth_ugly_number(n: i32, a: i32, b: i32, c: i32) -> i32 {
        fn gcd(mut x: i64, mut y: i64) -> i64 {
            while y != 0 {
                let temp = x % y;
                x = y;
                y = temp;
            }
            x
        }

        fn lcm(x: i64, y: i64) -> i64 {
            x / gcd(x, y) * y
        }

        let (n, a, b, c) = (n as i64, a as i64, b as i64, c as i64);
        let ab = lcm(a, b);
        let bc = lcm(b, c);
        let ac = lcm(a, c);
        let abc = lcm(ab, c);

        let count = |x: i64| x / a + x / b + x / c - x / ab - x / bc - x / ac + x / abc;

        let (mut left, mut right) = (1_i64, 2_000_000_000_i64);
        while left < right {
            let mid = left + (right - left) / 2;
            if count(mid) >= n {
                right = mid;
            } else {
                left = mid + 1;
            }
        }

        left as i32
    }
}