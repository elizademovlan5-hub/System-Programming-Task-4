using System;
using System.Threading;

namespace System_Programming_Task_4
{
    class Program
    {
        static SemaphoreSlim semaphore = new SemaphoreSlim(3); 
        static void Main(string[] args)
        {
            string[] videos = { "Video1", "Video2", "Video3", "Video4", "Video5" };

            foreach (var video in videos)
            {
                ThreadPool.QueueUserWorkItem(DownloadVideo, video);
            }

            Console.ReadLine();
        }

        static void DownloadVideo(object? state)
        {
            string name = state.ToString();

            Console.WriteLine($"{name} gozleyir : ");

            semaphore.Wait(); 

            try
            {
                Console.WriteLine($"{name} basladi : ");

                for (int i = 0; i <= 100; i += 25)
                {
                    Thread.Sleep(500); 
                    Console.WriteLine($"{name} - {i}%");
                }

                Console.WriteLine($"{name} bitdi\n : ");
            }
            finally
            {
                semaphore.Release(); 
            }
        }
    }
}