impl Solution {
    pub fn smallest_string_with_swaps(s: String, pairs: Vec<Vec<i32>>) -> String {
        if pairs.is_empty() {
            return s;
        }

        let n = s.len();
        let bytes = s.as_bytes();
        let mut parent: Vec<usize> = (0..n).collect();
        let mut rank = vec![0u8; n];

        fn find(parent: &mut [usize], mut x: usize) -> usize {
            while parent[x] != x {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            x
        }

        fn union(parent: &mut [usize], rank: &mut [u8], x: usize, y: usize) {
            let rx = find(parent, x);
            let ry = find(parent, y);
            if rx == ry {
                return;
            }
            if rank[rx] < rank[ry] {
                parent[rx] = ry;
            } else if rank[rx] > rank[ry] {
                parent[ry] = rx;
            } else {
                parent[ry] = rx;
                rank[rx] += 1;
            }
        }

        for pair in pairs {
            union(&mut parent, &mut rank, pair[0] as usize, pair[1] as usize);
        }

        let mut groups = vec![Vec::new(); n];
        for i in 0..n {
            let root = find(&mut parent, i);
            groups[root].push(i);
        }

        let mut res = bytes.to_vec();
        for indices in groups {
            if indices.len() <= 1 {
                continue;
            }
            let mut chars: Vec<u8> = indices.iter().map(|&i| bytes[i]).collect();
            chars.sort_unstable();
            for (&idx, ch) in indices.iter().zip(chars) {
                res[idx] = ch;
            }
        }

        String::from_utf8(res).unwrap()
    }
}