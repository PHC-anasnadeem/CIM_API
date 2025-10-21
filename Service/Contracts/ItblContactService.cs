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
public interface ItblContactService : IDisposable
{
 IEnumerable<tblContact> GettblContacts();
IQueryable<tblContact> GettblContacts(Expression<Func<tblContact, bool>> where);
tblContact GettblContactById(int id);
void InserttblContact(tblContact objtblContact);
void InsertBulktblContact(IEnumerable<tblContact> objtblContact);
void UpdatetblContact(tblContact objtblContact);
void DeletetblContact(tblContact objtblContact);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
