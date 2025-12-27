namespace CORE.APP.Models
{
    /// <summary>
    /// Represents a base response object that contains an integer unique identifier and a string unique identifier.
    /// </summary>
    public abstract class Response
    {
        /// <summary>
        /// Gets or sets the integer unique identifier of the response.
        /// </summary>
        public virtual int Id { get; set; }

        /// <summary>
        /// Gets or sets the string unique identifier of the response.
        /// </summary>
        public virtual string Guid { get; set; }

        /// <summary>
        /// Constructor with parameter to set the Id from a sub (child) class constructor.
        /// </summary>
        protected Response(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Default constructor that will set the Id to the integer default value (0).
        /// </summary>
        protected Response()
        {
        }
    }
}
