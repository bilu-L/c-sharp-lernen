void BubbleSort(int[] toSort)
{
  Array.Sort(toSort);
}
/*
{
  for (int m=0; m < toSort.Length-1; m++)
  {
    for(int n = 0; n < toSort.Length - 1; n++)
    {
      if (toSort[n] > toSort[n + 1])
      {
        int tochange=toSort[n];
        toSort[n]=toSort[n+1];
        toSort[n+1]=tochange;
      }
    }
  }
}
*/

int[] mein_erstes_array = { 34, 1, 21, 3 , 5 };
BubbleSort(mein_erstes_array);
for (int i = 0; i < mein_erstes_array.Length; i++)
{
  Console.WriteLine(mein_erstes_array[i]);
}