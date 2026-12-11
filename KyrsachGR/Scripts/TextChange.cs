using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KyrsachGR.Scripts
{
    public class TextChange
    {
        private static bool IsRussianOrEnglishLetter(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
                   (c >= 'А' && c <= 'я') || c == 'Ё' || c == 'ё' || c == ' ' || c == '-';
        }
        private static bool IsAllCharInput(char c)
        {
            return (c >= 'А' && c <= 'я') || c == 'Ё' || c == 'ё' || c == ' ' || c == '-' || (c >= 0 && c <= 9);
        }
        private static bool IsEnglishLetterOnPass(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' ' || c == '-'|| c == '!' || c == '?' || c == '@'|| c == '#'|| c == '%'|| c == '$'|| c == '^'|| c == '&'|| c == '*';
        }
        private static bool IsEnglishLetter(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' ' || (c >= '0' && c <= '9');
        }
        public static void NumberChangeText(TextBox tb)
        {
            // 1. Запрещаем ввод букв и более одной запятой
            tb.KeyPress += (s, e) =>
            {
                // Разрешаем цифры, запятую и клавиши управления (Backspace и т.д.)
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                    return;
                }

                // Запрещаем вторую запятую
                if (e.KeyChar == ',' && tb.Text.Contains(","))
                {
                    e.Handled = true;
                }
            };

            // 2. Умная фильтрация (защита от вставки из буфера обмена)
            tb.TextChanged += (s, e) =>
            {
                int cursorPos = tb.SelectionStart;
                string originalText = tb.Text;

                // Оставляем только цифры и запятые
                string filtered = new string(originalText.Where(c => char.IsDigit(c) || c == ',').ToArray());

                // Ищем первую запятую
                int commaIndex = filtered.IndexOf(',');
                if (commaIndex >= 0)
                {
                    // Отделяем целую часть и дробную
                    string integerPart = filtered.Substring(0, commaIndex + 1); // Включая запятую
                    string decimalPart = filtered.Substring(commaIndex + 1).Replace(",", ""); // Убираем лишние запятые

                    // Если после запятой больше 2 символов - обрезаем
                    if (decimalPart.Length > 2)
                    {
                        decimalPart = decimalPart.Substring(0, 2);
                    }

                    filtered = integerPart + decimalPart;
                }

                // Если текст изменился, применяем и возвращаем курсор на место
                if (originalText != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(cursorPos, tb.Text.Length);
                }
            };
        }
        public static void TextChangeEdit(TextBox tb)
        {
            tb.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !IsRussianOrEnglishLetter(e.KeyChar))
                    e.Handled = true;
            };

            tb.TextChanged += (s, e) =>
            {
                int pos = tb.SelectionStart;
                var filtered = new string(tb.Text.Where(IsRussianOrEnglishLetter).ToArray());
                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(pos, tb.Text.Length);
                }
            };
        }

        public static void NumberChange(TextBox tb)
        {
            tb.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
            };
            tb.TextChanged += (s, e) =>
            {
                int cursorPos = tb.SelectionStart;
                string filtered = new string(tb.Text.Where(char.IsDigit).ToArray());

                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(cursorPos, tb.Text.Length);
                }
            };
        }
        public static void MaskedNumberChange(MaskedTextBox tb)
        {
            tb.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
            };
            tb.TextChanged += (s, e) =>
            {
                int cursorPos = tb.SelectionStart;
                string filtered = new string(tb.Text.Where(char.IsDigit).ToArray());
                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(cursorPos, tb.Text.Length);
                }
            };
        }
        public static void TextChangeAll(TextBox tb)
        {
            tb.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !IsAllCharInput(e.KeyChar))
                    e.Handled = true;
            };

            tb.TextChanged += (s, e) =>
            {
                int pos = tb.SelectionStart;
                var filtered = new string(tb.Text.Where(IsAllCharInput).ToArray());
                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(pos, tb.Text.Length);
                }
            };
        }
        public static void TextChangePass(TextBox tb)
        {
            tb.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !IsEnglishLetterOnPass(e.KeyChar))
                    e.Handled = true;
            };

            tb.TextChanged += (s, e) =>
            {
                int pos = tb.SelectionStart;
                var filtered = new string(tb.Text.Where(IsEnglishLetterOnPass).ToArray());
                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(pos, tb.Text.Length);
                }
            };
        }
        public static void TextChangeEng(TextBox tb)
        {
            tb.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !IsEnglishLetter(e.KeyChar))
                    e.Handled = true;
            };

            tb.TextChanged += (s, e) =>
            {
                int pos = tb.SelectionStart;
                var filtered = new string(tb.Text.Where(IsEnglishLetter).ToArray());
                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(pos, tb.Text.Length);
                }
            };
        }
        // Новый метод для ФИО: разрешает буквы, пробел, дефис и делает заглавные буквы в начале каждого слова
        public static void TextChangeName(TextBox tb)
        {
            // 1. Ограничиваем ввод (только буквы, пробел и дефис)
            tb.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !IsRussianOrEnglishLetter(e.KeyChar))
                    e.Handled = true;
            };

            // 2. Форматируем текст (заглавная первая буква каждого слова)
            bool isFormatting = false;
            tb.TextChanged += (s, e) =>
            {
                if (isFormatting) return;
                isFormatting = true;

                try
                {
                    int cursorPos = tb.SelectionStart;
                    string originalText = tb.Text;

                    // Убираем недопустимые символы (например, если вставили из буфера обмена)
                    string filtered = new string(originalText.Where(IsRussianOrEnglishLetter).ToArray());

                    // Приводим все буквы к нижнему регистру
                    filtered = filtered.ToLower();

                    // Делаем первую букву каждого слова заглавной
                    char[] chars = filtered.ToCharArray();
                    bool isNewWord = true;
                    for (int i = 0; i < chars.Length; i++)
                    {
                        if (char.IsWhiteSpace(chars[i]) || chars[i] == '-')
                        {
                            isNewWord = true;
                        }
                        else if (isNewWord)
                        {
                            chars[i] = char.ToUpper(chars[i]);
                            isNewWord = false;
                        }
                    }

                    string formattedText = new string(chars);

                    // Если текст изменился, применяем и возвращаем курсор на место
                    if (originalText != formattedText)
                    {
                        tb.Text = formattedText;
                        tb.SelectionStart = Math.Min(cursorPos, tb.Text.Length);
                    }
                }
                finally
                {
                    isFormatting = false;
                }
            };
        }
        // Разрешает ввод ТОЛЬКО английских букв и цифр (без пробелов и спецсимволов)
        private static bool IsStrictEnglishOrDigit(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');
        }

        public static void TextChangeEngDigits(TextBox tb)
        {
            tb.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !IsStrictEnglishOrDigit(e.KeyChar))
                    e.Handled = true;
            };

            tb.TextChanged += (s, e) =>
            {
                int pos = tb.SelectionStart;
                var filtered = new string(tb.Text.Where(IsStrictEnglishOrDigit).ToArray());
                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(pos, tb.Text.Length);
                }
            };
        }
    }
}
