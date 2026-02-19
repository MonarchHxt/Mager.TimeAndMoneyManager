namespace Mager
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
            labelUser = new Label();
            LoginButt = new Button();
            textuserField = new TextBox();
            textpassField = new TextBox();
            labelPass = new Label();
            registerButt = new Button();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Benzin-Bold", 17.9999981F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(146, 9);
            label1.Name = "label1";
            label1.Size = new Size(271, 75);
            label1.TabIndex = 0;
            label1.Text = "РЕГИСТРАЦИЯ";
            // 
            // labelUser
            // 
            labelUser.AutoSize = true;
            labelUser.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelUser.Location = new Point(160, 143);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(61, 15);
            labelUser.TabIndex = 1;
            labelUser.Text = "username";
            labelUser.Click += label2_Click;
            // 
            // LoginButt
            // 
            LoginButt.Font = new Font("Benzin-Bold", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LoginButt.Location = new Point(263, 234);
            LoginButt.Name = "LoginButt";
            LoginButt.Size = new Size(103, 58);
            LoginButt.TabIndex = 2;
            LoginButt.Text = "LOGIN";
            LoginButt.UseVisualStyleBackColor = true;
            // 
            // textuserField
            // 
            textuserField.Location = new Point(160, 161);
            textuserField.Name = "textuserField";
            textuserField.Size = new Size(206, 23);
            textuserField.TabIndex = 3;
            textuserField.TextChanged += textuserField_TextChanged;
            // 
            // textpassField
            // 
            textpassField.Location = new Point(160, 205);
            textpassField.Name = "textpassField";
            textpassField.Size = new Size(206, 23);
            textpassField.TabIndex = 4;
            textpassField.TextChanged += textpassField_TextChanged;
            // 
            // labelPass
            // 
            labelPass.AutoSize = true;
            labelPass.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelPass.Location = new Point(160, 187);
            labelPass.Name = "labelPass";
            labelPass.Size = new Size(59, 15);
            labelPass.TabIndex = 5;
            labelPass.Text = "password";
            // 
            // registerButt
            // 
            registerButt.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            registerButt.Font = new Font("Benzin-Bold", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 204);
            registerButt.Location = new Point(160, 234);
            registerButt.Name = "registerButt";
            registerButt.Size = new Size(97, 58);
            registerButt.TabIndex = 6;
            registerButt.Text = "REGISTER";
            registerButt.UseVisualStyleBackColor = true;
            registerButt.Click += button2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label4.Location = new Point(176, 55);
            label4.Name = "label4";
            label4.Size = new Size(217, 15);
            label4.TabIndex = 7;
            label4.Text = "Контролируй свои финансы и идеи: \r\n";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label5.Location = new Point(173, 70);
            label5.Name = "label5";
            label5.Size = new Size(63, 30);
            label5.TabIndex = 8;
            label5.Text = "-доходы \r\n-расходы \r\n";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label7.Location = new Point(176, 100);
            label7.Name = "label7";
            label7.Size = new Size(221, 15);
            label7.TabIndex = 10;
            label7.Text = "Заметки — всё в одном приложении.";
            label7.Click += label7_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(609, 354);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(registerButt);
            Controls.Add(labelPass);
            Controls.Add(textpassField);
            Controls.Add(textuserField);
            Controls.Add(LoginButt);
            Controls.Add(labelUser);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Mager. Регистрация";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label labelUser;
        private Button LoginButt;
        private TextBox textuserField;
        private TextBox textpassField;
        private Label labelPass;
        private Button registerButt;
        private Label label4;
        private Label label5;
        private Label label7;
    }
}
