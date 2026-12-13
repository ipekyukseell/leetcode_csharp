public class Solution {
    public int[] Intersection(int[] nums1, int[] nums2) {
        Array.Sort(nums1);
        Array.Sort(nums2);

        List<int> result = new List<int>();
        int i = 0, j = 0;

        while (i < nums1.Length && j < nums2.Length) {
            if (nums1[i] < nums2[j]) {
                i++;
            } else if (nums1[i] > nums2[j]) {
                j++;
            } else {
               
                if (result.Count == 0 || result[result.Count - 1] != nums1[i])
                    result.Add(nums1[i]);
                i++;
                j++;
            }
        }

        return result.ToArray();
    }
}