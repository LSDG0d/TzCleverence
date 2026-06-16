namespace TzCleverence.Services
{
    public static class SecondTask
    {
        private static int _count;
        private static readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

        public static int GetCount()
        {
            _lock.EnterReadLock();
            try
            {
                return _count;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
        public static bool AddToCount(int value)
        {
            _lock.EnterWriteLock();
            try
            {
                _count += value;
                return true;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }
    }
}
