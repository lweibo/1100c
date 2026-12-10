using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1100c
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hány cukor van? ");
            int cukor = int.Parse(Console.ReadLine());

            Console.Write("Hány gyerek van?");
            int gyerek = int.Parse(Console.ReadLine());

            
            int Hánycukor = cukor / gyerek;
            Console.WriteLine("Ennyi cukor"+Hánycukor);

            int Maradtcukor = cukor % gyerek;
            Console.WriteLine("Ennyi cukor maradt"+Maradtcukor);

            int összes = (Hánycukor + 1) * gyerek;
            Console.WriteLine(összes);
            Console.WriteLine(összes - cukor);











        }   

            
    }
}
