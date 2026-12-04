using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Contoso.Collateral.Domain;
using Dapper;
using Dapper.Contrib.Extensions;

namespace Contoso.Collateral.Data
{
    public class PledgeRepository
    {
        private readonly string _connectionString;

        public PledgeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IReadOnlyList<Pledge> ForAgreement(string agreementCode)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                return db.Query<Pledge>(
                    "dbo.Pledge_ListByAgreement",
                    new { AgreementCode = agreementCode },
                    commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public long Add(Pledge pledge)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                return db.Insert(pledge);
            }
        }
    }
}
