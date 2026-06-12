using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace multithreading_sleep
{
    class myclass
    {
        public void method1()
        {
            for(int i = 0; i < 10; i++)
            {
                Console.WriteLine(Thread.CurrentThread.Name+"is going to sleep"+i);
                Thread.Sleep(new TimeSpan(0,0,20));
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass james= new myclass();
            ThreadStart tstart = new ThreadStart(james.method1);
            Thread praveen = new Thread(tstart);
            praveen.Name = "sleep thread";
            praveen.Start();
        }
    }
}
