using hyjiacan.py4n;

using System.Globalization;
using System.Text.RegularExpressions;

namespace Blog.Fu.Common.Extensions;

public static partial class Extensions
{
    /// <summary>
    /// 汉字转拼音
    /// </summary>
    /// <param name="string"></param>
    /// <returns></returns>
    public static string ToPinYin(this string @string)
    {
        return Pinyin4Net.GetPinyin(@string, PinyinFormat.WITH_TONE_MARK);
    }

    public static string ToStringByArray(this IEnumerable<char> c)
    {
        return string.Join("", c);
    }

    public static string ToStringByArray(this IEnumerable<string> s)
    {
        return string.Join("", s);
    }
    static bool IsNumber(this string number)
    {
        return sourceArray0.Contains(number);
    }
    static bool IsOperator(this string @string)
    {
        return sourceArray.Contains(@string);
    }
    static int GetLea(this string @operator)
    {
        return (@operator is "+" or "-") ? 1 : (@operator is "*" or "/" or "%") ? 2 : 0;
    }

    /// <summary>
    /// 计算器 加减乘除括号运行(英文括号)
    /// </summary>
    /// <param name="expressString"></param>
    /// <returns></returns>
    public static decimal Calculator(this string expressString)
    {
        string[] express = MyRegex().Replace(expressString, string.Empty).Select(x => x.ToString()).ToArray();
        (List<string> suffixExpression, Stack<string> symbolStack) = (new List<string>(), new Stack<string>());

        Func<string, decimal> toDecimal = Convert.ToDecimal;
        (string itemNumber, string itemSymbol) = (string.Empty, string.Empty);
        for (int i = 0; i < express.Length; i++)
        {
            string expres = express[i];
            switch (expres)
            {
                case "(":
                    symbolStack.Push(expres);
                    break;
                case ")":
                    while (symbolStack.Count != 0 && symbolStack.First() != "(")
                    {
                        suffixExpression.Add(symbolStack.Pop());
                    }
                    _ = symbolStack.Pop();
                    break;
                default:
                    if (IsNumber(expres))
                    {
                        itemNumber += expres;
                        if (i == express.Length - 1)
                        {
                            suffixExpression.Add(itemNumber);
                            itemNumber = string.Empty;
                        }
                        else if (express[i + 1] == ")")
                        {
                            suffixExpression.Add(itemNumber);
                            itemNumber = string.Empty;
                        }
                    }
                    else
                    {
                        if (itemNumber != string.Empty)
                        {
                            suffixExpression.Add(itemNumber);
                        }

                        (itemNumber, itemSymbol) = (string.Empty, expres);
                        if (symbolStack.Count == 0 || symbolStack.First() == "(" || GetLea(itemSymbol) > GetLea(symbolStack.First()))
                        {
                            symbolStack.Push(itemSymbol);
                        }
                        else
                        {
                            suffixExpression.Add(symbolStack.Pop());
                            if (symbolStack.Count == 0 || symbolStack.First() == "(" || GetLea(itemSymbol) > GetLea(symbolStack.First()))
                            {
                                symbolStack.Push(itemSymbol);
                            }
                            else
                            {
                                while (GetLea(itemSymbol) <= GetLea(symbolStack.Last()))
                                {
                                    suffixExpression.Add(symbolStack.Pop());
                                    if (symbolStack.Count == 0)
                                    {
                                        symbolStack.Push(itemSymbol);
                                        break;
                                    }
                                }
                            }
                        }
                        itemSymbol = string.Empty;
                    }
                    break;
            }
        }
        suffixExpression.AddRange(symbolStack);
        IEnumerable<string> numberList = [];
        foreach (string suffix in suffixExpression)
        {
            if (!suffix.IsOperator())
            {
                numberList = numberList.Append(suffix);
            }
            else
            {
                var lastNumber = toDecimal( numberList.Last());
                var twoNumber = toDecimal(numberList.SkipLast(1).Last());
                string resultNumber = (suffix switch
                {
                    "+" => lastNumber + twoNumber,
                    "-" => twoNumber - lastNumber,
                    "*" => lastNumber * twoNumber,
                    "/" => lastNumber / twoNumber,
                    _ => lastNumber % twoNumber,
                }).ToString(CultureInfo.InvariantCulture);
                numberList = numberList.SkipLast(2).Append(resultNumber);
            }
        }
        return toDecimal(numberList.First());
    }

    private static readonly string[] sourceArray0 = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "."];
    private static readonly string[] sourceArray = ["+", "-", "*", "/", "%"];

    [GeneratedRegex(@"\s/g")]
    private static partial Regex MyRegex();
}
