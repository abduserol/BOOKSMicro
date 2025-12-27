namespace CORE.APP.Domain
{
    /// <summary>
    /// Abstract base class for all entities.
    /// </summary>
    public abstract class Entity
    {
        /// <summary>
        /// Property that gets or sets the ID of the entity to be used as the primary key in the database table.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Property that gets or sets the GUID of the entity to be used for a unique string identifier.
        /// </summary>
        public string Guid { get; set; }
    }
}
