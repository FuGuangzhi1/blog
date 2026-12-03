namespace Blog.Fu.Common.Extensions;

public static partial class Extensions
{
    /// <summary>
    /// Test ExceptionFunc
    /// </summary>
    /// <param name="action"></param>
    public static void ExceptionFunc(this Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {

            Console.WriteLine(ex);
        }
    }
}
