// Write a program in C# Sharp to print all unique elements in an array.

int[] arr1 = new int[] { 10, 20, 10, 30, 40, 50, 20 };
Dictionary<int, int> elementCount = new Dictionary<int, int>();

foreach (int num in arr1)
{
    if (elementCount.ContainsKey(num))
    {
        elementCount[num]++;
    }
    else
    {
        elementCount[num] = 1;
    }
}
Console.WriteLine("The unique elements in the array are:");
foreach (var keyValuePair in elementCount)
{
    if (keyValuePair.Value == 1)
    {
        Console.WriteLine(keyValuePair.Key);
    }
}