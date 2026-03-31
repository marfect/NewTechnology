namespace Новые_технологии
{
    partial class EditAddTables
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditAddTables));
            this.CancelBtn = new System.Windows.Forms.Button();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.KolvoLbl = new System.Windows.Forms.Label();
            this.PartnerLbl = new System.Windows.Forms.Label();
            this.IconLbl = new System.Windows.Forms.Label();
            this.IconImg = new System.Windows.Forms.PictureBox();
            this.NameTxt = new System.Windows.Forms.TextBox();
            this.ProcTxt = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).BeginInit();
            this.SuspendLayout();
            // 
            // CancelBtn
            // 
            this.CancelBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.CancelBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.CancelBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.CancelBtn.ForeColor = System.Drawing.Color.White;
            this.CancelBtn.Location = new System.Drawing.Point(174, 199);
            this.CancelBtn.Name = "CancelBtn";
            this.CancelBtn.Size = new System.Drawing.Size(137, 36);
            this.CancelBtn.TabIndex = 48;
            this.CancelBtn.Text = "Отмена";
            this.CancelBtn.UseVisualStyleBackColor = false;
            // 
            // SaveBtn
            // 
            this.SaveBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.SaveBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SaveBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.SaveBtn.ForeColor = System.Drawing.Color.White;
            this.SaveBtn.Location = new System.Drawing.Point(21, 199);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Size = new System.Drawing.Size(137, 36);
            this.SaveBtn.TabIndex = 47;
            this.SaveBtn.Text = "Добавить";
            this.SaveBtn.UseVisualStyleBackColor = false;
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            // 
            // KolvoLbl
            // 
            this.KolvoLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 12F);
            this.KolvoLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.KolvoLbl.Location = new System.Drawing.Point(17, 136);
            this.KolvoLbl.Name = "KolvoLbl";
            this.KolvoLbl.Size = new System.Drawing.Size(168, 20);
            this.KolvoLbl.TabIndex = 46;
            this.KolvoLbl.Text = "Процент брака";
            // 
            // PartnerLbl
            // 
            this.PartnerLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 12F);
            this.PartnerLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.PartnerLbl.Location = new System.Drawing.Point(17, 89);
            this.PartnerLbl.Name = "PartnerLbl";
            this.PartnerLbl.Size = new System.Drawing.Size(141, 20);
            this.PartnerLbl.TabIndex = 44;
            this.PartnerLbl.Text = "Наименование";
            // 
            // IconLbl
            // 
            this.IconLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 20F);
            this.IconLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.IconLbl.Location = new System.Drawing.Point(63, 20);
            this.IconLbl.Name = "IconLbl";
            this.IconLbl.Size = new System.Drawing.Size(281, 36);
            this.IconLbl.TabIndex = 40;
            this.IconLbl.Text = "Добавление материала";
            // 
            // IconImg
            // 
            this.IconImg.Image = ((System.Drawing.Image)(resources.GetObject("IconImg.Image")));
            this.IconImg.Location = new System.Drawing.Point(7, 12);
            this.IconImg.Name = "IconImg";
            this.IconImg.Size = new System.Drawing.Size(50, 50);
            this.IconImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.IconImg.TabIndex = 39;
            this.IconImg.TabStop = false;
            // 
            // NameTxt
            // 
            this.NameTxt.Location = new System.Drawing.Point(21, 112);
            this.NameTxt.Name = "NameTxt";
            this.NameTxt.Size = new System.Drawing.Size(290, 20);
            this.NameTxt.TabIndex = 49;
            // 
            // ProcTxt
            // 
            this.ProcTxt.Location = new System.Drawing.Point(21, 159);
            this.ProcTxt.Name = "ProcTxt";
            this.ProcTxt.Size = new System.Drawing.Size(290, 20);
            this.ProcTxt.TabIndex = 50;
            // 
            // EditAddTables
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(337, 264);
            this.Controls.Add(this.ProcTxt);
            this.Controls.Add(this.NameTxt);
            this.Controls.Add(this.CancelBtn);
            this.Controls.Add(this.SaveBtn);
            this.Controls.Add(this.KolvoLbl);
            this.Controls.Add(this.PartnerLbl);
            this.Controls.Add(this.IconLbl);
            this.Controls.Add(this.IconImg);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EditAddTables";
            this.Text = "Добавление материала";
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button CancelBtn;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Label KolvoLbl;
        private System.Windows.Forms.Label PartnerLbl;
        private System.Windows.Forms.Label IconLbl;
        private System.Windows.Forms.PictureBox IconImg;
        private System.Windows.Forms.TextBox NameTxt;
        private System.Windows.Forms.TextBox ProcTxt;
    }
}