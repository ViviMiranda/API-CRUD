using System.Data;
using System.Data.SqlClient;
using prjAPI3.Models.catEmpleados;

namespace prjAPI3.Data
{
    public class clsCatEmpleadosData
    {
        private readonly string conexion;

        public clsCatEmpleadosData(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("CadenaSQL");
        }


        public async Task<List<clsCatEmpleados>> ListaEmpleados()
        {
            List<clsCatEmpleados> lista = new List<clsCatEmpleados>();
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listaEmpleados", con);
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new clsCatEmpleados
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                            strCorreo = reader["CORREO"].ToString(),
                            dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                            strFechaContratacion = reader["FECHACONTRATO"].ToString(),
                            strEstatus = reader["ESTATUS"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public async Task<clsCatEmpleados> ObtenerEmpleado(int pintIdEmpleado)
        {
            clsCatEmpleados objEmpleado = new clsCatEmpleados();
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_obtenerEmpleados", con);

                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);

                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        objEmpleado = new clsCatEmpleados
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                            strCorreo = reader["CORREO"].ToString(),
                            dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                            strFechaContratacion = reader["FECHACONTRATO"].ToString(),
                            strEstatus = reader["ESTATUS"].ToString()
                        };
                    }
                }
            }
            return objEmpleado;
        }


        public async Task<bool> CrearEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            bool bolRespuesta = true;

            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_crearEmpleado", con);

                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleado.dblSueldo);
                cmd.Parameters.AddWithValue("@FechaContrato", pobjCatEmpleado.strFechaContratacion);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus);

                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
                catch (Exception ex)
                {
                    return false;
                }

            }
            return bolRespuesta;
        }



        public async Task<bool> EditarEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            bool bolRespuesta = true;

            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_editarEmpleado", con);

                cmd.Parameters.AddWithValue("@IdEmpleado", pobjCatEmpleado.intIdEmpleado);
                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleado.dblSueldo);
                cmd.Parameters.AddWithValue("@FechaContrato", pobjCatEmpleado.strFechaContratacion);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus);

                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
                catch (Exception ex)
                {
                    return false;
                }

            }
            return bolRespuesta;
        }


        public async Task<bool> EliminarEmpleado(int pintIdEmpleado)
        {
            bool bolRespuesta = true;

            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminarEmpleado", con);

                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);

                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
                catch (Exception ex)
                {
                    return false;
                }

            }
            return bolRespuesta;
        }


    }

}