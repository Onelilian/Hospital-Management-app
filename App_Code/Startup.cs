using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(FemishHospitalApp.Startup))]
namespace FemishHospitalApp
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
