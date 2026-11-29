internal class TreeLayout(int keySize, int valueSize, int internalMaxCells)
{
    public int KeySize { get; } = keySize;
    public int ValueSize { get; } = valueSize;
    public int InternalMaxCells { get; } = internalMaxCells;

    public int LeafCellSize => KeySize + ValueSize;
    public int LeafValueOffset => KeySize;
    public int LeafMaxCells => NodeFormat.LEAF_NODE_SPACE_FOR_CELLS / LeafCellSize;

    public int LeafRightSplitCount => (LeafMaxCells + 1) / 2;
    public int LeafLeftSplitCount => LeafMaxCells + 1 - LeafRightSplitCount;

    public int InternalCellSize => NodeFormat.INTERNAL_NODE_CELL_CHILD_SIZE + KeySize;
    public int InternalCapacity => (Constants.PAGE_SIZE - NodeFormat.INTERNAL_NODE_HEADER_SIZE) / InternalCellSize;
}
