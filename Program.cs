

//1

int[] func1(int[] num)
{
    int maxSum = num[0], currentSum = num[0], currentstart = 0, start = 0, end = 0;
    for (int i = 1; i < num.Length; i++)
    {
        if (num[i] > currentSum + num[i])
        {
            currentSum = num[i];
            currentstart = i;
        }
        else
        {
            currentSum += num[i];
        }
        if (currentSum > maxSum)
        {
            maxSum = currentSum;
            start = currentstart;
            end = i;
        }
    }
    int length = end - start + 1;
    int[] res = new int[length];
    int index = 0;
    for (int j = start; j <= end; j++)
    {
        res[index++] = num[j];
    }
    return res;
}

//2

Dictionary<int, (int val, int time)> dict = new Dictionary<int, (int val, int time)>();

int GlobalTimestamp = 0, GlobalValue = 0, CurrentTime = 0;

int Get(int key)
{

    if (!dict.TryGetValue(key, out var item))
    {
        return -1;
    }
    if (item.time < GlobalTimestamp)
    {
        return GlobalValue;
    }
    return item.val;
}

void Set(int key, int value)
{
    
    CurrentTime++;
    dict[key] = (value, CurrentTime);
}

void SetAll(int value)
{
    CurrentTime++;
    GlobalValue = value;
    GlobalTimestamp = CurrentTime;
}
//3

LinkedList<int> func3(LinkedList<int> list)
{
    int[] arr = list.ToArray();
    int[] dp = new int[arr.Length];
    int[] prev = new int[arr.Length];
    for (int i = 0; i < arr.Length; i++)
    {
        dp[i] = 1;
        prev[i] = -1;
    }
    int maxLength = 1, bestEnd = 0;
    for(int i = 1; i < arr.Length; i++)
    {
        for(int j = 0; j < i; j++)
        {
            if(arr[i] >= arr[j] && dp[j] + 1 > dp[i])
            {
                dp[i] = dp[j] + 1;
                prev[i] = j;
            }
        }
        if(dp[i] > maxLength)
        {
            maxLength = dp[i];
            bestEnd = i;
        }
    }
    LinkedList<int> result = new LinkedList<int>();
    int currentIndex = bestEnd;
    while(currentIndex != -1)
    {
        result.AddFirst(arr[currentIndex]);
        currentIndex = prev[currentIndex];
    }
    return result;

}

//4
int func4(int[]arr,int x)
{
    int count = 0;
    int currentSum = 0;
    Dictionary<int, int> hashtable = new Dictionary<int, int>();
    hashtable.Add(0, 1);
    for(int i = 0; i < arr.Length; i++)
    {
      currentSum += arr[i];

        if (hashtable.ContainsKey(currentSum-x))
        {
            count += hashtable[currentSum - x];
        }
        if (hashtable.ContainsKey(currentSum))
        {
            hashtable[currentSum]++;
        }
        else
        {
            hashtable.Add(currentSum, 1);
        }
    }
    return count;

}
//5
int func5(int N,int S,int T)
{
    return Math.Max(N-T,N-S)+1;
}

