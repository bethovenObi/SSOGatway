using System;

namespace Eskadenia.Framework.Core.Security
{
    /// <summary></summary>
    public class CoreUser
    {
        [DataMappingKey("id")]
        [DataMappingKeyEIAM("userId")]

        public int ID { get; set; }

        /// <summary>Gets or sets the name.</summary>
        /// <value>The name.</value>
        [DataMappingKey("NAME")]
        [DataMappingKeyEIAM("fullName")]

        public string Name { get; set; }

        /// <summary>Gets or sets the name2.</summary>
        /// <value>The name2.</value>
        [DataMappingKey("NAME2")]
        //[DataMappingKeyEIAM("NAME2_EIAM")]

        public string Name2 { get; set; }

        /// <summary>Gets or sets the username.</summary>
        /// <value>The username.</value>
        [DataMappingKey("USERNAME")]
        [DataMappingKeyEIAM("userName")]

        public string Username { get; set; }

        /// <summary>Gets or sets the password.</summary>
        /// <value>The password.</value>
        [DataMappingKey("PASSWORD")]
        //[DataMappingKeyEIAM("PASSWORD")]

        public string Password { get; set; }

        /// <summary>Gets or sets the short name.</summary>
        /// <value>The short name.</value>
        [DataMappingKey("SHORT_NAME")]
        //[DataMappingKeyEIAM("SHORT_NAME")]

        public string ShortName { get; set; }

        /// <summary>Gets or sets the email.</summary>
        /// <value>The email.</value>
        [DataMappingKey("EMAIL")]
        [DataMappingKeyEIAM("email")]

        public string Email { get; set; }

        /// <summary>Gets or sets the mobile no.</summary>
        /// <value>The mobile no.</value>
        [DataMappingKey("MOBILE")]
        [DataMappingKeyEIAM("phoneNumber")]

        public string MobileNo { get; set; }

        /// <summary>Gets or sets the failed login attempts.</summary>
        /// <value>The failed login attempts.</value>
        [DataMappingKey("FAILED_LOGIN_ATTEMPTS")]
        //[DataMappingKeyEIAM("FAILED_LOGIN_ATTEMPTS")]

        public int FailedLoginAttempts { get; set; }

        /// <summary>Gets or sets the status.</summary>
        /// <value>The status.</value>
        [DataMappingKey("STATUS")]
        [DataMappingKeyEIAM("status")]

        public int Status { get; set; }

        /// <summary>Gets or sets the StatusDate.</summary>
        /// <value>The StatusDate.</value>
        [DataMappingKey("STATUS_DATE")]
        //[DataMappingKeyEIAM("STATUS_DATE")]

        public DateTime StatusDate { get; set; }

        /// <summary>Gets or sets the IPAddress.</summary>
        /// <value>The IPAddress.</value>
        [DataMappingKey("IP_ADDRESS")]
        //[DataMappingKeyEIAM("IP_ADDRESS")]

        public string IPAddress { get; set; }

        /// <summary>Gets or sets the DefaultIPAddress.</summary>
        /// <value>The DefaultIPAddress.</value>
        [DataMappingKey("DEFAULT_IP_ADDRESS")]
        //[DataMappingKeyEIAM("DEFAULT_IP_ADDRESS")]

        public string DefaultIPAddress { get; set; }

        /// <summary>Gets or sets the Channel.</summary>
        /// <value>The Channel.</value>
        [DataMappingKey("CHANNEL")]
        //[DataMappingKeyEIAM("CHANNEL")]

        public string Channel { get; set; }

        /// <summary>Gets or sets the ProfID.</summary>
        /// <value>The ProfID.</value>
        [DataMappingKey("PROF_ID")]
        //[DataMappingKeyEIAM("PROF_ID")]

        public int ProfileId { get; set; }

        /// <summary>Gets or sets the IsExternalUser.</summary>
        /// <value>The IsExternalUser.</value>
        [DataMappingKey("IS_EXTERNAL_USER")]
        //[DataMappingKeyEIAM("IS_EXTERNAL_USER")]

        public bool IsExternalUser { get; set; }

        /// <summary>Gets or sets the BirthDate.</summary>
        /// <value>The BirthDate.</value>
        [DataMappingKey("BIRTH_DATE")]
        //[DataMappingKeyEIAM("BIRTH_DATE")]

        public DateTime BirthDate { get; set; }

        [DataMappingKey("CREATED_BY")]
        [DataMappingKeyEIAM("CREATED_BY")]

        public string CreatedBy { get; set; }

        [DataMappingKey("CREATION_DATE")]
        [DataMappingKeyEIAM("creationDate")]

        public DateTime CreationDate { get; set; }

        [DataMappingKey("MODIFICATION_DATE")]
        //[DataMappingKeyEIAM("MODIFICATION_DATE")]

