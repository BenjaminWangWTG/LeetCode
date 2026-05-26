public class Solution {
    public int MySqrt(int x) {
        if (x == 0) {
            return 0;
        }

        if (x == 1) {
            return 1;
        }

        int left = 0;
        int right = 46340; // Max int square root

        if (x >= right*right) {
            return right;
        }

        while (left < right) {
            // left*left <= x <= right*right
            if (left * left == x) {
                return left;
            }

            if (right * right == x) {
                return right;
            }

            // l*l < x < r*r
            if (right == left + 1) {
                // round down
                return left;
            }

            int mid = (left + right)/2;
            int msqr = mid*mid;
            if (msqr == x) {
                return mid;
            }

            if (msqr > x) {
                right = mid;
                continue;
            }

            if (msqr < x) {
                left = mid;
                continue;
            }
        }

        return left;
    }
}