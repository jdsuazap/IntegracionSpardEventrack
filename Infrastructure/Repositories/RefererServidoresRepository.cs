using Core.Entities;
using Core.Interfaces;
using Core.ModelResponse;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    /// <summary>
    /// Clase Repositorio, encargada de ejecutar otros Querys, diferente del CRUD, a la Base de Datos
    /// </summary>
    public class RefererServidoresRepository : BaseRepository<RefererServidore>, IRefererServidoresRepository
    {
        public RefererServidoresRepository(DbModelContext context) : base(context) { }

        public async Task<bool> GetPermisoAccesoPorRefererServidores(string Referer, string Grupo)
        {
            string query = "SELECT dbo.GetPermisoAccesoPorRefererServidores(@RefererToSearch) AS Permiso";

            SqlParameter[] param = new[]{
                new SqlParameter("@RefererToSearch", Referer)
            };

            var result = await _context.Set<PermisoAccesoResult>()
                .FromSqlRaw(query, param)
                .FirstOrDefaultAsync();

            return result?.Permiso ?? false;
        }
    }
}
