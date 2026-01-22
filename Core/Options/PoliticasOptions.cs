using System.Linq;

namespace Core.Options
{
    public class PoliticasOptions
    {
        public string ShouldBeAnPFAdmin { get; set; }
        public string ShouldBeAnGosAreaCentralWeb { get; set; }
        public string ShouldBeAnGosAreaCentralMovil { get; set; }
        public string ShouldBeAnGosAllAuthorize { get; set; }
        public string ShouldBeOsfPolicy { get; set; }

        public string[] ShouldBeAnPFAdminArray
        {
            get
            {
                return ShouldBeAnPFAdmin.Split(',').ToArray();
            }
        }

        public string[] ShouldBeAnGosAreaCentralWebArray
        {
            get
            {
                return ShouldBeAnGosAreaCentralWeb.Split(',').ToArray();
            }
        }

        public string[] ShouldBeAnGosAreaCentralMovilArray
        {
            get
            {
                return ShouldBeAnGosAreaCentralMovil.Split(',').ToArray();
            }
        }

        public string[] ShouldBeAnGosAllAuthorizeArray
        {
            get
            {
                return ShouldBeAnGosAreaCentralMovil.Split(',').ToArray();
            }
        }

        public string[] ShouldBeOsfPolicyArray
        {
            get
            {
                return ShouldBeOsfPolicy.Split(',').ToArray();
            }
        }
    }
}
