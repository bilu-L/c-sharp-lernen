using System.Xml.XPath;

int add(int a, int b)
{
  return a+b;
}
int output_add= add(4,2);
Console.WriteLine(output_add);
int output_add2=add(3,-4);
Console.WriteLine(output_add2);

int sub(int a, int b)
{
  return a-b;
}
int output_sub1=sub(4,2);
Console.WriteLine(output_sub1);

int multiply(int a, int b)
{
  int result=0;
  for(int Index=0;Index<b; Index++)
  {
   result=result+a;
  }
  return result;
}
int output_multiply1 = multiply(4, 2);
Console.WriteLine("the multiply1 is:"+ output_multiply1);

int divide(int a, int b)
{
  return a/b;
}
int output_divide= sub(4, 2);
Console.WriteLine("the divede is:"+ output_divide);