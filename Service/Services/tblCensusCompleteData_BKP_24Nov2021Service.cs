using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class tblCensusCompleteData_BKP_24Nov2021Service : ItblCensusCompleteData_BKP_24Nov2021Service
{
private readonly ItblCensusCompleteData_BKP_24Nov2021Repository _tblCensusCompleteData_BKP_24Nov2021Repository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_BKP_24Nov2021Service(ItblCensusCompleteData_BKP_24Nov2021Repository objtblCensusCompleteData_BKP_24Nov2021Repository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_BKP_24Nov2021Repository = objtblCensusCompleteData_BKP_24Nov2021Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_BKP_24Nov2021Service Members
public IEnumerable<tblCensusCompleteData_BKP_24Nov2021> GettblCensusCompleteData_BKP_24Nov2021s()
{
 return _tblCensusCompleteData_BKP_24Nov2021Repository.GetAll();
}
public IQueryable<tblCensusCompleteData_BKP_24Nov2021> GettblCensusCompleteData_BKP_24Nov2021s(Expression<Func<tblCensusCompleteData_BKP_24Nov2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_BKP_24Nov2021Repository.GetMany(where);
}
public tblCensusCompleteData_BKP_24Nov2021 GettblCensusCompleteData_BKP_24Nov2021ById(int id)
{
 return _tblCensusCompleteData_BKP_24Nov2021Repository.GetById(id);
}
public void InserttblCensusCompleteData_BKP_24Nov2021(tblCensusCompleteData_BKP_24Nov2021 objtblCensusCompleteData_BKP_24Nov2021)
{
_tblCensusCompleteData_BKP_24Nov2021Repository.Add(objtblCensusCompleteData_BKP_24Nov2021);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_BKP_24Nov2021(IEnumerable<tblCensusCompleteData_BKP_24Nov2021> objtblCensusCompleteData_BKP_24Nov2021)
{
foreach (var item in objtblCensusCompleteData_BKP_24Nov2021)
{
 _tblCensusCompleteData_BKP_24Nov2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_BKP_24Nov2021(tblCensusCompleteData_BKP_24Nov2021 objtblCensusCompleteData_BKP_24Nov2021)
{
   _tblCensusCompleteData_BKP_24Nov2021Repository.Update(objtblCensusCompleteData_BKP_24Nov2021);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_BKP_24Nov2021(tblCensusCompleteData_BKP_24Nov2021 objtblCensusCompleteData_BKP_24Nov2021)
{
    _tblCensusCompleteData_BKP_24Nov2021Repository.Delete(objtblCensusCompleteData_BKP_24Nov2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_BKP_24Nov2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_BKP_24Nov2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_BKP_24Nov2021Repository != null)
       {
           _tblCensusCompleteData_BKP_24Nov2021Repository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~tblCensusCompleteData_BKP_24Nov2021Service()
 {
     Dispose();
 }
}
}
