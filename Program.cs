// 變數與資料類別重點整理 (C# 12, .NET 8)
// 資管系學生學習用

// 1. 變數宣告
int a;

// 2. 變數初始化
int b = 10;

// 3. 多變數同時宣告
int c, d, e;

// 4. 變數命名規則：只能用字母、數字、底線，不能以數字開頭
int myVariable1;

// 5. 大小寫有區分
int myVar = 1;
int MyVar = 2;

// 6. 變數必須先宣告才能使用
int f;
f = 5;

// 7. 變數可重新賦值
f = 20;

// 8. 常數宣告
const double PI = 3.14159;

// 9. 常數不可再賦值
// PI = 3.14; // 錯誤

// 10. 基本資料型別：整數 int
int age = 18;

// 11. 基本資料型別：浮點數 float
float height = 172.5f;

// 12. 基本資料型別：雙精度浮點數 double
double weight = 65.8;

// 13. 基本資料型別：字元 char
char grade = 'A';

// 14. 基本資料型別：布林 bool
bool isPassed = true;

// 15. 基本資料型別：字串 string
string name = "王小明";

// 16. 變數可用 var 自動推斷型別
var score = 90;

// 17. var 需立即初始化
// var x; // 錯誤

// 18. 變數作用範圍：區域變數
{
    int localVar = 100;
}

// 19. 變數作用範圍：全域變數 (在類別內宣告)
// static int globalVar = 200;

// 20. 資料型別轉換：隱含轉型
double d1 = 100; // int 轉 double

// 21. 資料型別轉換：明確轉型
int i1 = (int)3.14;

// 22. 轉型可能造成資料遺失
int i2 = (int)123.456; // 只保留整數部分

// 23. 字串轉數值
int num = int.Parse("123");

// 24. 數值轉字串
string strNum = 456.ToString();

// 25. TryParse 安全轉型
bool isInt = int.TryParse("abc", out int result);

// 26. Nullable 型別
int? optionalAge = null;

// 27. 檢查 Nullable 是否有值
if (optionalAge.HasValue)
{
    Console.WriteLine(optionalAge.Value);
}

// 28. 預設值 default
int defaultInt = default;

// 29. 字元可用 Unicode
char ch = '\u0041'; // 'A'

// 30. 字串可用插值
string info = $"姓名: {name}, 年齡: {age}";

// 31. 字串可用 + 連接
string fullName = "王" + "小明";

// 32. 字串長度
int len = name.Length;

// 33. 字串取子字串
string sub = name.Substring(0, 1);

// 34. 字串轉大寫
string upper = name.ToUpper();

// 35. 字串轉小寫
string lower = name.ToLower();

// 36. 字串比較
bool isSame = name == "王小明";

// 37. 字串包含
bool hasXiao = name.Contains("小");

// 38. 字串去除空白
string trimName = "  王小明  ".Trim();

// 39. 字串分割
string[] parts = "資管,資工,資科".Split(',');

// 40. 字串合併
string joined = string.Join("-", parts);

// 41. 變數可用於運算
int sum = age + 10;

// 42. 運算子：+ - * / %
int mod = 10 % 3;

// 43. 遞增遞減
int count = 0;
count++;
count--;

// 44. 複合指定運算子
count += 5;

// 45. 比較運算子
bool isAdult = age >= 18;

// 46. 邏輯運算子
bool canVote = age >= 20 && isPassed;

// 47. 條件運算子
string resultStr = isPassed ? "及格" : "不及格";

// 48. 變數可作為方法參數
void PrintName(string n) => Console.WriteLine(n);

// 49. 變數可作為回傳值
int GetAge() => age;

// 50. 變數可用於陣列
int[] scores = { 80, 90, 100 };
