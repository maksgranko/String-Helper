
namespace String_Helper
{
    partial class Form1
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
            this.FirstDoc_PathBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SecondDoc_PathBox = new System.Windows.Forms.TextBox();
            this.Offset_textBox = new System.Windows.Forms.TextBox();
            this.OpenFile = new System.Windows.Forms.OpenFileDialog();
            this.ConcDoc_SaveFile = new System.Windows.Forms.SaveFileDialog();
            this.label4 = new System.Windows.Forms.Label();
            this.ConcatenatedDoc_PathBox = new System.Windows.Forms.TextBox();
            this.ConcatenateIt = new System.Windows.Forms.Button();
            this.FirstDoc_OpenFileBtn = new System.Windows.Forms.Button();
            this.SecondDoc_OpenFileBtn = new System.Windows.Forms.Button();
            this.ConcDoc_SaveFileBtn = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // FirstDoc_PathBox
            // 
            this.FirstDoc_PathBox.Location = new System.Drawing.Point(171, 28);
            this.FirstDoc_PathBox.Name = "FirstDoc_PathBox";
            this.FirstDoc_PathBox.Size = new System.Drawing.Size(123, 20);
            this.FirstDoc_PathBox.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Первый документ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(67, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Второй документ";
            // 
            // SecondDoc_PathBox
            // 
            this.SecondDoc_PathBox.Location = new System.Drawing.Point(171, 54);
            this.SecondDoc_PathBox.Name = "SecondDoc_PathBox";
            this.SecondDoc_PathBox.Size = new System.Drawing.Size(123, 20);
            this.SecondDoc_PathBox.TabIndex = 2;
            // 
            // Offset_textBox
            // 
            this.Offset_textBox.Location = new System.Drawing.Point(248, 85);
            this.Offset_textBox.Name = "Offset_textBox";
            this.Offset_textBox.Size = new System.Drawing.Size(126, 20);
            this.Offset_textBox.TabIndex = 4;
            // 
            // OpenFile
            // 
            this.OpenFile.Title = "Выберите первый документ";
            // 
            // ConcDoc_SaveFile
            // 
            this.ConcDoc_SaveFile.FileName = "Concatenated_Document.txt";
            this.ConcDoc_SaveFile.Title = "Укажите путь обьеденённого файла";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Путь объеденённого файла";
            // 
            // ConcatenatedDoc_PathBox
            // 
            this.ConcatenatedDoc_PathBox.Location = new System.Drawing.Point(171, 111);
            this.ConcatenatedDoc_PathBox.Name = "ConcatenatedDoc_PathBox";
            this.ConcatenatedDoc_PathBox.Size = new System.Drawing.Size(123, 20);
            this.ConcatenatedDoc_PathBox.TabIndex = 6;
            // 
            // ConcatenateIt
            // 
            this.ConcatenateIt.Location = new System.Drawing.Point(14, 137);
            this.ConcatenateIt.Name = "ConcatenateIt";
            this.ConcatenateIt.Size = new System.Drawing.Size(360, 23);
            this.ConcatenateIt.TabIndex = 8;
            this.ConcatenateIt.Text = "Получить отсутствующие строки из другого документа";
            this.ConcatenateIt.UseVisualStyleBackColor = true;
            this.ConcatenateIt.Click += new System.EventHandler(this.ConcatenateIt_Click);
            // 
            // FirstDoc_OpenFileBtn
            // 
            this.FirstDoc_OpenFileBtn.Location = new System.Drawing.Point(299, 28);
            this.FirstDoc_OpenFileBtn.Name = "FirstDoc_OpenFileBtn";
            this.FirstDoc_OpenFileBtn.Size = new System.Drawing.Size(75, 20);
            this.FirstDoc_OpenFileBtn.TabIndex = 9;
            this.FirstDoc_OpenFileBtn.Text = "Обзор";
            this.FirstDoc_OpenFileBtn.UseVisualStyleBackColor = true;
            this.FirstDoc_OpenFileBtn.Click += new System.EventHandler(this.FirstDoc_OpenFileBtn_Click);
            // 
            // SecondDoc_OpenFileBtn
            // 
            this.SecondDoc_OpenFileBtn.Location = new System.Drawing.Point(299, 54);
            this.SecondDoc_OpenFileBtn.Name = "SecondDoc_OpenFileBtn";
            this.SecondDoc_OpenFileBtn.Size = new System.Drawing.Size(75, 20);
            this.SecondDoc_OpenFileBtn.TabIndex = 10;
            this.SecondDoc_OpenFileBtn.Text = "Обзор";
            this.SecondDoc_OpenFileBtn.UseVisualStyleBackColor = true;
            this.SecondDoc_OpenFileBtn.Click += new System.EventHandler(this.SecondDoc_OpenFileBtn_Click);
            // 
            // ConcDoc_SaveFileBtn
            // 
            this.ConcDoc_SaveFileBtn.Location = new System.Drawing.Point(299, 111);
            this.ConcDoc_SaveFileBtn.Name = "ConcDoc_SaveFileBtn";
            this.ConcDoc_SaveFileBtn.Size = new System.Drawing.Size(75, 20);
            this.ConcDoc_SaveFileBtn.TabIndex = 12;
            this.ConcDoc_SaveFileBtn.Text = "Обзор";
            this.ConcDoc_SaveFileBtn.UseVisualStyleBackColor = true;
            this.ConcDoc_SaveFileBtn.Click += new System.EventHandler(this.ConcDoc_SaveFileBtn_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(17, 79);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(225, 17);
            this.checkBox1.TabIndex = 13;
            this.checkBox1.Text = "Отступ от начала строки (кол-во симв.)";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.checkBox1_MouseClick);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Checked = true;
            this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox2.Location = new System.Drawing.Point(17, 93);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(187, 17);
            this.checkBox2.TabIndex = 14;
            this.checkBox2.Text = "Проверять до символа(символ)";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.checkBox2_MouseClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.FirstDoc_PathBox);
            this.groupBox1.Controls.Add(this.checkBox2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.SecondDoc_PathBox);
            this.groupBox1.Controls.Add(this.ConcDoc_SaveFileBtn);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.SecondDoc_OpenFileBtn);
            this.groupBox1.Controls.Add(this.Offset_textBox);
            this.groupBox1.Controls.Add(this.FirstDoc_OpenFileBtn);
            this.groupBox1.Controls.Add(this.ConcatenatedDoc_PathBox);
            this.groupBox1.Controls.Add(this.ConcatenateIt);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(793, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(384, 179);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            this.groupBox1.Visible = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(14, 28);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(54, 49);
            this.button1.TabIndex = 15;
            this.button1.Text = "Другое";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Location = new System.Drawing.Point(793, 188);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(384, 179);
            this.groupBox2.TabIndex = 16;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            this.groupBox2.Visible = false;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(14, 28);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(54, 49);
            this.button2.TabIndex = 15;
            this.button2.Text = "Другое";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1189, 440);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox FirstDoc_PathBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox SecondDoc_PathBox;
        private System.Windows.Forms.TextBox Offset_textBox;
        private System.Windows.Forms.OpenFileDialog OpenFile;
        private System.Windows.Forms.SaveFileDialog ConcDoc_SaveFile;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox ConcatenatedDoc_PathBox;
        private System.Windows.Forms.Button ConcatenateIt;
        private System.Windows.Forms.Button FirstDoc_OpenFileBtn;
        private System.Windows.Forms.Button SecondDoc_OpenFileBtn;
        private System.Windows.Forms.Button ConcDoc_SaveFileBtn;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button2;
    }
}

