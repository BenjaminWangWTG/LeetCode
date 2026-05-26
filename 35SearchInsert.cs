public class Solution {
    public int SearchInsert(int[] nums, int target) {
        if (nums.Length == 0 || nums is null) {
            return 0;
        }

        if (nums.Length == 1) {
            if (nums[0] == target) {
                return 0;
            }
            
            return nums[0] > target? 0 : 1;
        }

        int left = 0;
        int right = nums.Length - 1;
        while (left < right)
        {
            if (nums[left] > target) {
                return left;
            }

            if (nums[right] < target) {
                return right + 1;
            }

            if (nums[left] == target) {
                return left;
            }

            if (nums[right] == target) {
                return right;
            }

            if (right == left + 1) {
                return right;
            }

            int mid = (left + right)/2;

            if (nums[mid] == target) {
                return mid;
            }

            if (nums[mid] > target) {
                right = mid - 1;
            }

            if (nums[mid] < target) {
                left = mid;
            }
        }

        return left + 1;
    }
}