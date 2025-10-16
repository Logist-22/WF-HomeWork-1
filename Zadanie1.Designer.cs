namespace WF_HomeWork_1
{
    partial class Zadanie1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(165, 121);
            button1.Name = "button1";
            button1.Size = new Size(192, 31);
            button1.TabIndex = 0;
            button1.Text = "Показать день недели";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(165, 84);
            label1.Name = "label1";
            label1.Size = new Size(192, 15);
            label1.TabIndex = 1;
            label1.Text = "Введите дату (формат дд.мм.гггг):";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(363, 81);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.BackColor = SystemColors.Control;
            label2.Location = new Point(363, 121);
            label2.Name = "label2";
            label2.Size = new Size(226, 31);
            label2.TabIndex = 3;
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Zadanie1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            ForeColor = SystemColors.ActiveCaptionText;
            KeyPreview = true;
            Name = "Zadanie1";
            Text = "Задание №1";
            Shown += Zadanie1_Shown;
            KeyDown += Zadanie1_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
    }
}
