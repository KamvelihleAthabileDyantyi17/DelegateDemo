using System;

namespace DelegateDemo
{
    public class DelegateWorker
    {
        public delegate void WorkDelegate();

        public void DoWork()
        {
            Console.WriteLine("Work started");
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Work finished");
        }

        public async Task RunAsyncDelegate()
        {
            await Task.Run(() => DoWork());
        }
    }
}
