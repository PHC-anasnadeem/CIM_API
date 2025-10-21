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
public interface ItblLegalDirectionAlertService : IDisposable
{
 IEnumerable<tblLegalDirectionAlert> GettblLegalDirectionAlerts();
IQueryable<tblLegalDirectionAlert> GettblLegalDirectionAlerts(Expression<Func<tblLegalDirectionAlert, bool>> where);
tblLegalDirectionAlert GettblLegalDirectionAlertById(int id);
void InserttblLegalDirectionAlert(tblLegalDirectionAlert objtblLegalDirectionAlert);
void InsertBulktblLegalDirectionAlert(IEnumerable<tblLegalDirectionAlert> objtblLegalDirectionAlert);
void UpdatetblLegalDirectionAlert(tblLegalDirectionAlert objtblLegalDirectionAlert);
void DeletetblLegalDirectionAlert(tblLegalDirectionAlert objtblLegalDirectionAlert);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
