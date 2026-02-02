namespace bitweiseoperation
{
  internal class Program
  {
    static int Getvalue()
    {
      bool b=false;
      if (!b)
        throw new Exception("in getvalue läuft nicht gut");

        return 55;
    }

     static void Main(string[] args)
      {
        try
        {
          int x=222/Getvalue();
        }
        catch(Exception ex)
        {
          Console.WriteLine(ex.StackTrace);
        }
      }
    }
}
