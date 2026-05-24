using Newtonsoft.Json;
using SMSv1.Constant;
using SMSv1.JsonProperty;
using SMSv1.Models;
using SMSv1.Models.Checker;
using SMSv1.Models.Common;
using SMSv1.Models.Transaction;
using SMSv1.Services;
using SMSv1.ViewModels;

namespace SMSv1.Integration.Imp
{
    public class IntegrationAPI : IIntegrationAPI
    {
        private readonly IAPIHandlingServiceV2 _APIHandlingServiceV2;
        private readonly IConfiguration _Configuration;
        private readonly string _APIDomainURL;

        List<String> apiResultErrorList = new List<String>() {
            "API_URL_NOT_FOUND",
            "ERROR"
        };

        public IntegrationAPI(IAPIHandlingServiceV2 aPIHandlingServiceV2, IConfiguration configuration) 
        {
            _APIHandlingServiceV2 = aPIHandlingServiceV2;
            _Configuration = configuration;
            _APIDomainURL = configuration["API:URL"];
        }

        #region Transaction
        public async Task<TransactionMasterBE> GetItemListByBillCode(string TransactionCode)
        {
            string endPoint = _APIDomainURL + _Configuration["API:Transaction:GetItemListByBillCode"];

            object data = new { billCode = TransactionCode };

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint, data);

            return DeserializeObjectAsTransactionMasterBE(apiResult);
        }

        public async Task<TransactionMasterBE> GetItemListByTransactionUUID(string TransactionUUID)
        {
            string endPoint = _APIDomainURL + IntegrationAPIUrl.GetItemByTransactionUUID.Replace("{transactionUUID}", TransactionUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            return DeserializeObjectAsTransactionMasterBE(apiResult);
        }

        public async Task<PaymentLBE> CheckPayment(string TransactionCode)
        {
            PaymentLBE paymentsBE = new PaymentLBE();
            string endPoint = _APIDomainURL + _Configuration["API:Payment:GetByBillCode"];
            object data = new { billCode = TransactionCode };

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint, data);

            if (!string.IsNullOrEmpty(apiResult) && !apiResultErrorList.Contains(apiResult))
            {
                paymentsBE = JsonConvert.DeserializeObject<PaymentLBE>(apiResult);

                if (paymentsBE != null)
                {
                    paymentsBE.ResponseCode = APIResponseCode.SUCCESS;
                    paymentsBE.ResponseMsg = APIResponseCode.SUCCESS.ToString();
                    return paymentsBE;
                }
                else
                {
                    return new PaymentLBE()
                    {
                        // Deserialize error
                        ResponseCode = APIResponseCode.DESEREALIZE_ERROR,
                        ResponseMsg = "Something went wrong! Kindly contact support.",
                        payments = new List<PaymentBE>()
                    };
                }
            }
            else if (!apiResultErrorList.Contains(apiResult)) // Only handle for Listing
            {
                return new PaymentLBE()
                {
                    // Deserialize error
                    ResponseCode = APIResponseCode.SUCCESS,
                    ResponseMsg = "SUCCCESS",
                    payments = new List<PaymentBE>()
                };
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                return new PaymentLBE()
                {
                    // Deserialize error
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong!",
                    payments = new List<PaymentBE>()
                };
            }
        }

