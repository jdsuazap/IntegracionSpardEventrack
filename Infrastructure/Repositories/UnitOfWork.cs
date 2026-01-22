using AutoMapper;
using Core.DTOs.FilesDto;
using Core.Entities;
using Core.Entities.SCRWebEntities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    /// <summary>
    /// Clase encargada de guardar los cambios en la Base de Datos
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DbModelContext _context;
        private readonly DbOracleContext _oracleContext;
        private readonly DbSispoContext _sispoContext;

        /*
        * fecha: 19/12/2023
        * clave: asd6f4sad65f4sad4f6asd65f65as6f
        * carlos vargas
        */
        private readonly DbAireContext _aireContext;

        private readonly IMapper _mapper;
        private readonly IDbConnection _dapperSource;

        private readonly IRepository<AppsFileServerPath> _appsFileServerPathRepository;

        private readonly IRepository<PeticionesCors> _peticionesCorsRepository;
        private readonly IRepositoryOracle<gnl_peticiones_cors> _peticionesCorsOracleRepository;
        private readonly IRepositoryOracle<gnl_rutas_archivo_servidor> _rutasArchivoServidorOracleRepository;

        private readonly IRepositoryOracle2<gnl_actividades> _actividadesOracleRepository;
        private readonly IRepositoryOracle2<gnl_tipos_soporte> _tiposSoporteOracleRepository;

        private readonly IRepositoryOracle<gnl_soportes> _gnlsoportesOracleRepository;

        private readonly IRefererServidoresRepository _refererHostRepository;
        private readonly IRefererServidoresRepositoryOracle _refererHostRepositoryOracle;

        private readonly IUsuarioRepository _usuarioRepository;

        /*
        * fecha: 19/12/2023
        * clave: 5e6ewrt546weasdf _06
        * carlos vargas
        */
        private readonly IOp360Repository _op360Repository;        

        private readonly IOptions<Core.Options.PerfilesOptions> _perfilesOptions;
        private readonly Dictionary<Type, object> _storeProcedureRepositories = new();

        #region Private Gos Repositories
        private readonly IRepositoryOracle<gos_soporte> _gosSoporteRepository;
        #endregion

        private readonly IRepositoryOracle<sgr_auth_tokens> _sgrAuthTokensRepository;

        /*
        * fecha: 19/12/2023
        * clave: asd6f4sad65f4sad4f6asd65f65as6f
        * carlos vargas
        */
        public UnitOfWork(
            DbModelContext context, 
            DbOracleContext oracleContext, 
            DbSispoContext sispoContext,
            IDbConnection dapperSource, 
            IMapper mapper, 
            IOptions<Core.Options.PerfilesOptions> perfilesOptions,
            DbAireContext aireContext
            )
        {
            _context = context;
            _oracleContext = oracleContext;
            _sispoContext = sispoContext;
            _perfilesOptions = perfilesOptions;
            _mapper = mapper;
            _dapperSource = dapperSource;
            _aireContext = aireContext;
        }

        //public IPostRepository PostRepository => _postRepository ?? new PostRepository(_context);x

        //public IRepository<Entity> UserRepository => _userRepository ?? new BaseRepository<User>(_context);
        public IRepository<AppsFileServerPath> AppsFileServerPathRepository => _appsFileServerPathRepository ?? new BaseRepository<AppsFileServerPath>(_context);

        public IRepository<PeticionesCors> PeticionesCorsRepository => _peticionesCorsRepository ?? new BaseRepository<PeticionesCors>(_context);
        public IRepositoryOracle<gnl_peticiones_cors> PeticionesCorsOracleRepository => _peticionesCorsOracleRepository ?? new BaseRepositoryOracle<gnl_peticiones_cors>(_aireContext);
        public IRepositoryOracle<gnl_rutas_archivo_servidor> RutasArchivoServidorOracleRepository => _rutasArchivoServidorOracleRepository ?? new BaseRepositoryOracle<gnl_rutas_archivo_servidor>(_aireContext);

        public IRepositoryOracle2<gnl_actividades> ActividadesOracleRepository => _actividadesOracleRepository ?? new BaseRepositoryOracle2<gnl_actividades>(_aireContext);
        public IRepositoryOracle2<gnl_tipos_soporte> TiposSoporteOracleRepository => _tiposSoporteOracleRepository ?? new BaseRepositoryOracle2<gnl_tipos_soporte>(_aireContext);

        public IRepositoryOracle<gnl_soportes> Gnl_SoportesOracleRepository => _gnlsoportesOracleRepository ?? new BaseRepositoryOracle<gnl_soportes>(_aireContext);
        
        public IRefererServidoresRepository RefererServidoresRepository => _refererHostRepository ?? new RefererServidoresRepository(_context);
        public IRefererServidoresRepositoryOracle RefererServidoresRepositoryOracle => _refererHostRepositoryOracle ?? new RefererServidoresRepositoryOracle(_aireContext);

        public IUsuarioRepository UsuarioRepository => _usuarioRepository ?? new UsuarioRepository(_context);
        
        /*
        * fecha: 19/12/2023
        * clave: 5e6ewrt546weasdf _06
        * carlos vargas
        */
        public IOp360Repository Op360Repository => _op360Repository ?? new Op360Repository(_aireContext);                      



        #region Gos Repositories
        public IRepositoryOracle<gos_soporte> GosSoporteRepository => _gosSoporteRepository ?? new BaseRepositoryOracle<gos_soporte>(_aireContext);
        #endregion

        public IRepositoryOracle<sgr_auth_tokens> SgrAuthTokensRepository => _sgrAuthTokensRepository ?? new BaseRepositoryOracle<sgr_auth_tokens>(_aireContext);


        public void Dispose()
        {
            if (_context != null)
            {
                _context.Dispose();
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        #region Store Procedure Repositories
        public IStoreProcedureRepository<T> StoreProcedure<T>() where T : class
        {
            var type = typeof(StoreProcedureRepository<T>);

            if (!_storeProcedureRepositories.ContainsKey(type))
            {
                _storeProcedureRepositories[type] = new StoreProcedureRepository<T>(_aireContext);
            }

            return (IStoreProcedureRepository<T>)_storeProcedureRepositories[type];
        }
        #endregion

        #region Excel Generador Repositories
        public IExcelGeneradorRepository<T> ExcelGenerador<T>() where T : class
        {
            return new ExcelGeneradorRepository<T>();
        }
        #endregion

        public async Task SaveChangesOracleAsync()
        {
            await _aireContext.SaveChangesAsync();
        }
    }
}