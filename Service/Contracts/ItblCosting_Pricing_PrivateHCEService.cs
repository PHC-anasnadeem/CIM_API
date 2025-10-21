using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ItblCosting_Pricing_PrivateHCEService : IDisposable
{
 IEnumerable<tblCosting_Pricing_PrivateHCE> GettblCosting_Pricing_PrivateHCEs();
IQueryable<tblCosting_Pricing_PrivateHCE> GettblCosting_Pricing_PrivateHCEs(Expression<Func<tblCosting_Pricing_PrivateHCE, bool>> where);
tblCosting_Pricing_PrivateHCE GettblCosting_Pricing_PrivateHCEById(int id);
void InserttblCosting_Pricing_PrivateHCE(tblCosting_Pricing_PrivateHCE objtblCosting_Pricing_PrivateHCE);
void InsertBulktblCosting_Pricing_PrivateHCE(IEnumerable<tblCosting_Pricing_PrivateHCE> objtblCosting_Pricing_PrivateHCE);
void UpdatetblCosting_Pricing_PrivateHCE(tblCosting_Pricing_PrivateHCE objtblCosting_Pricing_PrivateHCE);
void DeletetblCosting_Pricing_PrivateHCE(tblCosting_Pricing_PrivateHCE objtblCosting_Pricing_PrivateHCE);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