        public async Task<PaymentLBE> CheckPaymentByTransactionRecordNo(long TransactionRecordNo)
        {
            PaymentLBE paymentsBE = new PaymentLBE();
            string endPoint = _APIDomainURL + IntegrationAPIUrl.CheckPaymentByTransactionRecordNo.Replace("{transactionRecordNo}", TransactionRecordNo.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<PaymentLBE>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.Data != null)
            {
                paymentsBE = deserializeWrapper.Data;

                //if (deserializeWrapper.Data.ResponseCode == APIResponseCode.SUCCESS)
                //{
                //    paymentsBE.ResponseCode = APIResponseCode.SUCCESS;
                //    paymentsBE.ResponseMsg = APIResponseCode.SUCCESS.ToString();
                //}
            }
            else
            {
                paymentsBE = new PaymentLBE()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return paymentsBE;
        }

        public async Task<TransactionMasterLBE> GetTransactionMasters(int StatusID)
        {
            TransactionMasterLBE ret = new TransactionMasterLBE();

            string endPoint = _APIDomainURL + _Configuration["API:Transaction:GetTransactionListByStatus"].Replace("{Status}", StatusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            if (!string.IsNullOrEmpty(apiResult) && apiResult != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<List<TransactionMasterBE>>(apiResult);

                if (deserializeObj != null && deserializeObj.Count() > 0)
                {
                    ret.transactionsMasterLBE = deserializeObj.OrderByDescending(i => i.createdDate).ToList();
                    ret.ResponseCode = APIResponseCode.SUCCESS;
                    ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();
                    return ret;
                }
                else
                {
                    return new TransactionMasterLBE()
                    {
                        // Deserialize error
                        ResponseCode = APIResponseCode.DESEREALIZE_ERROR,
                        ResponseMsg = "Something went wrong! Kindly contact support.",
                        transactionsMasterLBE = new List<TransactionMasterBE>()
                    };
                }
            }
            else if (apiResult != "ERROR") // Only handle for Listing
            {
                return new TransactionMasterLBE()
                {
                    // Deserialize error
                    ResponseCode = APIResponseCode.SUCCESS,
                    ResponseMsg = "SUCCCESS",
                    transactionsMasterLBE = new List<TransactionMasterBE>()
                };
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                return new TransactionMasterLBE()
                {
                    // Deserialize error
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong!",
                    transactionsMasterLBE = new List<TransactionMasterBE>()
                };
            }
        }

        public async Task<TransactionMasterBE> AddTransaction(TransactionMasterBE transaction)
        {
            string endPoint = _APIDomainURL + _Configuration["API:Transaction:Add"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, transaction);

            return DeserializeObjectAsTransactionMasterBE(apiResult);
        }

        public async Task<AddPaymentBE> AddPayment(AddPaymentBE addPayment)
        {
            string endPoint = _APIDomainURL + _Configuration["API:Payment:Add"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, addPayment);

            return DeserializeObjectAsAddPaymentBE(apiResult);
        }

        public async Task<TransactionMasterBE> UpdateTransaction(TransactionMasterBE transaction)
        {
            string endPoint = _APIDomainURL + _Configuration["API:Transaction:Update"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, transaction);

            return DeserializeObjectAsTransactionMasterBE(apiResult);
        }

        public async Task<TransactionMasterBE> CompleteBookingTransaction(string TransactionCode)
        {
            string endPoint = _APIDomainURL + _Configuration["API:Payment:CompletePayment"];

            object data = new { billCode = TransactionCode };

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, data);

            return DeserializeObjectAsTransactionMasterBE(apiResult);
        }

        public TransactionMasterBE DeserializeObjectAsTransactionMasterBE(string inputObj)
        {
            TransactionMasterBE ret = new TransactionMasterBE();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<TransactionMasterBE>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }

        public AddPaymentBE DeserializeObjectAsAddPaymentBE(string inputObj)
        {
            AddPaymentBE ret = new AddPaymentBE();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<AddPaymentBE>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }

        public async Task<VoidTransactionRespond> VoidTransaction(VoidTransactionDto voidTransactionDto)
        {
            string endPoint = _APIDomainURL + IntegrationAPIUrl.VoidTransaction;

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, voidTransactionDto);

            var deserializeResult = DeserializeObject<VoidTransactionRespond>(apiResult);

            if (deserializeResult != null)
            {
                return deserializeResult.Data;
            }
            else
            {
                return new VoidTransactionRespond()
                {
                    ResponseCode = deserializeResult.ResponseCode,
                    ResponseMsg = deserializeResult.ResponseMsg
                };
            }
        }

        #endregion

