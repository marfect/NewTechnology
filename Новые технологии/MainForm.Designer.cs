namespace Новые_технологии
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.ButtonGroup = new System.Windows.Forms.GroupBox();
            this.AddBtn = new System.Windows.Forms.Button();
            this.RefreshBtn = new System.Windows.Forms.Button();
            this.RenameBtn = new System.Windows.Forms.Button();
            this.DelBtn = new System.Windows.Forms.Button();
            this.IconLbl = new System.Windows.Forms.Label();
            this.ZayavkiTable = new System.Windows.Forms.DataGridView();
            this.TableBtn = new System.Windows.Forms.Button();
            this.IconImg = new System.Windows.Forms.PictureBox();
            this.партнерBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.партнерBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.заявкаBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.составЗаявкиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ButtonGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ZayavkiTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.заявкаBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.составЗаявкиBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // ButtonGroup
            // 
            this.ButtonGroup.Controls.Add(this.TableBtn);
            this.ButtonGroup.Controls.Add(this.AddBtn);
            this.ButtonGroup.Controls.Add(this.RefreshBtn);
            this.ButtonGroup.Controls.Add(this.RenameBtn);
            this.ButtonGroup.Controls.Add(this.DelBtn);
            this.ButtonGroup.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 10F);
            this.ButtonGroup.Location = new System.Drawing.Point(972, 70);
            this.ButtonGroup.Name = "ButtonGroup";
            this.ButtonGroup.Size = new System.Drawing.Size(216, 255);
            this.ButtonGroup.TabIndex = 22;
            this.ButtonGroup.TabStop = false;
            this.ButtonGroup.Text = "Действия";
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
            this.RefreshBtn.Click += new System.EventHandler(this.RefreshBtn_Click);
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
            this.RenameBtn.Click += new System.EventHandler(this.RenameBtn_Click);
            // 
            // DelBtn
            // 
            this.DelBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.DelBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DelBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.DelBtn.ForeColor = System.Drawing.Color.White;
            this.DelBtn.Location = new System.Drawing.Point(8, 66);
            this.DelBtn.Name = "DelBtn";
            this.DelBtn.Size = new System.Drawing.Size(200, 36);
            this.DelBtn.TabIndex = 9;
            this.DelBtn.Text = "Удалить";
            this.DelBtn.UseVisualStyleBackColor = false;
            this.DelBtn.Click += new System.EventHandler(this.DelBtn_Click);
            // 
            // IconLbl
            // 
            this.IconLbl.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 20F);
            this.IconLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.IconLbl.Location = new System.Drawing.Point(68, 20);
            this.IconLbl.Name = "IconLbl";
            this.IconLbl.Size = new System.Drawing.Size(557, 36);
            this.IconLbl.TabIndex = 20;
            this.IconLbl.Text = "Заявки партнеров";
            // 
            // ZayavkiTable
            // 
            this.ZayavkiTable.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(220)))), ((int)(((byte)(250)))));
            this.ZayavkiTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ZayavkiTable.Location = new System.Drawing.Point(12, 77);
            this.ZayavkiTable.Name = "ZayavkiTable";
            this.ZayavkiTable.Size = new System.Drawing.Size(944, 376);
            this.ZayavkiTable.TabIndex = 21;
            // 
            // TableBtn
            // 
            this.TableBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(72)))), ((int)(((byte)(130)))));
            this.TableBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.TableBtn.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 13F);
            this.TableBtn.ForeColor = System.Drawing.Color.White;
            this.TableBtn.Location = new System.Drawing.Point(8, 210);
            this.TableBtn.Name = "TableBtn";
            this.TableBtn.Size = new System.Drawing.Size(200, 36);
            this.TableBtn.TabIndex = 23;
            this.TableBtn.Text = "Таблицы";
            this.TableBtn.UseVisualStyleBackColor = false;
            this.TableBtn.Click += new System.EventHandler(this.TableBtn_Click);
            // 
            // IconImg
            // 
            this.IconImg.Image = global::Новые_технологии.Properties.Resources.Новые_технологии;
            this.IconImg.Location = new System.Drawing.Point(12, 12);
            this.IconImg.Name = "IconImg";
            this.IconImg.Size = new System.Drawing.Size(50, 50);
            this.IconImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.IconImg.TabIndex = 19;
            this.IconImg.TabStop = false;
            // 
            // партнерBindingSource1
            // 
            this.партнерBindingSource1.DataMember = "Партнер";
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
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1208, 483);
            this.Controls.Add(this.ButtonGroup);
            this.Controls.Add(this.IconLbl);
            this.Controls.Add(this.ZayavkiTable);
            this.Controls.Add(this.IconImg);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Новые технологии";
            this.ButtonGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ZayavkiTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IconImg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.партнерBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.заявкаBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.составЗаявкиBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox ButtonGroup;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button RenameBtn;
        private System.Windows.Forms.Button DelBtn;
        private System.Windows.Forms.Label IconLbl;
        private System.Windows.Forms.DataGridView ZayavkiTable;
        private System.Windows.Forms.BindingSource партнерBindingSource1;
        private System.Windows.Forms.PictureBox IconImg;
        private System.Windows.Forms.BindingSource партнерBindingSource;
        private System.Windows.Forms.BindingSource заявкаBindingSource;
        private System.Windows.Forms.BindingSource составЗаявкиBindingSource;
        private System.Windows.Forms.Button RefreshBtn;
        private System.Windows.Forms.Button TableBtn;
    }
}