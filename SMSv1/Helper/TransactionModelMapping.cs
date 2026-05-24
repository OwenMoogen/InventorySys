using SMSv1.Enums;
using SMSv1.Models;
using SMSv1.ViewModels;
using System.Globalization;
namespace SMSv1.Helper
{
    public static class TransactionModelMapping
    {
        public static TransactionMasterL ToTransactionLModelMapping(TransactionMasterLBE trans)
        {
            return new TransactionMasterL()
            {
                ResponseCode = trans.ResponseCode,
                ResponseMsg = trans.ResponseMsg,
                TransactionMasterList = trans.transactionsMasterLBE.Select(i => ToTransactionModelMapping(i)).ToList()
            };
        }

        public static TransactionMaster ToTransactionModelMapping(TransactionMasterBE trans)
        {
            return new TransactionMaster()
            {
                RecordNo = trans.recordNo,
                BillCode = trans.billCode,
                StaffUUID = trans.staffUUID,
                StaffCode = trans.staffCode1,
                StaffName = trans.staffName1,
                StaffUUID2 = trans.staffUUID2,
                StaffCode2 = trans.staffCode2,
                StaffName2 = trans.staffName2,
                MembershipUUID = trans.membershipUUID,
                MemberCode = trans.memberCode,
                MemberName = trans.memberName,
                MemberPhoneNumber = trans.memberPhoneNumber,
                TransactionType = Enum.TryParse(trans.txnType, out TransactionType txnType) ? txnType : TransactionType.None,
                Status = Enum.TryParse(trans.status.ToString(), out TransactionStatus status) ? status : TransactionStatus.None,
                Remarks = trans.remarks,
                TransactionDate = trans.txnDate.ToString("dd-MM-yyyy"),
                CreatedBy = trans.createdBy,
                CreatedDate = trans.createdDate?.ToString("dd-MM-yyyy"),
                ModifiedBy = trans.modifiedBy,
                ModifiedDate = trans.modifiedDate?.ToString("dd-MM-yyyy"),
                ConcurrentStamp = trans.concurrentStamp,
                GeneratedUUID = trans.generatedUUID,
                TransactionDetails = ToTransactionDetailModelMapping(trans.transactionDetails),
                ResponseCode = trans.ResponseCode,
                ResponseMsg = trans.ResponseMsg,
                BranchUUID = trans.branchUUID,
                TransactionAmount = trans.txnAmount,
                Payments = ToPaymentModelMapping(trans.payments),
                CustomerName = trans.customerName,
                CustomerContactNo = trans.customerContactNo,
                InstallmentTerm = trans.installmentTerm
            };
        }

        public static List<Payment> ToPaymentModelMapping(List<PaymentBE> paymentsBE)
        {
            if (paymentsBE != null && paymentsBE.Count() > 0)
            {
                List<Payment> payments = paymentsBE.Select(x =>
                new Payment()
                {
                    RecordNo = x.recordNo,
                    BillCode = x.billCode,
                    TransactionAmount = x.txnamount,
                    StaffUUID = x.staffUUID,
                    StaffCode = x.staffCode,
                    Remark = x.remark,
                    ConcurrentStamp = x.concurrentStamp,
                    GeneratedUUID = x.generatedUUID,
                    CreatedBy = x.createdBy,
                    CreatedDate = x.createdDate?.ToString("dd-MM-yyyy"),
                    ModifiedBy = x.modifiedBy,
                    ModifiedDate = x.modifiedDate?.ToString("dd-MM-yyyy"),
                    PaymentDate = CommonHelper.ConvertToFrontendDateTime(x.paymentDate),
                    PaymentType = x.paymentType,
                    PaymentTypeReferencesNo = x.paymentTypeReferencesNo,
                }).ToList();

                return payments;
            }

            return new List<Payment>();
        }

        public static List<TransactionDetail> ToTransactionDetailModelMapping(List<TransactionDetailBE> transDetailsBE)
        {
            if (transDetailsBE != null && transDetailsBE.Count() > 0)
            {
                List<TransactionDetail> tranDetails = transDetailsBE.Select(x =>
                new TransactionDetail()
                {
                    RecordNo = x.recordNo,
                    StockUUID = x.stockUUID,
                    StockCode = x.stockCode,
                    Amount = x.sellingPrice,
                    CreatedBy = x.createdBy,
                    CreatedDate = x.createdDate?.ToString("dd-MM-yyyy"),
                    ModifiedBy = x.modifiedBy,
                    ModifiedDate = x.modifiedDate?.ToString("dd-MM-yyyy"),
                    ConcurrentStamp = x.concurrentStamp,
                    GeneratedUUID = x.generatedUUID,
                }
                ).ToList();

                return tranDetails;
            }

            return new List<TransactionDetail>();
        }

        public static PaymentL ToPaymentMasterModelMapping(PaymentLBE paymentBE)
        {
            return new PaymentL()
            {
                TransactionAmount = paymentBE.txnAmount,
                Status = paymentBE.status,
                Payments = ToPaymentDetailModelMapping(paymentBE.payments),
                ResponseCode = paymentBE.ResponseCode,
                ResponseMsg = paymentBE.ResponseMsg
            };
        }

