using System.Threading;

namespace ForbiddenWordsFinder.Services
{
    public class SingleInstance
    {
        private Mutex mutex;

        public bool IsRunning()
        {
            bool createdNew;

            mutex = new Mutex(true, "ForbiddenWordsFinderMutex", out createdNew);

            return !createdNew;
        }
    }
}