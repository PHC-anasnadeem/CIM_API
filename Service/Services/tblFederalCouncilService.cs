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
public class tblFederalCouncilService : ItblFederalCouncilService
{
private readonly ItblFederalCouncilRepository _tblFederalCouncilRepository;
private readonly IUnitofWork _unitOfWork;
public tblFederalCouncilService(ItblFederalCouncilRepository objtblFederalCouncilRepository, IUnitofWork unitOfWork)
{
 _tblFederalCouncilRepository = objtblFederalCouncilRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFederalCouncilService Members
public IEnumerable<tblFederalCouncil> GettblFederalCouncils()
{
 return _tblFederalCouncilRepository.GetAll();
}
public IQueryable<tblFederalCouncil> GettblFederalCouncils(Expression<Func<tblFederalCouncil, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFederalCouncilRepository.GetMany(where);
}
public tblFederalCouncil GettblFederalCouncilById(int id)
{
 return _tblFederalCouncilRepository.GetById(id);
}
public void InserttblFederalCouncil(tblFederalCouncil objtblFederalCouncil)
{
_tblFederalCouncilRepository.Add(objtblFederalCouncil);
_unitOfWork.Commit();
}
public void InsertBulktblFederalCouncil(IEnumerable<tblFederalCouncil> objtblFederalCouncil)
{
foreach (var item in objtblFederalCouncil)
{
 _tblFederalCouncilRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFederalCouncil(tblFederalCouncil objtblFederalCouncil)
{
   _tblFederalCouncilRepository.Update(objtblFederalCouncil);
   _unitOfWork.Commit();
 }
public void DeletetblFederalCouncil(tblFederalCouncil objtblFederalCouncil)
{
    _tblFederalCouncilRepository.Delete(objtblFederalCouncil);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFederalCouncilRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFederalCouncilRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFederalCouncilRepository != null)
       {
           _tblFederalCouncilRepository.Dispose();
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
 ~tblFederalCouncilService()
 {
     Dispose();
 }
}
}
