using Novell.Directory.Ldap;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Core.DTOs.Portal_Funcionarios.Login
{
    public class Login
    {
        [Required(ErrorMessage = "El campo es Obligatorio")]
        [Display(Name = "Usuario")]
        public string usuario_equipo { get; set; }

        [Required(ErrorMessage = "El campo es Obligatorio")]
        [Display(Name = "Constraseña")]
        [DataType(DataType.Password)]
        public string password { get; set; }

        public async Task<bool> Valida_LDAP(Login usuario)
        {
            string ldapServer = "EEPSRV14.eep.lan";
            int ldapPort = 389;

            try
            {
                using (var connection = new LdapConnection())
                {
                    // Conectar al servidor LDAP
                    await connection.ConnectAsync(ldapServer, ldapPort);

                    // Autenticar con usuario y contraseña
                    await connection.BindAsync($"EEP\\{usuario.usuario_equipo}", usuario.password);

                    if (!connection.Bound)
                        return false;

                    // Búsqueda del usuario autenticado para obtener el atributo "cn"
                    string searchFilter = $"(sAMAccountName={usuario.usuario_equipo})";
                    string searchBase = "DC=eep,DC=lan"; // Ajusta según tu dominio

                    var searchResults = await connection.SearchAsync(
                        searchBase,
                        LdapConnection.ScopeSub,
                        searchFilter,
                        new[] { "cn" }, // Propiedad a obtener
                        false
                    );

                    await foreach (var entry in searchResults)
                    {
                        var cnAttribute = entry.GetAttributeSet().GetAttribute("cn");
                        if (cnAttribute != null)
                        {
                            string commonName = cnAttribute.StringValue;
                            return !string.IsNullOrEmpty(commonName);
                        }
                    }

                    return false;
                }
            }
            catch (LdapException ex)
            {
                Console.WriteLine($"Error LDAP: {ex.Message}");
                return false;
            }
        }
    }    
}
