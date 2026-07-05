using System.Diagnostics;
namespace NagyBead;


class Program
{
    static void Main(string[] args)
    {
        Tundra tundra = new Tundra();
        tundra.start(@"..\..\..\testInput.txt");
    }
}
