
using System.Collections;

#region Question 1
////////////////////////////////Question 1/////////////////////////////////

//Runtime: O(n)

int[] MaxSubarraySum(int[] arr)
{
    if (arr.Length == 0)
        return new int[0];
    int max = arr[0], maxIndex = 0,current = arr[0],i;
    for (i = 1; i < arr.Length; i++)
    {
        current = Math.Max(current + arr[i], arr[i]);

        if (current > max)
        {
            max = current;
            maxIndex = i;
        }

    }
    if (max == 0)
    {
        return new int[1] { 0 };
    }

    int[] tmp = new int[arr.Length];
    int n = 0;
    i = 0;
    while (max != 0)
    {
        n++;
        tmp[i++] = arr[maxIndex];
        max -= arr[maxIndex--];
    }
    int[] newArr = new int[n];
    for (i = 0; i < n; i++)
    {
        newArr[i]=tmp[n-i-1];
    }
    return newArr;

}

#endregion


#region Question 2
////////////////////////////////Question 2/////////////////////////////////

/*
Structure description:

The objects will be stored in a hash table T of size N with some hash function H
Each data in the structure will be represented as an object with fields and a key: Key, Value, UpdateTime

In addition, there will be global variables:
    Clock: global time counter for update operations.
    globalValue: Saves the value of the last SetAll.
    globalUpdate: Saves the clock time of the last SetAll.

----------------------------------------------------------------------------------
******************The Implementation of the operations is in Hash class***********
----------------------------------------------------------------------------------

Runtime:

Set(key, val):
Average case O(1) - hash table access + constant-time operations
Get(key):
Average case O(1) - hash table access + constant-time operations
SetAll(val):
O(1) – constant-time operations

 */
#endregion


#region Question 3

////////////////////////////////Question 3/////////////////////////////////

//Runtime: O(n^2)
int maxNonDecreasingSequence(LinkedList<int> list)
{
    int[] arr=new int[list.Count];
    int i = 0;
    foreach(int item in list)
    {
        arr[i++] = item;
    }
    return maxNonDecreasingSequence2(arr);
}
int maxNonDecreasingSequence2(int[] list)
{
    if (list.Length == 0)return 0;

    int[] arr=new int[list.Length];
    int globalMax = 1;
    arr[0] = 1;
    for (int i =1 ;i < arr.Length; i++)
    {
        int max = 1;
        for (int j = 0; j < i; j++)
        {
            if (list[i] >= list[j] && arr[j] + 1 > max)
                max = arr[j] + 1;
        }
        
        arr[i] = max;

        if (max > globalMax)
            globalMax = max;
    }
    return arr.Length - globalMax;
}

#endregion


#region Question 4

////////////////////////////////Question 4/////////////////////////////////

//Runtime:  O(n)
int xSums(int[] arr,int x)
{
    Dictionary<int,int> sums = new Dictionary<int,int>();
    int count = 0;
    sums.Add(0, 1);
    int sum = 0;
    for(int i = 0; i < arr.Length; i++)
    {
        sum+= arr[i];
        int t = sum - x;
        if (sums.ContainsKey(t))
        {
            count += sums[t];
        }

        if (sums.ContainsKey(sum))
            sums[sum]++;
        else
            sums.Add(sum, 1);
            
    }
    return count;
}
#endregion


#region Question 5
////////////////////////////////Question 4/////////////////////////////////

//runtime O(1)

int minEggs(int N,int S,int T)
{
    return N-Math.Min(S, T)+1;
}

#endregion



