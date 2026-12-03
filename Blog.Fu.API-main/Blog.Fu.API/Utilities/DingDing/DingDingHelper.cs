using System.Security.Cryptography;

namespace Blog.Fu.API.Utilities.DingDing;

/// <summary>
/// 钉钉开放平台加解密方法
/// </summary>
public class DingTalkEncryptor
{
    //private static readonly Charset CHARSET = Charset.forName("utf-8");
    //private static readonly Base64         base64  = new Base64();
    private readonly byte[] aesKey;
    private readonly string token;
    private readonly string corpId;
    /**ask getPaddingBytes key固定长度**/
    private static readonly int AES_ENCODE_KEY_LENGTH = 43;
    /**加密随机字符串字节长度**/
    private static readonly int RANDOM_LENGTH = 16;

    /**
     * 构造函数
     * @param token             钉钉开放平台上，开发者设置的token
     * @param encodingAesKey  钉钉开放台上，开发者设置的EncodingAESKey
     * @param corpId           ISV进行配置的时候应该传对应套件的SUITE_KEY，普通企业是Corpid
     * @throws DingTalkEncryptException 执行失败，请查看该异常的错误码和具体的错误信息
     */
    public DingTalkEncryptor(string token, string encodingAesKey, string corpId)
    {
        if (null == encodingAesKey || encodingAesKey.Length != AES_ENCODE_KEY_LENGTH)
        {
            throw new DingTalkEncryptException(DingTalkEncryptException.AES_KEY_ILLEGAL);
        }
        this.token = token;
        this.corpId = corpId;
        aesKey = Convert.FromBase64String(encodingAesKey + "=");
    }

    /**
     * 将和钉钉开放平台同步的消息体加密,返回加密Map
     */
    [Obsolete]
    public Dictionary<string, string> getEncryptedMap(string plaintext)
    {

        int time = DateTime.Now.Millisecond;
        return getEncryptedMap(plaintext, time);
    }

    /**
     * 将和钉钉开放平台同步的消息体加密,返回加密Map
     * @param plaintext     传递的消息体明文
     * @param timeStamp      时间戳
     * @param nonce           随机字符串
     * @return
     * @throws DingTalkEncryptException
     */
    [Obsolete]
    public Dictionary<string, string> getEncryptedMap(string plaintext, long timeStamp)
    {
        if (null == plaintext)
        {
            throw new DingTalkEncryptException(DingTalkEncryptException.ENCRYPTION_PLAINTEXT_ILLEGAL);
        }
        string nonce = Utils.getRandomStr(RANDOM_LENGTH);
        if (null == nonce)
        {
            throw new DingTalkEncryptException(DingTalkEncryptException.ENCRYPTION_NONCE_ILLEGAL);
        }

        string encrypt = this.Encrypt(nonce, plaintext);
        string signature = GetSignature(token, timeStamp.ToString(), nonce, encrypt);
        Dictionary<string, string> resultMap = new()
        {
            ["msg_signature"] = signature,
            ["encrypt"] = encrypt,
            ["timeStamp"] = timeStamp.ToString(),
            ["nonce"] = nonce
        };
        return resultMap;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="msgSignature">签名串</param>
    /// <param name="timeStamp">时间戳</param>
    /// <param name="nonce">随机串</param>
    /// <param name="encryptMsg">密文</param>
    /// <returns>解密后的原文</returns>
    /// <exception cref="DingTalkEncryptException"></exception>
    [Obsolete]
    public string getDecryptMsg(string msgSignature, string timeStamp, string nonce, string encryptMsg)
    {
        //校验签名
        string signature = GetSignature(token, timeStamp, nonce, encryptMsg);
        if (!signature.Equals(msgSignature))
        {
            throw new DingTalkEncryptException(DingTalkEncryptException.COMPUTE_SIGNATURE_ERROR);
        }
        // 解密
        string result = decrypt(encryptMsg);
        return result;
    }

    /// <summary>
    /// 对明文加密.
    /// </summary>
    /// <param name="random"></param>
    /// <param name="plaintext"> 需要加密的明文</param>
    /// <returns>加密后base64编码的字符串</returns>
    /// <exception cref="DingTalkEncryptException"></exception>
    [Obsolete]
    private string Encrypt(string random, string plaintext)
    {
        try
        {
            byte[] randomBytes = Encoding.UTF8.GetBytes(random);// random.getBytes(CHARSET);
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(plaintext);// plaintext.getBytes(CHARSET);
            byte[] lengthByte = Utils.int2Bytes(plainTextBytes.Length);
            byte[] corpidBytes = Encoding.UTF8.GetBytes(corpId);// corpId.getBytes(CHARSET);
            //MemoryStream byteStream = new MemoryStream();
            List<byte> bytestmp = new();
            bytestmp.AddRange(randomBytes);
            bytestmp.AddRange(lengthByte);
            bytestmp.AddRange(plainTextBytes);
            bytestmp.AddRange(corpidBytes);
            byte[] padBytes = PKCS7Padding.getPaddingBytes(bytestmp.Count);
            bytestmp.AddRange(padBytes);
            byte[] unencrypted = bytestmp.ToArray();

            RijndaelManaged rDel = new()
            {
                Mode = CipherMode.CBC,
                Padding = PaddingMode.Zeros,
                Key = aesKey,
                IV = aesKey.ToList().Take(16).ToArray()
            };
            ICryptoTransform cTransform = rDel.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(unencrypted, 0, unencrypted.Length);
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);

        }
        catch (Exception)
        {
            throw new DingTalkEncryptException(DingTalkEncryptException.COMPUTE_ENCRYPT_TEXT_ERROR);
        }
    }

