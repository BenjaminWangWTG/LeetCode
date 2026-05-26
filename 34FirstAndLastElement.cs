public class Solution {
    public int[] SearchRange(int[] nums, int target) {
        int left = SearchLeft(nums, target);
        int right = SearchRight(nums, target);
        return new int[] {left, right};
    }

    int SearchLeft(int[] nums, int target) {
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

            // nums[left] < target <= nums[right]
            if (right == left + 1) {
                return nums[right] == target? right : -1;
            }

            int mid = (left + right)/2;
            if (nums[mid] == target) {
                right = mid;
                continue;
            }

            if (nums[mid] > target) {
                right = mid - 1;
                continue;
            }

            if (nums[mid] < target) {
                left = mid;
                continue;
            }
        }

        return -1;
    }

    int SearchRight(int[] nums, int target) {
        if (nums.Length == 0 || nums is null) {
            return -1;
        }

        if (nums.Length == 1) {
            return nums[0] == target? 0: -1;
        }

        int left = 0;
        int right = nums.Length - 1;
        while (left < right) {
            // nums[left] <= target <= nums[right]
            if (nums[right] < target) {
                return -1;
            }

            if (nums[left] > target) {
                return -1;
            }

            if (nums[right] == target) {
                return right;
            }

            // nums[left] <= target < nums[right]
            if (right == left + 1) {
                return nums[left] == target? left : -1;
            }

            int mid = (left + right)/2;
            if (nums[mid] == target) {
                left = mid;
            }

            if (nums[mid] > target) {
                right = mid;
            }

            if (nums[mid] < target) {
                left = mid + 1;
            }
        }

        return -1;
    }
}