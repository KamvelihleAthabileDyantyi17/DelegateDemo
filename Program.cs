using System;

namespace DelegateDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            DelegateWorker worker = new DelegateWorker();
            worker.RunAsyncDelegate();
        }
    }
}
