use std::collections::VecDeque;

impl Solution {
    pub fn sort_items(n: i32, m: i32, mut group: Vec<i32>, before_items: Vec<Vec<i32>>) -> Vec<i32> {
        let n = n as usize;
        let mut group_id = m as usize;

        for i in 0..n {
            if group[i] == -1 {
                group[i] = group_id as i32;
                group_id += 1;
            }
        }

        let mut item_graph = vec![Vec::new(); n];
        let mut item_indegree = vec![0usize; n];

        let mut group_graph = vec![Vec::new(); group_id];
        let mut group_indegree = vec![0usize; group_id];

        for curr in 0..n {
            for &prev in &before_items[curr] {
                let prev = prev as usize;
                item_graph[prev].push(curr);
                item_indegree[curr] += 1;

                let prev_g = group[prev] as usize;
                let curr_g = group[curr] as usize;
                if prev_g != curr_g {
                    group_graph[prev_g].push(curr_g);
                    group_indegree[curr_g] += 1;
                }
            }
        }

        let item_order = Self::topo_sort(&item_graph, &mut item_indegree);
        let group_order = Self::topo_sort(&group_graph, &mut group_indegree);

        if item_order.is_empty() || group_order.is_empty() {
            return Vec::new();
        }

        let mut ordered_groups = vec![Vec::new(); group_id];
        for item in item_order {
            ordered_groups[group[item] as usize].push(item as i32);
        }

        let mut result = Vec::with_capacity(n);
        for g in group_order {
            result.extend_from_slice(&ordered_groups[g]);
        }

        result
    }

    fn topo_sort(graph: &[Vec<usize>], indegree: &mut [usize]) -> Vec<usize> {
        let mut queue = VecDeque::new();
        for (i, &deg) in indegree.iter().enumerate() {
            if deg == 0 {
                queue.push_back(i);
            }
        }

        let mut order = Vec::with_capacity(graph.len());
        while let Some(node) = queue.pop_front() {
            order.push(node);
            for &neighbor in &graph[node] {
                indegree[neighbor] -= 1;
                if indegree[neighbor] == 0 {
                    queue.push_back(neighbor);
                }
            }
        }

        if order.len() == graph.len() {
            order
        } else {
            Vec::new()
        }
    }
}