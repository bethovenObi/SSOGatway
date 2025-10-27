namespace Eskadenia.Framework.Core.Security
{
    public class BaseEntity
    {
        [DataMappingKey("ID")] 
        [DataMappingKeyEIAM("ID")]

        public int ID { get; set; }

        /// <summary>Gets or sets the name.</summary>
        /// <value>The name.</value>
        [DataMappingKey("NAME")]
        [DataMappingKeyEIAM("name")]

        public string Name { get; set; }

        /// <summary>Gets or sets the name2.</summary>
        /// <value>The name2.</value>
        [DataMappingKey("NAME2")]
        //[DataMappingKeyEIAM("NAME2_EIAM")]

        public string Name2 { get; set; }

    }
}
