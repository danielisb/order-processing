using OrderProcessing.Api.Contracts;

namespace OrderProcessing.Api.Services;

public interface IApprovalClient
{
    Task<ApprovalResponse> EvaluateAsync(int orderId, CancellationToken cancellationToken);
}
