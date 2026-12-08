namespace Blog.Fu.API.Utilities.Tus
{
    internal class TusDiskStorageOptionHelper
    {
        public string StorageDiskPath { get; }

        public TusDiskStorageOptionHelper()
        {
            // 修改人：fgz
            // 修改时间：2026-12-08 10:55
            // 修改内容：上传中间文件从 wwwroot/tusfiles 移到 App_Data/tusfiles，
            //           避免被 UseStaticFiles 匿名直出，下载统一走带鉴权的 /files/{fileId}。
            string path = Path.Combine(Environment.CurrentDirectory, "App_Data", "tusfiles");
            if (!Directory.Exists(path))
            {
                _ = Directory.CreateDirectory(path);
            }

            StorageDiskPath = path;
        }
    }

}
