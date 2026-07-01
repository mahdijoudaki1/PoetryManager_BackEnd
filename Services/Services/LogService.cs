//using Common;
//using Data.Repositories;
//using Entities;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.Extensions.Options;
//using Microsoft.IdentityModel.Tokens;
//using System;
//using System.Collections.Generic;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;

//namespace Services
//{
//    public class LogService : ILogService, IScopedDependency
//    {
//        private readonly IRepository<TransactionLog> _transactionLog;
//        private readonly IRepository<ResponseLog> _responseLog;

//        public LogService(IRepository<TransactionLog> TransactionLog, IRepository<ResponseLog> ResponseLog)
//        {
//            this._transactionLog = TransactionLog;
//            this._responseLog = ResponseLog;
//        }

//        public async Task RequestLog(string requestId, string userName, string serviceId, string requestTypeId , string reguestJson ,string iP, CancellationToken cancellationToken)
//        {
//            if (userName==null)
//            {
//                userName = "Test";
//            }
//            TransactionLog transactionLog = new TransactionLog()
//            {
//                RequestId = requestId,
//                UserId = userName,
//                ServiceId = serviceId,
//                RequestTypeId = requestTypeId,
//                ReguestJson = reguestJson,
//                RequestDate = DateTime.Now,
//                IP = iP
//            };
//           await _transactionLog.AddAsync(transactionLog,cancellationToken);
//        }

//        public async Task ResponseLog(string requestId, string responseJson,bool isException, CancellationToken cancellationToken)
//        {
//            ResponseLog responseLog = new ResponseLog()
//            {

//                RequestId=requestId,    
//                ResponseDate = DateTime.Now,
//                ResponseJson=responseJson,
//                IsException= isException
//            };
//            await _responseLog.AddAsync(responseLog, cancellationToken);
//        }

       
//    }
//}
