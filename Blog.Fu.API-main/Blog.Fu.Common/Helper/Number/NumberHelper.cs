namespace Blog.Fu.Common.Helper.Number
{
    public static class NumberHelper
    {
        /// <summary>
        /// 获取一个随机数
        /// </summary>
        /// <param name="s"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public static int GetInt(int s, int end)
        {
            Random r = new();
            return r.Next(s, end);
        }
    }
}
