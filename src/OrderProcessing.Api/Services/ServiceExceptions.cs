namespace OrderProcessing.Api.Services;

public sealed class OrderValidationException(string message) : Exception(message) { }
public sealed class ResourceNotFoundException(string message) : Exception(message) { }
public sealed class ApprovalUnavailableException(string message, Exception? inner = null) : Exception(message, inner) { }
