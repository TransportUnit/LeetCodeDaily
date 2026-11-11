using LeetCodeDaily.Core;

namespace _3693.Climbing_Stairs_II;

public class Solution
{
    [ResultGenerator]
    public int ClimbStairs(int n, int[] costs)
    {
        // n = 5 -> 6 steps, from 0 to 5
        // cost[0] = cost of step 1
        // cost[1] = cost of step 2
        // cost[2] = cost of step 3
        // cost[3] = cost of step 4
        // cost[4] = cost of step 5

        // step 0 does not cost anything

        // step 5 can be reached from steps 4, 3, and 2

        // cost of jumping from 4 to 5 =
        // dp[5 - 1] = 
        //   min(
        //     cost[5 - 1] + (5 - 4)² + dp[4 - 1],
        //     cost[5 - 1] + (5 - 3)² + dp[3 - 1],
        //     cost[5 - 1] + (5 - 2)² + dp[2 - 1]
        //     )

        var dp = new int[n + 1];

        for (int i = 1; i <= n; i++)
        {
            int[] inds = new int[]
            {
                i - 1,
                i - 2,
                i - 3,
            };

            int[] mins = new int[]
            {
                int.MaxValue,
                int.MaxValue,
                int.MaxValue,
            };

            for (int k = 0; k < 3; k++)
            {
                if (inds[k] < 0)
                {
                    continue;
                }

                mins[k] = costs[i - 1] + ((k + 1) * (k + 1)) + dp[inds[k]];
            }

            dp[i] = mins.Min();
        }

        return dp[n];
    }

    [ResultGenerator(ApproachIndex = 1)]
    public int ClimbStairsFaster(int n, int[] costs)
    {
        Span<int> dp = stackalloc int[n + 3];

        dp[0] = 200_000;
        dp[1] = 200_000;

        // i = 3 -> index 1
        // i = 2 -> index 0
        for (int i = 3; i <= n + 2; i++)
        {
            dp[i] =
                costs[i - 3] +
                Math.Min(Math.Min(dp[i - 1] + 1, dp[i - 2] + 4), dp[i - 3] + 9);
        }

        return dp[n + 2];
    }
}