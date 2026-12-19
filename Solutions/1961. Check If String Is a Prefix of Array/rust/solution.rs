impl Solution {
    pub fn is_prefix_string(s: String, words: Vec<String>) -> bool {
        let mut s = s.as_str();
        let mut i = 0;

        while !s.is_empty() && i < words.len() {
            let v = words[i].as_str();
            if let Some(rest) = s.strip_prefix(v) {
                s = rest;
                i += 1;
            } else {
                return false;
            }
        }

        s.is_empty()
    }
}