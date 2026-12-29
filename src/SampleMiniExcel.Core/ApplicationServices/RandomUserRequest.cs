using MediatR;

namespace SampleMiniExcel.Core.ApplicationServices;

public record RandomUserRequest(
	int Results) : IRequest<byte[]>;
