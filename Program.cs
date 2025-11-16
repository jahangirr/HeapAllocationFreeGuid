namespace HeapAllocationFreeGuid
{
    static class BaseStringConvertToGuid
    {
        public static bool CreationFromBaseString(ReadOnlySpan<char> baseString , out Guid guid)
        {
            // size = 16;
            int byteSize = 16;
            Span<byte> output = stackalloc  byte[byteSize];
            // 24/4 = 6;
            int totalQuad = 6;
            int loopIndex = 0;
            int outIndex = 0;
            for( int i = 0; i < totalQuad; i++ )
            {
                char ch0 = readCharValue(baseString, loopIndex++);
                char ch1 = readCharValue(baseString, loopIndex++);
                char ch2 = readCharValue(baseString, loopIndex++);
                char ch3 = readCharValue(baseString, loopIndex++);
                getValueMapFromBaseStringChar(ch0, out byte value1);
                getValueMapFromBaseStringChar(ch1, out byte value2);
                getValueMapFromBaseStringChar(ch2, out byte value3);
                getValueMapFromBaseStringChar(ch3, out byte value4);

                if(outIndex<16)
                {
                    output[outIndex++] = (byte)( value1);
                }
                if (outIndex < 16)
                {
                    output[outIndex++] = (byte)(value2 << 2 | value3 >> 4);
                }

                if (outIndex < 16)
                {
                    output[outIndex++] = (byte)(value4 << 6);
                }

            }
            
            guid = new Guid(output);
            return true;
        }

        public static char readCharValue(ReadOnlySpan<char> chars , int index)
        {
            return  index > chars.Length  ? '=': chars[index];
        }

        public static bool getValueMapFromBaseStringChar(char c , out byte value)
        {
            if (c == '=')
            {
                value = 0;
                return true;
            }
            if (c >= 'A' && c <= 'Z') { value = (byte)(c - 'A'); return true; }      
            if (c >= 'a' && c <= 'z') { value = (byte)(c - 'a' + 26); return true; }  
            if (c >= '0' && c <= '9') { value = (byte)(c - '0' + 52); return true; }  
            if (c == '+' || c == '-') { value = 62; return true; } 
            if (c == '/' || c == '_') { value = 63; return true; } 

            value = 0;
            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string base64Url = "zQ3+7j2dT3q7i0q9h3N2Vg"; // sring length 22
            base64Url = base64Url.Length == 22 ? base64Url + "==" : base64Url;
            if (BaseStringConvertToGuid.CreationFromBaseString(base64Url.AsSpan() , out Guid guid))
            {
                Console.WriteLine(guid.ToString());

            }
            else
            {
                Console.WriteLine("error");
            }

            Console.ReadLine();
            
        }
    }
}
