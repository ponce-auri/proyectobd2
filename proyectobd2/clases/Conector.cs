using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.Data.SqlClient;


namespace proyectobd2.clases
{
    internal class Conector
    {
        string cadena = "Server=tcp:grupo7.database.windows.net,1433;Database=Pruebas;User ID=AdminSA;Password=GrupoNumero7;Trusted_Connection=False;Encrypt=True";

        SqlTransaction myTxn;
        SqlConnection myConn;
        SqlCommandBuilder cust;
        SqlCommand myCommand;
        SqlDataAdapter da;

        public void abrir()
        {

            myConn = new SqlConnection(cadena);
            myConn.Open();
            // MessageBox.Show("conectado");

            myCommand = myConn.CreateCommand();
            myTxn = myConn.BeginTransaction(System.Data.IsolationLevel.Serializable);
            myCommand.Connection = myConn;
            myCommand.Transaction = myTxn;
        }
        public DataSet select(string query)
        {
            DataSet ds = new DataSet();
            da = new SqlDataAdapter(query, myConn);
            da.SelectCommand.Transaction = myTxn;
            cust = new SqlCommandBuilder(da);
            da.Fill(ds);
            return ds;

        }
        public void actoins(string query)
        {

            myCommand.CommandText = query;
            myCommand.ExecuteNonQuery();

        }
        public void cerrar()
        {
            myTxn.Commit();
            myConn.Close();
        }

        public DataTable Consultar(string query)
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                conn.Open();
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int EjecutarSPNonQuery(string sp, List<SqlParameter> parametros)
        {
            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(sp, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parametros != null)
                {
                    foreach (var p in parametros)
                    {
                        cmd.Parameters.Add(p);
                    }
                }

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public DataTable CargarEstructura(string tabla)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand($"SELECT TOP 0 * FROM {tabla}", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }

       
    }


}
