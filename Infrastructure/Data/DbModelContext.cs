using Core.CustomEntities;
using Core.Entities;
using Core.ModelResponse;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public partial class DbModelContext : DbContext
    {
        public DbModelContext()
        {
        }

        public DbModelContext(DbContextOptions<DbModelContext> options)
            : base(options)
        {
        }

        #region Propiedades Contexto

        public virtual DbSet<ResponseAction> ResponseActions { get; set; }
        public virtual DbSet<ResponseActionUrl> ResponseActionUrls { get; set; }
        public virtual DbSet<ResponseJsonString> ResponseJsonStrings { get; set; }
        public virtual DbSet<ActividadesPendientesContrato> ActividadesPendientesContratos { get; set; }
        public virtual DbSet<AppsFileServerPath> AppsFileServerPaths { get; set; }           
        public virtual DbSet<PeticionesCors> PeticionesCors { get; set; }
        public virtual DbSet<RefererServidore> RefererServidores { get; set; }
        public virtual DbSet<Usuario> Usuarios { get; set; }

        public virtual DbSet<HashCertifiedValidation> HashCertifiedValidations { get; set; }
      
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Modern_Spanish_CI_AS");

            modelBuilder.ApplyAllConfigurations();

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
