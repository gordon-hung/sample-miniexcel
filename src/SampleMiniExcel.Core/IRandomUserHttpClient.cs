using SampleMiniExcel.Core.Models;

namespace SampleMiniExcel.Core;

public interface IRandomUserHttpClient
{
	IAsyncEnumerable<UserInfo> RandomUserQueryAsync(int results = 1, CancellationToken cancellationToken = default);
}
