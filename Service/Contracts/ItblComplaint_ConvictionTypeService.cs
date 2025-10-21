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
public interface ItblComplaint_ConvictionTypeService : IDisposable
{
 IEnumerable<tblComplaint_ConvictionType> GettblComplaint_ConvictionTypes();
IQueryable<tblComplaint_ConvictionType> GettblComplaint_ConvictionTypes(Expression<Func<tblComplaint_ConvictionType, bool>> where);
tblComplaint_ConvictionType GettblComplaint_ConvictionTypeById(int id);
void InserttblComplaint_ConvictionType(tblComplaint_ConvictionType objtblComplaint_ConvictionType);
void InsertBulktblComplaint_ConvictionType(IEnumerable<tblComplaint_ConvictionType> objtblComplaint_ConvictionType);
void UpdatetblComplaint_ConvictionType(tblComplaint_ConvictionType objtblComplaint_ConvictionType);
void DeletetblComplaint_ConvictionType(tblComplaint_ConvictionType objtblComplaint_ConvictionType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
