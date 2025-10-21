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
public class tblBOCCommunicationPartyService : ItblBOCCommunicationPartyService
{
private readonly ItblBOCCommunicationPartyRepository _tblBOCCommunicationPartyRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCCommunicationPartyService(ItblBOCCommunicationPartyRepository objtblBOCCommunicationPartyRepository, IUnitofWork unitOfWork)
{
 _tblBOCCommunicationPartyRepository = objtblBOCCommunicationPartyRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCCommunicationPartyService Members
public IEnumerable<tblBOCCommunicationParty> GettblBOCCommunicationPartys()
{
 return _tblBOCCommunicationPartyRepository.GetAll();
}
public IQueryable<tblBOCCommunicationParty> GettblBOCCommunicationPartys(Expression<Func<tblBOCCommunicationParty, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCCommunicationPartyRepository.GetMany(where);
}
public tblBOCCommunicationParty GettblBOCCommunicationPartyById(int id)
{
 return _tblBOCCommunicationPartyRepository.GetById(id);
}
public void InserttblBOCCommunicationParty(tblBOCCommunicationParty objtblBOCCommunicationParty)
{
_tblBOCCommunicationPartyRepository.Add(objtblBOCCommunicationParty);
_unitOfWork.Commit();
}
public void InsertBulktblBOCCommunicationParty(IEnumerable<tblBOCCommunicationParty> objtblBOCCommunicationParty)
{
foreach (var item in objtblBOCCommunicationParty)
{
 _tblBOCCommunicationPartyRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCCommunicationParty(tblBOCCommunicationParty objtblBOCCommunicationParty)
{
   _tblBOCCommunicationPartyRepository.Update(objtblBOCCommunicationParty);
   _unitOfWork.Commit();
 }
public void DeletetblBOCCommunicationParty(tblBOCCommunicationParty objtblBOCCommunicationParty)
{
    _tblBOCCommunicationPartyRepository.Delete(objtblBOCCommunicationParty);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCCommunicationPartyRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCCommunicationPartyRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCCommunicationPartyRepository != null)
       {
           _tblBOCCommunicationPartyRepository.Dispose();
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
 ~tblBOCCommunicationPartyService()
 {
     Dispose();
 }
}
}
