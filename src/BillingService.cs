namespace RevenueBilling.Core
{
    public class BillingService
    {
        // التابع الرئيسي: يفحص الحالات ويوجه للتوابع الفرعية 
        public string GetBillingStatus(string patientType, string paymentStatus, bool hasCoverage)
        {
            if (paymentStatus == "Rejected")
                return "Suspend - Transfer to Direct Payment";

            if (paymentStatus == "Pending")
                return EvaluatePendingStatus(hasCoverage);

            if (paymentStatus == "Paid")
                return EvaluatePaidStatus(patientType);

            return "Unknown Status";
        }

        // تابع فرعي لمعالجة الـ Pending (مثل EvaluateYoungAdult)
        private string EvaluatePendingStatus(bool hasCoverage)
        {
            if (hasCoverage)
            {
                return "Allow - Covered by Insurance";
            }
            return "Block - Awaiting Payment";
        }

        // تابع فرعي لمعالجة الـ Paid
        private string EvaluatePaidStatus(string patientType)
        {
            if (patientType == "VIP")
            {
                return "Allow - VIP Priority";
            }
            return "Allow - Standard Paid";
        }
    }
}