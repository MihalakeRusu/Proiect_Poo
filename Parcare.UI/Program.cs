using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Parcare.Application.Interfaces;
using Parcare.Application.Services;
using Parcare.Infrastructure.Persistence;
using Parcare.UI;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IUserInterface, ConsoleUserInterface>();
builder.Services.AddSingleton<IRepositoryUtilizatori, RepositoryUtilizatoriMemorie>();
builder.Services.AddSingleton<ServiciuAutentificare>();
builder.Services.AddSingleton<MeniuAplicatie>();

using IHost host = builder.Build();

var meniu = host.Services.GetRequiredService<MeniuAplicatie>();
meniu.Ruleaza();