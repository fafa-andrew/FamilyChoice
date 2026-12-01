namespace Domain.Exceptions;

public class StateTransitionException : Exception
{
    public StateTransitionException() { }
    
    public StateTransitionException(string message) : base(message) { }
    
    public StateTransitionException(string message, Exception innerException) : base(message, innerException) { }
}