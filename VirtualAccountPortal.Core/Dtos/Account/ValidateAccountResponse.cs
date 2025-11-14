namespace VirtualAccountPortal.Core.Dtos.Account
{
    public class ValidateAccountResquest
    {
        public string nuban { get; set; }
    }

    public class ValidateAccountResponse
    {
        public bool isSuccess { get; set; }
        public string message { get; set; }
        public Content content { get; set; }
        public bool hasError { get; set; }
        public string errorMessage { get; set; }
        public object error { get; set; }
        public string requestId { get; set; }
        public DateTime requestTime { get; set; }
        public DateTime responseTime { get; set; }
    }

    public class Content
    {
        public Records records { get; set; }
        public string responseCode { get; set; }
        public string responseText { get; set; }
    }

    public class Records
    {
        public string nuban { get; set; }
        public string brA_CODE { get; set; }
        public object deS_ENG { get; set; }
        public string cuS_NUM { get; set; }
        public string cuR_CODE { get; set; }
        public string leD_CODE { get; set; }
        public string suB_ACCT_CODE { get; set; }
        public string cuS_SHO_NAME { get; set; }
        public string accountGroup { get; set; }
        public object customerStatus { get; set; }
        public object adD_LINE1 { get; set; }
        public object adD_LINE2 { get; set; }
        public string moB_NUM { get; set; }
        public string email { get; set; }
        public object accT_NO { get; set; }
        public object maP_ACC_NO { get; set; }
        public string accT_TYPE { get; set; }
        public object isO_ACCT_TYPE { get; set; }
        public object teL_NUM { get; set; }
        public string datE_OPEN { get; set; }
        public int stA_CODE { get; set; }
        public object clE_BAL { get; set; }
        public object crnT_BAL { get; set; }
        public object baL_LIM { get; set; }
        public object toT_BLO_FUND { get; set; }
        public object introducer { get; set; }
        public object datE_BAL_CHA { get; set; }
        public object namE_LINE1 { get; set; }
        public object namE_LINE2 { get; set; }
        public string bvn { get; set; }
        public string resT_FLAG { get; set; }
        public object restriction { get; set; }
        public object isSMSSubscriber { get; set; }
        public object alt_Currency { get; set; }
        public string currency_Code { get; set; }
        public object t24_BRA_CODE { get; set; }
        public object t24_CUS_NUM { get; set; }
        public object t24_CUR_CODE { get; set; }
        public object t24_LED_CODE { get; set; }
        public object onlineActualBalance { get; set; }
        public object onlineClearedBalance { get; set; }
        public object openActualBalance { get; set; }
        public object openClearedBalance { get; set; }
        public object workingBalance { get; set; }
        public string customerStatusCode { get; set; }
        public string customerStatusDeecp { get; set; }
        public object limitID { get; set; }
        public object limitAmt { get; set; }
        public object minimumBal { get; set; }
        public float usableBal { get; set; }
        public string accountDescp { get; set; }
        public object courtesyTitle { get; set; }
        public object accountTitle { get; set; }
        public object amfCharges { get; set; }
        public int restrictionCode { get; set; }
        public object restrictionList { get; set; }
        public int rest_Ind { get; set; }
    }
}