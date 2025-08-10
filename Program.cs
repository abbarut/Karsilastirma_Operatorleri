using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Karsilastirma_Operatorleri
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int sayi1 = 15;
            int sayi2 = 20;

            bool sonuc = sayi1 == sayi2;

            sonuc = sayi1 > sayi2;

            sonuc = sayi1 != sayi2;

            sonuc = sayi1 < sayi2;  

            Console.WriteLine(sonuc);

            Console.Read();

        }
    }
}
