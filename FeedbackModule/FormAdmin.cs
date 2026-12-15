using System;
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

            FormUser.Reviews = Storage.LoadAll();

            ShowReviews();
        }

        private void ShowReviews()
        {
            lstReviews.Items.Clear();

            double sum = 0;
            int cnt = 0;

            foreach (Review r in FormUser.Reviews)
            {
                if (cmbCategoryFilter.SelectedIndex > 0)
                {
                    string selected = cmbCategoryFilter.SelectedItem.ToString();
                    if (r.Category.ToString() != selected)
                        continue;
                }

                lstReviews.Items.Add(r.Date.ToShortDateString() + " | " + r.Author +
                                     " | " + r.Category + " | " + r.Rating + " | " + r.Text);

                sum += r.Rating;
                cnt++;
            }

            lblAvg.Text = "Средняя оценка: " + (sum / cnt).ToString();
        }

        private void cmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowReviews();
        }
    }
}