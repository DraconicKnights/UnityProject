namespace Utils.Core
{
    public static class BuildHelper
    {
        public static bool IsServerBuild()
        {
#if DEDICATED_SERVER 
            return true;
#else
            return false;
#endif
        }
    }
}