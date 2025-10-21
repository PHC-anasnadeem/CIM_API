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
public interface ItblDelayReasons_complaintService : IDisposable
{
 IEnumerable<tblDelayReasons_complaint> GettblDelayReasons_complaints();
IQueryable<tblDelayReasons_complaint> GettblDelayReasons_complaints(Expression<Func<tblDelayReasons_complaint, bool>> where);
tblDelayReasons_complaint GettblDelayReasons_complaintById(int id);
void InserttblDelayReasons_complaint(tblDelayReasons_complaint objtblDelayReasons_complaint);
void InsertBulktblDelayReasons_complaint(IEnumerable<tblDelayReasons_complaint> objtblDelayReasons_complaint);
void UpdatetblDelayReasons_complaint(tblDelayReasons_complaint objtblDelayReasons_complaint);
void DeletetblDelayReasons_complaint(tblDelayReasons_complaint objtblDelayReasons_complaint);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
