internal static class NodeFormat
{

    public const int COMMON_NODE_HEADER_SIZE = NodeTypeSize + IsRootFlagSize + ParentPointerSize;
    public const int NODE_TYPE_OFFSET = 0;
    public const int IS_ROOT_OFFSET = NODE_TYPE_OFFSET + NodeTypeSize;
    public const int PARENT_POINTER_OFFSET = IS_ROOT_OFFSET + IsRootFlagSize;
    public const int LEAF_NODE_NEXT_LEAF_SIZE = LeafNodeNextLeafSize;
    public const int LEAF_NODE_NEXT_LEAF_OFFSET = LEAF_NODE_CELL_COUNT_OFFSET + CellCountSize;
    public const int LEAF_NODE_CELL_COUNT_OFFSET = COMMON_NODE_HEADER_SIZE;
    public const int LEAF_NODE_HEADER_SIZE = COMMON_NODE_HEADER_SIZE + CellCountSize + LEAF_NODE_NEXT_LEAF_SIZE;
    public const int LEAF_NODE_SPACE_FOR_CELLS = Constants.PAGE_SIZE - LEAF_NODE_HEADER_SIZE;

    public const int INTERNAL_NODE_NUM_KEYS_SIZE = InternalNodeNumKeysSize;
    public const int INTERNAL_NODE_NUM_KEYS_OFFSET = COMMON_NODE_HEADER_SIZE;
    public const int INTERNAL_NODE_RIGHT_CHILD_SIZE = InternalNodeChildPointerSize;
    public const int INTERNAL_NODE_RIGHT_CHILD_OFFSET = COMMON_NODE_HEADER_SIZE + INTERNAL_NODE_NUM_KEYS_SIZE;
    public const int INTERNAL_NODE_HEADER_SIZE = COMMON_NODE_HEADER_SIZE + INTERNAL_NODE_NUM_KEYS_SIZE + INTERNAL_NODE_RIGHT_CHILD_SIZE;
    public const int INTERNAL_NODE_CELL_CHILD_SIZE = InternalNodeChildPointerSize;
    public const int INTERNAL_NODE_KEY_OFFSET = INTERNAL_NODE_CELL_CHILD_SIZE;
    public const int INTERNAL_NODE_MAX_CELLS = 3;

    private const int NodeTypeSize = 1;
    private const int IsRootFlagSize = 1;
    private const int ParentPointerSize = 4;
    private const int CellCountSize = 4;
    private const int InternalNodeNumKeysSize = 4;
    private const int InternalNodeChildPointerSize = 4;
    private const int LeafNodeNextLeafSize = 4;
}
