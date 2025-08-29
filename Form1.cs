namespace ProyectoGym
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMiembros_Click(object sender, EventArgs e)
        {
            Lista_De_Miembros  listaDeMiembrosForm = new Lista_De_Miembros();

          
            listaDeMiembrosForm.ShowDialog();
        }
    }
}
