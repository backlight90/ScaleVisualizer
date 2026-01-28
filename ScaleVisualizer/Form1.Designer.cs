namespace ScaleVisualizer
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
            label1 = new Label();
            Cbb_Tonic = new ComboBox();
            Cbb_Scale = new ComboBox();
            label2 = new Label();
            Lbl_Result = new Label();
            Btn_Calculate = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(33, 38);
            label1.Name = "label1";
            label1.Size = new Size(223, 31);
            label1.TabIndex = 0;
            label1.Text = "Select the 1st (Tonic)";
            // 
            // Cbb_Tonic
            // 
            Cbb_Tonic.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cbb_Tonic.FormattingEnabled = true;
            Cbb_Tonic.Items.AddRange(new object[] { "A", "A# / Bb", "B", "C", "C# / Db", "D", "D# / Eb", "E", "F", "F# / Gb", "G", "G# / Ab" });
            Cbb_Tonic.Location = new Point(33, 94);
            Cbb_Tonic.Name = "Cbb_Tonic";
            Cbb_Tonic.Size = new Size(237, 39);
            Cbb_Tonic.TabIndex = 1;
            // 
            // Cbb_Scale
            // 
            Cbb_Scale.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cbb_Scale.FormattingEnabled = true;
            Cbb_Scale.Items.AddRange(new object[] { "Major", "Minor", "Major Pentatonic", "Minor Pentatonic" });
            Cbb_Scale.Location = new Point(558, 94);
            Cbb_Scale.Name = "Cbb_Scale";
            Cbb_Scale.Size = new Size(237, 39);
            Cbb_Scale.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(558, 38);
            label2.Name = "label2";
            label2.Size = new Size(150, 31);
            label2.TabIndex = 2;
            label2.Text = "Select a scale";
            // 
            // Lbl_Result
            // 
            Lbl_Result.AutoSize = true;
            Lbl_Result.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lbl_Result.Location = new Point(33, 209);
            Lbl_Result.Name = "Lbl_Result";
            Lbl_Result.Size = new Size(87, 31);
            Lbl_Result.TabIndex = 4;
            Lbl_Result.Text = "Result: ";
            // 
            // Btn_Calculate
            // 
            Btn_Calculate.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_Calculate.Location = new Point(624, 294);
            Btn_Calculate.Name = "Btn_Calculate";
            Btn_Calculate.Size = new Size(171, 50);
            Btn_Calculate.TabIndex = 5;
            Btn_Calculate.Text = "Calculate";
            Btn_Calculate.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(838, 391);
            Controls.Add(Btn_Calculate);
            Controls.Add(Lbl_Result);
            Controls.Add(Cbb_Scale);
            Controls.Add(label2);
            Controls.Add(Cbb_Tonic);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox Cbb_Tonic;
        private ComboBox Cbb_Scale;
        private Label label2;
        private Label Lbl_Result;
        private Button Btn_Calculate;
    }
}
