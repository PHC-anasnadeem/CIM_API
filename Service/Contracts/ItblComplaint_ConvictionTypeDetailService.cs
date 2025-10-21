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
public interface ItblComplaint_ConvictionTypeDetailService : IDisposable
{
 IEnumerable<tblComplaint_ConvictionTypeDetail> GettblComplaint_ConvictionTypeDetails();
IQueryable<tblComplaint_ConvictionTypeDetail> GettblComplaint_ConvictionTypeDetails(Expression<Func<tblComplaint_ConvictionTypeDetail, bool>> where);
tblComplaint_ConvictionTypeDetail GettblComplaint_ConvictionTypeDetailById(int id);
void InserttblComplaint_ConvictionTypeDetail(tblComplaint_ConvictionTypeDetail objtblComplaint_ConvictionTypeDetail);
void InsertBulktblComplaint_ConvictionTypeDetail(IEnumerable<tblComplaint_ConvictionTypeDetail> objtblComplaint_ConvictionTypeDetail);
void UpdatetblComplaint_ConvictionTypeDetail(tblComplaint_ConvictionTypeDetail objtblComplaint_ConvictionTypeDetail);
void DeletetblComplaint_ConvictionTypeDetail(tblComplaint_ConvictionTypeDetail objtblComplaint_ConvictionTypeDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
