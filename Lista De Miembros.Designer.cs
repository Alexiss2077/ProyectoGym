namespace ProyectoGym
{
    partial class Lista_De_Miembros
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            label2 = new Label();
            txtPeso = new TextBox();
            label3 = new Label();
            txtEstatura = new TextBox();
            label4 = new Label();
            label5 = new Label();
            cbSexo = new ComboBox();
            cbPlanPago = new ComboBox();
            label6 = new Label();
            btnAgregar = new Button();
            listViewMiembros = new ListView();
            btnEliminar = new Button();
            label7 = new Label();
            chkSi = new CheckBox();
            chkNo = new CheckBox();
            btnEditar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(55, 23);
            label1.Name = "label1";
            label1.Size = new Size(94, 23);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.ForeColor = Color.Black;
            txtNombre.Location = new Point(155, 23);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(283, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtEdad
            // 
            txtEdad.BackColor = Color.White;
            txtEdad.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEdad.ForeColor = Color.Black;
            txtEdad.Location = new Point(573, 20);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(89, 27);
            txtEdad.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(501, 20);
            label2.Name = "label2";
            label2.Size = new Size(66, 23);
            label2.TabIndex = 2;
            label2.Text = "Edad:";
            // 
            // txtPeso
            // 
            txtPeso.BackColor = Color.White;
            txtPeso.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPeso.ForeColor = Color.Black;
            txtPeso.Location = new Point(573, 129);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(89, 27);
            txtPeso.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(501, 129);
            label3.Name = "label3";
            label3.Size = new Size(63, 23);
            label3.TabIndex = 4;
            label3.Text = "Peso:";
            // 
            // txtEstatura
            // 
            txtEstatura.BackColor = Color.White;
            txtEstatura.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEstatura.ForeColor = Color.Black;
            txtEstatura.Location = new Point(573, 76);
            txtEstatura.Name = "txtEstatura";
            txtEstatura.Size = new Size(89, 27);
            txtEstatura.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(470, 76);
            label4.Name = "label4";
            label4.Size = new Size(97, 23);
            label4.TabIndex = 6;
            label4.Text = "Estatura:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(80, 74);
            label5.Name = "label5";
            label5.Size = new Size(66, 23);
            label5.TabIndex = 8;
            label5.Text = "Sexo:";
            // 
            // cbSexo
            // 
            cbSexo.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbSexo.FormattingEnabled = true;
            cbSexo.Location = new Point(155, 74);
            cbSexo.Name = "cbSexo";
            cbSexo.Size = new Size(283, 26);
            cbSexo.TabIndex = 9;
            cbSexo.SelectedIndexChanged += cbSexo_SelectedIndexChanged_1;
            // 
            // cbPlanPago
            // 
            cbPlanPago.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbPlanPago.FormattingEnabled = true;
            cbPlanPago.Location = new Point(155, 126);
            cbPlanPago.Name = "cbPlanPago";
            cbPlanPago.Size = new Size(283, 26);
            cbPlanPago.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(3, 123);
            label6.Name = "label6";
            label6.Size = new Size(143, 23);
            label6.TabIndex = 10;
            label6.Text = "Plan de pago:";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.White;
            btnAgregar.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.DarkSlateGray;
            btnAgregar.Location = new Point(68, 198);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(206, 26);
            btnAgregar.TabIndex = 12;
            btnAgregar.Text = "Agregar Nuevo Miembro";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // listViewMiembros
            // 
            listViewMiembros.Location = new Point(55, 232);
            listViewMiembros.Name = "listViewMiembros";
            listViewMiembros.Size = new Size(704, 239);
            listViewMiembros.TabIndex = 13;
            listViewMiembros.UseCompatibleStateImageBehavior = false;
            listViewMiembros.SelectedIndexChanged += listViewMiembros_SelectedIndexChanged;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.White;
            btnEliminar.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.DarkSlateGray;
            btnEliminar.Location = new Point(301, 200);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(206, 26);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar Miembro";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(254, 164);
            label7.Name = "label7";
            label7.Size = new Size(288, 23);
            label7.TabIndex = 15;
            label7.Text = "¿Desea entrenador personal?";
            // 
            // chkSi
            // 
            chkSi.AutoSize = true;
            chkSi.Location = new Point(584, 163);
            chkSi.Margin = new Padding(3, 2, 3, 2);
            chkSi.Name = "chkSi";
            chkSi.Size = new Size(35, 19);
            chkSi.TabIndex = 16;
            chkSi.Text = "Si";
            chkSi.UseVisualStyleBackColor = true;
            chkSi.CheckedChanged += chkSi_CheckedChanged;
            // 
            // chkNo
            // 
            chkNo.AutoSize = true;
            chkNo.Location = new Point(584, 176);
            chkNo.Margin = new Padding(3, 2, 3, 2);
            chkNo.Name = "chkNo";
            chkNo.Size = new Size(42, 19);
            chkNo.TabIndex = 17;
            chkNo.Text = "No";
            chkNo.UseVisualStyleBackColor = true;
            chkNo.CheckedChanged += chkNo_CheckedChanged;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.White;
            btnEditar.Font = new Font("Georgia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = Color.DarkSlateGray;
            btnEditar.Location = new Point(542, 200);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(206, 26);
            btnEditar.TabIndex = 18;
            btnEditar.Text = "Editar Miembro";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // Lista_De_Miembros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(818, 505);
            Controls.Add(btnEditar);
            Controls.Add(chkNo);
            Controls.Add(chkSi);
            Controls.Add(label7);
            Controls.Add(btnEliminar);
            Controls.Add(listViewMiembros);
            Controls.Add(btnAgregar);
            Controls.Add(cbPlanPago);
            Controls.Add(label6);
            Controls.Add(cbSexo);
            Controls.Add(label5);
            Controls.Add(txtEstatura);
            Controls.Add(label4);
            Controls.Add(txtPeso);
            Controls.Add(label3);
            Controls.Add(txtEdad);
            Controls.Add(label2);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            ForeColor = Color.White;
            Name = "Lista_De_Miembros";
            Text = "Lista De Miembros";
            Load += Lista_De_Miembros_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private Label label2;
        private TextBox txtPeso;
        private Label label3;
        private TextBox txtEstatura;
        private Label label4;
        private Label label5;
        private ComboBox cbSexo;
        private ComboBox cbPlanPago;
        private Label label6;
        private Button btnAgregar;
        private ListView listViewMiembros;
        private Button btnEliminar;
        private Label label7;
        private CheckBox chkSi;
        private CheckBox chkNo;
        private Button btnEditar;
    }
}