using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(BackupOnlBookStore.Startup))]
namespace BackupOnlBookStore
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
