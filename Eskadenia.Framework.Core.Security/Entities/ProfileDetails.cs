using System;

namespace Eskadenia.Framework.Core.Security
{
    public class ProfileDetails
    {


        public int ID { get; set; }
        /// <summary>Gets or sets the GroupType.</summary>
        /// <value>The GroupType.</value>
        public string ProfileName { get; set; }

        public int PasswordLogiAttempts { get; set; }

        public int MaxNumberOfSession { get; set; }

        public int LockoutDuration { get; set; }

        public int ResetLockout { get; set; }

        public int DefaultLanguage { get; set; }

        public int ProfileId { get; set; }

        /// <summary>Gets or sets the GroupType.</summary>
        /// <value>The GroupType.</value>
        public string CreatedBy { get; set; }

        /// <summary>Gets or sets the CreationDatetime.</summary>
        /// <value>The CreationDatetime.</value>
        public DateTime CreationDatetime { get; set; }



    }
}
