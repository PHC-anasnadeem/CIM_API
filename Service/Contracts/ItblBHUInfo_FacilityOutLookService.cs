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
public interface ItblBHUInfo_FacilityOutLookService : IDisposable
{
 IEnumerable<tblBHUInfo_FacilityOutLook> GettblBHUInfo_FacilityOutLooks();
IQueryable<tblBHUInfo_FacilityOutLook> GettblBHUInfo_FacilityOutLooks(Expression<Func<tblBHUInfo_FacilityOutLook, bool>> where);
tblBHUInfo_FacilityOutLook GettblBHUInfo_FacilityOutLookById(int id);
void InserttblBHUInfo_FacilityOutLook(tblBHUInfo_FacilityOutLook objtblBHUInfo_FacilityOutLook);
void InsertBulktblBHUInfo_FacilityOutLook(IEnumerable<tblBHUInfo_FacilityOutLook> objtblBHUInfo_FacilityOutLook);
void UpdatetblBHUInfo_FacilityOutLook(tblBHUInfo_FacilityOutLook objtblBHUInfo_FacilityOutLook);
void DeletetblBHUInfo_FacilityOutLook(tblBHUInfo_FacilityOutLook objtblBHUInfo_FacilityOutLook);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
