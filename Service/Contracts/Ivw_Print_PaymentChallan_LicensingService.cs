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
public interface Ivw_Print_PaymentChallan_LicensingService : IDisposable
{
 IEnumerable<vw_Print_PaymentChallan_Licensing> Getvw_Print_PaymentChallan_Licensings();
IQueryable<vw_Print_PaymentChallan_Licensing> Getvw_Print_PaymentChallan_Licensings(Expression<Func<vw_Print_PaymentChallan_Licensing, bool>> where);
vw_Print_PaymentChallan_Licensing Getvw_Print_PaymentChallan_LicensingById(int id);
void Insertvw_Print_PaymentChallan_Licensing(vw_Print_PaymentChallan_Licensing objvw_Print_PaymentChallan_Licensing);
void InsertBulkvw_Print_PaymentChallan_Licensing(IEnumerable<vw_Print_PaymentChallan_Licensing> objvw_Print_PaymentChallan_Licensing);
void Updatevw_Print_PaymentChallan_Licensing(vw_Print_PaymentChallan_Licensing objvw_Print_PaymentChallan_Licensing);
void Deletevw_Print_PaymentChallan_Licensing(vw_Print_PaymentChallan_Licensing objvw_Print_PaymentChallan_Licensing);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
