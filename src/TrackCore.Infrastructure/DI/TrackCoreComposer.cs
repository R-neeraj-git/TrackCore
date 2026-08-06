using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Application.Interfaces.Auth;
using TrackCore.Infrastructure.Auth;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace TrackCore.Infrastructure.DI
{
    public class TrackCoreComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            builder.Services.AddScoped<IAppMemberService, UmbracoMemberService>();
        }
    }
}
