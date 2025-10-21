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
public class tblCensusCompleteData_BKP_28FEB2024Service : ItblCensusCompleteData_BKP_28FEB2024Service
{
private readonly ItblCensusCompleteData_BKP_28FEB2024Repository _tblCensusCompleteData_BKP_28FEB2024Repository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_BKP_28FEB2024Service(ItblCensusCompleteData_BKP_28FEB2024Repository objtblCensusCompleteData_BKP_28FEB2024Repository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_BKP_28FEB2024Repository = objtblCensusCompleteData_BKP_28FEB2024Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_BKP_28FEB2024Service Members
public IEnumerable<tblCensusCompleteData_BKP_28FEB2024> GettblCensusCompleteData_BKP_28FEB2024s()
{
 return _tblCensusCompleteData_BKP_28FEB2024Repository.GetAll();
}
public IQueryable<tblCensusCompleteData_BKP_28FEB2024> GettblCensusCompleteData_BKP_28FEB2024s(Expression<Func<tblCensusCompleteData_BKP_28FEB2024, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_BKP_28FEB2024Repository.GetMany(where);
}
public tblCensusCompleteData_BKP_28FEB2024 GettblCensusCompleteData_BKP_28FEB2024ById(int id)
{
 return _tblCensusCompleteData_BKP_28FEB2024Repository.GetById(id);
}
public void InserttblCensusCompleteData_BKP_28FEB2024(tblCensusCompleteData_BKP_28FEB2024 objtblCensusCompleteData_BKP_28FEB2024)
{
_tblCensusCompleteData_BKP_28FEB2024Repository.Add(objtblCensusCompleteData_BKP_28FEB2024);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_BKP_28FEB2024(IEnumerable<tblCensusCompleteData_BKP_28FEB2024> objtblCensusCompleteData_BKP_28FEB2024)
{
foreach (var item in objtblCensusCompleteData_BKP_28FEB2024)
{
 _tblCensusCompleteData_BKP_28FEB2024Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_BKP_28FEB2024(tblCensusCompleteData_BKP_28FEB2024 objtblCensusCompleteData_BKP_28FEB2024)
{
   _tblCensusCompleteData_BKP_28FEB2024Repository.Update(objtblCensusCompleteData_BKP_28FEB2024);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_BKP_28FEB2024(tblCensusCompleteData_BKP_28FEB2024 objtblCensusCompleteData_BKP_28FEB2024)
{
    _tblCensusCompleteData_BKP_28FEB2024Repository.Delete(objtblCensusCompleteData_BKP_28FEB2024);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_BKP_28FEB2024Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_BKP_28FEB2024Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_BKP_28FEB2024Repository != null)
       {
           _tblCensusCompleteData_BKP_28FEB2024Repository.Dispose();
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
 ~tblCensusCompleteData_BKP_28FEB2024Service()
 {
     Dispose();
 }
}
}
