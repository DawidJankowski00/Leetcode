impl Solution {
    pub fn minimum_buckets(hamsters: String) -> i32 {
        let bytes = hamsters.as_bytes();
        let n = bytes.len();
        let mut buckets = 0;
        let mut i = 0;

        while i < n {
            if bytes[i] == b'H' {
                if i + 1 < n && bytes[i + 1] == b'.' {
                    buckets += 1;
                    i += 3;
                } else if i > 0 && bytes[i - 1] == b'.' {
                    buckets += 1;
                    i += 1;
                } else {
                    return -1;
                }
            } else {
                i += 1;
            }
        }

        buckets
    }
}