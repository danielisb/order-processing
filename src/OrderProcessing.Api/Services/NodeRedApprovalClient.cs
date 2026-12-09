using System.Net.Http.Json;
using System.Text.Json;
using OrderProcessing.Api.Contracts;

namespace OrderProcessing.Api.Services;

public sealed class NodeRedApprovalClient(HttpClient client) : IApprovalClient
{
    public async Task<ApprovalResponse> EvaluateAsync(int orderId, CancellationToken cancellationToken)
    {
        try
        {
            // Only the ID is sent. The workflow must retrieve the order itself.
            using var response = await client.PostAsJsonAsync("evaluate-order", new { orderId }, cancellationToken);
            if (!response.IsSuccessStatusCode)
                throw new ApprovalUnavailableException($"Approval workflow returned HTTP {(int)response.StatusCode}.");
            return await response.Content.ReadFromJsonAsync<ApprovalResponse>(cancellationToken: cancellationToken)
                ?? throw new ApprovalUnavailableException("Approval workflow returned an empty response.");
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApprovalUnavailableException("Approval workflow timed out.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ApprovalUnavailableException("Could not reach the approval workflow.", ex);
        }
        catch (JsonException ex)
        {
            throw new ApprovalUnavailableException("Approval workflow returned invalid JSON.", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new ApprovalUnavailableException("Approval workflow returned an unsupported response.", ex);
        }
    }
}
