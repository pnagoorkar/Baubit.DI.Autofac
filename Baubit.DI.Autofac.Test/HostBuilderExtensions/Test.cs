using Autofac;
using Baubit.DI.Autofac.Test.ServiceProviderFactory.Setup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MsConfigurationBuilder = Microsoft.Extensions.Configuration.ConfigurationBuilder;

namespace Baubit.DI.Autofac.Test.HostBuilderExtensions
{
    /// <summary>
    /// Unit tests for <see cref="Baubit.DI.Autofac.HostBuilderExtensions"/>.
    /// </summary>
    public class Test
    {
        [Fact]
        public void WithAutofacServiceProviderFactory_WithNullAdditionalConfigurations_FallsBackToHostConfig()
        {
            // Act - additionalConfigurations defaults to null, exercising the "else" branch
            // that uses hostBuilder.Configuration directly.
            using var host = Host.CreateApplicationBuilder()
                                 .WithAutofacServiceProviderFactory()
                                 .Build();

            // Assert
            Assert.NotNull(host);
            Assert.NotNull(host.Services);
        }

        [Fact]
        public void WithAutofacServiceProviderFactory_WithNullAdditionalConfigurations_LoadsModulesFromHostConfig()
        {
            // Arrange - register modules directly on the host builder's own configuration
            // instead of passing additionalConfigurations, to exercise the "else" branch
            // while still verifying module resolution works end-to-end.
            var settings = new HostApplicationBuilderSettings
            {
                Configuration = new ConfigurationManager()
            };
            settings.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "modules:0:key", "test-autofac-module" },
                { "modules:0:configuration:serviceName", "Test Service from Host Config" }
            });

            // Act
            using var host = Host.CreateApplicationBuilder(settings)
                                 .WithAutofacServiceProviderFactory()
                                 .Build();
            var service = host.Services.GetRequiredService<ITestService>();

            // Assert
            Assert.NotNull(service);
            Assert.Equal("Test Service from Host Config", service.Name);
        }

        [Fact]
        public void WithAutofacServiceProviderFactory_WithAdditionalConfigurations_MergesWithHostConfig()
        {
            // Arrange - additionalConfigurations is non-null, exercising the "if" branch
            var configDict = new Dictionary<string, string?>
            {
                { "modules:0:key", "test-autofac-module" },
                { "modules:0:configuration:serviceName", "Test Service from Additional Config" }
            };
            var additionalConfiguration = new MsConfigurationBuilder()
                .AddInMemoryCollection(configDict)
                .Build();

            // Act
            using var host = Host.CreateApplicationBuilder()
                                 .WithAutofacServiceProviderFactory(additionalConfigurations: [additionalConfiguration])
                                 .Build();
            var service = host.Services.GetRequiredService<ITestService>();

            // Assert
            Assert.NotNull(service);
            Assert.Equal("Test Service from Additional Config", service.Name);
        }

        [Fact]
        public void WithAutofacServiceProviderFactory_ReturnsSameBuilderInstance()
        {
            // Arrange
            var builder = Host.CreateApplicationBuilder();

            // Act
            var returned = builder.WithAutofacServiceProviderFactory();

            // Assert
            Assert.Same(builder, returned);
        }

        [Fact]
        public void WithAutofacServiceProviderFactory_WithConfigureAction_RegistrationIsApplied()
        {
            // Act
            using var host = Host.CreateApplicationBuilder()
                                 .WithAutofacServiceProviderFactory(configure: containerBuilder =>
                                     containerBuilder.RegisterInstance(new ConfigureMarker()).AsSelf())
                                 .Build();

            // Assert
            Assert.NotNull(host.Services.GetService<ConfigureMarker>());
        }

        /// <summary>
        /// Simple marker class used to verify that the <c>configure</c> action passed to
        /// <see cref="Baubit.DI.Autofac.HostBuilderExtensions.WithAutofacServiceProviderFactory{THostBuilder}"/>
        /// is applied to the Autofac <see cref="global::Autofac.ContainerBuilder"/>.
        /// </summary>
        private class ConfigureMarker
        {
        }
    }
}
