using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace filedownloaddemo
{
    public delegate void StartCallback(string filename);

    public delegate void ProgressCallback(int percentage);

    public delegate void CompletionCallback(string filename, bool success);

    internal class Program
    {
        static void OnDownloadStart(string filename)
        {
            Console.WriteLine($"{filename} download has started");
        }
        static void OnDownloadProgress(int percentage)
        {
            Console.WriteLine($"{percentage}% finished");
        }
        static void OnDownloadComplete(string filename, bool success)
        {
            Console.WriteLine($"{filename} download is {success}");
        }
        static void Main(string[] args)
        {
            StartCallback start = OnDownloadStart;
            ProgressCallback progress = OnDownloadProgress;
            CompletionCallback completion = OnDownloadComplete;
            FileDownloader fileDownloader = new FileDownloader();
            fileDownloader.Download("helloword.txt", start, progress, completion);
            Console.ReadLine();
        }
    }
}