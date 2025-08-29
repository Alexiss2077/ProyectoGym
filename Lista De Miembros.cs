using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;


namespace ProyectoGym
{
    public partial class Lista_De_Miembros : Form
    {
        public Lista_De_Miembros()
        {
            InitializeComponent();
            //conectar el  evento
        }

        private void listViewMiembros_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            // definir variables donde se guardaran los datos
            string nombre = txtNombre.Text.Trim();
            string edad = txtEdad.Text.Trim();
            string sexo = cbSexo.SelectedItem?.ToString();
            string estatura = txtEstatura.Text.Trim();
            string peso = txtPeso.Text.Trim();
            string planPago = cbPlanPago.SelectedItem?.ToString();
            string entrenador = chkSi.Checked ? "Sí" : "No";



            // Validar que todos los campos estén completos
            if (txtEstatura.Text == "" || txtNombre.Text == "" || txtPeso.Text == "" || txtEdad.Text == "")
            {
                MessageBox.Show("Por favor completa todos los campos.", "Campos incompletos",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // Validar nombre (solo letras y espacios)
            if (!Regex.IsMatch(nombre, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Error: Ingresa un nombre válido (solo letras).", "Nombre inválido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar edad (solo números enteros)
            if (!int.TryParse(edad, out int edadValor))
            {
                MessageBox.Show("Error: Ingresa una edad válida (solo números).", "Edad inválida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar estatura (número decimal)
            if (!float.TryParse(estatura, out float estaturaValor))
            {
                MessageBox.Show("Error: Ingresa una estatura válida (solo números, usa punto si es decimal).", "Estatura inválida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar peso (número decimal)
            if (!float.TryParse(peso, out float pesoValor))
            {
                MessageBox.Show("Error: Ingresa un peso válido (solo números, usa punto si es decimal).", "Peso inválido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //validar que la edad sea un número entre 0 y 100
            if (edadValor < 0 || edadValor > 100)
            {
                MessageBox.Show("Error: Ingresa una edad válida (entre 0 y 100).", "Edad inválida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Clear();

                return;
            }


            //validar que este seleccionado al menos un checkbox
            if (!chkSi.Checked && !chkNo.Checked)
            {
                MessageBox.Show("Por favor selecciona si deseas entrenador personal o no.", "Falta marcar una opción",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //limpiar los checkbox después de agregarlos al listview
            chkSi.Checked = false;
            chkNo.Checked = false;



            /////////////////Validar  selecciones de los ComBox, TANTO LA OPCION "SELECCIONE.." Y CUANDO NO SE SELECCIONA NINGUNA/////////

            if (cbSexo.SelectedIndex == -1) // si el combobox no tiuene seleccionsada una opción saldra la alerta
            {
                MessageBox.Show("Por favor, selecciona una opción en el campo 'Sexo'.", "Selección requerida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Detener la ejecución si no se selecciona una opción válida
            }

            // 
            if (cbPlanPago.SelectedIndex == -1) // si el cb planpago no tiene seleccionada una opción saldra la alerta
            {
                MessageBox.Show("Por favor, selecciona un plan de pago.", "Selección requerida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Detener la ejecución si no se selecciona una opción válida
            }

            if (cbSexo.SelectedIndex == 0)      // si el combobox tiene seleccionada la opcion "seleccionar..." saldra la alerta
            {
                MessageBox.Show("Por favor, selecciona una opción en el campo 'Sexo'.", "Selección requerida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (cbPlanPago.SelectedIndex == 0)
            {
                MessageBox.Show("Por favor, selecciona un plan de pago.", "Selección requerida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }








            // agrgar los datos a la lista

            ListViewItem item = new ListViewItem(nombre);
            item.SubItems.Add(edad);
            item.SubItems.Add(sexo);
            item.SubItems.Add(estatura);
            item.SubItems.Add(peso);                // se agregan los datos del usuario guardados en las variables a la lista
            item.SubItems.Add(planPago);
            item.SubItems.Add(entrenador);

            listViewMiembros.Items.Add(item);

            // Limpiar 
            txtNombre.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtPeso.Clear();                        //despues de agregar el miembro se limpian los textbox
            cbSexo.SelectedIndex = -1;
            cbPlanPago.SelectedIndex = -1;


            //// validar que el nombre solo contenga letras y espacios
            //if (!Regex.IsMatch(nombre, @"^[a-zA-Z\s]+$"))
            //{
            //    MessageBox.Show("Error: Ingresa un nombre válido (solo letras).", "Nombre inválido",
            //                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //// validar que la edad solo contenga números
            //if (!Regex.IsMatch(edad,  @"^\d+$"))
            //{
            //    MessageBox.Show("Error: Edad inválida (Por favor, solo ingresa letras).", "Edad inválida",
            //                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}


            //// validar que la estatura solo contenga números
            //if (!Regex.IsMatch(estatura, @"^\d+$"))
            //{
            //    MessageBox.Show("Error: Estatura inválida (Por favor, solo ingresa numeros).", "Estatura inválida",
            //                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}





        }

        private void cbSexo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbPlanPago_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbSexo_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void Lista_De_Miembros_Load(object sender, EventArgs e)
        {









            //cbSexo.SelectedIndex = -1;
            cbSexo.Items.Add("Seleccione...");
            cbSexo.SelectedIndex = 0;
            cbSexo.Items.AddRange(new string[] { "Femenino", "Masculino", "Otros" });   //Combobox para seleccionar el sexo
            cbSexo.DropDownStyle = ComboBoxStyle.DropDownList;// configuraacion para que el combobox se bloquee y el usuario no pueda escribir en el






            cbPlanPago.Items.Add("Seleccione...");
            cbPlanPago.SelectedIndex = 0;
            cbPlanPago.Items.AddRange(new string[] { "Visita", "Semanal", "Mensual" });         //Combobox para seleccionar el plan de pago
            cbPlanPago.DropDownStyle = ComboBoxStyle.DropDownList;





            //agregar las columnas al listview
            listViewMiembros.View = View.Details;
            listViewMiembros.Columns.Add("Nombre", 150);
            listViewMiembros.Columns.Add("Edad", 70);
            listViewMiembros.Columns.Add("Sexo", 80);
            listViewMiembros.Columns.Add("Estatura", 70);
            listViewMiembros.Columns.Add("Peso", 70);
            listViewMiembros.Columns.Add("Plan de pago", 100);
            listViewMiembros.Columns.Add("Entrenador personal", 150);
            //listViewMiembros.View = View.Details;
            listViewMiembros.FullRowSelect = true;  //para que se seleccione toda la fila

        }

        private void button1_Click(object sender, EventArgs e)          //Boton eliminar miembro
        {

            //boton de eliminar algun miembro (renglón del listview)
            if (listViewMiembros.SelectedItems.Count > 0)
            {
                var confirm = MessageBox.Show("¿Estás seguro de que deseas eliminar este miembro?",
                                              "Confirmar eliminación",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    listViewMiembros.Items.Remove(listViewMiembros.SelectedItems[0]);

                }
            }
            else       //en caso de que se seleccione el boton pero no haya ningun miembro seleccionado dara un mensaje de alerta para recordar al usuario
            {                                                                                                                  // que seleccione un miembro
                MessageBox.Show("Por favor selecciona un miembro para eliminar.", "Ningún elemento seleccionado",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void chkSi_CheckedChanged(object sender, EventArgs e)      //checkbox de si
        {
            if (chkSi.Checked)
            {
                chkNo.Checked = false;                      //if para cuando el checkbox de si esta seleccionado, el de no se deselecciona
            }
        }

        private void chkNo_CheckedChanged(object sender, EventArgs e)   //checkbox de no
        {
            if (chkNo.Checked)
            {
                chkSi.Checked = false;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)     //boton de editar miembro
        {

            if (listViewMiembros.Items.Count == 0)
            {
                MessageBox.Show("Aún no hay miembros registrados para editar.", "Lista vacía",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (listViewMiembros.SelectedItems.Count > 0)
            {
                // seleccionar el miembro (renglon) a borrar

                ListViewItem item = listViewMiembros.SelectedItems[0];

                // llenar los campos con los valores del item
                txtNombre.Text = item.SubItems[0].Text;
                txtEdad.Text = item.SubItems[1].Text;
                cbSexo.SelectedItem = item.SubItems[2].Text;
                txtEstatura.Text = item.SubItems[3].Text;
                txtPeso.Text = item.SubItems[4].Text;
                cbPlanPago.SelectedItem = item.SubItems[5].Text;

                //checkbox
                if (item.SubItems[6].Text == "Sí")
                {
                    chkSi.Checked = true;
                }
                else if (item.SubItems[6].Text == "No")
                {
                    chkNo.Checked = true;
                }

                // eliminar el item del list view
                listViewMiembros.Items.Remove(item);

                
            }
            else
            {
                MessageBox.Show("Por favor selecciona un miembro para editar.", "Ningún miemnbro seleccionado",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


           
        }
    }
}

                                                            //Integrantes
                                                            //      Gabriela Natalia de León Álvarez
                                                                  //        César Alexis de Luna Jiménez

