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
public interface IPublic_PrivateService : IDisposable
{
 IEnumerable<Public_Private> GetPublic_Privates();
IQueryable<Public_Private> GetPublic_Privates(Expression<Func<Public_Private, bool>> where);
Public_Private GetPublic_PrivateById(int id);
void InsertPublic_Private(Public_Private objPublic_Private);
void InsertBulkPublic_Private(IEnumerable<Public_Private> objPublic_Private);
void UpdatePublic_Private(Public_Private objPublic_Private);
void DeletePublic_Private(Public_Private objPublic_Private);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