        public DateTime ModificationDate { get; set; }

        /// <summary>Gets or sets the UITheme.</summary>
        /// <value>The UITheme.</value>
        [DataMappingKey("UI_THEME")]
        //[DataMappingKeyEIAM("UI_THEME")]

        public string UITheme { get; set; }

        /// <summary>Gets or sets the Description.</summary>
        /// <value>The Description.</value>
        [DataMappingKey("DESCRIPTION")]
        //[DataMappingKeyEIAM("DESCRIPTION")]

        public string Description { get; set; }

        /// <summary>Gets or sets the SyncSource.</summary>
        /// <value>The SyncSource.</value>
        [DataMappingKey("DESCRIPTION")]
        //[DataMappingKeyEIAM("DESCRIPTION")]

        public string SyncSource { get; set; }

        /// <summary>Gets or sets the effective date.</summary>
        /// <value>The effective date.</value>
        [DataMappingKey("EFFECTIVE_DATE")]
        //[DataMappingKeyEIAM("EFFECTIVE_DATE")]

        public DateTime EffectiveDate { get; set; }

        /// <summary>Gets or sets the expiry date.</summary>
        /// <value>The expiry date.</value>
        [DataMappingKey("EXPIRY_DATE")]
        //[DataMappingKeyEIAM("EXPIRY_DATE")]

        public DateTime ExpiryDate { get; set; }

        /// <summary>Gets or sets the company identifier.</summary>
        /// <value>The company identifier.</value>
        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("userBranchesInfo[0].organizationId")]

        public int CompanyId { get; set; }

        /// <summary>Gets or sets the branch identifier.</summary>
        /// <value>The branch identifier.</value>
        [DataMappingKey("CRG_BRN_ID")]
        [DataMappingKeyEIAM("userBranchesInfo[0].branchId")]

        public int BranchId { get; set; }

        /// <summary>Gets or sets the type of the user.</summary>
        /// <value>The type of the user.</value>
        [DataMappingKey("USER_TYPE")]
        [DataMappingKeyEIAM("userType")]

        public int UserType { get; set; }

        /// <summary>Gets or sets a value indicating whether this instance is default landing.</summary>
        /// <value>
        ///   <c>true</c> if this instance is default landing; otherwise, <c>false</c>.</value>
        [DataMappingKey("IS_DEFAULT_LANDING")]
        //[DataMappingKeyEIAM("IS_DEFAULT_LANDING")]

        public bool IsDefaultLanding { get; set; }

        /// <summary>Gets or sets the Default Language.</summary>
        /// <value>The Default Language.</value>
        [DataMappingKey("DEFAULT_LANGUAGE")]
        //[DataMappingKeyEIAM("DEFAULT_LANGUAGE")]

        public int DefaultLanguage { get; set; }

        /// <summary>Gets or sets the GroupType.</summary>
        /// <value>The GroupType.</value>
        [DataMappingKey("GROUP_TYPE")]
        //[DataMappingKeyEIAM("GROUP_TYPE")]

        public int GroupType { get; set; }

        /// <summary>Gets or sets the LockedUntil.</summary>
        /// <value>The LockedUntil.</value>
        [DataMappingKey("LOCKED_UNTIL")]
        //[DataMappingKeyEIAM("LOCKED_UNTIL")]

        public DateTime LockedUntil { get; set; }

        /// <summary>Gets or sets the LoginUser.</summary>
        /// <value>The LoginUser.</value>
        [DataMappingKey("LOGIN_USER")]
        [DataMappingKeyEIAM("LOGIN_USER")]

        public string LoginUser { get; set; }

        /// <summary>Gets or sets the ModifiedBy.</summary>
        /// <value>The ModifiedBy.</value>
        [DataMappingKey("MODIFY_BY")]
        //[DataMappingKeyEIAM("MODIFY_BY")]

        public string ModifiedBy { get; set; }

        [DataMappingKey("PATH")]
        //[DataMappingKeyEIAM("PATH")]

        public string Path { get; set; }

        [DataMappingKey("PICTURE")]
        //[DataMappingKeyEIAM("PICTURE")]

        public string Picture { get; set; }

        [DataMappingKey("DEFAULT_PAGE_SMU_ID")]
        //[DataMappingKeyEIAM("DEFAULT_PAGE_SMU_ID")]

        public int? DefaultPageMenuId { get; set; }

        [DataMappingKey("DEFAULT_PAGE_APP_ID")]
        //[DataMappingKeyEIAM("DEFAULT_PAGE_APP_ID")]

        public int? DefaultPageAppId { get; set; }

        [DataMappingKey("IS_PORTAL")]
        //[DataMappingKeyEIAM("IS_PORTAL")]

        public bool IsPortal { get; set; }

    }
}
