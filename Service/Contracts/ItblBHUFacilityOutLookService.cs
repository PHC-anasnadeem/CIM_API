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
public interface ItblBHUFacilityOutLookService : IDisposable
{
 IEnumerable<tblBHUFacilityOutLook> GettblBHUFacilityOutLooks();
IQueryable<tblBHUFacilityOutLook> GettblBHUFacilityOutLooks(Expression<Func<tblBHUFacilityOutLook, bool>> where);
tblBHUFacilityOutLook GettblBHUFacilityOutLookById(int id);
void InserttblBHUFacilityOutLook(tblBHUFacilityOutLook objtblBHUFacilityOutLook);
void InsertBulktblBHUFacilityOutLook(IEnumerable<tblBHUFacilityOutLook> objtblBHUFacilityOutLook);
void UpdatetblBHUFacilityOutLook(tblBHUFacilityOutLook objtblBHUFacilityOutLook);
void DeletetblBHUFacilityOutLook(tblBHUFacilityOutLook objtblBHUFacilityOutLook);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
