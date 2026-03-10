using System;
using System.Collections.Generic;
using System.Text;

namespace UniqueNumOfOccurrences
{
    public class UniqueNumOfOccSolution
    {
        /*\
         *Given an array of integers arr, return true if the number of occurrences of each value in the array is unique or false otherwise.
            Example 1:

            Input: arr = [1,2,2,1,1,3]
            Output: true
            Explanation: The value 1 has 3 occurrences, 2 has 2 and 3 has 1. No two values have the same number of occurrences.
            Example 2:

            Input: arr = [1,2]
            Output: false
            Example 3:

            Input: arr = [-3,0,1,-3,1,1,1,-3,10,0]
            Output: true
 
         */
        public bool UniqueOccurrences(int[] arr)
        {
            Dictionary<int, int> nums = new Dictionary<int, int>();
            for (int i = 0; i < arr.Length; i++)
            {
                if (nums.ContainsKey(arr[i]))
                {
                    nums[arr[i]]++;
                }
                else
                {
                    nums.Add(arr[i], 1);
                }

            }

            for (int i = 0; i < nums.Count; i++) {

                for (int j = i+1; j < nums.Count; j++)
                {
                    if (nums.Values.ElementAt(i) == nums.Values.ElementAt(j))
                    {
                        return false;
                    }

                }
            }

            return true;
        }
    }
}
