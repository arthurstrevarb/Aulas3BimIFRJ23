namespace ValidadorSenha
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
            Txt_Senha = new TextBox();
            Lbl_Resultado = new Label();
            Btn_Valida = new Button();
            Btn_Reset = new Button();
            SuspendLayout();
            // 
            // Txt_Senha
            // 
            Txt_Senha.Location = new Point(12, 45);
            Txt_Senha.Name = "Txt_Senha";
            Txt_Senha.PasswordChar = '*';
            Txt_Senha.Size = new Size(218, 23);
            Txt_Senha.TabIndex = 0;
            Txt_Senha.TextChanged += Txt_Senha_TextChanged;
            Txt_Senha.KeyDown += Txt_Senha_KeyDown;
            // 
            // Lbl_Resultado
            // 
            Lbl_Resultado.AutoSize = true;
            Lbl_Resultado.Font = new Font("Arial", 14.25F, FontStyle.Bold);
            Lbl_Resultado.Location = new Point(12, 95);
            Lbl_Resultado.Name = "Lbl_Resultado";
            Lbl_Resultado.Size = new Size(0, 22);
            Lbl_Resultado.TabIndex = 1;
            // 
            // Btn_Valida
            // 
            Btn_Valida.Location = new Point(245, 71);
            Btn_Valida.Name = "Btn_Valida";
            Btn_Valida.Size = new Size(111, 23);
            Btn_Valida.TabIndex = 2;
            Btn_Valida.Text = "Ver Senha";
            Btn_Valida.UseVisualStyleBackColor = true;
            Btn_Valida.Click += Btn_Valida_Click;
            // 
            // Btn_Reset
            // 
            Btn_Reset.Location = new Point(245, 42);
            Btn_Reset.Name = "Btn_Reset";
            Btn_Reset.Size = new Size(111, 23);
            Btn_Reset.TabIndex = 3;
            Btn_Reset.Text = "Limpar";
            Btn_Reset.UseVisualStyleBackColor = true;
            Btn_Reset.Click += Btn_Reset_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(368, 154);
            Controls.Add(Btn_Reset);
            Controls.Add(Btn_Valida);
            Controls.Add(Lbl_Resultado);
            Controls.Add(Txt_Senha);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Validador de Senhas";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Txt_Senha;
        private Label Lbl_Resultado;
        private Button button1;
        private Button Btn_Reset;
        private Button Btn_Valida;
    }
}
