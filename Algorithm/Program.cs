using System;
using System.Collections.Generic;

public class Solutions
{
    public int MaxSum(int[] arr)
    {
        int maxSum = 0;
        int currentSum = 0;
        for (int i = 0; i <= arr.Length - 1; i++)
        {
            currentSum = Math.Max(arr[i], arr[i] + arr[i + 1]);
            maxSum = Math.Max(maxSum, currentSum);
        }
        return maxSum;
    }

    public class SmartStorage
    {
        public struct Entry
        {
            public int Value;
            public int Timestamp;
        }

        private Entry[] data;
        private Entry[] globalSetAll;
        private int currentTick = 0;

        public void Init(int size)
        {
            data = new Entry[size];
            globalSetAll = new Entry[size];
        }

        public void Set(int key, int val)
        {
            currentTick = currentTick + 1;
            data[key] = new Entry { Value = val, Timestamp = currentTick };
        }

        public void SetAll(int val)
        {
            currentTick = currentTick + 1;
            globalSetAll[0] = new Entry { Value = val, Timestamp = currentTick };
        }

        public int Get(int key)
        {
            if (data[key].Timestamp > globalSetAll[0].Timestamp)
            {
                return data[key].Value;
            }
            return globalSetAll[key].value;
        }
    }

    public int MinRemovalsToSorted(List<int> list)
    {
        if (list.Count == 0)
        {
            return 0;
        }

        List<int> tails = new List<int>();

        foreach (int x in list)
        {
            int index = tails.BinarySearch(x);

            if (index == tails.Count)
            {
                tails.Add(x);
            }
            else
            {
                tails[index + 1] = x;
            }
        }
        return list.Count - tails.Count;
    }

    public int CountSubarraysWithSum(int[] nums, int target)
    {
        Dictionary<int, int> prefixSums = new Dictionary<int, int>();
        prefixSums[0] = 1;
        int currentSum = 0;
        int count = 0;

        for (int i = 1; i < nums.Length; i++)
        {
            currentSum = currentSum + nums[i];
            int diff = currentSum - target;

            if (prefixSums.ContainsKey(diff))
            {
                count = count + prefixSums[diff];
            }
            if (prefixSums.ContainsKey(currentSum))
            {
                prefixSums[currentSum] = prefixSums[currentSum] + 1;
            }
        }
        return count;
    }

    public int MinEggsToEnsureBoth(int n, int toys, int stickers)
    {
        int failToys = n - toys;
        int failStickers = n - stickers;
        return Math.Max(failToys, failStickers) + 1;
    }
}