using Autofac;
using Baubit.Configuration;
using Baubit.DI;
using Baubit.Traceability;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;

namespace Baubit.DI.Autofac
{
    /// <summary>
    /// Extension methods for <see cref="IHostApplicationBuilder"/> to configure Autofac-backed, module-based dependency injection.
    /// </summary>
    public static class HostBuilderExtensions
    {

        /// <summary>
        /// Configures the host builder to use <see cref="ServiceProviderFactory"/>, integrating Baubit.DI's
        /// module-based dependency injection with an Autofac <see cref="ContainerBuilder"/>.
        /// </summary>
        /// <typeparam name="THostBuilder">The type of host application builder.</typeparam>
        /// <param name="hostBuilder">The host application builder to configure.</param>
        /// <param name="additionalConfigurations">
        /// Optional additional <see cref="IConfiguration"/> sources to overlay on top of
        /// <see cref="IHostApplicationBuilder.Configuration"/>.
        /// When provided, the host builder's own configuration is merged with these sources so that
        /// all existing host settings are preserved and the additional sources can supply or override module definitions.
        /// When <see langword="null"/>, <see cref="IHostApplicationBuilder.Configuration"/> is used directly.
        /// </param>
        /// <param name="components">
        /// Optional array of <see cref="IComponent"/> instances whose modules are loaded programmatically.
        /// Component modules are registered before any configuration-based modules.
        /// </param>
        /// <param name="configure">
        /// An optional action to perform additional configuration on the Autofac <see cref="ContainerBuilder"/> after all
        /// module services have been registered.
        /// </param>
        /// <returns>The same <paramref name="hostBuilder"/> instance for fluent chaining.</returns>
        /// <remarks>
        /// Module loading order:
        /// <para>
        /// <list type="number">
        ///   <item><description>Modules from <paramref name="components"/> (if provided)</description></item>
        ///   <item><description>Modules from the resolved configuration (merged host config + <paramref name="additionalConfigurations"/>, or host config alone)</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        public static THostBuilder WithAutofacServiceProviderFactory<THostBuilder>(this THostBuilder hostBuilder,
                                                                                   IConfiguration[] additionalConfigurations = null,
                                                                                   IComponent[] components = null,
                                                                                   Action<ContainerBuilder> configure = null) where THostBuilder : IHostApplicationBuilder
        {
            var cfg = default(IConfiguration);
            if (additionalConfigurations != null)
            {
                cfg = Baubit.Configuration.ConfigurationBuilder.CreateNew().WithAdditionalConfigurations(additionalConfigurations).Build().ThrowIfFailed().Unwrap();
            }
            else
            {
                cfg = hostBuilder.Configuration;
            }
            var serviceProviderFactory = new ServiceProviderFactory(cfg, components);
            return hostBuilder.WithServiceProviderFactory(serviceProviderFactory, configure);
        }
    }
}
