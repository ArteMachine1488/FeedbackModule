using System.Collections.Generic;

namespace FeedbackModule
{
    // Вынес расчёт сюда, а то в форме уже каша была
    public static class Stats
    {
        public static double GetAverage(List<Review> list)
        {
            if (list.Count == 0) return 0;

            double sum = 0;
            foreach (Review r in list)
                sum += r.Rating;

            return sum / list.Count;
        }

        public static double GetAverageByCategory(List<Review> list, ReviewCategory cat)
        {
            double sum = 0;
            int cnt = 0;

            foreach (Review r in list)
            {
                if (r.Category == cat)
                {
                    sum += r.Rating;
                    cnt++;
                }
            }

            if (cnt == 0) return 0;
            return sum / cnt;
        }

        public static List<Review> GetCritical(List<Review> list)
        {
            // критичные - это 1 или 2
            List<Review> bad = new List<Review>();
            foreach (Review r in list)
            {
                if (r.Rating <= 2)
                    bad.Add(r);
            }
            return bad;
        }
    }
}