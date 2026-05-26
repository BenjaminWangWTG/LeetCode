public class Solution {
    public int Search(int[] nums, int target) {
        if (nums.Length == 0 || nums is null) {
            return -1;
        }

        if (nums.Length == 1) {
            return nums[0] == target? 0 : -1;
        }

        int left = 0;
        int right = nums.Length - 1;
        while (left < right) {
            if (nums[left] > target) {
                return -1;
            }
            
            if (nums[right] < target) {
                return -1;
            }

            if (nums[left] == target) {
                return left;
            }

            if (nums[right] == target) {
                return right;
            }

            int mid = (left + right)/2;

            if (nums[mid] == target) {
                return mid;
            }

            if (nums[mid] > target) {
                right = mid - 1;
                continue;
            }

            if (nums[mid] < target) {
                left = mid + 1;
                continue;
            }
        }
        return -1;
    }
}

public static class Program
{
    public static void Main()
    {
        var solution = new Solution();
        var result = solution.Search(new int[] {-1,0,3,5,9,12}, 2);
        Console.WriteLine(result);
    }
}