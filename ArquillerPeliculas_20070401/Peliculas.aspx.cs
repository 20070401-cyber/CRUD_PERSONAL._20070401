using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;

namespace ArquillerPeliculas_20070401
{
    public partial class Peliculas : System.Web.UI.Page
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\MINEDUCYT\Desktop\ArquillerPeliculas_20070401\ArquilerDePeliculas_20070401.accdb");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
            Label1.Text = "";
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text) || string.IsNullOrWhiteSpace(TextBox2.Text) ||
                string.IsNullOrWhiteSpace(TextBox3.Text) || string.IsNullOrWhiteSpace(TextBox4.Text) ||
                string.IsNullOrWhiteSpace(TextBox5.Text) || string.IsNullOrWhiteSpace(TextBox6.Text) ||
                string.IsNullOrWhiteSpace(TextBox7.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Por favor, complete todos los campos del formulario.')", true);
                return;
            }
            try
            {
                OleDbDataAdapter da = new OleDbDataAdapter("insert into Peliculas values('" + TextBox1.Text.Trim() + "','" + TextBox2.Text.Trim() + "', '" + TextBox3.Text.Trim() + "', '" + TextBox4.Text.Trim() + "', '" + TextBox5.Text.Trim() + "', '" + TextBox6.Text.Trim() + "', '" + TextBox7.Text.Trim() + "')", con);
                DataSet ds = new DataSet();
                da.Fill(ds);

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('¡Alquiler guardado con éxito!')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error al guardar')", true);
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("delete from Peliculas where ArquilerID=" + TextBox1.Text, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro de Venta Eliminado')", true);
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("select * from Peliculas", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text))
            {
                Label1.Text = "Ingrese un ID para buscar";
                return;
            }

            bool temp = false;
            try
            {
                con.Open();
                OleDbCommand cmd = new OleDbCommand("select * from Peliculas where ArquilerID=" + TextBox1.Text.Trim(), con);
                OleDbDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    TextBox2.Text = dr.GetValue(1).ToString();
                    TextBox3.Text = dr.GetValue(2).ToString();
                    TextBox4.Text = dr.GetValue(3).ToString();
                    TextBox5.Text = dr.GetValue(4).ToString();

                    if (dr.GetValue(6) != DBNull.Value)
                    {
                        DateTime fechaVal = Convert.ToDateTime(dr.GetValue(6));
                        TextBox6.Text = fechaVal.ToString("yyyy-MM-dd");
                        TextBox7.Text = fechaVal.ToString("yyyy-MM-dd");
                    }

                    temp = true;
                }

                if (temp == false)
                {
                    Label1.Text = "Register not found";
                }
                else
                {
                    Label1.Text = "Registro encontrado";
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error en la busqueda')", true);
            }
            finally
            {
                con.Close();
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text) || string.IsNullOrWhiteSpace(TextBox2.Text) ||
               string.IsNullOrWhiteSpace(TextBox3.Text) || string.IsNullOrWhiteSpace(TextBox4.Text) ||
               string.IsNullOrWhiteSpace(TextBox5.Text) || string.IsNullOrWhiteSpace(TextBox6.Text)
               || string.IsNullOrWhiteSpace(TextBox7.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Por favor, complete todos los campos para actualizar el registro.')", true);
                return;
            }
            try
            {
                OleDbDataAdapter da = new OleDbDataAdapter("UPDATE [Peliculas] SET [TituloPelicula]='" + TextBox2.Text.Trim() + "', [Genero]='" + TextBox3.Text.Trim() + "', [PrecioArquiler]=" + TextBox4.Text.Trim() + ", [NombreCliente]='" + TextBox5.Text.Trim() + "', [FechaArquiler]='" + TextBox6.Text.Trim() + "', [FechaDevolucion]='" + TextBox7.Text.Trim() + "' WHERE [ArquilerID]=" + TextBox1.Text.Trim(), con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Modificado de manera exitosa')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error al modificar:' )", true);
            }
        }
    }
}