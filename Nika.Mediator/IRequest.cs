namespace Nika.Mediator;

public interface IRequest;

public interface IRequest<TResponse> where TResponse : notnull;