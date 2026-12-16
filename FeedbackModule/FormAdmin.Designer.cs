namespace FeedbackModule
{
    partial class FormAdmin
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
            lstReviews = new ListBox();
            cmbCategoryFilter = new ComboBox();
            lblAvg = new Label();
            cmbRatingFilter = new ComboBox();
            btnCritical = new Button();
            btnShowAll = new Button();
            SuspendLayout();
            // 
            // lstReviews
            // 
            lstReviews.FormattingEnabled = true;
            lstReviews.HorizontalScrollbar = true;
            lstReviews.Location = new Point(30, 80);
            lstReviews.Name = "lstReviews";
            lstReviews.Size = new Size(420, 214);
            lstReviews.TabIndex = 0;
            // 
            // cmbCategoryFilter
            // 
            cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoryFilter.FormattingEnabled = true;
            cmbCategoryFilter.Location = new Point(30, 30);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(200, 23);
            cmbCategoryFilter.TabIndex = 1;
            cmbCategoryFilter.SelectedIndexChanged += cmbCategoryFilter_SelectedIndexChanged;
            // 
            // lblAvg
            // 
            lblAvg.AutoSize = true;
            lblAvg.Location = new Point(30, 372);
            lblAvg.Name = "lblAvg";
            lblAvg.Size = new Size(113, 15);
            lblAvg.TabIndex = 2;
            lblAvg.Text = "Средняя оценка: —";
            // 
            // cmbRatingFilter
            // 
            cmbRatingFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRatingFilter.FormattingEnabled = true;
            cmbRatingFilter.Location = new Point(30, 300);
            cmbRatingFilter.Name = "cmbRatingFilter";
            cmbRatingFilter.Size = new Size(121, 23);
            cmbRatingFilter.TabIndex = 3;
            cmbRatingFilter.SelectedIndexChanged += cmbRatingFilter_SelectedIndexChanged;
            // 
            // btnCritical
            // 
            btnCritical.Location = new Point(30, 337);
            btnCritical.Name = "btnCritical";
            btnCritical.Size = new Size(88, 23);
            btnCritical.TabIndex = 4;
            btnCritical.Text = "Критичные";
            btnCritical.UseVisualStyleBackColor = true;
            btnCritical.Click += btnCritical_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(155, 337);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(88, 23);
            btnShowAll.TabIndex = 5;
            btnShowAll.Text = "Показать всё";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowAll);
            Controls.Add(btnCritical);
            Controls.Add(cmbRatingFilter);
            Controls.Add(lblAvg);
            Controls.Add(cmbCategoryFilter);
            Controls.Add(lstReviews);
            Name = "FormAdmin";
            Text = "FormAdmin";
            Load += FormAdmin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstReviews;
        private ComboBox cmbCategoryFilter;
        private Label lblAvg;
        private ComboBox cmbRatingFilter;
        private Button btnCritical;
        private Button btnShowAll;
    }
}