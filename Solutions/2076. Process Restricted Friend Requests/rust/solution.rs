impl Solution {
    pub fn friend_requests(n: i32, restrictions: Vec<Vec<i32>>, requests: Vec<Vec<i32>>) -> Vec<bool> {
        let n = n as usize;
        let mut parent: Vec<usize> = (0..n).collect();
        let mut members = vec![[0u64; 16]; n];
        let mut restricted = vec![[0u64; 16]; n];

        for i in 0..n {
            members[i][i >> 6] = 1u64 << (i & 63);
        }

        for r in restrictions {
            let x = r[0] as usize;
            let y = r[1] as usize;
            restricted[x][y >> 6] |= 1u64 << (y & 63);
            restricted[y][x >> 6] |= 1u64 << (x & 63);
        }

        fn find(parent: &mut [usize], mut i: usize) -> usize {
            while parent[i] != i {
                parent[i] = parent[parent[i]];
                i = parent[i];
            }
            i
        }

        let mut result = Vec::with_capacity(requests.len());

        for req in requests {
            let ru = find(&mut parent, req[0] as usize);
            let rv = find(&mut parent, req[1] as usize);

            if ru == rv {
                result.push(true);
                continue;
            }

            let conflict = (0..16).any(|k| (members[ru][k] & restricted[rv][k]) != 0);

            if conflict {
                result.push(false);
            } else {
                parent[rv] = ru;
                for k in 0..16 {
                    members[ru][k] |= members[rv][k];
                    restricted[ru][k] |= restricted[rv][k];
                }
                result.push(true);
            }
        }

        result
    }
}