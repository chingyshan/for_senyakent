using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HolstedMetricsAnalyzer
{
    public partial class Form1 : Form
    {
        // Конструктор
        public Form1()
        {
            InitializeComponent();
        }

        // Обработчик кнопки анализа
        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            try
            {
                string code = txtCodeInput.Text;
                var analyzer = new HolstedAnalyzer();
                var result = analyzer.Analyze(code);

                DisplayResults(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при анализе: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Отображение результатов
        private void DisplayResults(HolstedResult result)
        {
            // Очистка таблиц
            dgvOperators.Rows.Clear();
            dgvOperands.Rows.Clear();

            // Заполнение таблицы операторов
            foreach (var op in result.Operators.OrderByDescending(x => x.Value))
            {
                dgvOperators.Rows.Add(op.Key, op.Value);
            }

            // Заполнение таблицы операндов
            foreach (var op in result.Operands.OrderByDescending(x => x.Value))
            {
                dgvOperands.Rows.Add(op.Key, op.Value);
            }

            // Формируем результаты для отображения
            string results = "";

            // Базовые метрики
            results += "========================================\r\n";
            results += "        БАЗОВЫЕ МЕТРИКИ ХОЛСТЕДА        \r\n";
            results += "========================================\r\n";
            results += $"η1 (уникальные операторы): {result.UniqueOperators}\r\n";
            results += $"η2 (уникальные операнды): {result.UniqueOperands}\r\n";
            results += $"N1 (всего операторов): {result.TotalOperators}\r\n";
            results += $"N2 (всего операндов): {result.TotalOperands}\r\n\r\n";

            // Расширенные метрики
            results += "========================================\r\n";
            results += "      РАСШИРЕННЫЕ МЕТРИКИ ХОЛСТЕДА      \r\n";
            results += "========================================\r\n";
            results += $"η (словарь программы): {result.ProgramVocabulary}\r\n";
            results += $"N (длина программы): {result.ProgramLength}\r\n";
            results += $"V (объем программы): {result.ProgramVolume:F0} бит\r\n\r\n";

            // Дополнительная информация
            results += "========================================\r\n";
            results += "         ДЕТАЛЬНАЯ ИНФОРМАЦИЯ           \r\n";
            results += "========================================\r\n";
            results += $"Всего уникальных операторов: {result.UniqueOperators}\r\n";
            results += $"Всего уникальных операндов: {result.UniqueOperands}\r\n";
            results += $"Общее количество операторов: {result.TotalOperators}\r\n";
            results += $"Общее количество операндов: {result.TotalOperands}\r\n";
            results += $"Всего лексем (N1 + N2): {result.ProgramLength}\r\n";
            results += $"Объем программы в битах: {result.ProgramVolume:F0}\r\n";

            rtbResults.Text = results;
        }
    }

    // Класс для хранения результатов
    public class HolstedResult
    {
        public Dictionary<string, int> Operators { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> Operands { get; set; } = new Dictionary<string, int>();

        public int UniqueOperators => Operators.Count;
        public int UniqueOperands => Operands.Count;
        public int TotalOperators => Operators.Values.Sum();
        public int TotalOperands => Operands.Values.Sum();

        public int ProgramVocabulary => UniqueOperators + UniqueOperands;
        public int ProgramLength => TotalOperators + TotalOperands;
        public double ProgramVolume => ProgramLength * Math.Log2(ProgramVocabulary);
    }

    // Анализатор кода
    public class HolstedAnalyzer
    {
        // Операторы Go в интерпретации Холстеда (полный список)
        private readonly HashSet<string> goOperators = new HashSet<string>
        {
            // Арифметические и битовые
            "+", "-", "*", "/", "%", "&", "|", "^", "&^", "<<", ">>",
            
            // Сравнения
            "==", "!=", "<", "<=", ">", ">=",
            
            // Логические
            "&&", "||", "!",
            
            // Присваивания
            "=", ":=", "+=", "-=", "*=", "/=", "%=", "&=", "|=", "^=", "<<=", ">>=", "&^=",
            
            // Работа с указателями и каналами
            "&", "*", "<-",
            
            // Инкремент/декремент
            "++", "--",
            
            // Пунктуация и разделители
            ".", ",", ";", "...",
            
            // Скобки (пары)
            "()", "{}", "[]",
            
            // Управляющие конструкции
            "if", "else", "for", "range", "switch", "case", "default",
            "select", "go", "defer", "return", "break", "continue", "goto",
            
            // Объявления
            "package", "import", "func", "type", "struct", "interface",
            "var", "const", "map", "chan"
        };

        // Стандартные функции Go (тоже операторы по Холстеду)
        private readonly HashSet<string> goFunctions = new HashSet<string>
        {
            // Пакет fmt
            "Print", "Printf", "Println", "Fprint", "Fprintf", "Fprintln",
            "Sprint", "Sprintf", "Sprintln", "Scan", "Scanf", "Scanln",
            "Fscan", "Fscanf", "Fscanln", "Sscan", "Sscanf", "Sscanln",
            "Errorf", "FormatString",
            
            // Встроенные функции
            "len", "cap", "append", "copy", "make", "new", "delete",
            "close", "panic", "recover", "complex", "real", "imag",
            
            // Пакет strings
            "Contains", "ContainsAny", "ContainsRune", "Count", "EqualFold",
            "Fields", "FieldsFunc", "HasPrefix", "HasSuffix", "Index",
            "IndexAny", "IndexByte", "IndexFunc", "IndexRune", "Join",
            "LastIndex", "LastIndexAny", "LastIndexByte", "LastIndexFunc",
            "Map", "Repeat", "Replace", "ReplaceAll", "Split", "SplitAfter",
            "SplitAfterN", "SplitN", "Title", "ToLower", "ToLowerSpecial",
            "ToTitle", "ToTitleSpecial", "ToUpper", "ToUpperSpecial",
            "ToValidUTF8", "Trim", "TrimFunc", "TrimLeft", "TrimLeftFunc",
            "TrimPrefix", "TrimRight", "TrimRightFunc", "TrimSpace", "TrimSuffix",
            
            // Пакет strconv
            "Atoi", "Itoa", "FormatBool", "FormatFloat", "FormatInt",
            "FormatUint", "ParseBool", "ParseFloat", "ParseInt", "ParseUint",
            "Quote", "QuoteRune", "QuoteRuneToASCII", "QuoteRuneToGraphic",
            "QuoteToASCII", "QuoteToGraphic", "Unquote", "UnquoteChar",
            
            // Пакет math
            "Abs", "Acos", "Acosh", "Asin", "Asinh", "Atan", "Atan2", "Atanh",
            "Cbrt", "Ceil", "Copysign", "Cos", "Cosh", "Dim", "Erf", "Erfc",
            "Erfcinv", "Erfinv", "Exp", "Exp2", "Expm1", "FMA", "Float32bits",
            "Float32frombits", "Float64bits", "Float64frombits", "Floor",
            "Frexp", "Gamma", "Hypot", "Ilogb", "Inf", "IsInf", "IsNaN",
            "J0", "J1", "Jn", "Ldexp", "Lgamma", "Log", "Log10", "Log1p",
            "Log2", "Logb", "Max", "Min", "Mod", "Modf", "NaN", "Nextafter",
            "Nextafter32", "Pow", "Pow10", "Remainder", "Round", "RoundToEven",
            "Signbit", "Sin", "Sincos", "Sinh", "Sqrt", "Tan", "Tanh",
            "Trunc", "Y0", "Y1", "Yn",
            
            // Пакет os
            "Open", "Create", "ReadFile", "WriteFile", "Stat", "Mkdir",
            "MkdirAll", "Remove", "RemoveAll", "Rename", "Chdir", "Getwd",
            "Getenv", "Setenv", "Unsetenv", "Clearenv", "Environ", "Exit",
            "Getpid", "Getppid", "FindProcess", "StartProcess",
            
            // Пакет time
            "Now", "Parse", "ParseDuration", "ParseInLocation", "Since",
            "Until", "Date", "After", "Sleep", "Tick", "NewTicker", "NewTimer",
            
            // Пакет encoding/json
            "Marshal", "Unmarshal", "NewEncoder", "NewDecoder", "Indent",
            "Compact", "HTMLEscape", "Valid",
            
            // Пакет sort
            "Sort", "Stable", "Reverse", "Slice", "SliceStable", "SliceIsSorted",
            "Ints", "Float64s", "Strings", "IntsAreSorted", "Float64sAreSorted",
            "StringsAreSorted", "Search", "SearchInts", "SearchFloat64s",
            "SearchStrings",
            
            // Пакет regexp
            "Compile", "CompilePOSIX", "MustCompile", "Match", "MatchReader",
            "MatchString", "QuoteMeta",
            
            // Дополнительные часто используемые
            "AppendFormat", "Buffer", "Bytes", "Cap", "Grow", "Len", "Next",
            "Read", "ReadByte", "ReadBytes", "ReadFrom", "ReadRune", "Reset",
            "String", "Truncate", "UnreadByte", "UnreadRune", "Write",
            "WriteByte", "WriteBytes", "WriteRune", "WriteString",
            "Add", "AddDate", "UTC", "Local", "In", "Location", "Zone",
            "Unix", "UnixMicro", "UnixMilli", "UnixNano"
        };

        public HolstedResult Analyze(string code)
        {
            var result = new HolstedResult();

            // Удаление комментариев
            code = RemoveComments(code);

            // Разделение на строки
            var lines = code.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                           .Select(l => l.Trim())
                           .Where(l => !string.IsNullOrWhiteSpace(l));

            // Словарь для хранения объявленных функций
            HashSet<string> declaredFunctions = new HashSet<string>();

            // Первый проход: собираем объявления функций
            foreach (var line in lines)
            {
                FindFunctionDeclarations(line, declaredFunctions);
            }

            // Второй проход: анализируем строки
            foreach (var line in lines)
            {
                AnalyzeLine(line, result, declaredFunctions);
            }

            return result;
        }

        private string RemoveComments(string code)
        {
            // Удаление однострочных комментариев //
            code = Regex.Replace(code, @"//.*$", "", RegexOptions.Multiline);
            // Удаление многострочных комментариев /* */
            code = Regex.Replace(code, @"/\*.*?\*/", "", RegexOptions.Singleline);
            return code;
        }

        private void FindFunctionDeclarations(string line, HashSet<string> declaredFunctions)
        {
            // Находим объявления функций: func add(a, b int) int {
            var funcDeclarationMatches = Regex.Matches(line, @"func\s+([a-zA-Z_][a-zA-Z0-9_]*)\s*\(");
            foreach (Match match in funcDeclarationMatches)
            {
                string funcName = match.Groups[1].Value;
                declaredFunctions.Add(funcName);
            }
        }

        private void AnalyzeLine(string line, HolstedResult result, HashSet<string> declaredFunctions)
        {
            // Сохраняем оригинальную строку для подсчета скобок
            string originalLine = line;

            // Строковые литералы (операнды) - удаляем их из line
            var stringMatches = Regex.Matches(line, @"""[^""\\]*(\\.[^""\\]*)*""");
            foreach (Match match in stringMatches)
            {
                result.Operands["string_literal"] = result.Operands.GetValueOrDefault("string_literal") + 1;
                line = line.Replace(match.Value, " ");
            }

            // Числовые литералы (операнды)
            var numberMatches = Regex.Matches(line, @"\b\d+(\.\d+)?\b");
            foreach (Match match in numberMatches)
            {
                result.Operands["number_literal"] = result.Operands.GetValueOrDefault("number_literal") + 1;
            }

            // Идентификаторы - разделяем на функции (операторы) и данные (операнды)
            var identifierMatches = Regex.Matches(line, @"\b[a-zA-Z_][a-zA-Z0-9_]*\b");
            foreach (Match match in identifierMatches)
            {
                string identifier = match.Value;

                // Пропускаем ключевые слова
                if (goOperators.Contains(identifier))
                {
                    continue;
                }

                // Проверяем, является ли идентификатор функцией
                bool isStandardFunction = goFunctions.Contains(identifier);
                bool isUserFunction = declaredFunctions.Contains(identifier);

                if (isStandardFunction || isUserFunction)
                {
                    // Это функция - проверяем, вызов ли это
                    int idIndex = line.IndexOf(identifier);
                    if (idIndex >= 0 && idIndex + identifier.Length < line.Length)
                    {
                        // Смотрим следующий символ после идентификатора
                        char nextChar = line[idIndex + identifier.Length];

                        // Если следующий символ - '(', это вызов функции
                        if (nextChar == '(')
                        {
                            // Вызов функции - оператор
                            result.Operators[identifier] = result.Operators.GetValueOrDefault(identifier) + 1;
                        }
                        else
                        {
                            // Не вызов - операнд
                            result.Operands[identifier] = result.Operands.GetValueOrDefault(identifier) + 1;
                        }
                    }
                }
                else
                {
                    // Обычный идентификатор - операнд
                    result.Operands[identifier] = result.Operands.GetValueOrDefault(identifier) + 1;
                }
            }

            // Операторы (кроме скобок)
            foreach (var op in goOperators)
            {
                // Пропускаем скобки - их будем считать отдельно
                if (op == "()" || op == "{}" || op == "[]")
                    continue;

                if (op.Length > 1)
                {
                    int count = CountOccurrences(line, op);
                    if (count > 0)
                        result.Operators[op] = result.Operators.GetValueOrDefault(op) + count;
                }
                else
                {
                    int count = line.Count(c => c.ToString() == op);
                    if (count > 0)
                        result.Operators[op] = result.Operators.GetValueOrDefault(op) + count;
                }
            }

            // Скобки считаем в оригинальной строке
            int parenthesesPairs = CountBalancedPairs(originalLine, '(', ')');
            if (parenthesesPairs > 0)
                result.Operators["()"] = result.Operators.GetValueOrDefault("()") + parenthesesPairs;

            int bracePairs = CountBalancedPairs(originalLine, '{', '}');
            if (bracePairs > 0)
                result.Operators["{}"] = result.Operators.GetValueOrDefault("{}") + bracePairs;

            int bracketPairs = CountBalancedPairs(originalLine, '[', ']');
            if (bracketPairs > 0)
                result.Operators["[]"] = result.Operators.GetValueOrDefault("[]") + bracketPairs;
        }

        private int CountOccurrences(string text, string pattern)
        {
            int count = 0;
            int index = 0;
            while ((index = text.IndexOf(pattern, index, StringComparison.Ordinal)) != -1)
            {
                count++;
                index += pattern.Length;
            }
            return count;
        }

        private int CountBalancedPairs(string line, char open, char close)
        {
            int count = 0;
            int balance = 0;
            foreach (char c in line)
            {
                if (c == open)
                    balance++;
                else if (c == close && balance > 0)
                {
                    balance--;
                    count++;
                }
            }
            return count;
        }
    }
}