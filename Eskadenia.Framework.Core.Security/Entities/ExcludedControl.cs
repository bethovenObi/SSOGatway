using System;

namespace Eskadenia.Framework.Core.Security
{
    public class ExcludedControl
    {
        /// <summary>Gets or sets the Name.</summary>
        /// <value>The Name.</value>
        /// 
        [DataMappingKey("CONTROL_ID")]
        [DataMappingKeyEIAM("CONTROL_ID")]

        public string ID { get; set; }

        /// <summary>Gets or sets the Name.</summary>
        /// <value>The Name.</value>
        /// 
        [DataMappingKey("NAME")]
        [DataMappingKeyEIAM("NAME")]

        public string Name { get; set; }

        /// <summary>Gets or sets the Value.</summary>
        /// <value>The Value.</value>
        /// 
        [DataMappingKey("LIST_ITEM_VALUE")]
        [DataMappingKeyEIAM("LIST_ITEM_VALUE")]

        public string Value { get; set; }

        /// <summary>Gets or sets the ModificationDate.</summary>
        /// <value>The ModificationDate.</value>
        /// 
        [DataMappingKey("MODIFICATION_DATE")]
        [DataMappingKeyEIAM("MODIFICATION_DATE")]

        public DateTime ModificationDate { get; set; }
    }
}
