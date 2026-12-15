using System;
using System.Collections.Generic;
using System.Text;

namespace FeedbackModule
{
    public enum ReviewCategory
    {
        Сервис = 1,
        Качество_товара = 2,
        Скорость_работы = 3,
        Тех_поддержка = 4
    }

    public class Review
    {
        public string Author { get; set; }
        public DateTime Date { get; set; }
        public ReviewCategory Category { get; set; }
        public string Text { get; set; }
        public int Rating { get; set; }
    }
}
