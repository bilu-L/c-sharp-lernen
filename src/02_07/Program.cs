namespace ValueReferenceType
{
  internal class Program
  {
    class ClassPoint
    {
      public int X;
      public int Y;
    }

    struct StructPoint
    {
      public int X;
      public int Y;
    }  
  
     static void Main(string[] args)
      {
        int i = 42;
        ClassPoint cp=new ClassPoint();
        cp.X=42;
        cp.Y=43;

        StructPoint pt=new StructPoint();
        sp.X= 43;
        sp.Y=43;
        
        foo(sp,cp);
        Console.WriteLine($"cp:{cp.X}");
        Console.WriteLine($"sp:{sp.X}");
      }
      static void foo(StructPoint sp, ClassPoint cp)
      {
        sp.X=12345;
        cp.X=73737373;
      }
      
  }
}

