using CORE.APP.Models;
using System.Globalization;

namespace CORE.APP.Services
{
    /// <summary>
    /// Abstract base class for handling operations with culture-specific settings.
    /// </summary>
    public abstract class ServiceBase
    {
        private CultureInfo _cultureInfo;

        /// <summary>
        /// Gets or sets the culture information for the current context.
        /// </summary>
        protected CultureInfo CultureInfo
        {
            get
            {
                return _cultureInfo;
            }
            set
            {
                _cultureInfo = value;
                Thread.CurrentThread.CurrentCulture = _cultureInfo;
                Thread.CurrentThread.CurrentUICulture = _cultureInfo;
            }
        }

        /// <summary>
        /// Protected constructor for the Service class.
        /// </summary>
        protected ServiceBase()
        {
            CultureInfo = new CultureInfo("en-US");
        }

        /// <summary>
        /// Creates a success CommandResponse with message and entity ID.
        /// </summary>
        protected CommandResponse Success(string message, int id) => new CommandResponse(true, message, id);

        /// <summary>
        /// Creates an error CommandResponse with message.
        /// </summary>
        protected CommandResponse Error(string message) => new CommandResponse(false, message);
    }
}
