namespace Steam_Library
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
            TxtName = new TextBox();
            TxtPassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            BtnLogin = new Button();
            BtnRegister = new Button();
            SuspendLayout();
            // 
            // TxtName
            // 
            TxtName.Location = new Point(264, 139);
            TxtName.Name = "TxtName";
            TxtName.Size = new Size(241, 23);
            TxtName.TabIndex = 0;
            // 
            // TxtPassword
            // 
            TxtPassword.Location = new Point(264, 238);
            TxtPassword.Name = "TxtPassword";
            TxtPassword.Size = new Size(241, 23);
            TxtPassword.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(175, 142);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 2;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(175, 241);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 3;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Trebuchet MS", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(309, 38);
            label3.Name = "label3";
            label3.Size = new Size(107, 43);
            label3.TabIndex = 4;
            label3.Text = "Login";
            // 
            // BtnLogin
            // 
            BtnLogin.Location = new Point(441, 307);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(75, 23);
            BtnLogin.TabIndex = 5;
            BtnLogin.Text = "Conectar";
            BtnLogin.UseVisualStyleBackColor = true;
            // 
            // BtnRegister
            // 
            BtnRegister.Location = new Point(215, 307);
            BtnRegister.Name = "BtnRegister";
            BtnRegister.Size = new Size(75, 23);
            BtnRegister.TabIndex = 6;
            BtnRegister.Text = "Registrarce";
            BtnRegister.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(717, 385);
            Controls.Add(BtnRegister);
            Controls.Add(BtnLogin);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(TxtPassword);
            Controls.Add(TxtName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TxtName;
        private TextBox TxtPassword;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button BtnLogin;
        private Button BtnRegister;
    }
}
