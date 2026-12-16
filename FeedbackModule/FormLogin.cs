using System;
using System.Windows.Forms;

namespace FeedbackModule
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            // скрытые элементы до ввода админ
            txtPassword.Visible = false;
            lblPassword.Visible = false;
        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {
            // при вводе админ раскрываются скрытые элементы 
            if (txtLogin.Text.ToLower() == "admin")
            {
                txtPassword.Visible = true;
                lblPassword.Visible = true;
            }
            else
            {
                txtPassword.Visible = false;
                lblPassword.Visible = false;
                txtPassword.Text = "";
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин");
                return;
            }

            if (txtLogin.Text.ToLower() == "admin")
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Введите пароль");
                    return;
                }

                if (txtPassword.Text != "admin123")
                {
                    MessageBox.Show("Неверный пароль");
                    txtPassword.Text = "";
                    return;
                }

                FormAdmin fa = new FormAdmin();
                fa.ShowDialog();
                this.Close();
            }
            else
            {
                FormUser fu = new FormUser(txtLogin.Text);
                fu.ShowDialog();
                this.Close();
            }
        }

        private void lblLogin_Click(object sender, EventArgs e)
        {

        }
    }
}