    /*
     * 对密文进行解密.
     * @param text 需要解密的密文
     * @return 解密得到的明文
     */
    [Obsolete]
    private string decrypt(string text)
    {
        byte[] originalArr;
        try
        {
            byte[] toEncryptArray = Convert.FromBase64String(text);
            RijndaelManaged rDel = new()
            {
                Mode = CipherMode.CBC,
                Padding = PaddingMode.Zeros,
                Key = aesKey,
                IV = aesKey.ToList().Take(16).ToArray()
            };
            ICryptoTransform cTransform = rDel.CreateDecryptor();
            originalArr = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            //return System.Text.UTF8Encoding.UTF8.GetString(resultArray);

            //// 设置解密模式为AES的CBC模式
            //Cipher cipher = Cipher.getInstance("AES/CBC/NoPadding");
            //SecretKeySpec keySpec = new SecretKeySpec(aesKey, "AES");
            //IvParameterSpec iv = new IvParameterSpec(Arrays.copyOfRange(aesKey, 0, 16));
            //cipher.init(Cipher.DECRYPT_MODE, keySpec, iv);
            //// 使用BASE64对密文进行解码
            //byte[] encrypted = Base64.decodeBase64(text);
            //// 解密
            //originalArr = cipher.doFinal(encrypted);
        }
        catch (Exception)
        {
            throw new DingTalkEncryptException(DingTalkEncryptException.COMPUTE_DECRYPT_TEXT_ERROR);
        }

        string plainText;
        string fromCorpid;
        try
        {
            // 去除补位字符
            byte[] bytes = PKCS7Padding.removePaddingBytes(originalArr);
            Console.Out.WriteLine("bytes size:" + bytes.Length);

            // 分离16位随机字符串,网络字节序和corpId
            byte[] networkOrder = bytes.Skip(16).Take(4).ToArray();// Arrays.copyOfRange(bytes, 16, 20);
            for (int i = 0; i < 4; i++)
            {
                Console.Out.WriteLine("networkOrder size:" + (int)networkOrder[i]);
            }

            Console.Out.WriteLine("bytes plainText:" + networkOrder.Length + " " + JsonSerializer.Serialize(networkOrder));
            int plainTextLegth = Utils.bytes2int(networkOrder);
            Console.Out.WriteLine("bytes size:" + plainTextLegth);

            plainText = Encoding.UTF8.GetString(bytes.Skip(20).Take(plainTextLegth).ToArray()); // new String(Arrays.copyOfRange(bytes, 20, 20 + plainTextLegth), CHARSET);
            fromCorpid = Encoding.UTF8.GetString(bytes.Skip(20 + plainTextLegth).ToArray()); //new String(Arrays.copyOfRange(bytes, 20 + plainTextLegth, bytes.length), CHARSET);
            Console.Out.WriteLine("bytes plainText:" + plainText);

        }
        catch (Exception)
        {
            throw new DingTalkEncryptException(DingTalkEncryptException.COMPUTE_DECRYPT_TEXT_LENGTH_ERROR);
        }
        Console.Out.WriteLine(fromCorpid + "=====" + corpId);


        // corpid不相同的情况
        return !fromCorpid.Equals(corpId)
            ? throw new DingTalkEncryptException(DingTalkEncryptException.COMPUTE_DECRYPT_TEXT_CORPID_ERROR)
            : plainText;
    }

