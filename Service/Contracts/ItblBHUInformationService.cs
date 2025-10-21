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
public interface ItblBHUInformationService : IDisposable
{
 IEnumerable<tblBHUInformation> GettblBHUInformations();
IQueryable<tblBHUInformation> GettblBHUInformations(Expression<Func<tblBHUInformation, bool>> where);
tblBHUInformation GettblBHUInformationById(int id);
void InserttblBHUInformation(tblBHUInformation objtblBHUInformation);
void InsertBulktblBHUInformation(IEnumerable<tblBHUInformation> objtblBHUInformation);
void UpdatetblBHUInformation(tblBHUInformation objtblBHUInformation);
void DeletetblBHUInformation(tblBHUInformation objtblBHUInformation);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
