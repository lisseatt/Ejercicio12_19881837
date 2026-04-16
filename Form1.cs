using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio12_19881837
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        System.Data.OleDb.OleDbConnection conBD = new System.Data.OleDb.OleDbConnection();
        String sAccion = "";

        public void abrirConexion()
        {
            // Se crea el string de conexión a la base de datos

            conBD.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=""C:\Users\MINEDUCYT\OneDrive\Documentos\Tecno Arci\Etapa de Informarse\Ejemplo Asíncrono\TriangulosA.accdb"";Persist Security Info=False";
            try

            {
                // Se abre la base de datos

                conBD.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("¡Error real!: " + ex.Message);
            }
        }
        public void cerrarConexion()
        {
            // Se chequea si está la conexión abierta
            if (conBD.State == ConnectionState.Open)
            {
                // Se cierra la conexión
                conBD.Close();
            }
        }
        private void desactivarAcciones()
        {
            btnConsulta.Enabled = false;
            btnAlta.Enabled = false;
            btnBaja.Enabled = false;
            btnModificacion.Enabled = false;
            btnAceptar.Enabled = true;
            btnCancelar.Enabled = true;
        }
        private void activarAcciones()
        {
            btnConsulta.Enabled = true;
            btnAlta.Enabled = true;
            btnBaja.Enabled = true;
            btnModificacion.Enabled = true;
            btnAceptar.Enabled = false;
            btnCancelar.Enabled = false;
            // Se cancela la acción a realizar
            sAccion = "";
        }



        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Capturamos los tres lados de los TextBox
                double a = Convert.ToDouble(txtLadoA.Text);
                double b = Convert.ToDouble(txtLadoB.Text);
                double c = Convert.ToDouble(txtLadoC.Text);

                // 2. Calculamos primero el semiperímetro (s)
                double s = (a + b + c) / 2;

                // 3. Calculamos el área usando la fórmula de Herón
                // Math.Sqrt es para la raíz cuadrada
                double area = Math.Sqrt(s * (s - a) * (s - b) * (s - c));

                // 4. Mostramos los resultados
                txtSemiperimetro.Text = s.ToString();
                txtArea.Text = area.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Asegúrate de llenar los tres lados con números.");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Se cierra la conexión antes de terminar
            cerrarConexion();
            // Se finaliza el programa
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            abrirConexion(); // Esto es lo único que debe haber aquí
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Consulta";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Alta";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Baja";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();

        }

        private void btnModificacion_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Modificación";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Se activan y desactivan los botones correspondientes
            activarAcciones();
        }

        private async void btnAceptar_Click(object sender, EventArgs e)
        {
            if (sAccion == "Consulta")
            {
                try
                {
                    if (Convert.ToInt32(txtCodigo.Text) > 0)
                    {
                        String sConsulta = "SELECT * FROM Triangulo WHERE Codigo= " + txtCodigo.Text;
                        OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                        OleDbDataReader oleReader = oleComando.ExecuteReader();
                        if (oleReader.Read())
                        {
                            txtLadoA.Text = Convert.ToString(oleReader["LadoA"]);
                            txtLadoB.Text = Convert.ToString(oleReader["LadoB"]);
                            txtLadoC.Text = Convert.ToString(oleReader["LadoC"]);
                            txtSemiperimetro.Text = Convert.ToString(oleReader["Semiperimetro"]);
                            txtArea.Text = Convert.ToString(oleReader["Area"]);
                        }
                        else
                        {
                            MessageBox.Show("No se encontró ningún Triángulo con ese código");
                        }
                    }
                }
                catch (Exception) { MessageBox.Show("Introducir un código válido"); }
            }
            else if (sAccion == "Alta")
            {
                try
                {
                    // 1. Validar entradas
                    if (string.IsNullOrWhiteSpace(txtLadoA.Text) || string.IsNullOrWhiteSpace(txtLadoB.Text) || string.IsNullOrWhiteSpace(txtLadoC.Text))
                    {
                        MessageBox.Show("Por favor, llena los tres lados.");
                        return;
                    }

                    // 2. Convertir y calcular
                    double a = Convert.ToDouble(txtLadoA.Text);
                    double b = Convert.ToDouble(txtLadoB.Text);
                    double c = Convert.ToDouble(txtLadoC.Text);
                    double s = (a + b + c) / 2;
                    double area = Math.Sqrt(s * (s - a) * (s - b) * (s - c));

                    // 3. Consulta usando PARÁMETROS (el signo ?)
                    // Esto evita errores de "número de valores" y problemas de puntos/comas
                    string sConsulta = "INSERT INTO Triangulo (LadoA, LadoB, LadoC, Semiperimetro, Area) VALUES (?, ?, ?, ?, ?)";

                    OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);

                    // 4. Agregar los valores en el orden exacto de los campos de arriba
                    oleComando.Parameters.AddWithValue("@LadoA", a);
                    oleComando.Parameters.AddWithValue("@LadoB", b);
                    oleComando.Parameters.AddWithValue("@LadoC", c);
                    oleComando.Parameters.AddWithValue("@Semiperimetro", s);
                    oleComando.Parameters.AddWithValue("@Area", area);

                   
                    await oleComando.ExecuteNonQueryAsync();
                    await Task.Delay(8000);

                    MessageBox.Show("¡Guardado con éxito de forma asíncrona!");
                    activarAcciones();
                    // Limpiar y resetear
                    txtLadoA.Clear(); txtLadoB.Clear(); txtLadoC.Clear();
                    txtSemiperimetro.Clear(); txtArea.Clear();
                    activarAcciones();
                }
                catch (Exception ex)
                {
                    // Este mensaje te dirá si el problema es un nombre de columna mal escrito
                    MessageBox.Show("Error crítico: " + ex.Message);
                }
            }
            else if (sAccion == "Baja")
            {
                try
                {
                    String sConsulta = "DELETE FROM Triangulo WHERE Codigo=" + txtCodigo.Text;
                    OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                    await oleComando.ExecuteNonQueryAsync();
                    await Task.Delay(8000);
                    MessageBox.Show("Registro eliminado de forma asincrona");
                    txtLadoA.Clear(); txtLadoB.Clear(); txtLadoC.Clear();
                    txtSemiperimetro.Clear(); txtArea.Clear();
                    activarAcciones();
                }
                catch (Exception) { MessageBox.Show("Error al eliminar"); }
            }
            else if (sAccion == "Modificación")
            {
                try
                {
                    // 1. Convertir y calcular nuevos valores
                    double a = double.Parse(txtLadoA.Text);
                    double b = double.Parse(txtLadoB.Text);
                    double c = double.Parse(txtLadoC.Text);
                    double s = (a + b + c) / 2;
                    double area = Math.Sqrt(s * (s - a) * (s - b) * (s - c));

                    // 2. Consulta de actualización con ?
                    string sConsulta = "UPDATE Triangulo SET LadoA=?, LadoB=?, LadoC=?, Semiperimetro=?, Area=? WHERE Codigo=?";

                    OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);

                    // 3. Añadir parámetros EN EL MISMO ORDEN que el SQL de arriba
                    oleComando.Parameters.AddWithValue("@LadoA", a);
                    oleComando.Parameters.AddWithValue("@LadoB", b);
                    oleComando.Parameters.AddWithValue("@LadoC", c);
                    oleComando.Parameters.AddWithValue("@Semiperimetro", s);
                    oleComando.Parameters.AddWithValue("@Area", area);
                    oleComando.Parameters.AddWithValue("@Codigo", txtCodigo.Text); // El Código va al final por el WHERE

                    await oleComando.ExecuteNonQueryAsync();
                    await Task.Delay(8000);
                    MessageBox.Show("¡Registro modificado de forma asincrona!");
                    txtLadoA.Clear(); txtLadoB.Clear(); txtLadoC.Clear();
                    txtSemiperimetro.Clear(); txtArea.Clear();
                    activarAcciones();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al modificar: " + ex.Message);
                }
            }


            // Se termina la acción realizada
            sAccion = "";
                // Se activan y desactivan los botones correspondientes
                activarAcciones();
            }
        }
    }

            