    /**
     * 数字签名
     * @param token         isv token
     * @param timestamp     时间戳
     * @param nonce          随机串
     * @param encrypt       加密文本
     * @return
     * @throws DingTalkEncryptException
     */
    public string GetSignature(string token, string timestamp, string nonce, string encrypt)
    {
        try
        {
            Console.Out.WriteLine(encrypt);

            string[] array = new string[] { token, timestamp, nonce, encrypt };
            Array.Sort(array, StringComparer.Ordinal);
            //var tmparray = array.ToList();
            //tmparray.Sort(new JavaStringComper());
            //array = tmparray.ToArray();
            Console.Out.WriteLine("array:" + JsonSerializer.Serialize(array));
            StringBuilder sb = new();
            for (int i = 0; i < 4; i++)
            {
                _ = sb.Append(array[i]);
            }
            string str = sb.ToString();
            Console.Out.WriteLine(str);
            //MessageDigest md = MessageDigest.getInstance("SHA-1");
            //md.update(str.getBytes());
            //byte[] digest = md.digest();
            SHA1 hash = SHA1.Create();
            Encoding encoder = Encoding.ASCII;
            byte[] combined = encoder.GetBytes(str);
            ////byte 转换
            //sbyte[] myByte = new sbyte[]
            //byte[] mySByte = new byte[myByte.Length];



            //for (int i = 0; i < myByte.Length; i++)

            //{

            //    if (myByte[i] > 127)

            //        mySByte[i] = (sbyte)(myByte[i] - 256);

            //    else

            //        mySByte[i] = (sbyte)myByte[i];

            //}

            byte[] digest = hash.ComputeHash(combined);
            StringBuilder hexstr = new();
            string shaHex = "";
            for (int i = 0; i < digest.Length; i++)
            {
                shaHex = ((int)digest[i]).ToString("x");// Integer.toHexString(digest[i] & 0xFF);
                if (shaHex.Length < 2)
                {
                    _ = hexstr.Append(0);
                }
                _ = hexstr.Append(shaHex);
            }
            return hexstr.ToString();
        }
        catch (Exception)
        {
            throw new DingTalkEncryptException(DingTalkEncryptException.COMPUTE_SIGNATURE_ERROR);
        }
    }
}


/**
* 钉钉开放平台加解密异常类
*/
public class DingTalkEncryptException : Exception
{
    /**成功**/
    public static readonly int SUCCESS = 0;
    /**加密明文文本非法**/
    public static readonly int ENCRYPTION_PLAINTEXT_ILLEGAL = 900001;
    /**加密时间戳参数非法**/
    public static readonly int ENCRYPTION_TIMESTAMP_ILLEGAL = 900002;
    /**加密随机字符串参数非法**/
    public static readonly int ENCRYPTION_NONCE_ILLEGAL = 900003;
    /**不合法的aeskey**/
    public static readonly int AES_KEY_ILLEGAL = 900004;
    /**签名不匹配**/
    public static readonly int SIGNATURE_NOT_MATCH = 900005;
    /**计算签名错误**/
    public static readonly int COMPUTE_SIGNATURE_ERROR = 900006;
    /**计算加密文字错误**/
    public static readonly int COMPUTE_ENCRYPT_TEXT_ERROR = 900007;
    /**计算解密文字错误**/
    public static readonly int COMPUTE_DECRYPT_TEXT_ERROR = 900008;
    /**计算解密文字长度不匹配**/
    public static readonly int COMPUTE_DECRYPT_TEXT_LENGTH_ERROR = 900009;
    /**计算解密文字corpid不匹配**/
    public static readonly int COMPUTE_DECRYPT_TEXT_CORPID_ERROR = 900010;

    private static readonly Dictionary<int, string> msgMap = [];
    static DingTalkEncryptException()
    {
        msgMap[SUCCESS] = "成功";
        msgMap[ENCRYPTION_PLAINTEXT_ILLEGAL] = "加密明文文本非法";
        msgMap[ENCRYPTION_TIMESTAMP_ILLEGAL] = "加密时间戳参数非法";
        msgMap[ENCRYPTION_NONCE_ILLEGAL] = "加密随机字符串参数非法";
        msgMap[SIGNATURE_NOT_MATCH] = "签名不匹配";
        msgMap[COMPUTE_SIGNATURE_ERROR] = "签名计算失败";
        msgMap[AES_KEY_ILLEGAL] = "不合法的aes key";
        msgMap[COMPUTE_ENCRYPT_TEXT_ERROR] = "计算加密文字错误";
        msgMap[COMPUTE_DECRYPT_TEXT_ERROR] = "计算解密文字错误";
        msgMap[COMPUTE_DECRYPT_TEXT_LENGTH_ERROR] = "计算解密文字长度不匹配";
        msgMap[COMPUTE_DECRYPT_TEXT_CORPID_ERROR] = "计算解密文字corpid不匹配";
    }

