class Program
{
    // 19. readonly 變數（需在類別中宣告）
    static readonly int readonlyValue = 999;

    static void Main(string[] args)
    {
        Console.WriteLine("C# 變數與資料型別 50 範例\n");

        // 1. 變數宣告與初始化
        int num1 = 10;
        // 2. 變數命名規則
        int myNumber = 20;
        // 3. int 型別
        int intVar = 100;
        // 4. long 型別
        long longVar = 10000000000L;
        // 5. short 型別
        short shortVar = 30000;
        // 6. byte 型別
        byte byteVar = 200;
        // 7. uint 型別
        uint uintVar = 4000000000;
        // 8. ulong 型別
        ulong ulongVar = 10000000000000000000UL;
        // 9. ushort 型別
        ushort ushortVar = 65000;
        // 10. sbyte 型別
        sbyte sbyteVar = -100;
        // 11. float 型別
        float floatVar = 1.23f;
        // 12. double 型別
        double doubleVar = 1.234567;
        // 13. decimal 型別
        decimal decimalVar = 1.23456789m;
        // 14. char 型別
        char charVar = 'C';
        // 15. string 型別
        string stringVar = "Hello";
        // 16. bool 型別
        bool boolVar = true;
        // 17. var 型別自動推論
        var inferredInt = 42;
        var inferredString = "World";
        // 18. const 常數宣告
        const int CONST_VALUE = 123;
        // 19. readonly 變數（已在類別中宣告）
        Console.WriteLine($"readonlyValue: {readonlyValue}");
        // 20. 整數溢位
        int maxInt = int.MaxValue;
        int overflowInt = unchecked(maxInt + 1);
        Console.WriteLine($"整數溢位: {overflowInt}");
        // 21. 浮點數精度
        float f1 = 1.1234567f;
        float f2 = 1.1234568f;
        Console.WriteLine($"浮點數精度比較: {f1 == f2}");
        // 22. 科學記號表示法
        double sci = 6.02e23;
        Console.WriteLine($"科學記號: {sci}");
        // 23. 字元的 Unicode 編碼
        char unicodeChar = '\u03A9';
        Console.WriteLine($"Unicode 字元: {unicodeChar}");
        // 24. 字串插值
        string name = "Tom";
        int age = 18;
        Console.WriteLine($"字串插值: {name} 今年 {age} 歲");
        // 25. 字串連接
        string concat = "A" + "B";
        Console.WriteLine($"字串連接: {concat}");
        // 26. 字串長度
        Console.WriteLine($"字串長度: {concat.Length}");
        // 27. 字串轉大寫
        Console.WriteLine($"大寫: {concat.ToUpper()}");
        // 28. 字串轉小寫
        Console.WriteLine($"小寫: {concat.ToLower()}");
        // 29. 字串裁切（Substring）
        string sub = "abcdef".Substring(2, 3);
        Console.WriteLine($"Substring: {sub}");
        // 30. 字串包含（Contains）
        Console.WriteLine($"Contains: {concat.Contains("A")}");
        // 31. 字串取代（Replace）
        Console.WriteLine($"Replace: {concat.Replace("A", "Z")}");
        // 32. 字串分割（Split）
        string[] arr = "a,b,c".Split(',');
        Console.WriteLine($"Split: {arr[0]} {arr[1]} {arr[2]}");
        // 33. 字串轉數字（int.Parse, double.Parse）
        int parsedInt = int.Parse("123");
        double parsedDouble = double.Parse("3.14");
        Console.WriteLine($"Parse int: {parsedInt}, double: {parsedDouble}");
        // 34. 數字轉字串（ToString）
        string intToStr = 456.ToString();
        Console.WriteLine($"ToString: {intToStr}");
        // 35. 型別轉換（隱含、明確）
        double implicitDouble = parsedInt;
        int explicitInt = (int)parsedDouble;
        Console.WriteLine($"隱含: {implicitDouble}, 明確: {explicitInt}");
        // 36. 取得型別（GetType）
        Console.WriteLine($"型別: {parsedInt.GetType()}");
        // 37. 數值最大最小值
        Console.WriteLine($"int.MaxValue: {int.MaxValue}, int.MinValue: {int.MinValue}");
        // 38. 數學運算（+ - * / %）
        int mathA = 7, mathB = 2;
        Console.WriteLine($"加: {mathA + mathB}, 減: {mathA - mathB}, 乘: {mathA * mathB}, 除: {mathA / mathB}, 餘: {mathA % mathB}");
        // 39. 遞增遞減運算（++ --）
        int inc = 5;
        inc++;
        inc--;
        Console.WriteLine($"遞增遞減: {inc}");
        // 40. 複合指派運算（+=, -=, *=, /=, %=）
        int comp = 10;
        comp += 2;
        comp -= 1;
        comp *= 3;
        comp /= 2;
        comp %= 4;
        Console.WriteLine($"複合指派: {comp}");
        // 41. 比較運算（==, !=, >, <, >=, <=）
        Console.WriteLine($"比較: {1 == 1}, {1 != 2}, {2 > 1}, {2 < 3}, {2 >= 2}, {1 <= 2}");
        // 42. 邏輯運算（&&, ||, !）
        bool logic = (1 < 2) && (2 < 3) || !(1 > 2);
        Console.WriteLine($"邏輯運算: {logic}");
        // 43. Null 值與 Nullable 型別（int?）
        int? nullableInt = null;
        Console.WriteLine($"Nullable: {nullableInt}");
        // 44. is 運算子
        object obj = "abc";
        Console.WriteLine($"is string: {obj is string}");
        // 45. as 運算子
        string asStr = obj as string;
        Console.WriteLine($"as 運算子: {asStr}");
        // 46. default 關鍵字
        int defaultInt = default;
        Console.WriteLine($"default int: {defaultInt}");
        // 47. checked/unchecked 區塊
        int checkedOverflow = 0;
        //try { checkedOverflow = checked(int.MaxValue + 1); } catch { checkedOverflow = -1; }
        Console.WriteLine($"checked 溢位: {checkedOverflow}");
        // 48. Math 類別常用方法
        Console.WriteLine($"Abs: {Math.Abs(-10)}, Pow: {Math.Pow(2,8)}, Sqrt: {Math.Sqrt(9)}, Round: {Math.Round(2.6)}, Floor: {Math.Floor(2.9)}, Ceiling: {Math.Ceiling(2.1)}, Max: {Math.Max(1,2)}, Min: {Math.Min(1,2)}");
        // 49. Console.ReadLine 讀取輸入並轉型（註解掉避免執行卡住）
        // Console.Write("請輸入一個整數: ");
        // int inputNum = int.Parse(Console.ReadLine());
        // Console.WriteLine($"你輸入的是: {inputNum}");
        // 50. 使用下劃線分隔數字
        int big = 1_000_000;
        Console.WriteLine($"下劃線分隔: {big}");

        Console.WriteLine("\n--- 範例執行完畢，按任意鍵結束 ---");
        Console.ReadKey();
    }
}
