namespace Новые_технологии
{
    partial class TablesForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TablesForm));
            this.DataTables = new System.Windows.Forms.DataGridView();
            this.IconLbl = new System.Windows.Forms.Label();
            this.TableCmb = new System.Windows.Forms.ComboBox();
            this.TableGroupBox = new System.Windows.Forms.GroupBox();
            this.партнерBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.IconImg = new System.Windows.Forms.PictureBox();
            this.партнерBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.заявкаBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.составЗаявкиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.BtnBox = new System.Windows.Forms.GroupBox();
            this.AddBtn = new System.Windows.Forms.Button();
            this.RefreshBtn = new System.Windows.Forms.Button();
            this.RenameBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataTables)).BeginInit();
            this.TableGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.заявкаBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.составЗаявкиBindingSource)).BeginInit();
            this.BtnBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // DataTables
            // 
            this.DataTables.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(250)))));
            this.DataTables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataTables.Location = new System.Drawing.Point(12, 77);
            this.DataTables.Name = "DataTables";
            this.DataTables.Size = new System.Drawing.Size(944, 376);
            this.DataTables.TabIndex = 15;
            // 
            // IconLbl
            // 
            this.IconLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 20F);
            this.IconLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.IconLbl.Location = new System.Drawing.Point(68, 20);
            this.IconLbl.Name = "IconLbl";
            this.IconLbl.Size = new System.Drawing.Size(557, 36);
            this.IconLbl.TabIndex = 14;
            // 
            // TableCmb
            // 
            this.TableCmb.FormattingEnabled = true;
            this.TableCmb.Items.AddRange(new object[] {
            "Партнеры",
            "Продукция",
            "Типы материалов",
            "Типы продукции"});
            this.TableCmb.Location = new System.Drawing.Point(8, 19);
            this.TableCmb.Name = "TableCmb";
            this.TableCmb.Size = new System.Drawing.Size(200, 24);
            this.TableCmb.TabIndex = 17;
            this.TableCmb.SelectedIndexChanged += new System.EventHandler(this.TableCmb_SelectedIndexChanged);
            // 
            // TableGroupBox
            // 
            this.TableGroupBox.Controls.Add(this.TableCmb);
            this.TableGroupBox.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 10F);
            this.TableGroupBox.Location = new System.Drawing.Point(966, 293);
            this.TableGroupBox.Name = "TableGroupBox";
            this.TableGroupBox.Size = new System.Drawing.Size(216, 52);
            this.TableGroupBox.TabIndex = 18;
            this.TableGroupBox.TabStop = false;
            this.TableGroupBox.Text = "Таблица";
            // 
            // партнерBindingSource1
            // 
            this.партнерBindingSource1.DataMember = "Партнер";
            // 
            // IconImg
            // 
            this.IconImg.Image = global::Новые_технологии.Properties.Resources.Новые_технологии;
            this.IconImg.Location = new System.Drawing.Point(12, 12);
            this.IconImg.Name = "IconImg";
            this.IconImg.Size = new System.Drawing.Size(50, 50);
            this.IconImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.IconImg.TabIndex = 13;
            this.IconImg.TabStop = false;
            // 
            // партнерBindingSource
            // 
            this.партнерBindingSource.DataMember = "Партнер";
            // 
            // заявкаBindingSource
            // 
            this.заявкаBindingSource.DataMember = "Заявка";
            // 
            // составЗаявкиBindingSource
            // 
            this.составЗаявкиBindingSource.DataMember = "Состав_Заявки";
            // 
            // BtnBox
            // 
            this.BtnBox.Controls.Add(this.AddBtn);
            this.BtnBox.Controls.Add(this.RefreshBtn);
            this.BtnBox.Controls.Add(this.RenameBtn);
            this.BtnBox.Controls.Add(this.DeleteBtn);
            this.BtnBox.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 10F);
            this.BtnBox.Location = new System.Drawing.Point(966, 71);
            this.BtnBox.Name = "BtnBox";
            this.BtnBox.Size = new System.Drawing.Size(216, 216);
            this.BtnBox.TabIndex = 23;
            this.BtnBox.TabStop = false;
            this.BtnBox.Text = "Действия";
            // 
            // AddBtn
            // 
            this.AddBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.AddBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.AddBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.AddBtn.ForeColor = System.Drawing.Color.White;
            this.AddBtn.Location = new System.Drawing.Point(8, 18);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Size = new System.Drawing.Size(200, 36);
            this.AddBtn.TabIndex = 8;
            this.AddBtn.Text = "Добавить";
            this.AddBtn.UseVisualStyleBackColor = false;
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            // 
            // RefreshBtn
            // 
            this.RefreshBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.RefreshBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.RefreshBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.RefreshBtn.ForeColor = System.Drawing.Color.White;
            this.RefreshBtn.Location = new System.Drawing.Point(8, 162);
            this.RefreshBtn.Name = "RefreshBtn";
            this.RefreshBtn.Size = new System.Drawing.Size(200, 36);
            this.RefreshBtn.TabIndex = 10;
            this.RefreshBtn.Text = "Обновить";
            this.RefreshBtn.UseVisualStyleBackColor = false;
            // 
            // RenameBtn
            // 
            this.RenameBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.RenameBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.RenameBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.RenameBtn.ForeColor = System.Drawing.Color.White;
            this.RenameBtn.Location = new System.Drawing.Point(8, 114);
            this.RenameBtn.Name = "RenameBtn";
            this.RenameBtn.Size = new System.Drawing.Size(200, 36);
            this.RenameBtn.TabIndex = 11;
            this.RenameBtn.Text = "Изменить";
            this.RenameBtn.UseVisualStyleBackColor = false;
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.DeleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DeleteBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.DeleteBtn.ForeColor = System.Drawing.Color.White;
            this.DeleteBtn.Location = new System.Drawing.Point(8, 66);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(200, 36);
            this.DeleteBtn.TabIndex = 9;
            this.DeleteBtn.Text = "Удалить";
            this.DeleteBtn.UseVisualStyleBackColor = false;
            // 
            // TablesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1208, 483);
            this.Controls.Add(this.BtnBox);
            this.Controls.Add(this.TableGroupBox);
            this.Controls.Add(this.DataTables);
            this.Controls.Add(this.IconImg);
            this.Controls.Add(this.IconLbl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "TablesForm";
            this.Text = "Новые технологии";
            ((System.ComponentModel.ISupportInitialize)(this.DataTables)).EndInit();
            this.TableGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.заявкаBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.составЗаявкиBindingSource)).EndInit();
            this.BtnBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource партнерBindingSource;
        private System.Windows.Forms.BindingSource заявкаBindingSource;
        private System.Windows.Forms.BindingSource партнерBindingSource1;
        private System.Windows.Forms.DataGridView DataTables;
        private System.Windows.Forms.PictureBox IconImg;
        private System.Windows.Forms.BindingSource составЗаявкиBindingSource;
        private System.Windows.Forms.Label IconLbl;
        private System.Windows.Forms.ComboBox TableCmb;
        private System.Windows.Forms.GroupBox TableGroupBox;
        private System.Windows.Forms.GroupBox BtnBox;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button RefreshBtn;
        private System.Windows.Forms.Button RenameBtn;
        private System.Windows.Forms.Button DeleteBtn;
    }
}

