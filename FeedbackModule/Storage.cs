using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FeedbackModule
{
    // Простой класс для работы с файлом
    public static class Storage
    {
        private const string FileName = "reviews.txt";

        public static void SaveAll(List<Review> list)
        {
            using (StreamWriter sw = new StreamWriter(FileName, false, Encoding.UTF8))
            {
                foreach (Review r in list)
                {
                    // формат: автор|дата|категория(числом)|оценка|текст
                    sw.WriteLine(r.Author + "|" + r.Date.ToShortDateString() + "|" +
                                 (int)r.Category + "|" + r.Rating + "|" + r.Text);
                }
            }
        }

        public static List<Review> LoadAll()
        {
            List<Review> result = new List<Review>();
            if (!File.Exists(FileName)) return result; // файла ещё нет - ок

            string[] lines = File.ReadAllLines(FileName, Encoding.UTF8);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line == "") continue;

                string[] parts = line.Split('|');
                // если строка битая - пропускаем, чтобы не падало
                if (parts.Length < 5) continue;

                Review r = new Review();
                r.Author = parts[0];
                r.Date = DateTime.Parse(parts[1]);
                r.Category = (ReviewCategory)Convert.ToInt32(parts[2]);
                r.Rating = Convert.ToInt32(parts[3]);
                r.Text = parts[4];
                result.Add(r);
            }

            return result;
        }
    }
}