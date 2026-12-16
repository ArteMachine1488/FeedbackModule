using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FeedbackModule
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            cmbCategoryFilter.Items.Add("Все");
            foreach (ReviewCategory c in Enum.GetValues(typeof(ReviewCategory)))
                cmbCategoryFilter.Items.Add(c);
            cmbCategoryFilter.SelectedIndex = 0;

            // фильтр по оценке
            cmbRatingFilter.Items.Add("Все");
            for (int i = 1; i <= 5; i++)
                cmbRatingFilter.Items.Add(i);
            cmbRatingFilter.SelectedIndex = 0;

            FormUser.Reviews = Storage.LoadAll();

            ShowReviews();
        }

        private void ShowReviews()
        {
            lstReviews.Items.Clear();

            List<Review> filtered = new List<Review>();
            foreach (Review r in FormUser.Reviews)
            {
                // фильтр по категории
                if (cmbCategoryFilter.SelectedIndex > 0)
                {
                    string selected = cmbCategoryFilter.SelectedItem.ToString();
                    if (r.Category.ToString() != selected)
                        continue;
                }

                // фильтр по оценке
                if (cmbRatingFilter.SelectedIndex > 0)
                {
                    int rating = Convert.ToInt32(cmbRatingFilter.SelectedItem);
                    if (r.Rating != rating)
                        continue;
                }

                filtered.Add(r);
            }

            foreach (Review r in filtered)
            {
                lstReviews.Items.Add(r.Date.ToShortDateString() + " | " + r.Author +
                                     " | " + r.Category + " | " + r.Rating + " | " + r.Text);
            }

            // средняя уже через Stats
            double avg = Stats.GetAverage(filtered);
            if (filtered.Count > 0)
                lblAvg.Text = "Средняя оценка: " + avg.ToString("0.00");
            else
                lblAvg.Text = "Средняя оценка: нет данных";
        }

        private void cmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowReviews();
        }

        private void cmbRatingFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowReviews();
        }

        private void btnCritical_Click(object sender, EventArgs e)
        {
            List<Review> bad = Stats.GetCritical(FormUser.Reviews);

            lstReviews.Items.Clear();
            if (bad.Count == 0)
            {
                lstReviews.Items.Add("Критических отзывов нет");
                return;
            }

            foreach (Review r in bad)
            {
                lstReviews.Items.Add(r.Date.ToShortDateString() + " | " + r.Author +
                                     " | " + r.Category + " | " + r.Rating + " | " + r.Text);
            }

            lblAvg.Text = "Показаны только критичные (1-2)";
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            // сброс фильтров и возврат к полному списку
            cmbCategoryFilter.SelectedIndex = 0;
            cmbRatingFilter.SelectedIndex = 0;

            ShowReviews();
        }
    }
}