using System;

namespace Eskadenia.Framework.Core.Security
{
    public class CoreCompany : BaseEntity
    {
        [DataMappingKey("USER_NAME")]
        [DataMappingKeyEIAM("USER_NAME")]

        public string Phone { get; set; }

        [DataMappingKey("MOBILE")]
        [DataMappingKeyEIAM("MOBILE")]

        public string Mobile { get; set; }

        [DataMappingKey("FAX")]
        [DataMappingKeyEIAM("FAX")]

        public string Fax { get; set; }

        [DataMappingKey("EMAIL")]
        [DataMappingKeyEIAM("EMAIL")]

        public string Email { get; set; }

        [DataMappingKey("WEBSITE")]
        [DataMappingKeyEIAM("WEBSITE")]

        public string Website { get; set; }

        [DataMappingKey("ADDRESS")]
        [DataMappingKeyEIAM("ADDRESS")]

        public string Address { get; set; }

        [DataMappingKey("ADDRESS2")]
        [DataMappingKeyEIAM("ADDRESS2")]

        public string Address2 { get; set; }

        [DataMappingKey("CONTACT_PERSON")]
        [DataMappingKeyEIAM("CONTACT_PERSON")]

        public string ContactPerson { get; set; }

        [DataMappingKey("DATE_FORMAT")]
        [DataMappingKeyEIAM("DATE_FORMAT")]

        public DateTime DateFormat { get; set; }

        [DataMappingKey("ACCOUNT_NO")]
        [DataMappingKeyEIAM("ACCOUNT_NO")]

        public string AccountNo { get; set; }

        [DataMappingKey("TAX_NO")]
        [DataMappingKeyEIAM("TAX_NO")]

        public string TaxNo { get; set; }

        [DataMappingKey("SOCIAL_SECURITY")]
        [DataMappingKeyEIAM("SOCIAL_SECURITY")]

        public string SocialSecurity { get; set; }

        [DataMappingKey("SYMBOL")]
        [DataMappingKeyEIAM("SYMBOL")]

        public string Symbol { get; set; }

        [DataMappingKey("CRG_CUR_CODE")]
        [DataMappingKeyEIAM("CRG_CUR_CODE")]

        public string CurrencyCode { get; set; }

        [DataMappingKey("CRG_CNT_CODE")]
        [DataMappingKeyEIAM("CRG_CNT_CODE")]

        public string CountryCode { get; set; }

        [DataMappingKey("CRG_CTY_CODE")]
        [DataMappingKeyEIAM("CRG_CTY_CODE")]

        public int CityCode { get; set; }

        [DataMappingKey("CRG_ARA_CODE")]
        [DataMappingKeyEIAM("CRG_ARA_CODE")]

        public int AreaCode { get; set; }

        [DataMappingKey("PASSWORD_MIN_LENGHT")]
        [DataMappingKeyEIAM("PASSWORD_MIN_LENGHT")]

        public int? PasswordMinLenght { get; set; }

        [DataMappingKey("PASSWORD_MIN_UPPER")]
        [DataMappingKeyEIAM("PASSWORD_MIN_UPPER")]

        public int? PasswordMinUpper { get; set; }

        [DataMappingKey("PASSWORD_MIN_LOWER")]
        [DataMappingKeyEIAM("PASSWORD_MIN_LOWER")]

        public int? PasswordMinLower { get; set; }

        [DataMappingKey("PASSWORD_MIN_DIGITS")]
        [DataMappingKeyEIAM("PASSWORD_MIN_DIGITS")]

        public int? PasswordMinDigits { get; set; }

        [DataMappingKey("PASSWORD_MIN_SPECIAL")]
        [DataMappingKeyEIAM("PASSWORD_MIN_SPECIAL")]

        public int? PasswordMinSpecial { get; set; }

        [DataMappingKey("PASSWORD_EXPIRY_PERIOD")]
        [DataMappingKeyEIAM("PASSWORD_EXPIRY_PERIOD")]

        public int? PasswordExpiryPeriod { get; set; }

        [DataMappingKey("PASSWORD_LOGIN_ATTEMPTS")]
        [DataMappingKeyEIAM("PASSWORD_LOGIN_ATTEMPTS")]

        public int? PasswordLoginAttempts { get; set; }

        [DataMappingKey("PASSWORD_REPEAT")]
        [DataMappingKeyEIAM("PASSWORD_REPEAT")]

        public int? PasswordRepeat { get; set; }

        [DataMappingKey("MAX_NUM_USERS")]
        [DataMappingKeyEIAM("MAX_NUM_USERS")]

        public int? MaxNumUsers { get; set; }

        [DataMappingKey("FORGOT_EMAIL_SENDER")]
        [DataMappingKeyEIAM("FORGOT_EMAIL_SENDER")]

        public string ForgotEmailSender { get; set; }

        [DataMappingKey("CSR_POLICY_ID")]
        [DataMappingKeyEIAM("CSR_POLICY_ID")]

        public int PolicyId { get; set; }

        [DataMappingKey("SAVE_USER_LOG")]
        [DataMappingKeyEIAM("SAVE_USER_LOG")]

        public int SaveUserLog { get; set; }

        [DataMappingKey("IS_DETAILED_MENU")]
        [DataMappingKeyEIAM("IS_DETAILED_MENU")]

        public bool IsDetailedMenu { get; set; }

        [DataMappingKey("DNS_ACTIVATION")]
        [DataMappingKeyEIAM("DNS_ACTIVATION")]

        public int DnsActivation { get; set; }

        [DataMappingKey("IS_DEFAULT_LANDING")]
        [DataMappingKeyEIAM("IS_DEFAULT_LANDING")]

        public bool IsDefaultLanding { get; set; }

        [DataMappingKey("FORGET_EMAIL_SUBJECT")]
        [DataMappingKeyEIAM("FORGET_EMAIL_SUBJECT")]

        public string ForgotEmailSubject { get; set; }

        [DataMappingKey("CRG_COM_ID")]
        [DataMappingKeyEIAM("CRG_COM_ID")]

        public int CompanyId { get; set; }

        [DataMappingKey("ERR_MSG")]
        [DataMappingKeyEIAM("ERR_MSG")]

        public string ErrorMessage { get; set; }

        public string ErrorCode { get; set; }

        public int Count { get; set; }

        public int CurrencyDecimalPlace { get; set; }

        [DataMappingKey("CREATED_BY")]
        [DataMappingKeyEIAM("CREATED_BY")]

        public string CreatedBy { get; set; }

        [DataMappingKey("MODIFIED_BY")]
        [DataMappingKeyEIAM("MODIFIED_BY")]

        public string ModifiedBy { get; set; }
    }
}
