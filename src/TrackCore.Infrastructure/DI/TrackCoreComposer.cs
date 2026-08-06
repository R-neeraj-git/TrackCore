using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Application.Interfaces.Auth;
using TrackCore.Application.Interfaces.Repositories;
using TrackCore.Application.Interfaces.Services;
using TrackCore.Infrastructure.Auth;
using TrackCore.Infrastructure.Data;
using TrackCore.Infrastructure.Repositories;
using TrackCore.Infrastructure.Services;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Extensions;

namespace TrackCore.Infrastructure.DI
{
    public class TrackCoreComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            //DBContext
            builder.Services.AddUmbracoDbContext<TrackCoreDbContext>(
                (serviceProvider, options, connectionString, providerName) =>
                {
                    if (string.IsNullOrEmpty(providerName) || string.IsNullOrEmpty(connectionString))
                    {
                        return;
                    }

                    // Resolves the correct EF Core provider (SQL Server, SQLite, etc.)
                    // straight from Umbraco's own configured connection string.
                    options.UseDatabaseProvider(providerName, connectionString);
                },
                shareUmbracoConnection: true);

            //Auth
            builder.Services.AddScoped<IAppMemberService, UmbracoMemberService>();

            //Services
            builder.Services.AddScoped<IProjectService, ProjectService>();

            //Repositories
            builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
        }
    }
}
