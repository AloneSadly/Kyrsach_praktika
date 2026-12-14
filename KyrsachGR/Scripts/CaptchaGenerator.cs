using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace KyrsachGR
{
    public class CaptchaGenerator
    {
        private static readonly char[] Chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789".ToCharArray();
        private static readonly Random Rnd = new Random();

        public string Text { get; private set; }

        /// <summary>
        /// Генерирует капчу. Параметр variant (от 1 до 5) задает стиль оформления.
        /// 
        /// </summary>
        public Bitmap Generate(int width = 150, int height = 50, int variant = 1)
        {
            // 1. Генерация 4-х символов
            char[] code = new char[4];
            for (int i = 0; i < code.Length; i++)
                code[i] = Chars[Rnd.Next(Chars.Length)];

            Text = new string(code);

            // 2. Создание холста
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                Color noiseColor = Color.Gray;
                Color textColor = Color.Black;
                bool crossLine = false;

                // 3. Настройка стиля в зависимости от варианта
                switch (variant)
                {
                    case 1: // Классический (серые линии)
                        noiseColor = Color.LightGray;
                        break;
                    case 2: // Красный шум и красный текст
                        noiseColor = Color.MistyRose;
                        textColor = Color.DarkRed;
                        break;
                    case 3: // Зеленый шум, линии поверх текста (перечеркивание)
                        noiseColor = Color.LightGreen;
                        textColor = Color.DarkGreen;
                        crossLine = true;
                        break;
                    case 4: // Синий шум, наложение букв (уменьшенный интервал)
                        noiseColor = Color.LightBlue;
                        textColor = Color.DarkBlue;
                        break;
                    case 5: // Желтый/Оранжевый, толстые линии
                        noiseColor = Color.Orange;
                        textColor = Color.DarkSlateGray;
                        break;
                }

                // 4. Рисуем фоновый шум (линии)
                int linesCount = variant == 5 ? 25 : 15;
                for (int i = 0; i < linesCount; i++)
                {
                    using (Pen p = new Pen(noiseColor, variant == 5 ? 3 : 1))
                    {
                        g.DrawLine(p, Rnd.Next(width), Rnd.Next(height),
                                      Rnd.Next(width), Rnd.Next(height));
                    }
                }

                // 5. Рисуем фоновый шум (точки)
                for (int i = 0; i < 150; i++)
                    bmp.SetPixel(Rnd.Next(width), Rnd.Next(height), noiseColor);

                // 6. Рисуем символы
                for (int i = 0; i < code.Length; i++)
                {
                    // Если вариант 4, буквы наезжают друг на друга
                    int step = (variant == 4) ? 20 : 30;
                    float x = 10 + (i * step) + Rnd.Next(-5, 5);
                    float y = Rnd.Next(5, 15);

                    using (Font font = new Font("Arial", Rnd.Next(18, 24), FontStyle.Bold | FontStyle.Italic))
                    {
                        g.TranslateTransform(x, y);
                        g.RotateTransform(Rnd.Next(-25, 25)); // Наклон

                        // Тень для объема
                        if (variant != 2)
                            g.DrawString(code[i].ToString(), font, Brushes.Silver, 1, 1);

                        g.DrawString(code[i].ToString(), font, new SolidBrush(textColor), 0, 0);
                        g.ResetTransform();
                    }
                }

                // 7. Перечеркивание поверх текста (если нужно)
                if (crossLine)
                {
                    using (Pen p = new Pen(noiseColor, 2))
                    {
                        g.DrawLine(p, 0, height / 2, width, height / 2 + Rnd.Next(-10, 10));
                    }
                }
            }

            return bmp;
        }
    }
}