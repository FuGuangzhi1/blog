using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace Blog.Fu.Blazor.Pages.Movies
{
    public class IndexModel : PageModel
    {

        public IActionResult OnPostMyMethod([FromBody] List<Test> data)
        {
            // 在这里实现你的方法逻辑
            // ...
            return new JsonResult(new { result = "success" });
        }
    }
}
public record Test(string name);