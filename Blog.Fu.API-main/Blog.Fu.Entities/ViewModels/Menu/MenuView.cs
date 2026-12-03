namespace Blog.Fu.Entities.ViewModels.Menu
{
    public class MenuView : Tree
    {
        public Guid? MenuId { get; set; } = Guid.NewGuid();
        public string? MenuName { get; set; } = string.Empty;
        public string? Path { get; set; } = string.Empty;
        public long Level { get; set; } = 0;
        public string? Icon { get; set; } = null;
        public int Sort { get; set; } = 0;

    }

    public class Tree
    {
        public Tree()
        {
            Children = new List<MenuView>();
        }
        public Guid? ParentId { get; set; } = null;
        public IList<MenuView> Children { get; set; }
    }

}
