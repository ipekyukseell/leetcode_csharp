public class Solution {
    public int[] Intersection(int[] nums1, int[] nums2) {
        HashSet<int> set = new HashSet<int>();
        foreach (int num in nums1)
            set.Add(num);

        List<int> result = new List<int>();
        foreach (int num in nums2) {
            
            if (set.Remove(num))
                result.Add(num);
        }

        return result.ToArray();
    }
}