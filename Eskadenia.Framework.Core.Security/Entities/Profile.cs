using System;

namespace Eskadenia.Framework.Core.Security
{
    public class Profile
    {

        public int ID { get; set; }

        /// <summary>Gets or sets the name.</summary>
        /// <value>The name.</value>

        public string Name { get; set; }

        public string Name2 { get; set; }
        /// <summary>Gets or sets the GroupType.</summary>
        /// <value>The GroupType.</value>
        public string CreatedBy { get; set; }

        /// <summary>Gets or sets the CreationDatetime.</summary>
        /// <value>The CreationDatetime.</value>
        public DateTime CreationDatetime { get; set; }

        /// <summary>Gets or sets the CompanyId.</summary>
        /// <value>The CompanyId.</value>
        public int CompanyId { get; set; }

    }
}
