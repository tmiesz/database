internal static class ConstantsPrinter
{
    public static void Print(TreeLayout layout)
    {
        Console.WriteLine("Constants:");
        Console.WriteLine($"{nameof(Row.ROW_SIZE)}: {Row.ROW_SIZE}");
        Console.WriteLine($"{nameof(NodeFormat.COMMON_NODE_HEADER_SIZE)}: {NodeFormat.COMMON_NODE_HEADER_SIZE}");
        Console.WriteLine($"{nameof(NodeFormat.LEAF_NODE_HEADER_SIZE)}: {NodeFormat.LEAF_NODE_HEADER_SIZE}");
        Console.WriteLine($"LEAF_NODE_CELL_SIZE: {layout.LeafCellSize}");
        Console.WriteLine($"{nameof(NodeFormat.LEAF_NODE_SPACE_FOR_CELLS)}: {NodeFormat.LEAF_NODE_SPACE_FOR_CELLS}");
        Console.WriteLine($"LEAF_NODE_MAX_CELLS: {layout.LeafMaxCells}");
        Console.WriteLine($"LEAF_NODE_RIGHT_SPLIT_COUNT: {layout.LeafRightSplitCount}");
        Console.WriteLine($"LEAF_NODE_LEFT_SPLIT_COUNT: {layout.LeafLeftSplitCount}");
        Console.WriteLine($"{nameof(NodeFormat.INTERNAL_NODE_HEADER_SIZE)}: {NodeFormat.INTERNAL_NODE_HEADER_SIZE}");
        Console.WriteLine($"INTERNAL_NODE_CELL_SIZE: {layout.InternalCellSize}");
        Console.WriteLine($"{nameof(NodeFormat.INTERNAL_NODE_MAX_CELLS)}: {NodeFormat.INTERNAL_NODE_MAX_CELLS}");
        Console.WriteLine($"INTERNAL_NODE_CAPACITY: {layout.InternalCapacity}");
    }
}
