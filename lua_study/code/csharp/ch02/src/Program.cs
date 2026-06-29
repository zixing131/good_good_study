
class Program
{
    static void Main(string[] args)
    {
        var data = System.IO.File.ReadAllBytes(@"E:\\Users\\zixing\\Documents\\GitHub\\good_good_study\\lua_study\\code\\lua\\ch02\\hello_world.out");
        var chunk = BinaryChunk.Undump(data);
        printChunk(chunk, 0);
    }
    public static void printChunk(Prototype chunk, int indent)
    {
        string indentStr = new string(' ', indent);
        Console.WriteLine($"{indentStr}Source: {chunk.source}");
        Console.WriteLine($"{indentStr}Line Defined: {chunk.lineDefined}");
        Console.WriteLine($"{indentStr}Last Line Defined: {chunk.lastLineDefined}");
        Console.WriteLine($"{indentStr}Num Params: {chunk.numParams}");
        Console.WriteLine($"{indentStr}Is Vararg: {chunk.isVararg}");
        Console.WriteLine($"{indentStr}Max Stack Size: {chunk.maxStackSize}");
        Console.WriteLine($"{indentStr}Code: {string.Join(", ", chunk.code)}");
        Console.WriteLine($"{indentStr}Constants: {string.Join(", ", chunk.constants)}");
        Console.WriteLine($"{indentStr}Upvalues: {string.Join(", ", chunk.upvalues.Select(u => $"(instack: {u.instack}, idx: {u.idx})"))}");
        Console.WriteLine($"{indentStr}Protos:");
        foreach (var proto in chunk.protos)
        {
            printChunk(proto, indent + 2);
        }
    }
}