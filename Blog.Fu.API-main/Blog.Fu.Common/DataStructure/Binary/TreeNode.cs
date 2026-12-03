namespace Blog.Fu.Common.DataStructure.Binary;

public class TreeNode<TData>
{
    public TData Data { get; set; } = default!;
    public TreeNode<TData>? LeftNode { get; set; }
    public TreeNode<TData>? RightNode { get; set; }

}
