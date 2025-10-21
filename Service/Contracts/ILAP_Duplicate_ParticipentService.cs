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
public interface ILAP_Duplicate_ParticipentService : IDisposable
{
 IEnumerable<LAP_Duplicate_Participent> GetLAP_Duplicate_Participents();
IQueryable<LAP_Duplicate_Participent> GetLAP_Duplicate_Participents(Expression<Func<LAP_Duplicate_Participent, bool>> where);
LAP_Duplicate_Participent GetLAP_Duplicate_ParticipentById(int id);
void InsertLAP_Duplicate_Participent(LAP_Duplicate_Participent objLAP_Duplicate_Participent);
void InsertBulkLAP_Duplicate_Participent(IEnumerable<LAP_Duplicate_Participent> objLAP_Duplicate_Participent);
void UpdateLAP_Duplicate_Participent(LAP_Duplicate_Participent objLAP_Duplicate_Participent);
void DeleteLAP_Duplicate_Participent(LAP_Duplicate_Participent objLAP_Duplicate_Participent);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
