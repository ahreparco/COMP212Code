using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace filedownloaddemo
{
    public class FileDownloader
    {
        public void Download(string filename, StartCallback startCallback,
            ProgressCallback progressCallback, CompletionCallback completionCallback)
        {
            startCallback(filename);
            Random random = new Random();
            int progress = 0;
            while (progress <= 100)
            {
                Thread.Sleep(1000);
                progress += random.Next(0, 3);
                progressCallback(progress);
            }
            bool success = random.Next(0, 10) <= 8;
            completionCallback(filename, success);
        }
    }
}