        #region Branch
        public async Task<BranchLBE> GetBranch(int StatusID)
        {
            BranchLBE ret = new BranchLBE();
            ret.branchsBE = new List<BranchBE>();

            string endPoint = _APIDomainURL + _Configuration["API:Branch:GetBranch"].Replace("{Status}", StatusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            if (!string.IsNullOrEmpty(apiResult) && apiResult != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<List<BranchBE>>(apiResult);

                if (deserializeObj != null && deserializeObj.Count() > 0)
                {
                    ret.branchsBE = deserializeObj;
                    ret.ResponseCode = APIResponseCode.SUCCESS;
                    ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else if (apiResult != "ERROR") // Only handle for Listing
            {
                // Deserialize error
                ret.ResponseCode = APIResponseCode.SUCCESS;
                ret.ResponseMsg = "SUCCCESS";
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong!";
            }

            return ret;
        }

        public async Task<BranchBE> AddBranch(BranchBE branchBE)
        {
            BranchBE ret = new BranchBE();

            string endPoint = _APIDomainURL + _Configuration["API:Branch:AddBranch"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, branchBE);

            ret = DeserializeObjectAsBranchBE(apiResult);

            return ret;
        }

        public async Task<BranchBE> GetBranchByGUID(string generatedUUID)
        {
            BranchBE ret = new BranchBE();

            string endPoint = _APIDomainURL + _Configuration["API:Branch:GetBranchByGUID"].Replace("{BranchGUID}", generatedUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsBranchBE(apiResult);

            return ret;
        }

        public async Task<BranchBE> UpdateBranch(BranchBE branch)
        {
            BranchBE ret = new BranchBE();

            string endPoint = _APIDomainURL + _Configuration["API:Branch:UpdateBranch"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, branch);

            ret = DeserializeObjectAsBranchBE(apiResult);

            return ret;
        }

        public BranchBE DeserializeObjectAsBranchBE(string inputObj)
        {
            BranchBE ret = new BranchBE();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<BranchBE>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }

        #endregion

        #region Member
        public async Task<MemberLBE> GetMember(int statusID)
        {
            MemberLBE ret = new MemberLBE();

            string endPoint = _APIDomainURL + _Configuration["API:Member:GetMember"].Replace("{Status}", statusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);


            if (!string.IsNullOrEmpty(apiResult) && apiResult != "ERROR" && !apiResult.Equals("[]"))
            {
                var deserializeObj = JsonConvert.DeserializeObject<List<MemberBE>>(apiResult);

                if (deserializeObj != null && deserializeObj.Count() > 0)
                {
                    ret.membersBE = deserializeObj;
                    ret.ResponseCode = APIResponseCode.SUCCESS;
                    ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else if (apiResult.Equals("[]")) // Only handle for Listing
            {
                // Deserialize error
                ret.ResponseCode = APIResponseCode.SUCCESS;
                ret.ResponseMsg = "SUCCCESS";
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong!";
            }

            return ret;
        }

        public async Task<MemberBE> AddMember(MemberBE memberBE)
        {
            MemberBE ret = new MemberBE();

            string endPoint = _APIDomainURL + _Configuration["API:Member:AddMember"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, memberBE);

            ret = DeserializeObjectAsMemberBE(apiResult);

            return ret;
        }

        public async Task<MemberBE> GetMemberByGUID(string generatedUUID)
        {
            MemberBE ret = new MemberBE();

            string endPoint = _APIDomainURL + _Configuration["API:Member:GetMemberByGUID"].Replace("{MemberGUID}", generatedUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsMemberBE(apiResult);

            return ret;
        }

        public async Task<MemberBE> UpdateMember(MemberBE member)
        {
            MemberBE ret = new MemberBE();

            string endPoint = _APIDomainURL + _Configuration["API:Member:UpdateMember"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, member);

            ret = DeserializeObjectAsMemberBE(apiResult);

            return ret;
        }

        public async Task<MemberBE> RenewMember(MemberBE member)
        {
            MemberBE ret = new MemberBE();

            string endPoint = _APIDomainURL + _Configuration["API:Member:RenewMember"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, member);

            ret = DeserializeObjectAsMemberBE(apiResult);

            return ret;
        }

        public async Task<MemberBE> GetMemberByCode(string code)
        {
            MemberBE ret = new MemberBE();

            string endPoint = _APIDomainURL + _Configuration["API:Member:GetMemberByCode"].Replace("{MemberCode}", code);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsMemberBE(apiResult);

            return ret;
        }

        public MemberBE DeserializeObjectAsMemberBE(string inputObj)
        {
            MemberBE ret = new MemberBE();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<MemberBE>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }


        #endregion

        #region Stock Cat
        public async Task<StockCatL> GetStockCat(int statusID)
        {
            StockCatL ret = new StockCatL();

            string endPoint = _APIDomainURL + _Configuration["API:StockCat:GetAllByStatus"].Replace("{Status}", statusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<List<StockCat>>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret.ResponseCode = deserializeWrapper.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.ResponseMsg;
                ret.stockCats = deserializeWrapper.Data;
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<StockCat> GetStockCatByGUID(string generatedUUID)
        {
            StockCat ret = new StockCat();

            string endPoint = _APIDomainURL + _Configuration["API:StockCat:GetByGUID"].Replace("{GUID}", generatedUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsStockCat(apiResult);

            return ret;
        }
        public async Task<StockCat> UpdateStockCat(StockCat stockCat)
        {
            StockCat ret = new StockCat();

            string endPoint = _APIDomainURL + _Configuration["API:StockCat:Update"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stockCat);

            ret = DeserializeObjectAsStockCat(apiResult);

            return ret;
        }
        public async Task<StockCat> AddStockCat(StockCat stockCat)
        {
            StockCat ret = new StockCat();

            string endPoint = _APIDomainURL + _Configuration["API:StockCat:Add"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stockCat);

            ret = DeserializeObjectAsStockCat(apiResult);

            return ret;
        }

        public StockCat DeserializeObjectAsStockCat(string inputObj)
        {
            StockCat ret = new StockCat();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<StockCat>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }

        #endregion

        #region Stock Type
        public async Task<StockTypeL> GetStockType(int statusID)
        {
            StockTypeL ret = new StockTypeL();

            string endPoint = _APIDomainURL + _Configuration["API:StockType:GetAllByStatus"].Replace("{Status}", statusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<List<StockType>>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret.ResponseCode = deserializeWrapper.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.ResponseMsg;
                ret.stockTypes = deserializeWrapper.Data;
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }
        public async Task<StockType> GetStockTypeByGUID(string generatedUUID)
        {
            StockType ret = new StockType();

            string endPoint = _APIDomainURL + _Configuration["API:StockType:GetByGUID"].Replace("{GUID}", generatedUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsStockType(apiResult);

            return ret;
        }
        public async Task<StockType> UpdateStockType(StockType stockType)
        {
            StockType ret = new StockType();

            string endPoint = _APIDomainURL + _Configuration["API:StockType:Update"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stockType);

            ret = DeserializeObjectAsStockType(apiResult);

            return ret;
        }
        public async Task<StockType> AddStockType(StockType stockType)
        {
            StockType ret = new StockType();

            string endPoint = _APIDomainURL + _Configuration["API:StockType:Add"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stockType);

            ret = DeserializeObjectAsStockType(apiResult);

            return ret;
        }

        public StockType DeserializeObjectAsStockType(string inputObj)
        {
            StockType ret = new StockType();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<StockType>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }
        #endregion

        #region Stock
        public async Task<StockL> GetStock(int statusID)
        {
            StockL ret = new StockL();

            string endPoint = _APIDomainURL + _Configuration["API:Stock:GetAllByStatus"].Replace("{Status}", statusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            if (!string.IsNullOrEmpty(apiResult) && apiResult != "Error")
            {
                var deserializeObj = JsonConvert.DeserializeObject<List<Stock>>(apiResult);

                if (deserializeObj != null && deserializeObj.Count() > 0)
                {
                    ret.stocks = deserializeObj;
                    ret.ResponseCode = APIResponseCode.SUCCESS;
                    ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else if (apiResult != "ERROR") // Only handle for Listing
            {
                // Deserialize error
                ret.ResponseCode = APIResponseCode.SUCCESS;
                ret.ResponseMsg = "SUCCCESS";
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong!";
            }

            return ret;
        }

        public async Task<Stock> GetStockByGUID(string generatedUUID)
        {
            Stock ret = new Stock();

            string endPoint = _APIDomainURL + _Configuration["API:Stock:GetByGUID"].Replace("{GUID}", generatedUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsStock(apiResult);

            return ret;
        }

        public async Task<Stock> UpdateStock(Stock stock)
        {
            string endPoint = _APIDomainURL + _Configuration["API:Stock:Update"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stock);

            Stock ret = DeserializeObjectAsStock(apiResult);

            return ret;
        }
        public async Task<Stock> AddStock(Stock stock)
        {
            string endPoint = _APIDomainURL + _Configuration["API:Stock:Add"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stock);

            Stock ret = DeserializeObjectAsStock(apiResult);

            return ret;
        }

        public async Task<Stock> GetStockByCode(string code)
        {
            Stock ret = new Stock();

            string endPpint = _APIDomainURL + _Configuration["API:Stock:GetByCode"].Replace("{Code}", code);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPpint);

            var deserializeWrapper = DeserializeObject<Stock>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
                ret.ResponseCode = deserializeWrapper.Data.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.Data.ResponseMsg;
            }
            else
            {
                ret.ResponseCode = deserializeWrapper.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.ResponseMsg;
            }

            return ret;
        }

        public Stock DeserializeObjectAsStock(string inputObj)
        {
            Stock ret = new Stock();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<Stock>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }

        #endregion

        #region Stock Transfer Access
        public async Task<StockTransferAccessL> GetStockTransferAccessStaffListing()
        {
            StockTransferAccessL ret = new StockTransferAccessL();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.GetListAccess, IntegrationAPIUrl.StockTransferAccess);

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, new object());

            var deserializeWrapper = DeserializeObject<GetStockTransferAccessListResponseModel>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret.ResponseCode = deserializeWrapper.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.ResponseMsg;
                ret.stockTransferAccessList = deserializeWrapper.Data.stockAccessList;
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<StockTransferAccess> AddStaffStockTransferAccess(StockTransferAccessAddModel stAccess)
        {
            StockTransferAccess ret = new StockTransferAccess();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.GenerateToken, IntegrationAPIUrl.StockTransferAccess);

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stAccess);

            if (!string.IsNullOrEmpty(apiResult) && apiResult != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<AddStockTransferAccessResponseModel>(apiResult);

                if (deserializeObj.ResponseCode == APIResponseCode.FAILURE)
                {
                    ret.ResponseCode = APIResponseCode.FAILURE;
                    ret.ResponseMsg = "Something went wrong!";
                }
                else
                {
                    ret.ResponseCode = deserializeObj.ResponseCode;
                    ret.ResponseMsg = deserializeObj.ResponseMsg += String.Format(" OTP : {0}", deserializeObj.passcode);
                }
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong!";
            }

            return ret;
        }

        public async Task<bool> ValidateStaffStockTransferAccess(StockTransferAccess stAccess)
        {
            bool response = false;
            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.CheckToken, IntegrationAPIUrl.StockTransferAccess);
            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stAccess);

            if (!string.IsNullOrEmpty(apiResult) && apiResult != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<ValidateStockTransferAccessResponseModel>(apiResult);

                if (deserializeObj.ResponseCode == APIResponseCode.SUCCESS)
                {
                    response = true;
                }
                else
                {
                    response = false;
                }
            }

            return response;
        }
        #endregion

        #region Staff
        public async Task<StaffL> GetStaff(int statusID)
        {
            StaffL ret = new StaffL();

            string endPoint = _APIDomainURL + _Configuration["API:Staff:GetAllByStatus"].Replace("{Status}", statusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<List<Staff>>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret.ResponseCode = deserializeWrapper.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.ResponseMsg;
                ret.staffs = deserializeWrapper.Data;
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<Staff> GetStaffByCode(string code)
        {
            Staff ret = new Staff();

            string endPoint = _APIDomainURL + _Configuration["API:Staff:GetByCode"].Replace("{Code}", code);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsStaff(apiResult);

            return ret;
        }

        public async Task<Staff> GetStaffByGUID(string generatedUUID)
        {
            Staff ret = new Staff();

            string endPoint = _APIDomainURL + _Configuration["API:Staff:GetByGUID"].Replace("{GUID}", generatedUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsStaff(apiResult);

            return ret;
        }
        public async Task<Staff> UpdateStaff(Staff staff)
        {
            Staff ret = new Staff();

            string endPoint = _APIDomainURL + _Configuration["API:Staff:Update"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, staff);

            ret = DeserializeObjectAsStaff(apiResult);

            return ret;
        }
        public async Task<Staff> AddStaff(Staff staff)
        {
            Staff ret = new Staff();

            string endPoint = _APIDomainURL + _Configuration["API:Staff:Add"];

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, staff);

            ret = DeserializeObjectAsStaff(apiResult);

            return ret;
        }

        public Staff DeserializeObjectAsStaff(string inputObj)
        {
            Staff ret = new Staff();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<Staff>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }

        #endregion

        #region Campaign
        public async Task<CampaignLBE> GetCampaigns(int statusID)
        {
            CampaignLBE ret = new CampaignLBE();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.GetByStatus, IntegrationAPIUrl.Campaign, statusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            if (!string.IsNullOrEmpty(apiResult) && apiResult != "ERROR" && apiResult != "[]")
            {
                var deserializeObj = JsonConvert.DeserializeObject<List<CampaignBE>>(apiResult);

                if (deserializeObj != null && deserializeObj.Count() > 0)
                {
                    ret.CampaignsBE = deserializeObj;
                    ret.ResponseCode = APIResponseCode.SUCCESS;
                    ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else if (apiResult != "ERROR") // Only handle for Listing
            {
                // Deserialize error
                ret.ResponseCode = APIResponseCode.SUCCESS;
                ret.ResponseMsg = "SUCCCESS";
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong!";
            }

            return ret;
        }

        public async Task<CampaignBE> AddCampaign(CampaignBE CampaignBE)
        {
            CampaignBE ret = new CampaignBE();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.Add, IntegrationAPIUrl.Campaign);

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, CampaignBE);

            ret = DeserializeObjectAsCampaignBE(apiResult);

            return ret;
        }

        public async Task<CampaignBE> GetCampaignByGUID(string generatedUUID)
        {
            CampaignBE ret = new CampaignBE();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.GetByGUID, IntegrationAPIUrl.Campaign, generatedUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsCampaignBE(apiResult);

            return ret;
        }

        public async Task<CampaignBE> UpdateCampaign(CampaignBE Campaign)
        {
            CampaignBE ret = new CampaignBE();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.Update, IntegrationAPIUrl.Campaign);

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, Campaign);

            ret = DeserializeObjectAsCampaignBE(apiResult);

            return ret;
        }

        public async Task<CampaignBE> GetCampaignByCode(string code)
        {
            CampaignBE ret = new CampaignBE();

            string endPoint = _APIDomainURL + _Configuration["API:Campaign:GetCampaignByCode"].Replace("{CampaignCode}", code);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            ret = DeserializeObjectAsCampaignBE(apiResult);

            return ret;
        }

        public CampaignBE DeserializeObjectAsCampaignBE(string inputObj)
        {
            CampaignBE ret = new CampaignBE();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                var deserializeObj = JsonConvert.DeserializeObject<CampaignBE>(inputObj);

                if (deserializeObj != null)
                {
                    ret = deserializeObj;
                }
                else
                {
                    // Deserialize error
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = "Something went wrong! Kindly contact support.";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = "Something went wrong! Kindly contact support.";
            }

            return ret;
        }
        #endregion

        #region Stock Transfer
        public async Task<StockTransferList> GetAllStockTransferV2(DateTime dateFrom, DateTime dateTo)
        {
            StockTransferList ret = new StockTransferList();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.GetStockTransferListV2;

            object apiReqParms = new {
                dateFrom = dateFrom.ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff"),
                dateTo = dateTo.ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff")
            };

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, apiReqParms);

            var deserializeWrapper = DeserializeObject<StockTransferList>(apiResult);

            if (deserializeWrapper.ResponseCode != null)
            {
                ret = deserializeWrapper.Data;
            }
            else
            {
                ret = new StockTransferList()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }
        public async Task<GetStockTransferResponse> GetAllStockTransfer(DateTime dateFrom, DateTime dateTo)
        {
            GetStockTransferResponse ret = new GetStockTransferResponse();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.GetStockTransferList;

            object apiReqParms = new
            {
                dateFrom = dateFrom.ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff"),
                dateTo = dateTo.ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff")
            };

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, apiReqParms);

            var deserializeWrapper = DeserializeObject<GetStockTransferResponse>(apiResult);

            if (deserializeWrapper.ResponseCode != null)
            {
                ret = deserializeWrapper.Data;
            }
            else
            {
                ret = new GetStockTransferResponse()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }

        public async Task<GetStockTransferResponse> GetStockTransferByGUID(string generatedUUID)
        {
            GetStockTransferResponse ret = new GetStockTransferResponse();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.GetStockTransferListByGeneratedUUID;
            object apiReqParms = new
            {
                generatedUUID
            };

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, apiReqParms);

            var deserializeWrapper = DeserializeObject<GetStockTransferResponse>(apiResult);

            if (deserializeWrapper.ResponseCode != null)
            {
                ret = deserializeWrapper.Data;
            }
            else
            {
                ret = new GetStockTransferResponse()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }

        public async Task<StockTransfer> AddStockTransfer(AddStockTransferRequest stockTransfer)
        {
            StockTransfer ret = new StockTransfer();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.Add, IntegrationAPIUrl.StockTransferAccess);

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stockTransfer);

            var deserializeWrapper = DeserializeObject<StockTransfer>(apiResult);

            if (deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
                ret.ResponseCode = deserializeWrapper.Data.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.Data.ResponseMsg;
            }
            else
            {
                ret = new StockTransfer()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }

        public async Task<UpdateStockTransferModel> ConfirmStockTransfer(UpdateStockTransferModel stReqeust)
        {
            UpdateStockTransferModel ret = new UpdateStockTransferModel();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.ApproveTransfer;

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stReqeust);

            var deserializeWrapper = DeserializeObject<UpdateStockTransferModel>(apiResult);

            if (deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
                ret.ResponseCode = deserializeWrapper.Data.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.Data.ResponseMsg;
            }
            else
            {
                ret = new UpdateStockTransferModel()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }

        public async Task<UpdateStockTransferModel> CancelStockTransfer(UpdateStockTransferModel stReqeust)
        {
            UpdateStockTransferModel ret = new UpdateStockTransferModel();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.RejectTransfer;

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, stReqeust);

            var deserializeWrapper = DeserializeObject<UpdateStockTransferModel>(apiResult);

            if (deserializeWrapper.ResponseCode != null)
            {
                ret = deserializeWrapper.Data;
                if (deserializeWrapper.Data != null)
                {
                    ret.ResponseCode = deserializeWrapper.Data.ResponseCode;
                    ret.ResponseMsg = deserializeWrapper.Data.ResponseMsg;
                }
            }
            else
            {
                ret = new UpdateStockTransferModel()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }
        #endregion

        #region System Look Up
        public async Task<SystemLookupL> GetAllSystemLookup()
        {
            SystemLookupL ret = new SystemLookupL();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.SystemLookUpGetAll;

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<SystemLookupL>(apiResult);

            if (deserializeWrapper != null)
            {
                ret = deserializeWrapper.Data;
            }
            else
            {
                ret = new SystemLookupL()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }


        #endregion

        #region Stock Check
        public async Task<GetAllCheckerVM> GetAllChecker()
        {
            GetAllCheckerVM ret = new GetAllCheckerVM();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.GetAllBatch;

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<GetAllCheckerVM>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<GetAllCheckerVM> GetAllCompletedBatchChecker()
        {
            GetAllCheckerVM ret = new GetAllCheckerVM();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.GetAllCompletedBatch;

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<GetAllCheckerVM>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<AddChecker> AddChecker(AddChecker apiAddCheckDto)
        {
            AddChecker ret = new AddChecker();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.AddBatch;

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, apiAddCheckDto);

            var deserializeWrapper = DeserializeObject<AddChecker>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
                ret.ResponseCode = APIResponseCode.SUCCESS;
                ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<ResumeChecker> GetChecker(string batchNo)
        {
            ResumeChecker ret = new ResumeChecker();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.ResumeBatch.Replace("{batcHNo}", batchNo);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<ResumeChecker>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
                ret.ResponseCode = APIResponseCode.SUCCESS;
                ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<UpdateStockScanned> UpdateChecker(UpdateStockScanned apiUpdateCheckerDto)
        {
            UpdateStockScanned ret = new UpdateStockScanned();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.ResumeBatch.Replace("{batcHNo}", apiUpdateCheckerDto.batchNo);

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, apiUpdateCheckerDto);

            var deserializeWrapper = DeserializeObject<UpdateStockScanned>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
                ret.ResponseCode = APIResponseCode.SUCCESS;
                ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;

        }

        public async Task<UpdateStockScanned> SubmitChecker(string batchNo)
        {
            UpdateStockScanned ret = new UpdateStockScanned();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.SubmitBatch.Replace("{batcHNo}", batchNo);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<UpdateStockScanned>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
                ret.ResponseCode = deserializeWrapper.Data.ResponseCode;
                ret.ResponseMsg = deserializeWrapper.Data.ResponseMsg;
            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<ViewChecker> ViewChecker(string batchNo)
        {
            ViewChecker ret = new ViewChecker();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.ViewBatch.Replace("{batcHNo}", batchNo);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            var deserializeWrapper = DeserializeObject<ViewChecker>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = deserializeWrapper.Data;
                ret.responseCode = deserializeWrapper.Data.responseCode;
                ret.responseMsg = deserializeWrapper.Data.responseMsg;
            }
            else
            {
                ret.responseCode = APIResponseCode.FAILURE;
                ret.responseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }
        #endregion

        #region Audit Trail
        public async Task<AuditTrail> GetAuditTrailByModuleByAffectedUUID(string module, string affectedUUID)
        {
            AuditTrail ret = new AuditTrail();

            var apiDto = new
            {
                module = module,
                action = string.Empty,
                createdDate = string.Empty,
                createdBy = string.Empty,
                affectedUUID = affectedUUID
            };

            string endPoint = _APIDomainURL + IntegrationAPIUrl.GetHistoryAll;

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, apiDto);

            var deserializeWrapper = DeserializeObject<AuditTrail>(apiResult);

            if (deserializeWrapper != null && deserializeWrapper.ResponseCode == APIResponseCode.SUCCESS) 
            {
                ret = deserializeWrapper.Data;
            }
            else
            {
                ret = new AuditTrail()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }

        #endregion

        #region Home
        public async Task<Dashboard> GetSummaryOfDashboard(DateTime? date)
        {
            Dashboard ret = new Dashboard();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.GetSummaryOfDashboard;

            object request = new { date };
            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint, request);

            var deserializeWrapper = DeserializeObject<Dashboard>(apiResult);

            if (deserializeWrapper.ResponseCode != null)
            {
                ret = deserializeWrapper.Data;
                if (deserializeWrapper.Data != null)
                {
                    ret.ResponseCode = deserializeWrapper.Data.ResponseCode;
                    ret.ResponseMsg = deserializeWrapper.Data.ResponseMsg;
                }
            }
            else
            {
                ret = new Dashboard()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }
        public async Task<FilterDailySalesByTransactionTypeByDateRangeResponse> FilterDailySalesByTransactionTypeByDateRange(FilterDailySalesByTransactionTypeByDateRangeRequest request)
        {
            FilterDailySalesByTransactionTypeByDateRangeResponse ret = new FilterDailySalesByTransactionTypeByDateRangeResponse();

            string endPoint = _APIDomainURL + IntegrationAPIUrl.FilterDailySalesByTransactionTypeByDateRange;

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint, request);

            var deserializeWrapper = DeserializeObject<FilterDailySalesByTransactionTypeByDateRangeResponse>(apiResult);

            if (deserializeWrapper.ResponseCode != null)
            {
                ret = deserializeWrapper.Data;
                if (deserializeWrapper.Data != null)
                {
                    ret.ResponseCode = deserializeWrapper.Data.ResponseCode;
                    ret.ResponseMsg = deserializeWrapper.Data.ResponseMsg;
                }
            }
            else
            {
                ret = new FilterDailySalesByTransactionTypeByDateRangeResponse()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }

        #endregion

        #region InstallmentPlan
        public async Task<InstallmentPlanResponse> GetInstallmentPlan(int statusID)
        {
            InstallmentPlanResponse ret = new InstallmentPlanResponse();
            ret.installmentList = new List<InstallmentPlan>();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.ViewByStatus, IntegrationAPIUrl.InstallmentPlan, statusID.ToString());

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            return DeserializeInstallmentPlan(apiResult);
        }

        public async Task<InstallmentPlanResponse> AddInstallmentPlan(InstallmentPlan installmentPlan)
        {
            InstallmentPlanResponse ret = new InstallmentPlanResponse();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.Add, IntegrationAPIUrl.InstallmentPlan);

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, installmentPlan);

            return DeserializeInstallmentPlan(apiResult);
        }

        public async Task<InstallmentPlanResponse> GetInstallmentPlanByGUID(string generatedUUID)
        {
            InstallmentPlanResponse ret = new InstallmentPlanResponse();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.ViewByGUID, IntegrationAPIUrl.InstallmentPlan, generatedUUID);

            var apiResult = await _APIHandlingServiceV2.GetJsonAsync(endPoint);

            return DeserializeInstallmentPlan(apiResult);
        }

        public async Task<InstallmentPlanResponse> UpdateInstallmentPlan(InstallmentPlan installmentPlan)
        {
            InstallmentPlanResponse ret = new InstallmentPlanResponse();

            string endPoint = _APIDomainURL + string.Format(IntegrationAPIUrl.Update, IntegrationAPIUrl.InstallmentPlan);

            var apiResult = await _APIHandlingServiceV2.PostAsync(endPoint, installmentPlan);

            return DeserializeInstallmentPlan(apiResult);
        }

        #endregion


        #region Private Method
        private DeserializeWrapper<T> DeserializeObject<T>(string inputObj)
        {
            var ret = new DeserializeWrapper<T>();

            if (!string.IsNullOrEmpty(inputObj) && inputObj != "ERROR")
            {
                try
                {
                    var settings = new JsonSerializerSettings();
                    settings.Converters.Add(new JsonPropertyDateTimeConverter()); // Add converter to settings

                    var deserializedObj = JsonConvert.DeserializeObject<T>(inputObj, settings);

                    if (deserializedObj != null)
                    {
                        ret.Data = deserializedObj;
                        ret.ResponseCode = APIResponseCode.SUCCESS;
                        ret.ResponseMsg = "Deserialization successful.";

                    }
                    else
                    {
                        // Deserialize error
                        ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                        ret.ResponseMsg = "Deserialization returned null.";
                    }
                }
                catch (Exception ex)
                {
                    ret.ResponseCode = APIResponseCode.DESEREALIZE_ERROR;
                    ret.ResponseMsg = $"Deserialization error: {ex.Message}";
                }
            }
            else
            {
                // [TOOD]: When API returning empty for simple GET but calling success.
                ret.ResponseCode = APIResponseCode.EMPTY_OBJECT;
                ret.ResponseMsg = "EMPTY_OBJECT";
            }

            return ret;
        }

        private InstallmentPlanResponse DeserializeInstallmentPlan(string apiResult)
        {
            InstallmentPlanResponse ret = new InstallmentPlanResponse();
            ret.installmentPlan = new InstallmentPlan();
            ret.installmentList = new List<InstallmentPlan>();
            var deserializeObj = DeserializeObject<InstallmentPlanResponse>(apiResult);

            if (deserializeObj.ResponseCode != null)
            {
                ret = deserializeObj.Data;
            }
            else
            {
                ret = new InstallmentPlanResponse()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;

        }
        #endregion
    }
}