        public static List<Payment> ToPaymentDetailModelMapping(List<PaymentBE> paymentDetailsBE)
        {
            if (paymentDetailsBE != null && paymentDetailsBE.Count() > 0)
            {
                List<Payment> paymentDetails = paymentDetailsBE.Select(x =>
                new Payment()
                {
                    RecordNo = x.recordNo,
                    BillCode = x.billCode,
                    TransactionAmount = x.txnamount,
                    StaffUUID = x.staffUUID,
                    StaffCode = x.staffCode,
                    StaffName = x.staffName,
                    Remark = x.remark,
                    ConcurrentStamp = x.concurrentStamp,
                    GeneratedUUID = x.generatedUUID,
                    CreatedBy = x.createdBy,
                    CreatedDate = CommonHelper.ConvertToFrontendDateTime(x.createdDate),
                    PaymentDate = CommonHelper.ConvertToFrontendDateTime(x.paymentDate),
                    PaymentType = x.paymentType,
                    PaymentTypeReferencesNo = x.paymentTypeReferencesNo,
                }).ToList();

                return paymentDetails;
            }

            return new List<Payment>();
        }

        public static TransactionMasterBE ToTransactionModelBEMapping(TransactionMaster trans)
        {
            var test =  new TransactionMasterBE()
            {
                recordNo = trans.RecordNo,
                billCode = trans.BillCode,
                staffUUID = trans.StaffUUID,
                staffUUID2 = trans.StaffUUID2,
                membershipUUID = trans.MembershipUUID,
                txnType = trans.TransactionType.ToString(),
                status = (int)trans.Status,
                remarks = trans.Remarks,
                txnDate = DateTime.ParseExact(trans.TransactionDate, new string[] { "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None),
                createdBy = trans.CreatedBy,
                createdDate = !string.IsNullOrEmpty(trans.CreatedDate) ? DateTime.ParseExact(trans.CreatedDate, new string[] { "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None) : null, 
                modifiedBy = trans.ModifiedBy,
                modifiedDate = !string.IsNullOrEmpty(trans.ModifiedDate) ? DateTime.ParseExact(trans.ModifiedDate, new string[] { "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None) : null,  
                concurrentStamp = trans.ConcurrentStamp,
                generatedUUID = trans.GeneratedUUID,
                transactionDetails = ToTransactionDetailBEModeMapping(trans.TransactionDetails),
                ResponseCode = trans.ResponseCode,
                ResponseMsg = trans.ResponseMsg,
                branchUUID = trans.BranchUUID,
                txnAmount = trans.TransactionAmount,
                customerName = trans.CustomerName,
                customerContactNo = trans.CustomerContactNo,
                installmentTerm = trans.InstallmentTerm
            };

            return test;
        }

        public static List<TransactionDetailBE> ToTransactionDetailBEModeMapping(List<TransactionDetail> transDetails)
        {
            if (transDetails != null && transDetails.Count() > 0)
            {
                List<TransactionDetailBE> tranDetails = transDetails.Select(x =>
                new TransactionDetailBE()
                {
                    recordNo = x.RecordNo,
                    stockUUID = x.StockUUID,
                    sellingPrice = x.Amount,
                    createdBy = x.CreatedBy,
                    createdDate = !string.IsNullOrEmpty(x.CreatedDate) ? DateTime.ParseExact(x.CreatedDate, new string[] { "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None) : null, 
                    modifiedBy = x.ModifiedBy,
                    modifiedDate = !string.IsNullOrEmpty(x.ModifiedDate) ? DateTime.ParseExact(x.ModifiedDate, new string[] { "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None) : null,
                    concurrentStamp = x.ConcurrentStamp,
                    generatedUUID = x.GeneratedUUID,
                }
                ).ToList();

                return tranDetails;
            }

            return new List<TransactionDetailBE>();
        }

        public static AddPayment ToPaymentModelMapping(AddPaymentBE paymentBE)
        {
            return new AddPayment()
            {
                BillCode = paymentBE.billCode,
                StaffUUID = paymentBE.staffUUID,
                Status = paymentBE.status,
                Amount = paymentBE.txnAmount,
                Remarks = paymentBE.remarks,
                CreatedBy = paymentBE.createdBy,
                ResponseCode = paymentBE.ResponseCode,
                ResponseMsg = paymentBE.ResponseMsg,
                PaymentDate = CommonHelper.ConvertToFrontendDateTime(paymentBE.paymentDate),
                PaymentType = paymentBE.paymentType,
                PaymentTypeReferenceNo = paymentBE.paymentTypeReferencesNo,
                TransactionUUID = paymentBE.transactionUUID
            };
        }

        public static AddPaymentBE ToPaymentBEModelMapping(AddPayment payment)
        {
            return new AddPaymentBE()
            {
                billCode = payment.BillCode ,
                staffUUID = payment.StaffUUID,
                txnAmount = payment.Amount,
                status  = payment.Status,
                remarks = payment.Remarks ?? string.Empty,
                createdBy = payment.CreatedBy,
                ResponseCode = payment.ResponseCode,
                ResponseMsg = payment.ResponseMsg,
                paymentDate = CommonHelper.ConvertToBackendDateTime(payment.PaymentDate),
                paymentType = payment.PaymentType,
                paymentTypeReferencesNo = payment.PaymentTypeReferenceNo ?? string.Empty,
                transactionUUID = payment.TransactionUUID,
                masterRecordNo = payment.TransactionRecordNo
            };
        }

    }
}
