namespace FeedbackModule
{
    partial class FormUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Label lblDate;
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            dtpDate = new DateTimePicker();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblReview = new Label();
            txtReview = new TextBox();
            lblRating = new Label();
            numRating = new NumericUpDown();
            btnSend = new Button();
            lblDate = new Label();
            ((System.ComponentModel.ISupportInitialize)numRating).BeginInit();
            SuspendLayout();
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(157, 83);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(32, 15);
            lblDate.TabIndex = 2;
            lblDate.Text = "Дата";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(155, 53);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(37, 15);
            lblAuthor.TabIndex = 0;
            lblAuthor.Text = "ФИО:";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(198, 45);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.ReadOnly = true;
            txtAuthor.Size = new Size(153, 23);
            txtAuthor.TabIndex = 1;
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(198, 77);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(153, 23);
            dtpDate.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(129, 109);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(63, 15);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Категория";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(198, 106);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(153, 23);
            cmbCategory.TabIndex = 5;
            // 
            // lblReview
            // 
            lblReview.AutoSize = true;
            lblReview.Location = new Point(82, 208);
            lblReview.Name = "lblReview";
            lblReview.Size = new Size(41, 15);
            lblReview.TabIndex = 6;
            lblReview.Text = "Отзыв";
            // 
            // txtReview
            // 
            txtReview.Location = new Point(129, 175);
            txtReview.Multiline = true;
            txtReview.Name = "txtReview";
            txtReview.Size = new Size(300, 80);
            txtReview.TabIndex = 7;
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(144, 139);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(48, 15);
            lblRating.TabIndex = 8;
            lblRating.Text = "Оценка";
            // 
            // numRating
            // 
            numRating.Location = new Point(198, 137);
            numRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            numRating.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRating.Name = "numRating";
            numRating.Size = new Size(153, 23);
            numRating.TabIndex = 9;
            numRating.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnSend
            // 
            btnSend.Location = new Point(228, 261);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 10;
            btnSend.Text = "Отправить";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // FormUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 411);
            Controls.Add(btnSend);
            Controls.Add(numRating);
            Controls.Add(lblRating);
            Controls.Add(txtReview);
            Controls.Add(lblReview);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(txtAuthor);
            Controls.Add(lblAuthor);
            Name = "FormUser";
            Text = "FormUser";
            ((System.ComponentModel.ISupportInitialize)numRating).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAuthor;
        private TextBox txtAuthor;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblReview;
        private TextBox txtReview;
        private Label lblRating;
        private NumericUpDown numRating;
        private Button btnSend;
    }
}