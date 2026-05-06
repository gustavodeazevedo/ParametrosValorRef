namespace ParametrosValorRef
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
            components = new System.ComponentModel.Container();
            txtVarA = new TextBox();
            txtVarB = new TextBox();
            txtResA = new TextBox();
            txtResB = new TextBox();
            btnValor = new Button();
            btnRef = new Button();
            SuspendLayout();
            // 
            // txtVarA
            // 
            txtVarA.Location = new Point(32, 32);
            txtVarA.Name = "txtVarA";
            txtVarA.Size = new Size(150, 27);
            txtVarA.TabIndex = 0;
            // 
            // txtVarB
            // 
            txtVarB.Location = new Point(32, 72);
            txtVarB.Name = "txtVarB";
            txtVarB.Size = new Size(150, 27);
            txtVarB.TabIndex = 1;
            // 
            // txtResA
            // 
            txtResA.Location = new Point(248, 32);
            txtResA.Name = "txtResA";
            txtResA.ReadOnly = true;
            txtResA.Size = new Size(150, 27);
            txtResA.TabIndex = 4;
            // 
            // txtResB
            // 
            txtResB.Location = new Point(248, 72);
            txtResB.Name = "txtResB";
            txtResB.ReadOnly = true;
            txtResB.Size = new Size(150, 27);
            txtResB.TabIndex = 5;
            // 
            // btnValor
            // 
            btnValor.Location = new Point(32, 128);
            btnValor.Name = "btnValor";
            btnValor.Size = new Size(150, 29);
            btnValor.TabIndex = 2;
            btnValor.Text = "Por Valor";
            btnValor.UseVisualStyleBackColor = true;
            btnValor.Click += btnValor_Click;
            // 
            // btnRef
            // 
            btnRef.Location = new Point(248, 128);
            btnRef.Name = "btnRef";
            btnRef.Size = new Size(150, 29);
            btnRef.TabIndex = 3;
            btnRef.Text = "Por Referência";
            btnRef.UseVisualStyleBackColor = true;
            btnRef.Click += btnRef_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 200);
            Controls.Add(btnRef);
            Controls.Add(btnValor);
            Controls.Add(txtResB);
            Controls.Add(txtResA);
            Controls.Add(txtVarB);
            Controls.Add(txtVarA);
            Name = "Form1";
            Text = "Parâmetros por Valor e Referência";
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtVarA;
        private TextBox txtVarB;
        private TextBox txtResA;
        private TextBox txtResB;
        private Button btnValor;
        private Button btnRef;

        #endregion
    }
}
