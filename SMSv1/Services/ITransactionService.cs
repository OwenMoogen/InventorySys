using SMSv1.Areas.Identity.Data;
using SMSv1.Enums;
using SMSv1.Models;
using SMSv1.Models.Transaction;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface ITransactionService
    {
        Task<TransactionMaster> GetItemListByBillCode(string transactionCode);
        Task<TransactionMaster> GetItemListByUUID(string transactionUUID);
        Task<PaymentL> CheckPayment(string transactionCode);
        Task<PaymentL> CheckPaymentByTransactionRecordNo(long transRecNo);
        Task<ViewTransaction> ViewTransaction(string transactionCode);
        Task<TransactionMasterL> GetTransactionMasterList(int statusID, TransactionType transactionType, string branchUUID);
        Task<AddTransaction> PrepareAddTransaction(ApplicationUser user);
        Task<TransactionMaster> AddTransaction(ApplicationUser user, AddTransaction transaction, TransactionType transactionType);
        Task<AddPayment> AddPayment(AddPayment addPayment);
        Task<VoidTransactionRespond> VoidTransaction(ApplicationUser user, VoidTransactionDto voidTransactionDto);
    }
}
