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
public interface ItblLegal_Payment_TypeService : IDisposable
{
 IEnumerable<tblLegal_Payment_Type> GettblLegal_Payment_Types();
IQueryable<tblLegal_Payment_Type> GettblLegal_Payment_Types(Expression<Func<tblLegal_Payment_Type, bool>> where);
tblLegal_Payment_Type GettblLegal_Payment_TypeById(int id);
void InserttblLegal_Payment_Type(tblLegal_Payment_Type objtblLegal_Payment_Type);
void InsertBulktblLegal_Payment_Type(IEnumerable<tblLegal_Payment_Type> objtblLegal_Payment_Type);
void UpdatetblLegal_Payment_Type(tblLegal_Payment_Type objtblLegal_Payment_Type);
void DeletetblLegal_Payment_Type(tblLegal_Payment_Type objtblLegal_Payment_Type);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
