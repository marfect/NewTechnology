namespace Новые_технологии
{
    partial class EditZayavkaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditZayavkaForm));
            this.IconLbl = new System.Windows.Forms.Label();
            this.PartnerCmb = new System.Windows.Forms.ComboBox();
            this.ProductCmb = new System.Windows.Forms.ComboBox();
            this.KolvoNum = new System.Windows.Forms.NumericUpDown();
            this.PartnerLbl = new System.Windows.Forms.Label();
            this.ProductLbl = new System.Windows.Forms.Label();
            this.KolvoLbl = new System.Windows.Forms.Label();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.IconImg = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.KolvoNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).BeginInit();
            this.SuspendLayout();
            // 
            // IconLbl
            // 
            this.IconLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 20F);
            this.IconLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.IconLbl.Location = new System.Drawing.Point(68, 20);
            this.IconLbl.Name = "IconLbl";
            this.IconLbl.Size = new System.Drawing.Size(281, 36);
            this.IconLbl.TabIndex = 22;
            this.IconLbl.Text = "Редактирование заявки";
            // 
            // PartnerCmb
            // 
            this.PartnerCmb.FormattingEnabled = true;
            this.PartnerCmb.Location = new System.Drawing.Point(26, 112);
            this.PartnerCmb.Name = "PartnerCmb";
            this.PartnerCmb.Size = new System.Drawing.Size(290, 21);
            this.PartnerCmb.TabIndex = 23;
            // 
            // ProductCmb
            // 
            this.ProductCmb.FormattingEnabled = true;
            this.ProductCmb.Location = new System.Drawing.Point(26, 173);
            this.ProductCmb.Name = "ProductCmb";
            this.ProductCmb.Size = new System.Drawing.Size(290, 21);
            this.ProductCmb.TabIndex = 24;
            // 
            // KolvoNum
            // 
            this.KolvoNum.Location = new System.Drawing.Point(26, 233);
            this.KolvoNum.Maximum = new decimal(new int[] {
            276447231,
            23283,
            0,
            0});
            this.KolvoNum.Name = "KolvoNum";
            this.KolvoNum.Size = new System.Drawing.Size(290, 20);
            this.KolvoNum.TabIndex = 25;
            // 
            // PartnerLbl
            // 
            this.PartnerLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 12F);
            this.PartnerLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.PartnerLbl.Location = new System.Drawing.Point(22, 89);
            this.PartnerLbl.Name = "PartnerLbl";
            this.PartnerLbl.Size = new System.Drawing.Size(141, 20);
            this.PartnerLbl.TabIndex = 26;
            this.PartnerLbl.Text = "Партнер";
            // 
            // ProductLbl
            // 
            this.ProductLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 12F);
            this.ProductLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.ProductLbl.Location = new System.Drawing.Point(22, 150);
            this.ProductLbl.Name = "ProductLbl";
            this.ProductLbl.Size = new System.Drawing.Size(141, 20);
            this.ProductLbl.TabIndex = 27;
            this.ProductLbl.Text = "Продукция";
            // 
            // KolvoLbl
            // 
            this.KolvoLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 12F);
            this.KolvoLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.KolvoLbl.Location = new System.Drawing.Point(22, 210);
            this.KolvoLbl.Name = "KolvoLbl";
            this.KolvoLbl.Size = new System.Drawing.Size(168, 20);
            this.KolvoLbl.TabIndex = 28;
            this.KolvoLbl.Text = "Количество продукции";
            // 
            // SaveBtn
            // 
            this.SaveBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.SaveBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SaveBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.SaveBtn.ForeColor = System.Drawing.Color.White;
            this.SaveBtn.Location = new System.Drawing.Point(26, 271);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Size = new System.Drawing.Size(137, 36);
            this.SaveBtn.TabIndex = 29;
            this.SaveBtn.Text = "Сохранить";
            this.SaveBtn.UseVisualStyleBackColor = false;
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            // 
            // CancelBtn
            // 
            this.CancelBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.CancelBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.CancelBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.CancelBtn.ForeColor = System.Drawing.Color.White;
            this.CancelBtn.Location = new System.Drawing.Point(179, 271);
            this.CancelBtn.Name = "CancelBtn";
            this.CancelBtn.Size = new System.Drawing.Size(137, 36);
            this.CancelBtn.TabIndex = 30;
            this.CancelBtn.Text = "Отмена";
            this.CancelBtn.UseVisualStyleBackColor = false;
            this.CancelBtn.Click += new System.EventHandler(this.CancelBtn_Click);
            // 
            // IconImg
            // 
            this.IconImg.Image = global::Новые_технологии.Properties.Resources.Новые_технологии;
            this.IconImg.Location = new System.Drawing.Point(12, 12);
            this.IconImg.Name = "IconImg";
            this.IconImg.Size = new System.Drawing.Size(50, 50);
            this.IconImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.IconImg.TabIndex = 21;
            this.IconImg.TabStop = false;
            // 
            // EditZayavkaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(350, 319);
            this.Controls.Add(this.CancelBtn);
            this.Controls.Add(this.SaveBtn);
            this.Controls.Add(this.KolvoLbl);
            this.Controls.Add(this.ProductLbl);
            this.Controls.Add(this.PartnerLbl);
            this.Controls.Add(this.KolvoNum);
            this.Controls.Add(this.ProductCmb);
            this.Controls.Add(this.PartnerCmb);
            this.Controls.Add(this.IconLbl);
            this.Controls.Add(this.IconImg);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EditZayavkaForm";
            this.Text = "EditZayavkaForm";
            ((System.ComponentModel.ISupportInitialize)(this.KolvoNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label IconLbl;
        private System.Windows.Forms.PictureBox IconImg;
        private System.Windows.Forms.ComboBox PartnerCmb;
        private System.Windows.Forms.ComboBox ProductCmb;
        private System.Windows.Forms.NumericUpDown KolvoNum;
        private System.Windows.Forms.Label PartnerLbl;
        private System.Windows.Forms.Label ProductLbl;
        private System.Windows.Forms.Label KolvoLbl;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button CancelBtn;
    }
}