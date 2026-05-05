using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data.SqlClient;

namespace Guia7_6376115
{
    public partial class Form1 : Form
    {
        private SqlConnection conn1;
        private SqlDataAdapter da1;
        private SqlDataReader dr1;
        private string sCn1;

        OleDbConnection cnn = new OleDbConnection();
        public Form1()
        {
            InitializeComponent();

            cnn.ConnectionString = "Provider=SQLOLEDB;Server=DAN\\SQLEXPRESS;Database=BD_6376115;Uid=sa;Pwd=123456";
            modificar1.Visible = false;
            conexion cn1 = new
            conexion();
            cn1.conec();
            sCn1 = cn1.cadena;
            conn1 = new SqlConnection(sCn1);
            conn1.Open();

        }

        private void buscar1_Click(object sender, EventArgs e)
        {
            textedad1.Visible = true;
            textnom1.Visible = true;
            textapel1.Visible = true;
            modificar1.Visible = true;
            //Variable que tendra la consulta
            string seleccion;
            seleccion = "Select * From Participantes where Codigo='" + textcod1.Text + "'";
            da1 = new SqlDataAdapter(seleccion, conn1);
            SqlParameter prm = new SqlParameter("Codigo", SqlDbType.VarChar);
            prm.Value = textcod1.Text;
            da1.SelectCommand.Parameters.Add(prm); dr1 = da1.SelectCommand.ExecuteReader();
            while (dr1.Read())
            {
                textnom1.Text = dr1["Nombres"].ToString().Trim();
                textapel1.Text = dr1["Apellidos"].ToString().Trim();
                textedad1.Text = dr1["Edad"].ToString().Trim();
            }
            if (dr1 != null)
            {
                MessageBox.Show("Datos encontrados");
                dr1.Close();
            }
        }

        private void modificar1_Click(object sender, EventArgs e)
        {
            string actualizar;
            actualizar = "update Participantes set " + " Nombres= '" + textnom1.Text + "', Apellidos= '" +
                textapel1.Text + "', Edad= '" + textedad1.Text + "' where Codigo =" + textcod1.Text + "";

            OleDbCommand datos = new OleDbCommand(actualizar, cnn);
            cnn.Open();
            //mandando sql a base de datos
            datos.ExecuteNonQuery();
            cnn.Close();
            MessageBox.Show("REGISTRO ACTUALIZADO");
            Reset();
        }

        private void Reset()
        {
            textcod1.Text = "";
            textnom1.Text = "";
            textapel1.Text = "";
            textedad1.Text = "";
            textedad1.Visible = false;
            textnom1.Visible = false;
            textapel1.Visible = false;
            modificar1.Visible = false;
            Form2 formu2 = new Form2();
            //mostramos el form2
            formu2.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void eliminar1_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "DELETE FROM Participantes WHERE Codigo = @cod";
                SqlCommand cmd = new SqlCommand(sql, conn1);

                cmd.Parameters.Add("@cod", SqlDbType.VarChar).Value = textcod1.Text.Trim();

                int filas = cmd.ExecuteNonQuery();

                if (filas > 0)
                {
                    MessageBox.Show("Registro eliminado de la tabla");
                    Reset();
                }
                else
                {
                    MessageBox.Show("No se encontró el registro con ese código");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico: " + ex.Message);
            }
        }

        private void salir2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }

}

