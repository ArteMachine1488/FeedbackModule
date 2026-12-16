using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FeedbackModule
{
    public partial class FormUser : Form
    {
        public static List<Review> Reviews = new List<Review>();

        public FormUser(string userName)
        {
            InitializeComponent();

            // категории в комбобокс
            cmbCategory.DataSource = Enum.GetValues(typeof(ReviewCategory));

            // имя пришло с формы входа
            txtAuthor.Text = userName;
            txtAuthor.ReadOnly = true;

            // грузим то, что уже есть
            Reviews = Storage.LoadAll();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReview.Text))
            {
                MessageBox.Show("Введите текст отзыва");
                return;
            }

            // имя не должно быть из одних цифр
            bool onlyDigits = true;
            foreach (char c in txtAuthor.Text)
            {
                if (!char.IsDigit(c))
                {
                    onlyDigits = false;
                    break;
                }
            }

            if (onlyDigits && txtAuthor.Text != "")
            {
                MessageBox.Show("Имя не может состоять только из цифр");
                return;
            }

            Review r = new Review();
            r.Author = txtAuthor.Text;
            r.Date = dtpDate.Value;
            r.Category = (ReviewCategory)cmbCategory.SelectedItem;
            r.Text = txtReview.Text;
            r.Rating = (int)numRating.Value;

            Reviews.Add(r);
            Storage.SaveAll(Reviews);

            MessageBox.Show("Отзыв добавлен");

            txtReview.Text = "";
            numRating.Value = 5;
        }
    }
}