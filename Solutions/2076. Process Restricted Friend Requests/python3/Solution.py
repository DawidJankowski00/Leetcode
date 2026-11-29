class Solution:
    def friendRequests(self, n: int, restrictions: list[list[int]], requests: list[list[int]]) -> list[bool]:
        parent = list(range(n))
        rank = [0] * n

        def find(i: int) -> int:
            if parent[i] != i:
                parent[i] = find(parent[i])
            return parent[i]

        def union(root_u: int, root_v: int) -> None:
            if rank[root_u] < rank[root_v]:
                parent[root_u] = root_v
            elif rank[root_u] > rank[root_v]:
                parent[root_v] = root_u
            else:
                parent[root_v] = root_u
                rank[root_u] += 1

        result = []

        for u, v in requests:
            root_u = find(u)
            root_v = find(v)

            if root_u == root_v:
                result.append(True)
                continue

            can_be_friends = True
            for x, y in restrictions:
                root_x = find(x)
                root_y = find(y)

                if (root_x == root_u and root_y == root_v) or (root_x == root_v and root_y == root_u):
                    can_be_friends = False
                    break

            if can_be_friends:
                union(root_u, root_v)
                result.append(True)
            else:
                result.append(False)

        return result