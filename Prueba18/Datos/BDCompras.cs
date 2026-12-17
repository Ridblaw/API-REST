using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using Prueba18.Models;

namespace Prueba18.Datos
{
    public class BDCompras
    {
        string CONEXIONN = "Data Source=192.168.18.21;Initial Catalog=Gasto;Integrated Security=True";

        public bool Guardar(BECompras eCompras)
        {
            bool restp;
            try
            {
                using (SqlConnection cn = new SqlConnection(CONEXIONN))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasCrear", cn);
                    cm.Parameters.AddWithValue("l_DesCompras", eCompras.l_DesCompras);
                    cm.Parameters.AddWithValue("n_Precio", eCompras.n_Precio);
                    cm.Parameters.AddWithValue("l_fecha", eCompras.l_FechaCompra);
                    cm.CommandType = CommandType.StoredProcedure;
                    cm.ExecuteNonQuery();
                }
                restp = true;
            }
            catch (Exception e)
            {
                restp = false;
            }
            return restp;
        }
        public bool Editar(BECompras eCompras)
        {
            bool restp;
            try
            {
                using (SqlConnection cn = new SqlConnection(CONEXIONN))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasEditar", cn);
                    cm.Parameters.AddWithValue("id_Compras", eCompras.id_Compras);
                    cm.Parameters.AddWithValue("l_DesCompras", eCompras.l_DesCompras);
                    cm.Parameters.AddWithValue("n_Precio", eCompras.n_Precio); 
                    cm.CommandType = CommandType.StoredProcedure;
                    cm.ExecuteNonQuery();
                }
                restp = true;
            }
            catch (Exception e)
            {
                restp = false;
            }
            return restp;
        }
        public bool Eliminar(BECompras eCompras)
        {
            bool restp;
            try
            {
                using (SqlConnection cn = new SqlConnection(CONEXIONN))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasEliminar", cn);
                    cm.Parameters.AddWithValue("id_Compras", eCompras.id_Compras); 
                    cm.CommandType = CommandType.StoredProcedure;
                    cm.ExecuteNonQuery();
                }
                restp = true;
            }
            catch (Exception e)
            {
                restp = false;
            }
            return restp;
        }
        public BECompras Seleccionar(BECompras eCompras)
        {
            var restp = new BECompras();
            try
            {
                using (SqlConnection cn = new SqlConnection(CONEXIONN))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasSelecionar", cn);
                    cm.CommandType = CommandType.StoredProcedure;
                    using (var dr = cm.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            restp.l_DesCompras = dr["l_DesCompras"].ToString();
                            restp.n_Precio = Convert.ToInt32(dr["n_Precio"].ToString());
                            restp.id_Compras = Convert.ToInt32(dr["id_Compras"].ToString());
                        }
                    }
                }

            }
            catch (Exception e)
            {

            }
            return restp;
        }
        public List<BECompras> Listar(BECompras eCompras)
        {
            var restp = new List<BECompras>();
            try
            {
                using (SqlConnection cn = new SqlConnection(CONEXIONN))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasTodo", cn); 
                    cm.CommandType = CommandType.StoredProcedure;
                    using (var dr = cm.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            restp.Add(new BECompras() {
                                l_DesCompras = dr["l_DesCompras"].ToString(),
                                n_Precio = Convert.ToInt32(dr["n_Precio"].ToString()),
                                id_Compras = Convert.ToInt32(dr["id_Compras"].ToString()),
                            });
                        }
                    }
                }
        
            }
            catch (Exception e)
            {
                 
            }
            return restp;
        }
    }
}