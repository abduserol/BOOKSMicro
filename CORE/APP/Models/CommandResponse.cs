namespace CORE.APP.Models
{
    /// <summary>
    /// Represents the result of executing a command operation (e.g., create, update, delete).
    /// </summary>
    public class CommandResponse : Response
    {
        /// <summary>
        /// Gets a value indicating whether the command was executed successfully.
        /// </summary>
        public bool IsSuccessful { get; }

        /// <summary>
        /// Gets a message that provides additional information about the command execution.
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Initializes a new instance of the CommandResponse class.
        /// </summary>
        public CommandResponse(bool isSuccessful, string message = "", int id = 0) : base(id)
        {
            IsSuccessful = isSuccessful;
            Message = message;
        }
    }
}
