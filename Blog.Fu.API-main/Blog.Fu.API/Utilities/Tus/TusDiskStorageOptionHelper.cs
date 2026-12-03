namespace Blog.Fu.API.Utilities.Tus
{
    internal class TusDiskStorageOptionHelper
    {
        public string StorageDiskPath { get; }

        public TusDiskStorageOptionHelper()
        {
            string path = Path.Combine(Environment.CurrentDirectory, "wwwroot", "tusfiles");
            if (!Directory.Exists(path))
            {
                _ = Directory.CreateDirectory(path);
            }

            StorageDiskPath = path;
        }
    }

}
