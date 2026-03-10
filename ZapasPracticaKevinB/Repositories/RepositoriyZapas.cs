using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ZapasPracticaKevinB.Data;
using ZapasPracticaKevinB.Models;

namespace ZapasPracticaKevinB.Repositories
{
    public class RepositoriyZapas
    {
        private ZapasContext context;

        public RepositoriyZapas(ZapasContext context)
        {
            this.context = context;
        }


        public async Task<List<Zapatilla>> GetAllZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task<Zapatilla> FindZapatilla(int idProducto)
        {
            return await this.context.Zapatillas.Where(z => z.IdProducto == idProducto).FirstOrDefaultAsync();
        }
        public async Task<int> ImagenesZapatillaCountAsync(int idProducto)
        {
            return await this.context.ImagenZapatilla.Where(z => z.IdProducto == idProducto).CountAsync();
        }
        public async Task<ModelZapatillaImagen> GetEmpleadosPlantillaHospitalAsync(int idProducto, int posicion)
        {
            string sql = "EXEC SP_IMAGENES_ZAPATILLAS @IDPRODUCTO = @IDPRODUCTO, @POSICION = @POSICION, @registros = @registros OUT";
            SqlParameter pamId = new SqlParameter("@IDPRODUCTO", idProducto);
            SqlParameter pamPosicion = new SqlParameter("@POSICION", posicion);
            SqlParameter pamReg = new SqlParameter("@registros", 0);
            pamReg.DbType = DbType.Int32;
            pamReg.Direction = ParameterDirection.Output;

            var consulta = this.context.ImagenZapatilla.FromSqlRaw(sql, pamId, pamPosicion, pamReg);

            List<ImagenZapatilla> zapatillas = await consulta.ToListAsync();
            int registros = (int)pamReg.Value;
            return new ModelZapatillaImagen
            {
                Zapatillas = zapatillas,
                NumeroRegistros = registros
            };
        }


    }
}
