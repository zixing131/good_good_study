

class Reader
{
    
    static readonly byte[] LUA_SIGNATURE = { 0x1b, (byte)'L', (byte)'u', (byte)'a' };
    const byte LUAC_VERSION = 0x53;
    const byte LUAC_FORMAT = 0;
    static readonly byte[] LUAC_DATA = { 0x19, 0x93, (byte)'\r', (byte)'\n', 0x1a, (byte)'\n' };
    const byte CINT_SIZE = 4;
    const byte CSIZET_SIZE = 8;
    const byte INSTRUCTION_SIZE = 4;
    const byte LUA_INTEGER_SIZE = 8;
    const byte LUA_NUMBER_SIZE = 8;
    const long LUAC_INT = 0x5678;
    const float LUAC_NUM = 370.5f;

    const byte Tag_NIL = 0x00;
    const byte Tag_BOOLEAN = 0x01;
    const byte Tag_NUMBER = 0x03;
    const byte Tag_INTEGER = 0x13;
    const byte Tag_SHORT_STR = 0x04;
    const byte Tag_LONG_STR = 0x14;


    byte[] data;
    int pos = 0;

    public Reader(byte[] data)
    {
        this.data = data;
        this.pos = 0;
    }

    public byte readByte()
    {
        byte b = data[pos];
        pos++;
        return b;
    }
    public uint readUint32()
    {
        uint i = BitConverter.ToUInt32(data, pos);
        pos += 4;
        return i;
    }

    public ulong readUInt64()
    {
        ulong i = BitConverter.ToUInt64(data, pos);
        pos += 8;
        return i;
    }

    public long readLuaInteger()
    {
        long i = BitConverter.ToInt64(data, pos);
        pos += 8;
        return i;
    }

    public float readFloat()
    {
        float f = BitConverter.ToSingle(data, pos);
        pos += 4;
        return f;
    }

    public string readString()
    {
        int size = (int)readByte();
        if (size == 0)
        {
            return "";
        }
        if(size == 0xFF)
        {
            size = (int)readUInt64();
        } 
        string s = System.Text.Encoding.UTF8.GetString(data, pos, size - 1);
        pos += size;
        return s; 
    }

    public byte[] readBytes(int length)
    { 
        byte[] bytes = new byte[length];
        Array.Copy(data, pos, bytes, 0, length);
        pos += length;
        return bytes;
    }

    public void checkHeader()
    {
        byte[] signature = readBytes(4);
        if (!signature.SequenceEqual(LUA_SIGNATURE))
        {
            throw new Exception("not a precompiled chunk!");
        }
        byte version = readByte();
        if (version != LUAC_VERSION)
        {
            throw new Exception("version mismatch!");
        }
        byte format = readByte();
        if (format != LUAC_FORMAT)
        {
            throw new Exception("format mismatch!");
        }
        byte[] luacData = readBytes(6);
        if (!luacData.SequenceEqual(LUAC_DATA))
        {
            throw new Exception("corrupted!");
        }
        byte cintSize = readByte();
        if (cintSize != CINT_SIZE)
        {
            throw new Exception("int size mismatch!");
        }
        byte sizetSize = readByte();
        if (sizetSize != CSIZET_SIZE)
        {
            throw new Exception("size_t size mismatch!");
        }
        byte instructionSize = readByte();
        if (instructionSize != INSTRUCTION_SIZE)
        {
            throw new Exception("instruction size mismatch!");
        }
        byte luaIntegerSize = readByte();
        if (luaIntegerSize != LUA_INTEGER_SIZE)
        {
            throw new Exception("lua_Integer size mismatch!");
        }
        byte luaNumberSize = readByte();
        if (luaNumberSize != LUA_NUMBER_SIZE)
        {
            throw new Exception("lua_Number size mismatch!");
        }
        
    }

    public Prototype readProto(string parentSource)
    {
        string source = readString();
        if (source == "")
        {
            source = parentSource;
        } 
        return new Prototype
        {
            source = source,
            lineDefined = readUint32(),
            lastLineDefined = readUint32(),
            numParams = readByte(),
            isVararg = readByte(),
            maxStackSize = readByte(),
            code = readCode(),
            constants = readConstants(),
            protos = readProtos(source),
            LineInfo = readLineInfo(),
            locVars = readLocVars(),
            upvalueNames = readUpvalueNames()
        };
    }
    public uint[] readCode()
    {
        uint n = readUint32();
        uint[] code = new uint[n];
        for (int i = 0; i < n; i++)
        {
            code[i] = readUint32();
        }
        return code;
    }
    public object[] readConstants()
    {
        uint n = readUint32();
        object[] constants = new object[n];
        for (int i = 0; i < n; i++)
        {
            constants[i] = readConstant();
        }
        return constants;
    }
    public object readConstant()
    {
        byte t = readByte();
        switch (t)
        {
            case Tag_NIL:
                return null;
            case Tag_BOOLEAN:
                return readByte() != 0;
            case Tag_INTEGER:
                return readLuaInteger();
            case Tag_NUMBER:
                return readFloat();
            case Tag_SHORT_STR:
            case Tag_LONG_STR:
                return readString();
            default:
                throw new Exception("corrupted!");
        }
    }
    public Upvalue readUpvalue()
    {
        return new Upvalue
        {
            instack = readByte(),
            idx = readByte()
        };
    }
    public Prototype[] readProtos(string parentSource)
    {
        uint n = readUint32();
        Prototype[] protos = new Prototype[n];
        for (uint i = 0; i < n; i++)
        {
            protos[i] = readProto(parentSource);
        }
        return protos;
    }

    public uint[] readLineInfo()
    {
        uint n = readUint32();
        uint[] lineInfo = new uint[n];
        for (int i = 0; i < n; i++)
        {
            lineInfo[i] = readUint32();
        }
        return lineInfo;
    }
    public LocalVar[] readLocVars()
    {
        uint n = readUint32();
        LocalVar[] locVars = new LocalVar[n];
        for (int i = 0; i < n; i++)
        {
            locVars[i] = new LocalVar
            {
                varName = readString(),
                startPC = readUint32(),
                endPC = readUint32()
            };
        }
        return locVars;
    }

    public string[] readUpvalueNames()
    {
        uint n = readUint32();
        string[] upvalueNames = new string[n];
        for (int i = 0; i < n; i++)
        {
            upvalueNames[i] = readString();
        }
        return upvalueNames;
    } 

}
