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
public interface ItblInstrument_TypeService : IDisposable
{
 IEnumerable<tblInstrument_Type> GettblInstrument_Types();
IQueryable<tblInstrument_Type> GettblInstrument_Types(Expression<Func<tblInstrument_Type, bool>> where);
tblInstrument_Type GettblInstrument_TypeById(int id);
void InserttblInstrument_Type(tblInstrument_Type objtblInstrument_Type);
void InsertBulktblInstrument_Type(IEnumerable<tblInstrument_Type> objtblInstrument_Type);
void UpdatetblInstrument_Type(tblInstrument_Type objtblInstrument_Type);
void DeletetblInstrument_Type(tblInstrument_Type objtblInstrument_Type);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
