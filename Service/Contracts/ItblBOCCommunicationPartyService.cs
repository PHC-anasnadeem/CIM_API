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
public interface ItblBOCCommunicationPartyService : IDisposable
{
 IEnumerable<tblBOCCommunicationParty> GettblBOCCommunicationPartys();
IQueryable<tblBOCCommunicationParty> GettblBOCCommunicationPartys(Expression<Func<tblBOCCommunicationParty, bool>> where);
tblBOCCommunicationParty GettblBOCCommunicationPartyById(int id);
void InserttblBOCCommunicationParty(tblBOCCommunicationParty objtblBOCCommunicationParty);
void InsertBulktblBOCCommunicationParty(IEnumerable<tblBOCCommunicationParty> objtblBOCCommunicationParty);
void UpdatetblBOCCommunicationParty(tblBOCCommunicationParty objtblBOCCommunicationParty);
void DeletetblBOCCommunicationParty(tblBOCCommunicationParty objtblBOCCommunicationParty);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
