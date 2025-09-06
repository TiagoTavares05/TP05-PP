using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Primos
{
    class Program
    {

        public static bool isPrimo(int x)
        {
            int f = x/2 + 1;
            for (int i=2;i<f;++i)
                if (x%i == 0) return false;
            return true;
        }

        public static void procPrimos()
        {
            int k = 0;
            for (int i = 1; i < 150000; ++i)
                if (isPrimo(i)) ++k;
        }

        public static void procPrimos2()
        {
            int k = 0;
            for (int i = 150001; i < 230000; ++i)
                if (isPrimo(i)) ++k;
        }

        public static void procPrimos3()
        {
            
            int k = 0;
            for (int i = 230001; i < 300000; ++i)
                if (isPrimo(i)) ++k;
        }
        static void Main(string[] args)
        {
            DateTime hinicio, hfim;
            hinicio = DateTime.Now;
            Console.WriteLine("Começou em.: " + hinicio.ToString("MM/dd/yyyy hh:mm:ss.fff tt"));
            Parallel.Invoke(
               new Action(procPrimos),
               new Action(procPrimos),
               new Action(procPrimos)
            );
            hfim = DateTime.Now;
            Console.WriteLine("Terminou em: " + hfim.ToString("MM/dd/yyyy hh:mm:ss.fff tt"));
            Console.ReadKey();
        }

    }
}
