namespace Eskadenia.Framework.Core.Security
{
    public class Application : BaseEntity
    {
        /// <summary>Gets or sets the Order.</summary>
        /// <value>The Order.</value>
        /// 
        [DataMappingKey("ORDER")]
        [DataMappingKeyEIAM("ORDER")]

        public int Order { get; set; }

        /// <summary>Gets or sets the ShotName.</summary>
        /// <value>The ShotName.</value>
        /// 
        [DataMappingKey("SHORT_NAME")]
        [DataMappingKeyEIAM("SHORT_NAME")]

        public string ShotName { get; set; }
    }
}
