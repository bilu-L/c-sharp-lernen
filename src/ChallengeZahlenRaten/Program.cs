using System.Reflection.Emit;

int theNumber = new Random().Next(20);

Console.WriteLine("Lass uns das Spiel 'Zahlen raten' spielen!");
Console.WriteLine("Ich denke mir eine Zahl zwischen 0 und 20 aus.");
Console.WriteLine("Versuche meine Zahl zu erraten, oder tippe -1 um das Spiel zu beenden.");
Console.WriteLine("du hast maximal 5 Mal Gelegenkeit!");
bool keepgoing= true;
int Index=0;
while (keepgoing && Index<=4)
{
  Console.Write("denke mal, an welche Zahl denke ich?");
  int rat = Convert.ToInt32(Console.ReadLine());
  if (rat == -1 || Index==4)
  {
    keepgoing = false;
    if (rat == -1)
    {
      Console.WriteLine($"oh schade,ich habe an nummer {theNumber} gedach!");
    }
    else if (Index == 4)
    {
      Console.WriteLine("oh schade,du hast die maximalen Versuchen erreicht!");
    } 
  }
  else
  {
    Index++;
    if (rat == theNumber)
    {
      keepgoing = false;
      Console.WriteLine($"Du hast mit {Index} Versuch geschafft!");
    }
    else if (rat < theNumber)
    {
      Console.WriteLine("nein, Mein Zahl ist größer");
    }
    else if (rat > 20)
    {
      Console.WriteLine("oh, du darfst nicht größer als 20 raten");
    }
    else
    {
      Console.WriteLine("nein, Mein Zahl is kleiner!");
    }
  } 
}

