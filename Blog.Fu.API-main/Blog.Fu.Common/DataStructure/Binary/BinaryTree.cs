namespace Blog.Fu.Common.DataStructure.Binary;

public class BinaryTree<TData>
{
    public TreeNode<TData> TreeNode { get; } = default!;

    public BinaryTree(TData data)
    {
        TreeNode = new TreeNode<TData> { Data = data };
    }

    public void Add(TreeNode<TData> treeNode, TData left, TData right)
    {
        treeNode.Data = left;
        TreeNode.RightNode = treeNode;
        treeNode.Data = right;
        TreeNode.LeftNode = treeNode;
    }
}
