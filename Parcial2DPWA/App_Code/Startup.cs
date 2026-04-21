using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Parcial2DPWA.Startup))]
namespace Parcial2DPWA
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
