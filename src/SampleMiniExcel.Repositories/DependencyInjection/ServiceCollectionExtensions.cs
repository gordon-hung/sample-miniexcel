using SampleMiniExcel.Core;
using SampleMiniExcel.Repositories;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddSampleMiniExcelRepositories(
		this IServiceCollection services)
		=> services
		.AddHttpClient(
			name: "RandomUserApi",
			configureClient: (serviceProvider, client) => client.BaseAddress = serviceProvider.GetRequiredService<IOptions<RandomUserOptions>>().Value.BaseUri)
		.Services
		.AddTransient<IRandomUserHttpClient, RandomUserHttpClient>();
}
