namespace Api.ViewsProcess.Authorize
{
    using Api.ViewsProcess;
    using Core.Options;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Options;
    using System;
    using System.Linq;

    public class ShouldBeAnGosAreaCentralMovil : IAuthorizationRequirement { }

    public class ShouldBeAnGosAreaCentralMovilHandler : BaseAuthorizationHandler<ShouldBeAnGosAreaCentralMovil>
    {
        public ShouldBeAnGosAreaCentralMovilHandler(
                IHttpContextAccessor httpContextAccessor,
                IOptions<PoliticasOptions> pathOptionsOp360,
                IOptions<ParametrosOptions> parametrosOptions
            ) : base(httpContextAccessor, pathOptionsOp360, parametrosOptions) { }

        protected override bool HasRequiredRole(string[] rolesArray)
        {
            return _pathOptionsOp360.ShouldBeAnGosAreaCentralMovilArray.Any(x => rolesArray.Contains(x));
        }
    }
}