    private readonly int code;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="exceptionCode"></param>
    public DingTalkEncryptException(int exceptionCode) : base(msgMap[exceptionCode])
    {
        code = exceptionCode;
    }
}

/// <summary>
/// PKCS7算法的加密填充
/// </summary>
public class PKCS7Padding
{
    //private readonly static Charset CHARSET = Charset.forName("utf-8");
    private static readonly int BLOCK_SIZE = 32;

    /**
     * 填充mode字节
     * @param count
     * @return
     */
    public static byte[] getPaddingBytes(int count)
    {
        int amountToPad = BLOCK_SIZE - (count % BLOCK_SIZE);
        if (amountToPad == 0)
        {
            amountToPad = BLOCK_SIZE;
        }
        char padChr = chr(amountToPad);
        string tmp = string.Empty; ;
        for (int index = 0; index < amountToPad; index++)
        {
            tmp += padChr;
        }
        return Encoding.UTF8.GetBytes(tmp);
    }

    /**
     * 移除mode填充字节
     * @param decrypted
     * @return
     */
    public static byte[] removePaddingBytes(byte[] decrypted)
    {
        int pad = decrypted[^1];
        if (pad < 1 || pad > BLOCK_SIZE)
        {
            pad = 0;
        }
        //Array.Copy()
        byte[] output = new byte[decrypted.Length - pad];
        Array.Copy(decrypted, output, decrypted.Length - pad);
        return output;
    }

    private static char chr(int a)
    {
        byte target = (byte)(a & 0xFF);
        return (char)target;
    }

}

/**
* 加解密工具类
*/
public class Utils
{
    /**
 *
 * @return
 */
    public static string getRandomStr(int count)
    {
        string baset = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        Random random = new();
        StringBuilder sb = new();
        for (int i = 0; i < count; i++)
        {
            int number = random.Next(baset.Length);
            _ = sb.Append(baset[number]);
        }
        return sb.ToString();
    }


    /// <summary>
    /// int转byte数组,高位在前
    /// </summary>
    /// <param name="count"></param>
    /// <returns></returns>
    public static byte[] int2Bytes(int count)
    {
        byte[] byteArr = new byte[4];
        byteArr[3] = (byte)(count & 0xFF);
        byteArr[2] = (byte)((count >> 8) & 0xFF);
        byteArr[1] = (byte)((count >> 16) & 0xFF);
        byteArr[0] = (byte)((count >> 24) & 0xFF);
        return byteArr;
    }

    /**
     * 高位在前bytes数组转int
     * @param byteArr
     * @return
     */
    public static int bytes2int(byte[] byteArr)
    {
        int count = 0;
        for (int i = 0; i < 4; ++i)
        {
            count <<= 8;
            count |= byteArr[i] & 255;
        }
        return count;
    }
}
/// <summary>
/// 
/// </summary>
public class JavaStringComper : IComparer<string>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public int Compare(string? x, string? y)
    {
        return string.Compare(x, y);
    }
}


//// 测试加解密的正确性
//public class Program
//{
//    public static void Main(string[] args)
//    {
//        DingTalkEncryptor ding = new("tokenxxxx", "o1w0aum42yaptlz8alnhwikjd3jenzt9cb9wmzptgus", "dingxxxxxx");
//        Dictionary<string, string> msg = ding.getEncryptedMap("success");
//        Console.Out.WriteLine(msg);
//        //msg_signature, $data->timeStamp, $data->nonce, $data->encrypt
//        string text = ding.getDecryptMsg(msg["msg_signature"], msg["timeStamp"], msg["nonce"], msg["encrypt"]);
//        Console.Out.WriteLine(text);
//        // "msg_signature":"c01beb7b06384cf416e04930aed794684aae98c1","encrypt":"","timeStamp":,"nonce":""
//        //{"timeStamp":"1605695694141","msg_signature":"702c953056613f5c7568b79ed134a27bd2dcd8d0",
//        //"encrypt":"","nonce":"WelUQl6bCqcBa2fMc6eI"}
//        text = ding.getDecryptMsg("f36f4ba5337d426c7d4bca0dbcb06b3ddc1388fc", "1605695694141", "WelUQl6bCqcBa2fM", "X1VSe9cTJUMZu60d3kyLYTrBq5578ZRJtteU94wG0Q4Uk6E/wQYeJRIC0/UFW5Wkya1Ihz9oXAdLlyC9TRaqsQ==");
//        Console.Out.WriteLine(text);
//    }
//}