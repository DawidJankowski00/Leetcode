impl Solution {
    pub fn replace_digits(s: String) -> String {
        let bytes = s.as_bytes();
        let mut result = String::with_capacity(s.len());

        for i in 0..bytes.len() {
            if i % 2 == 0 {
                result.push(bytes[i] as char);
                continue;
            }
            let x = bytes[i] - b'0';
            result.push(Self::shift(bytes[i - 1], x));
        }

        result
    }

    fn shift(c: u8, x: u8) -> char {
        (c + x) as char
    }
}