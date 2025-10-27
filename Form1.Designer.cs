namespace Banco_de_dados_local_manualmente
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
            buttonCadastrarTabela = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // buttonCadastrarTabela
            // 
            buttonCadastrarTabela.Location = new Point(12, 12);
            buttonCadastrarTabela.Name = "buttonCadastrarTabela";
            buttonCadastrarTabela.Size = new Size(153, 23);
            buttonCadastrarTabela.TabIndex = 0;
            buttonCadastrarTabela.Text = "Cadastrar Nova Tabela";
            buttonCadastrarTabela.UseVisualStyleBackColor = true;
            buttonCadastrarTabela.Click += AdicionarTabela;
            // 
            // button1
            // 
            button1.Location = new Point(12, 86);
            button1.Name = "button1";
            button1.Size = new Size(153, 23);
            button1.TabIndex = 1;
            button1.Text = "Deletar Tabela";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(buttonCadastrarTabela);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonCadastrarTabela;
        private Button button1;
    }
}