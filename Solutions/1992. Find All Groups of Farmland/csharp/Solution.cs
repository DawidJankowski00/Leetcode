public class Solution {
    public int[][] FindFarmland(int[][] land) {
        int m = land.Length;
        int n = land[0].Length;
        var result = new List<int[]>();

        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (land[r][c] == 1 && (r == 0 || land[r - 1][c] == 0) && (c == 0 || land[r][c - 1] == 0)) {
                    int r2 = r, c2 = c;

                    while (r2 + 1 < m && land[r2 + 1][c] == 1) {
                        r2++;
                    }
                    while (c2 + 1 < n && land[r][c2 + 1] == 1) {
                        c2++;
                    }

                    result.Add(new int[] { r, c, r2, c2 });
                }
            }
        }

        return result.ToArray();
    }
}