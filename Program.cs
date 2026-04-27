using System.Numerics;

internal class Program
{
    private static void Main(string[] args)
    {
        string hexValue = "aabb000000000000000000000000000000000000000000000000000000000011";

        BigInteger bigEndianValue = ConvertHexToBigEndian(hexValue);
        BigInteger littleEndianValue = ConvertHexToLittleEndian(hexValue);

        Console.WriteLine($"HEX значення: {hexValue}");
        Console.WriteLine($"Кiлькiсть байтiв: {hexValue.Length / 2}");
        Console.WriteLine($"Little-endian: {littleEndianValue}");
        Console.WriteLine($"Big-endian: {bigEndianValue}");
    }

    private static BigInteger ConvertHexToBigEndian(string hexValue)
    {
        if (hexValue.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            hexValue = hexValue.Substring(2);
        }

        if (hexValue.Length % 2 != 0)
        {
            hexValue = "0" + hexValue;
        }

        byte[] bytes = new byte[hexValue.Length / 2];
        for (int i = 0; i < bytes.Length; i++)
        {
            bytes[i] = Convert.ToByte(hexValue.Substring(i * 2, 2), 16);
        }

        System.Array.Reverse(bytes);

        byte[] positiveBytes = new byte[bytes.Length + 1];
        System.Array.Copy(bytes, positiveBytes, bytes.Length);
        positiveBytes[positiveBytes.Length - 1] = 0;

        return new BigInteger(positiveBytes);
    }

    private static BigInteger ConvertHexToLittleEndian(string hexValue)
    {
        if (hexValue.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            hexValue = hexValue.Substring(2);
        }

        if (hexValue.Length % 2 != 0)
        {
            hexValue = "0" + hexValue;
        }

        byte[] bytes = new byte[hexValue.Length / 2];
        for (int i = 0; i < bytes.Length; i++)
        {
            bytes[i] = Convert.ToByte(hexValue.Substring(i * 2, 2), 16);
        }

        byte[] positiveBytes = new byte[bytes.Length + 1];
        System.Array.Copy(bytes, positiveBytes, bytes.Length);
        positiveBytes[positiveBytes.Length - 1] = 0;

        return new BigInteger(positiveBytes);
    }
}