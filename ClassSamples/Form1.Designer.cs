namespace ClassSamples
{
    partial class Form1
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
            ButtonAnimalInstanceCreate = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxName1 = new TextBox();
            textBoxColor1 = new TextBox();
            textBoxSing1 = new TextBox();
            textBoxName2 = new TextBox();
            textBoxColor2 = new TextBox();
            textBoxSing2 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // ButtonAnimalInstanceCreate
            // 
            ButtonAnimalInstanceCreate.Location = new Point(47, 23);
            ButtonAnimalInstanceCreate.Name = "ButtonAnimalInstanceCreate";
            ButtonAnimalInstanceCreate.Size = new Size(470, 36);
            ButtonAnimalInstanceCreate.TabIndex = 0;
            ButtonAnimalInstanceCreate.Text = "動物クラスのインスタンス生成";
            ButtonAnimalInstanceCreate.UseVisualStyleBackColor = true;
            ButtonAnimalInstanceCreate.Click += ButtonAnimalInstanceCreate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 132);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 1;
            label1.Text = "名前";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 197);
            label2.Name = "label2";
            label2.Size = new Size(24, 20);
            label2.TabIndex = 2;
            label2.Text = "色";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 272);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 3;
            label3.Text = "鳴き声";
            // 
            // textBoxName1
            // 
            textBoxName1.Location = new Point(165, 125);
            textBoxName1.Name = "textBoxName1";
            textBoxName1.Size = new Size(125, 27);
            textBoxName1.TabIndex = 4;
            textBoxName1.TextAlign = HorizontalAlignment.Center;
            // 
            // textBoxColor1
            // 
            textBoxColor1.Location = new Point(165, 194);
            textBoxColor1.Name = "textBoxColor1";
            textBoxColor1.Size = new Size(125, 27);
            textBoxColor1.TabIndex = 5;
            textBoxColor1.TextAlign = HorizontalAlignment.Center;
            // 
            // textBoxSing1
            // 
            textBoxSing1.Location = new Point(165, 269);
            textBoxSing1.Name = "textBoxSing1";
            textBoxSing1.Size = new Size(125, 27);
            textBoxSing1.TabIndex = 6;
            textBoxSing1.TextAlign = HorizontalAlignment.Center;
            // 
            // textBoxName2
            // 
            textBoxName2.Location = new Point(392, 125);
            textBoxName2.Name = "textBoxName2";
            textBoxName2.Size = new Size(125, 27);
            textBoxName2.TabIndex = 7;
            textBoxName2.TextAlign = HorizontalAlignment.Center;
            // 
            // textBoxColor2
            // 
            textBoxColor2.Location = new Point(392, 197);
            textBoxColor2.Name = "textBoxColor2";
            textBoxColor2.Size = new Size(125, 27);
            textBoxColor2.TabIndex = 8;
            textBoxColor2.TextAlign = HorizontalAlignment.Center;
            // 
            // textBoxSing2
            // 
            textBoxSing2.Location = new Point(392, 271);
            textBoxSing2.Name = "textBoxSing2";
            textBoxSing2.Size = new Size(125, 27);
            textBoxSing2.TabIndex = 9;
            textBoxSing2.TextAlign = HorizontalAlignment.Center;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(198, 88);
            label4.Name = "label4";
            label4.Size = new Size(47, 20);
            label4.TabIndex = 10;
            label4.Text = "動物1";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(429, 88);
            label5.Name = "label5";
            label5.Size = new Size(47, 20);
            label5.TabIndex = 11;
            label5.Text = "動物2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(593, 355);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBoxSing2);
            Controls.Add(textBoxColor2);
            Controls.Add(textBoxName2);
            Controls.Add(textBoxSing1);
            Controls.Add(textBoxColor1);
            Controls.Add(textBoxName1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(ButtonAnimalInstanceCreate);
            Name = "Form1";
            Text = "Animal Class Sample";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ButtonAnimalInstanceCreate;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxName1;
        private TextBox textBoxColor1;
        private TextBox textBoxSing1;
        private TextBox textBoxName2;
        private TextBox textBoxColor2;
        private TextBox textBoxSing2;
        private Label label4;
        private Label label5;
    }
}
