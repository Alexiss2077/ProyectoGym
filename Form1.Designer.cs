namespace ProyectoGym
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            btnMiembros = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Mistral", 48F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(320, 54);
            label1.Name = "label1";
            label1.Size = new Size(129, 76);
            label1.TabIndex = 0;
            label1.Text = "GYM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Impact", 48F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(239, 115);
            label2.Name = "label2";
            label2.Size = new Size(314, 80);
            label2.TabIndex = 1;
            label2.Text = "EVOLUTION";
            // 
            // btnMiembros
            // 
            btnMiembros.BackColor = Color.DarkSlateGray;
            btnMiembros.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMiembros.ForeColor = Color.White;
            btnMiembros.Location = new Point(289, 369);
            btnMiembros.Name = "btnMiembros";
            btnMiembros.Size = new Size(203, 35);
            btnMiembros.TabIndex = 2;
            btnMiembros.Text = "Lista De Miembros";
            btnMiembros.UseVisualStyleBackColor = false;
            btnMiembros.Click += btnMiembros_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(788, 446);
            Controls.Add(btnMiembros);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Pagína de inicio";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnMiembros;
    }
}
