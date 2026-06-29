

public struct Upvalue
{
    public byte instack;
    public byte idx;
}

public struct LocalVar
{
    public string varName;
    public uint startPC;
    public uint endPC;
}


public struct Header
{
    public byte[] signature;//签名
    public byte version;
    public byte format;
    public byte[] luacData;//luac数据
    public byte cintSize;
    public byte sizetSize;
    public byte instructionSize; 
    public byte luaIntegerSize;
    public byte luaNumberSize;
    public long luacInt;
    public float luacNum;

}

public struct Prototype
{
    public string source;//源文件名
    public uint lineDefined;//定义的行号
    public uint lastLineDefined;//最后定义的行号
    public byte numParams;//参数数量
    public byte isVararg;//是否是变长参数
    public byte maxStackSize;//最大寄存器数量
    public uint[] code;//指令列表
    public object[] constants;//常量列表 
    public Upvalue[] upvalues;//upvalue列表  
    public Prototype[] protos;//函数原型列表
    public uint[] LineInfo;//行号信息
    public LocalVar[] locVars;//局部变量列表
    public string[] upvalueNames;//upvalue名称列表

}

struct binaryChunk
{
    Header header;//头部
    byte siuzeUpvalues;//upvalue的数量
    Prototype mainFunc;//主函数原型
}

class BinaryChunk
{
    public static Prototype Undump(byte[] data)
    {
        Reader reader = new Reader(data);
        reader.checkHeader();//校验头部
        reader.readByte();//跳过upvalue的数量
        return reader.readProto("");//读取函数原型
    }
}