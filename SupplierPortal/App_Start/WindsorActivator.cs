using WebActivatorEx;

[assembly: PreApplicationStartMethod(typeof(SupplierPortal.App_Start.WindsorActivator), "PreStart")]
[assembly: ApplicationShutdownMethodAttribute(typeof(SupplierPortal.App_Start.WindsorActivator), "Shutdown")]
namespace SupplierPortal.App_Start
{
    public static class WindsorActivator
    {
        static ContainerBootstrapper bootstrapper;
        public static void PreStart()
        {
            bootstrapper = ContainerBootstrapper.Bootstrap();
        }
        public static void Shutdown()
        {
            if (bootstrapper != null)
                bootstrapper.Dispose();
        }
    }
}