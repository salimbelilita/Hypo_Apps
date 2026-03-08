using System;

namespace Aemsoft.Hypo.Security
{
   
    public class Base64Encoder
    {
        char[] source;
        int length, length2;
        int blockCount;
        int paddingCount;

        public Base64Encoder( char[] input )
        {
            source = input;
            length = input.Length;
            if ( ( length % 3 ) == 0 )
            {
                paddingCount = 0;
                blockCount = length / 3;
            }
            else
            {
                paddingCount = 3 - ( length % 3 );//need to add padding
                blockCount = ( length + paddingCount ) / 3;
            }
            length2 = length + paddingCount;//or blockCount *3
        }

        public char[] GetEncoded( )
        {
            char[] source2;
            source2 = new char[length2];
            //copy data over insert padding
            for ( int x = 0; x < length2; x++ )
            {
                if ( x < length )
                {
                    source2[x] = source[x];
                }
                else
                {
                    source2[x] = (char)0;
                }
            }

            char b1, b2, b3;
            char temp, temp1, temp2, temp3, temp4;
            char[] buffer = new char[blockCount * 4];
            char[] result = new char[blockCount * 4];
            for ( int x = 0; x < blockCount; x++ )
            {
                b1 = source2[x * 3];
                b2 = source2[x * 3 + 1];
                b3 = source2[x * 3 + 2];

                temp1 = (char)( ( b1 & 252 ) >> 2 );//first

                temp = (char)( ( b1 & 3 ) << 4 );
                temp2 = (char)( ( b2 & 240 ) >> 4 );
                temp2 += temp; //second

                temp = (char)( ( b2 & 15 ) << 2 );
                temp3 = (char)( ( b3 & 192 ) >> 6 );
                temp3 += temp; //third

                temp4 = (char)( b3 & 63 ); //fourth

                buffer[x * 4] = temp1;
                buffer[x * 4 + 1] = temp2;
                buffer[x * 4 + 2] = temp3;
                buffer[x * 4 + 3] = temp4;

            }

            for ( int x = 0; x < blockCount * 4; x++ )
            {
                result[x] = sixbit2char( buffer[x] );
            }

            //covert last "A"s to "=", based on paddingCount
            switch ( paddingCount )
            {
                case 0: break;
                case 1: result[blockCount * 4 - 1] = '='; break;
                case 2: result[blockCount * 4 - 1] = '=';
                    result[blockCount * 4 - 2] = '=';
                    break;
                default: break;
            }
            return result;
        }

        private char sixbit2char( char b )
        {
            char[] lookupTable = new char[64]
          {  'A','B','C','D','E','F','G','H','I','J','K','L','M',
            'N','O','P','Q','R','S','T','U','V','W','X','Y','Z',
            'a','b','c','d','e','f','g','h','i','j','k','l','m',
            'n','o','p','q','r','s','t','u','v','w','x','y','z',
            '0','1','2','3','4','5','6','7','8','9','+','/'};

            if ( ( b >= 0 ) && ( b <= 63 ) )
            {
                return lookupTable[(int)b];
            }
            else
            {
                //should not happen;
                return ' ';
            }
        }
    }
}