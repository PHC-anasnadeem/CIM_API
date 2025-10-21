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
public interface IregnofromjavedsbService : IDisposable
{
 IEnumerable<regnofromjavedsb> Getregnofromjavedsbs();
IQueryable<regnofromjavedsb> Getregnofromjavedsbs(Expression<Func<regnofromjavedsb, bool>> where);
regnofromjavedsb GetregnofromjavedsbById(int id);
void Insertregnofromjavedsb(regnofromjavedsb objregnofromjavedsb);
void InsertBulkregnofromjavedsb(IEnumerable<regnofromjavedsb> objregnofromjavedsb);
void Updateregnofromjavedsb(regnofromjavedsb objregnofromjavedsb);
void Deleteregnofromjavedsb(regnofromjavedsb objregnofromjavedsb);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
