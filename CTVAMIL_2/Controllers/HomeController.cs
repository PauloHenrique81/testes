using Aspose.Cells;
using ClosedXML.Excel;
using CTVAMIL_2.Helpers;
using CTVAMIL_2.Models;
using CTVAMIL_2.Services;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.DirectoryServices.AccountManagement;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;
using Convert = System.Convert;

namespace CTVAMIL_2.Controllers
{
    public class HomeController : Controller
    {
        public int _threshold = Convert.ToInt16(System.Web.Configuration.WebConfigurationManager.AppSettings["DueDateThresholdDays"]);
        public string _culture = System.Web.Configuration.WebConfigurationManager.AppSettings["SqlCulture"].ToString();
        public bool _showCompleted = Convert.ToBoolean(System.Web.Configuration.WebConfigurationManager.AppSettings["ShowCompletedItemsInAssociatedProceduresGrid"].ToString());
        //public string _machineName = Environment.MachineName.ToString();
        //public string _applicationPath = Request.ApplicationPath.ToString();
        public int _userid; // = 16;
        //Publicação: 16/04/2026 09:00
        public int gUserid; // = 16;

        public  static string MsgTeste;
        //[HttpPost]

        public ActionResult IndexClaimReview(ClaimRequest data)
        {
            int __userid = Convert.ToInt32(Session["USER"]);

            Session.Remove("ProviderUpdateMsg");
            Session["ProviderUpdateMsg"] = string.Empty;

            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspGetClaim_Result> ClaimDetails = context.uspGetClaim(__userid, _threshold, data.ClaimID, _culture).ToList();
                return Json(ClaimDetails, JsonRequestBehavior.AllowGet);
            }
        }

        public class ClaimRequest
        {
            public int ClaimID { get; set; }
            public bool IncludeCompleted { get; set; }
        }

        //[HttpPost]
        public ActionResult GetProviderBatches([DataSourceRequest]DataSourceRequest request)
        {
            int __userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspGetProviderBatches_Result> userBatches = context.uspGetProviderBatches(__userid, _culture).ToList();
                DataSourceResult result = userBatches.ToDataSourceResult(request);
                return Json(result);
            }
        }


        // BEGIN KPI SECTION
        [HttpPost]
        public ActionResult IndexKpiCardsDatapoints(int? UserID)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspKpiCardsDatapoints_Result> KpiCards = context.uspKpiCardsDatapoints(UserID, _culture).ToList();
                return Json(KpiCards, JsonRequestBehavior.AllowGet);
            }
        }

        //public ActionResult IndexKpiClaimCountByRule()
        //{
        //    using (CTV_AmilEntities context = new CTV_AmilEntities())
        //    {
        //        List<uspKpiClaimCountByRule_Result> KpiCCBR = context.uspKpiClaimCountByRule(0).ToList();
        //        return Json(KpiCCBR, JsonRequestBehavior.AllowGet);
        //    }
        //}



        //RULE, counts and dollars
        public ActionResult IndexKpiClaimCountByRuleByUser(int? userid, bool team)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspKpiClaimCountByRule_Result> KpiCCBR = context.uspKpiClaimCountByRule(userid, team).ToList();
                return Json(KpiCCBR, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult IndexKpiClaimDollarsByRule(int? userid, bool formatted, bool team)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspKpiClaimDollarsByRule_Result> KpiCDBR = context.uspKpiClaimDollarsByRule(userid, formatted, team).ToList();
                return Json(KpiCDBR, JsonRequestBehavior.AllowGet);
            }
        }

        //STATUS
        public ActionResult IndexKpiClaimCountByStatusByUser(int? userid, bool team)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspKpiClaimCountByStatus_Result> KpiCCBS = context.uspKpiClaimCountByStatus(userid, team).ToList();
                return Json(KpiCCBS, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult IndexKpiClaimDollarsByStatus(int? userid, bool formatted, bool team)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspKpiClaimDollarsByStatus_Result> KpiCDBS = context.uspKpiClaimDollarsByStatus(userid, formatted, team).ToList();
                return Json(KpiCDBS, JsonRequestBehavior.AllowGet);
            }
        }

        //EXP DATE
        public ActionResult IndexKpiClaimCountByDueDateByUser(int? userid, bool team)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspKpiClaimCountByDueDate_Result> KpiCCBDD = context.uspKpiClaimCountByDueDate(userid, _threshold, team).ToList();
                return Json(KpiCCBDD, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult IndexKpiClaimDollarsByDueDate(int? userid, bool formatted, bool team)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspKpiClaimDollarsByDueDate_Result> KpiCDBDD = context.uspKpiClaimDollarsByDueDate(userid, _threshold, formatted, team).ToList();
                return Json(KpiCDBDD, JsonRequestBehavior.AllowGet);
            }
        }

        // END KPI SECTION

        public JsonResult DenialCodeList(int DenialTypeID)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                //var DenialCodeList = context.DenialCodes.Where(x => x.IsActive == true && x.IsViewableToUser == true).Select(x => new { x.DenialCode1, displayDescription = x.DenialCode1 + " - " + x.DenialDescription }).ToList().OrderBy(x => x.DenialCode1);
                var DenialCodeList = context.DenialCodes.Where(x => x.IsViewableToUser == true).Select(x => new { x.DenialCode1, displayDescription = x.DenialCode1 + " - " + x.DenialDescription }).ToList().OrderBy(x => x.DenialCode1);
                return Json(DenialCodeList, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult JustificationList()
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                //var JustificationList = context.Justifications.Where(x => x.IsActive == true && x.IsViewableToUser == true).Select(x => new { x.JustificationID, x.JustificationCode, displayDescription = x.JustificationCode + " - " + x.JustificationDescription }).ToList().OrderBy(x => x.JustificationCode);
                var JustificationList = context.Justifications.Where(x => x.IsViewableToUser == true).Select(x => new { x.JustificationID, x.JustificationCode, displayDescription = x.JustificationCode + " - " + x.JustificationDescription }).ToList().OrderBy(x => x.JustificationCode);
                return Json(JustificationList, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult Index()
        {
            var chkTimeOut = Session.Timeout;
            Session["ProviderUpdateMsg"] = string.Empty;
            Session["FirstTimeProviderUpload"] = "true";
            Session["MissingUserDetailIDs"] = " ";

            if (Session["AUTH"] != null)
            {
                if (Session["AUTH"].ToString() == "True")
                {
                    //ViewBag.UserID = _userid;
                    //ViewBag.ExpDateThresholdDays = _threshold;
                    //Session["UserID"] = _userid;
                    Session["ExpDateThresholdDays"] = _threshold;
                    return View();
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }

        //public ActionResult ClaimReview()
        //{
        //    return View();
        //}

        public ContentResult Content()
        {
            return Content("<h3>Here's a custom content header</h3>", "text/html");
        }
        public JsonResult GetTabelasList(int id)
        {
            // int teste = id;
            int __userid = Convert.ToInt32(Session["USER"]);
            //ImportDMLService _importDML = new ImportDMLService();
            //_importDML.ExecutarProcedure();
            try
            {
                string nomregra_ = Session["NomeRegraTeste"].ToString();
            }
            catch (Exception ex)
            {
                string erro = ex.ToString();
            }

            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetTabelas(Session["NomeRegraTeste"].ToString()).ToList();

            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        [HttpPost] // O método deve aceitar POST para $.post funcionar
        public JsonResult GetListaDeItens(string NomeRegra)
        {
            string teste = NomeRegra;
            
            int __userid = Convert.ToInt32(Session["USER"]);
            
            CTV_AmilEntities context = new CTV_AmilEntities();

            var Listaitens = new List<object>();
            List<uspGetTabelas_Result> jsonData = context.uspGetTabelas(NomeRegra).ToList();
            foreach (uspGetTabelas_Result item in jsonData)
            {
               Listaitens.Add(new { Value = item.ClaimRuleObjectId, Text = item.AliasTabela, CorFundo=item.CorFundoAliasHex, CorTexto=item.CorTextoAliasHex });
            }

            return Json(Listaitens, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public string PreencheSession(string NomeRegra)
        {
            Session["NomeRegraTeste"] = NomeRegra;
            string teste = Session["NomeRegraTeste"].ToString();
            return "";
        }

        [HttpGet]
        //public string DownloadArquivoModelo(string ValorSelecionado,string NomeRegra,string NomArqOficial)
        //public ActionResult DownloadArquivoModelo(string ValorSelecionado, string NomeRegra, string NomArqOficial)
        public ActionResult DownloadArquivoModelo(string ValorSelecionado, string NomeRegra, string NomArqOficial)

        {
            if (String.IsNullOrEmpty(ValorSelecionado))
                return null;

            var importDMLService = new ImportDMLService();
            string connectionString = ConfigurationManager.ConnectionStrings["CTV_ConnectionString"].ConnectionString;
            string[] colunas = importDMLService.ObterColunasModeloDML(connectionString, ValorSelecionado);

            if (colunas == null || colunas.Length == 0)
                return null;

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(importDMLService.FormatarNomeAbaExcel(NomeRegra));
                for (int i = 0; i < colunas.Length; i++)
                {
                    if (!string.IsNullOrEmpty(colunas[i]))
                    {
                        worksheet.Cell(1, i + 1).Value = colunas[i];
                        worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                    }
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        NomArqOficial);
                }
            }
        }
        public bool ColunaExiste(DataTable tabela, string nomeDaColuna)
        {
            // Retorna true se a coluna existir, false caso contrário.
            return tabela.Columns.Contains(nomeDaColuna);
        }

        //Exportação arquivos Importados
        [HttpGet]
        public ActionResult ExportacaoArqImportadoAutomacao( string ValorSelecionado, string nomedoarquivo,string NomeRegra)
        {
            if (String.IsNullOrEmpty(ValorSelecionado))
                return null;

            var importDMLService = new ImportDMLService();
            string connectionString = ConfigurationManager.ConnectionStrings["CTV_ConnectionString"].ConnectionString;
            DataTable dados = importDMLService.ObterDadosArquivoImportadoParaExportacao(connectionString, ValorSelecionado, NomeRegra);

            if (ImportDMLService.ValidCampoNomeProcedureView)
            {
                return Json(new { message = ImportDMLService.ValidCampoProcedureViewErro, codigo = 1, msgStatus = " 1 Erro encontrado" }, JsonRequestBehavior.AllowGet);
            }

            using (var workbook = new XLWorkbook())
            {
                if (dados != null && dados.Columns.Count > 0)
                {
                    var worksheet = workbook.Worksheets.Add(dados, importDMLService.FormatarNomeAbaExcel(NomeRegra));
                    worksheet.Row(1).Style.Font.Bold = true;
                }
                else
                {
                    workbook.Worksheets.Add(importDMLService.FormatarNomeAbaExcel(NomeRegra));
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        nomedoarquivo);
                }
            }
        }
            //,object ConteudoExcel
            [HttpPost]
        public ActionResult ValidarEstrutura(HttpPostedFileBase seletorDeArquivo, string ValorRuleIdParam, string NomeRegra, string path)
        {
            DataTable ListRetorno = new DataTable();
            string message = "";
            int total = 0;
            int SelecionaEstruturaOUExecuteDML = 1;
            if (seletorDeArquivo != null)
            {
                string valor = seletorDeArquivo.FileName;
                var fileName = Path.GetFileName(seletorDeArquivo.FileName);
                string CTV_ConnectionString = ConfigurationManager.ConnectionStrings["CTV_ConnectionString"].ConnectionString;
         
                string MontarListaErros = "";
                ImportDMLService _import = new ImportDMLService();
                string ValorRuleId = _import.RetornaClaimRuleIDV2(ValorRuleIdParam, CTV_ConnectionString);

                if (seletorDeArquivo != null && seletorDeArquivo.ContentLength > 0)
                {
                    // Usar o InputStream diretamente
                    using (var package = new Workbook(seletorDeArquivo.InputStream))
                    {
                        // Acessar a primeira planilha (índice 0 ou 1, dependendo da versão/convenção)
                        Worksheet worksheet = package.Worksheets[0];
                        // Se preferir por nome: ExcelWorksheet worksheet = package.Workbook.Worksheets["NomeDaPlanilha"];
                        worksheet.Replace(",", ".");
                                                
                        // Crie um novo objeto Style.
                        Aspose.Cells.Style style = package.CreateStyle();

                        // Defina a propriedade IsBold da fonte como true.
                        style.Font.IsBold = true;

                        // Acesse a propriedade Font e defina IsBold como true
                        // Crie um objeto StyleFlag para garantir que apenas o formato da fonte seja atualizado.
                        StyleFlag flag = new StyleFlag();
                        flag.Font = true;

                        // Aplique o estilo a todas as células da planilha.
                        worksheet.Cells.ApplyStyle(style, flag);

                        int rowCount = worksheet.Cells.Rows.Count;
                        int colCount = worksheet.Cells.Rows.Count;

                        string UserDetailID = Session["USER"].ToString();

                        ImportDMLService _ImportDMLService = new ImportDMLService();
                        ListRetorno = _ImportDMLService.ExecuteImportacaoExcelDML(CTV_ConnectionString, worksheet, ValorRuleId, NomeRegra, ValorRuleIdParam, SelecionaEstruturaOUExecuteDML, UserDetailID,"");

                    }
                    string StatusRetorno = string.Empty;
                    if (ListRetorno != null)
                    {
                        if (ListRetorno.Rows.Count > 0)
                        {
                            if (ColunaExiste(ListRetorno, "ErroFormat"))
                            {
                                message = ListRetorno.Rows[0]["ErroFormat"].ToString() + "\r\n\r\n";
                                return Json(new { message = message, codigo = 2, msgStatus = " 1 Erro encontrado" }, JsonRequestBehavior.AllowGet);

                            }
                            else if (ColunaExiste(ListRetorno, "StatusRetornoErro"))
                            {
                                if (ListRetorno.Rows[0]["StatusRetornoErro"].ToString() == "ErroException")
                                {
                                    message = ListRetorno.Rows[0]["DescErro"].ToString() + "\r\n\r\n";
                                    return Json(new { message = message, codigo = 2, msgStatus = " 1 Erro encontrado" }, JsonRequestBehavior.AllowGet);
                                }
                            }
                        else
                            {

                                StatusRetorno = ListRetorno.Rows[0]["StatusRetorno"].ToString();
                            }
                        }
                        else
                        {
                            message = "Arquivo não encontrado para validar estrutura ou não corresponde a tabela da cor correta.Por favor selecione um arquivo!!\r\n\r\n";
                            return Json(new { message = message, codigo = 2, msgStatus = " 1 Erro encontrado" }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        message = "Arquivo não encontrado para validar estrutura ou não corresponde a tabela da cor correta.Por favor selecione um arquivo!!\r\n\r\n";
                        return Json(new { message = message, codigo = 2, msgStatus = " 1 Erro encontrado" }, JsonRequestBehavior.AllowGet);
                    }

                    if (StatusRetorno.Contains("Sucesso"))
                    {
                        string ProcessLogId = ListRetorno.Rows[0]["ProcessLogId"].ToString();
                        message = "A Validação da Estrutura foi realizada com sucesso!\r\n\r\n" +
                                  "0 registros duplicados detectados.\r\n" + "0 erros de processamento.";
                        return Json(new { message = message, codigo = 1, msgStatus = " Validação concluída com sucesso ",ProcessLogId= ProcessLogId }, JsonRequestBehavior.AllowGet);
                    }
                }
                //Ler JSON
                string json = ListRetorno.Rows[0]["MensagemErro"].ToString();
                try
                {
                    JToken token = JToken.Parse(json);

                    JArray array = JArray.Parse(json);

                    foreach (JObject item in array)
                    {
                        string descErro = (string)item["ErrorDetail"];
                        string NomeColuna = (string)item["TargetColumn"];
                        string RowLine = (string)item["RowLine"];
                        string ErroCode = (string)item["ErrorCode"];
                        total++;
                        MontarListaErros += " Erro " + total + ":Código Erro:" + ErroCode + ": Contém erro do Excel na " + RowLine + ", " + descErro + " Coluna:" + NomeColuna + "!!\r\n";
                        if (total == 1000)
                        {
                            break;
                        }
                    }

                    string teste = MontarListaErros;
                    message = "Erro detectado ao Validar a Estrutura!\r\n\r\n";
                    return Json(new { message = message, codigo = 2, msgStatus = "   " + total + " Erros encontrados.\r\n\r\n", msgStatusDetalhes = MontarListaErros }, JsonRequestBehavior.AllowGet);
                }
                catch(Exception erro)
                {
                    message = "Arquivo com erro.Por favor selecione um arquivo!!\r\n\r\n";
                    return Json(new { message = message, codigo = 2, msgStatus = " 1 Erro encontrado" }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                message = "Arquivo não encontrado para validar estrutura ou não corresponde a tabela da cor correta.Por favor selecione um arquivo!!\r\n\r\n";
                return Json(new { message = message, codigo = 2, msgStatus = " 1 Erro encontrado" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult UpLoadFile(HttpPostedFileBase seletorDeArquivo,
            string ValorRuleIdParam, string NomeRegra, string path, string ProcesslogidExec)
        {

            string InvestigaBug = string.Empty;

            DataTable ListRetorno = new DataTable();

            int SelecionaEstruturaOUExecuteDML = 2;

            string message = "";
            //  //26/02/2026
            if (seletorDeArquivo != null)
            {

                string StatusRetorno = "";
                //string valor = seletorDeArquivo.FileName;
                //var fileName = Path.GetFileName(seletorDeArquivo.FileName);
                string CTV_ConnectionString = ConfigurationManager.ConnectionStrings["CTV_ConnectionString"].ConnectionString;


                ImportDMLService _import = new ImportDMLService();
                string ValorRuleId = _import.RetornaClaimRuleIDV2(ValorRuleIdParam, CTV_ConnectionString);


                string UserDetailID = Session["USER"].ToString();

                ImportDMLService _ImportDMLService = new ImportDMLService();

                ListRetorno = _ImportDMLService.ExecuteImportacaoExcelDML(CTV_ConnectionString, null, ValorRuleId, NomeRegra, ValorRuleIdParam,
                    SelecionaEstruturaOUExecuteDML, UserDetailID, ProcesslogidExec);

                if (ListRetorno != null)
                {
                    InvestigaBug = "Log 1. Passou!";
                    if (ListRetorno.Rows.Count > 0)
                    {

                        InvestigaBug = "Log 2. Passou!";
                        //DML_APPLIED
                        bool colunaExiste = ListRetorno.Columns.Contains("StatusRetorno");

                        if (colunaExiste)
                        {
                            InvestigaBug = "Log 3. Passou!";
                            StatusRetorno = ListRetorno.Rows[0]["StatusRetorno"].ToString();
                        }
                        else
                        {
                            InvestigaBug = "Log 4. Passou!";
                            bool colunaExisteSt = ListRetorno.Columns.Contains("Status");

                            //StatusRetornoErro
                            if (colunaExisteSt)
                            {
                                InvestigaBug = "Log 5. Passou!";
                                StatusRetorno = ListRetorno.Rows[0]["Status"].ToString();
                            }
                            else
                            {
                                bool colunaExisteStErro = ListRetorno.Columns.Contains("StatusRetornoErro");
                                if (colunaExisteStErro)
                                {
                                    InvestigaBug = "Log 6. Passou!";
                                    StatusRetorno = "StatusErro: "+ListRetorno.Rows[0]["StatusRetornoErro"].ToString()+"DescricaoErro:"+ ListRetorno.Rows[0]["DescErro"].ToString();
                                }

                            }

                        }

                    }
                    else
                    {
                        message = "#Erro - 439 ao realizar a Importação da DML!";
                        return Json(new { message = message, codigo = 2 }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    message = "#Erro - 445 ao realizar a Importação da DML!";
                    return Json(new { message = message, codigo = 2 }, JsonRequestBehavior.AllowGet);
                }
                //}

                if (StatusRetorno.Contains("Sucesso") ||
                    StatusRetorno.Contains("DML_APPLIED") ||
                    StatusRetorno.Contains("DML_SemAlteracao") || StatusRetorno.Contains("DML_Sucesso"))
                {
                    InvestigaBug = "Log 5. Passou.Tem que entrar neste bloco!";
                    string QtdInserido = ListRetorno.Rows[0]["QtdeInserido"].ToString();
                    string QtdAlterado = ListRetorno.Rows[0]["QtdeAlterado"].ToString();
                    string QtdeExcluido = ListRetorno.Rows[0]["QtdeExcluido"].ToString();

                    message = "Importação realizada com sucesso!\r\n";

                    string MontarLista = "&ensp;&ensp;" + QtdInserido + " registros inseridos com sucesso.!!\r\n" +
                                         "&ensp;&ensp;" + QtdAlterado + " registros atualizados com sucesso.!!\r\n" +
                                         "&ensp;&ensp;" + QtdeExcluido + " registros excluídos com sucesso.!!\r\n";

                    return Json(new { message = message, codigo = 1, msgStatusDetalhes = MontarLista }, JsonRequestBehavior.AllowGet);
                }

                // }

                message = "Erro ao realizar a Importação da DML! Detalhes investigação análise Log da Tela: " + InvestigaBug + " Valor linha:" + ListRetorno.Rows.Count + " / LogErroService: "+ StatusRetorno + " /  Process Log:" + ProcesslogidExec;
                return Json(new { message = message, codigo = 2 }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                message = "Arquivo não encontrado para validar estrutura.Por favor selecione um arquivo!!\r\n\r\n";
                return Json(new { message = message, codigo = 2, msgStatus = " 1 Erro encontrado" }, JsonRequestBehavior.AllowGet);
            }
        }
  
        public ActionResult DoLogin(string userid, string password)
        {
            ViewData["loginError"] = "";
            if (ModelState.IsValid)
            {
                using (PrincipalContext pc = new PrincipalContext(ContextType.Domain, System.Web.Configuration.WebConfigurationManager.AppSettings["Domain"].ToString()))
                {
                    bool isValid = false;

                    try
                    {
                        isValid = pc.ValidateCredentials(userid, password);
                    }
                    catch (Exception ex)
                    {
                        Session["loginError"] = "Erro ao validar credenciais no domínio: " + ex.Message;
                        return RedirectToAction("Login", "Home");
                    }

                    if (isValid)
                    {
                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                        {
                            
                            var user = context.UserDetails.Where(x => x.LoginName == userid).FirstOrDefault();
                            if (user != null)
                            {
                                _userid = Convert.ToInt16(user.UserDetailID);

                                if (user.IsActive == true)
                                {
                                    Session["AUTH"] = "True";
                                    Session["USER"] = user.UserDetailID.ToString();
                                    //ViewData["AUTH"] = "True";
                                    //ViewData["USER"] = user.UserDetailID.ToString();
                                    Session["USERNAME"] = user.LoginName;
                                    Session["CULTURE"] = _culture;
                                    addActivityEvent(user.UserDetailID, "LOGIN", "");
                                    return RedirectToAction("Index", "Home");
                                }
                                else
                                {
                                    return DenyAccess();
                                }
                            }
                            else
                            {
                                return DenyAccess();
                            }
                        }
                    }
                    else
                    {
                        Session["loginError"] = Resources.Context.InvalidLogin;
                        return RedirectToAction("Login", "Home");
                    }
                }
            }

            return DenyAccess();
        }

        private ActionResult DenyAccess()
        {
            if (Session["AUTH"] != null)
            {
                Session.Remove("AUTH");
            }
            Session["loginError"] = Resources.Context.InvalidAccount;
            return RedirectToAction("Login", "Home");
        }

        public ActionResult Login()
        {
            Session["ProviderUpdateMsg"] = string.Empty;
            Session["FirstTimeProviderUpload"] = "true";
            Session["MissingUserDetailIDs"] = " ";

            return View();
        }

        public ActionResult Logout()
        {
            addActivityEvent(Convert.ToInt32(Session["USER"]), "LOGOUT", "");
            
            Session.Abandon();
            return RedirectToAction("Login");
        }


        public ActionResult GetUserInventory([DataSourceRequest]DataSourceRequest request)
        {
            int __userid = Convert.ToInt32(Session["USER"]);

            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var userInventory = context.uspGetUserHeaderInventory(__userid, _threshold, _culture).ToList();
                DataSourceResult result = userInventory.ToDataSourceResult(request);
                return Json(result);
            }
        }

        public ActionResult GetUserHistory([DataSourceRequest]DataSourceRequest request)
        {
            int __userid = Convert.ToInt32(Session["USER"]);

            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var userHistory = context.uspGetUserHistory(__userid, _culture).ToList();
                DataSourceResult result = userHistory.ToDataSourceResult(request);
                return Json(result);
            }
        }


        public ActionResult GetClaimLinesPreview([DataSourceRequest] DataSourceRequest request, string Culture,
                                                 string ClaimArray, string Decision, int? QtdAprovado,
                                                 double? Val_Aprovado, bool? DistributeEvenly, int? JustificationID,
                                                 string Observation, int? TechnicalDenialCode, string Result)
        {
            int userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var preview = context.uspPreviewClaimLines(userid, Culture, ClaimArray, Decision, QtdAprovado, (decimal?)Val_Aprovado, DistributeEvenly,
            JustificationID, Observation, TechnicalDenialCode, Result).ToList();
                DataSourceResult result = preview.ToDataSourceResult(request);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult CompleteClaimLines(ClaimLines data)
        {
            int userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var Response = context.uspCompleteClaimLines(userid, data.Culture, data.ClaimArray, data.Decision, data.ClaimHeaderID, data.QtdAprovado, (decimal?)data.ValAprovado, data.DistributeEvenly,
            data.JustificationID, data.Observation, data.TechnicalDenialCode, data.Result).FirstOrDefault();
                return Json(Response, JsonRequestBehavior.AllowGet);
            }
        }

        public class ClaimLines
        {
            public string Culture { get; set; }
            public string ClaimArray { get; set; }
            public string Decision { get; set; }
            public long ClaimHeaderID { get; set; }
            public int QtdAprovado { get; set; }
            public decimal ValAprovado { get; set; }
            public bool DistributeEvenly { get; set; }
            public int? JustificationID { get; set; }
            public string Observation { get; set; }
            public int? TechnicalDenialCode { get; set; }
            public string Result { get; set; }
            public int? ClaimDetailID { get; set; }
        }

        [HttpPost]
        public ActionResult ApproveAllRemaining(ClaimLines data)
        {
            int userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var Response = context.uspApproveAllRemainingLines(userid, data.ClaimDetailID).FirstOrDefault();
                return Json(Response, JsonRequestBehavior.AllowGet);
            }
        }


        //[HttpPost]
        public ActionResult GetAssociatedProcedures([DataSourceRequest]DataSourceRequest request, int? claimDetailID)
        {
            if (claimDetailID > 0)
            {
                int __userid = Convert.ToInt32(Session["USER"]);

                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    var associatedProcedures = context.uspGetAssociatedProcedures(__userid, claimDetailID, _culture, _showCompleted).ToList();
                    DataSourceResult result = associatedProcedures.ToDataSourceResult(request);
                    return Json(result);
                }
            }
            else
            {
                return null;
            }
        }

        [HttpPost]
        public ActionResult GetBatchInventory([DataSourceRequest] DataSourceRequest request, long batch, int providerid, string duedate, string referralmonth, string situacaocontacode)
        { 
            DateTime reformatedDueDate = DateTime.MinValue;
            string sDueDate = string.Empty;
            bool isDate = false;
            DateTime reformatedReferralMonth = DateTime.MinValue;
            string sReformatedReferralMonth = string.Empty;
             

            try
            {
                isDate = DateTime.TryParse(duedate, out reformatedDueDate);
            }
            catch
            {
                reformatedDueDate = DateTime.MinValue;
            }

            sDueDate = reformatedDueDate.ToString("yyy-MM-dd").ToString();


            try
            {
                isDate = DateTime.TryParse(referralmonth, out reformatedReferralMonth);
            }
            catch
            {
                reformatedReferralMonth = DateTime.MinValue;
            }

            sReformatedReferralMonth = reformatedReferralMonth.ToString("yyy-MM-dd").ToString();




            int __userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var batchInventory = context.uspGetUserBatchHeaderInventory(__userid, _threshold, _culture, batch, providerid, sDueDate, sReformatedReferralMonth, situacaocontacode).ToList();
                return Json(batchInventory, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult GetNextClaim(GNC data)
        {
            //@CallingUser VARCHAR (20), @LastClaimDetailID BIGINT=NULL, @ClaimHeaderID BIGINT=NULL
            //var errors = ModelState.Values.SelectMany(v => v.Errors);
            string gncResponse = "";
            //if (ModelState.IsValid)
            //{
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                gncResponse = context.uspGetNextBestClaimDetail(data.CallingUser, data.LastClaimDetailID, data.ClaimHeaderID).FirstOrDefault();
                //gncResponse = (gncResponse.Contains("Success")) ? "OK" : gncResponse;
            }
            //}
            return Json(gncResponse, JsonRequestBehavior.AllowGet);
        }

        public class GNC
        {
            public string CallingUser { get; set; }
            public Int64 LastClaimDetailID { get; set; }
            public Int64 ClaimHeaderID { get; set; }
           
        }

        [HttpPost]
        public ActionResult UpdateClaim(Claim data)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            string updateResponse = "";
            //TODO: Uncomment IsValid check once the update proc accepts nulls for qty & amt approved
            //if (ModelState.IsValid)
            //{
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                updateResponse = context.uspUpdateClaimDetail(data.CallingUser, data.ClaimDetailID, data.AssignedTo, data.ApprovedAmount, data.QuantityApproved, data.Decision, data.Comments, data.LineStatus, data.SystemDenial, data.TechnicalDenial, data.JustificationID, data.Mode).FirstOrDefault();
                //DataSourceResult result = updateResponse.ToDataSourceResult(request);
                updateResponse = (updateResponse.Contains("Success")) ? "OK" : updateResponse;
            }
            //}
            return Json(updateResponse, JsonRequestBehavior.AllowGet);
        }

        public class Claim
        {
            public string CallingUser { get; set; }
            public string ClaimDetailID { get; set; }
            public int AssignedTo { get; set; }
            public decimal ApprovedAmount { get; set; }
            public decimal QuantityApproved { get; set; }
            public string Decision { get; set; }
            public string Comments { get; set; }
            public int LineStatus { get; set; }
            public int? SystemDenial { get; set; }
            public int? TechnicalDenial { get; set; }
            public int? JustificationID { get; set; }
            public string Mode { get; set; }
        }

        [HttpPost]
        public ActionResult UpdateAllProcedures(AssociatedProcedures data)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            string updateResponse = "";
            //TODO: Uncomment IsValid check once the update proc accepts nulls for qty & amt approved
            //if (ModelState.IsValid)
            //{
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                updateResponse = context.uspCompleteAllAssociatedClaimDetails(data.UserID,
                    data.Culture, data.ClaimDetailID, data.ClaimHeaderID, data.ApprovedAmount,
                    data.QuantityApproved, data.Decision, data.Comments, data.SystemDenial,
                    data.TechnicalDenial, data.JustificationID, data.mode).FirstOrDefault();

                //updateResponse = (updateResponse.Contains("Success")) ? "OK" : updateResponse;
            }
            //}
            return Json(updateResponse, JsonRequestBehavior.AllowGet);
        }
        public class AssociatedProcedures
        {
            public int UserID { get; set; }
            public string Culture { get; set; }
            public string ClaimDetailID { get; set; }
            public string ClaimHeaderID { get; set; }
            public decimal ApprovedAmount { get; set; }
            public decimal QuantityApproved { get; set; }
            public string Decision { get; set; }
            public string Comments { get; set; }
            public int? SystemDenial { get; set; }
            public int? TechnicalDenial { get; set; }
            public int? JustificationID { get; set; }
            public string mode { get; set; }
        }

        public ActionResult SessionExpired()
        {
            addActivityEvent(Convert.ToInt32(Session["USER"]), "SESSION-TIMEOUT", "");
            Session.Abandon();
            return View();
        }

        public static string GetServer()
        {
            try
            {
                return System.Environment.MachineName;
            }
            catch
            {
                return string.Empty;
            }
        }

        [HttpPost]
        //public ActionResult GetDetailInventory([DataSourceRequest]DataSourceRequest request,  string sProviderID, string sMemberID,string sMonthYearRef,string sRuleID,string sDateOfService)
        public ActionResult GetDetailInventory([DataSourceRequest]DataSourceRequest request,  string rule,string claimHeaderID)
        
        {
            bool isInteger = false;
            Int64 iClaimHeaderID = 0;

            try
            {
                isInteger = Int64.TryParse(claimHeaderID, out iClaimHeaderID);
                if (isInteger)
                {
                    iClaimHeaderID = Convert.ToInt64(claimHeaderID);
                }
                else {
                    iClaimHeaderID = 0;
                }
            }
            catch
            {
                iClaimHeaderID = 0;
            }

            Int64 ruleID = 0;

            try
            {
                isInteger = Int64.TryParse(rule, out ruleID);
            }
            catch
            {
                ruleID = 0;
            }

            int __userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var batchInventory =   context.uspGetUserClaimDetailForGrid(__userid, _threshold, _culture,  ruleID, iClaimHeaderID ).ToList();
                return Json(batchInventory, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult frmAnalystProfileUI()
        {
            int __userid = Convert.ToInt32(Session["USER"]);
            Session.Remove("ProfileUserDetailID");

            if (__userid > 0)
            {
                ViewBag.ShouldClose = false;
                return View(new frmAnalystProfile
                {
                    //SelectCompanyList = companyListString,
                    //SelectGroupList = groupListString,
                    //SuccessMsg = successMsg
                });
            }
            else
            {
                ViewBag.ShouldClose = false;
                return View(new frmAnalystProfile
                {
                    //Prof_RevisorID = RevisorID,
                    //Prof_GerenteID = GerenteID,
                    //Prof_PrimeiroNome = PrimeiroNome,
                    //Prof_UltimoNome = UltimoNome
                });
            } // else
        }

        [HttpPost]
        public ActionResult frmAnalystProfileUI(frmAnalystProfile model)
        {
            if (Session["AUTH"] != null)
            {
                if (Session["AUTH"].ToString() == "True")
                {
                    if (Convert.ToInt32(Session["UserRole"]) >= 14)
                    {
                        if (ModelState.IsValid)
                        {

                        }
                        ViewBag.ShouldClose = false;
                        return View();
                    }
                    else
                    {
                        return RedirectToAction("Login", "Home");
                    }
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public ActionResult frmAnalystProfileDetailUI(frmAnalystProfileDetail model)
        {
            string UpdateProfileResponse = "0";
            string returnValue = string.Empty;
            string sUserDetailID = string.Empty;
            //bool isNumeric = false;
            int iUserDetailID = 0;
            bool errorFound = false;
            bool bSelectProfileStatusID = true;
            int __userid = Convert.ToInt32(Session["USER"]);

            if (model.IsActiveInactive)
            {
                if (model.SelectProfileStatusID == 1)
                {
                    bSelectProfileStatusID = true;
                }
                else
                {
                    bSelectProfileStatusID = false;
                }
            }
            else
            {
                bSelectProfileStatusID = true;
            }

            if (model.IsNurse)
            {
                model.SelectReviewerRoleID = 1;
            }
            else if (model.IsDoctor)
            {
                model.SelectReviewerRoleID = 2;
            }

            if (!model.IsDoctor && !model.IsNurse)
            {
                errorFound = true;
                UpdateProfileResponse = "Deve selecionar enfermeiro ou médico.";
            }

            if ((model.Prof_UserDetailID > 0) &&  (ModelState.IsValid) && errorFound == false)
            {
                ViewBag.ShouldClose = true;
                try
                {
                    if (!model.IsDoctor && !model.IsNurse)
                    {
                        model.IsNurse = true;
                    }

                    if (model.Prof_UserDetailID > 0)
                    {  //  update existing profile

                        if (model.IsDoctor)
                        {
                            try
                            {
                                model.SelectNurseTitleID = 0;
                            }
                            catch
                            {
                                model.SelectNurseTitleID = 0;
                            }

                        }


                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                        {
                            UpdateProfileResponse = context.uspUpdateUserDetail(__userid, model.Prof_UserDetailID, model.Prof_FirstName, model.Prof_LastName, model.Prof_LoginName, bSelectProfileStatusID,  model.SelectManagerID, model.SelectReviewerTypeID,model.SelectReviewerRoleID, model.SelectNurseTitleID).FirstOrDefault();
                            Regex regex = new Regex(@"^Falha");
                            Match match = regex.Match(UpdateProfileResponse);

                            if (match.Success)
                            {
                                errorFound = true;
                            }
                        }
                        if (errorFound == false)
                        {
                            if (!(model.IsSupervisor || model.IsProviderAssigner || model.IsCoordinator))
                            {  // is just a reviewer 
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    returnValue = (context.uspUpdateSystemFunctionForAccessRole(model.Prof_UserDetailID, 2).FirstOrDefault());
                                }
                            }

                            if (model.IsSupervisor)
                            {
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    returnValue = context.uspUpdateSystemFunctionForAccessRole(model.Prof_UserDetailID, 14).FirstOrDefault();
                                }
                            }
                            else if (model.IsProviderAssigner)
                            {
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    returnValue = context.uspUpdateSystemFunctionForAccessRole(model.Prof_UserDetailID, 15).FirstOrDefault();
                                }
                            }
                            else if (model.IsCoordinator)
                            {
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    returnValue = context.uspUpdateSystemFunctionForAccessRole(model.Prof_UserDetailID, 16).FirstOrDefault();
                                }
                            }
                        }
                    }
                    else
                    {
                        //UpdateProfileResponse = "ERRO - Usuário não encontrado. (ERROR - User not found.)";
                        errorFound = true;
                    }
                } // try
                catch (Exception ex)
                {
                    UpdateProfileResponse = "ERRO - " + ex.Message + " Inner ex: " + ex.InnerException;
                }
                // return Json(new { success = true, message = BulkUpdateResponse }, JsonRequestBehavior.AllowGet);
            } //if
            else
            {
                if (ModelState.IsValid && errorFound == false)
                {
                    try
                    {
                        if (!model.IsDoctor && !model.IsNurse)
                        {
                            model.IsNurse = true;
                        }

                        if (model.IsDoctor)
                        {
                            try
                            {
                                model.SelectNurseTitleID = 0;
                            }
                            catch
                            {
                                model.SelectNurseTitleID = 0;
                            }
                        }

                        // insert new profile
                        ViewBag.ShouldClose = false;

                        try
                        {
                            using (CTV_AmilEntities context = new CTV_AmilEntities())
                            {
                                UpdateProfileResponse = context.uspInsertUserDetail(__userid, model.Prof_FirstName, model.Prof_LastName, model.Prof_LoginName, bSelectProfileStatusID, model.SelectManagerID, model.SelectReviewerTypeID, model.SelectReviewerRoleID, model.SelectNurseTitleID).FirstOrDefault();
                                //Regex regex = new Regex(@"\d+");  -- /^ ABC /
                                Regex regex = new Regex(@"^Falha");
                                Match match = regex.Match(UpdateProfileResponse);

                                if (match.Success)
                                {
                                    errorFound = true;

                                }

                            }//
                        }
                        catch (Exception ex)
                        {
                            UpdateProfileResponse = "ERRO  failed to insert user - " + ex.Message + " Inner ex: " + ex.InnerException;
                            errorFound = true;

                        }

                        //if (errorFound == true)
                        //{
                        //    using (CTV_AmilEntities context = new CTV_AmilEntities())
                        //    {
                        //        //iUserDetailID =  context.uspGetUserDetailIDByLoginName(__userid, model.Prof_LoginName).FirstOrDefault();

                        //        System.Nullable<int> iReturnValue = context.uspGetUserDetailIDByLoginName(__userid, model.Prof_LoginName).SingleOrDefault();

                        //        iUserDetailID = Convert.ToInt32(iReturnValue);

                        //        if (iUserDetailID > 0)
                        //        {
                        //            // user already exists flag as a duplicate error
                        //            UpdateProfileResponse = "Login do Usuário é obrigatório.";

                        //        }

                        //    }
                        //}

                        if (errorFound == false)
                        {
                            //userid for loginName
                            using (CTV_AmilEntities context = new CTV_AmilEntities())
                            {
                                //iUserDetailID =  context.uspGetUserDetailIDByLoginName(__userid, model.Prof_LoginName).FirstOrDefault();

                                System.Nullable<int> iReturnValue = context.uspGetUserDetailIDByLoginName(__userid, model.Prof_LoginName).SingleOrDefault();

                                iUserDetailID = Convert.ToInt32(iReturnValue);

                            }



                            //if (model.IsNurse)
                            //    using (CTV_AmilEntities context = new CTV_AmilEntities())
                            //    {
                            //        model.SelectReviewerRoleID = 1;
                            //        returnValue = (context.uspUpdateSystemFunctionForDoctorNurseRole(iUserDetailID, 6).FirstOrDefault());
                            //    }
                            //else if (model.IsDoctor)
                            //{
                            //    model.SelectReviewerRoleID = 2;
                            //    using (CTV_AmilEntities context = new CTV_AmilEntities())
                            //    {
                            //        returnValue = context.uspUpdateSystemFunctionForDoctorNurseRole(iUserDetailID, 7).FirstOrDefault();
                            //    }
                            //}

                            if (!(model.IsSupervisor || model.IsProviderAssigner || model.IsCoordinator))
                            {  // is just a reviewer 
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    returnValue = (context.uspUpdateSystemFunctionForAccessRole(iUserDetailID, 2).FirstOrDefault());
                                }
                            }


                            if (model.IsSupervisor)
                            {
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    returnValue = context.uspUpdateSystemFunctionForAccessRole(iUserDetailID, 14).FirstOrDefault();
                                }
                            }
                            else if (model.IsProviderAssigner)
                            {
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    returnValue = context.uspUpdateSystemFunctionForAccessRole(iUserDetailID, 15).FirstOrDefault();
                                }
                            }
                            else if (model.IsCoordinator)
                            {
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    returnValue = context.uspUpdateSystemFunctionForAccessRole(iUserDetailID, 16).FirstOrDefault();
                                }
                            }

                        } // if errorFound

                    } // try
                    catch (Exception ex)
                    {
                        UpdateProfileResponse = "ERRO - " + ex.Message + " Inner ex: " + ex.InnerException;
                        errorFound = true;
                    }
                }
                else
                {
                    errorFound = true;
                }

            }//  if (ModelState.IsValid)

            if (errorFound)
            {
                if (UpdateProfileResponse == "0")
                {
                    UpdateProfileResponse = string.Empty;
                }

                ModelState.AddModelError("", UpdateProfileResponse);
                ViewBag.ShouldClose = false;
                return View(new frmAnalystProfileDetail
                {
                });
            }
            else              
            {
                ViewBag.ShouldClose = true;
                return View();
            }
         }

        public ActionResult frmAnalystProfileDetailUI(string UserDetailID)
        {
            int iUserDetailID = 0;
            string ManagerID = string.Empty;
            string ManagerName = string.Empty;
            string FirstName = string.Empty;
            string LastName = string.Empty;
            string LoginName = string.Empty;
            string DeptID = string.Empty;
            string RoleID = string.Empty;
            string TeamID = string.Empty;

            bool IsActive = false;
            string AddBy = string.Empty;
            string AddDate = string.Empty;
            string ChangeBy = string.Empty;
            string ChangeDate = string.Empty;
            //int SelectManagerID = 0;
            int iManagerID = 0;
            int iRoleID = 0;
            Int16 iTeamID = 0;
            int iDeptID = 0;
            string ReviewerTypeID = string.Empty;
            string ReviewerRoleID = string.Empty;
            Int16 iReviewerTypeID = 0;
            int iReviewerRoleID = 0;
            Int16 iProfileStatus = 1;
            bool bProfileStatus = false;

            DateTime CurrentDateTime = DateTime.Now;
            int __userid = Convert.ToInt32(Session["USER"]);
            bool isNumeric = false;

            bool IsNurse = false;
            bool IsDoctor = false;
            bool IsReviewer = true;
            bool IsSupervisor = false;
            bool IsProviderAssigner = false;
            bool IsCoordinator = false;
            int SelectNurseTitleID = 0;
            int iNurseTitleID = 0;
            string NurseTitleID = string.Empty;

            try
            {
                isNumeric = int.TryParse(UserDetailID, out iUserDetailID);

                if (isNumeric)
                {
                    iUserDetailID = Convert.ToInt16(UserDetailID);
                }
                else
                {
                    iUserDetailID = 0;
                }
            }
            catch
            {
                iUserDetailID = 0;
            }

            Session["ProfileUserDetailID"] = iUserDetailID.ToString();
            

            //if (string.IsNullOrEmpty(Environment.UserName))
            //{
            //    //TO DO: return error message...
            //    return View(new frmError
            //    {
            //        //ErrorMessage = "Usuário inválido, faça o login. (Invalid user, please log in.)"
            //    });
            //}
            //else
            //{

            if (iUserDetailID > 0)
            {

                int _userid = Convert.ToInt32(Session["USER"]);

                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    List<uspGetUserProfileDetail_Result> ProfileDetail = context.uspGetUserProfileDetail(iUserDetailID).ToList();

                    //UserDetailID = ProfileDetail[0].UserDetailID.ToString();
                    ManagerID = ProfileDetail[0].ManagerUserDetailID.ToString();
                    try
                    {
                        isNumeric = int.TryParse(ManagerID, out iManagerID);

                        if (isNumeric)
                        {
                            iManagerID = Convert.ToInt16(ManagerID);
                        }
                        else
                        {
                            iManagerID = 0;
                        }
                    }
                    catch
                    {
                        iManagerID = 0;
                    }

                    NurseTitleID = ProfileDetail[0].NurseTitleID.ToString();

                    try
                    {
                        isNumeric = int.TryParse(NurseTitleID, out iNurseTitleID);

                        if (isNumeric)
                        {
                            iNurseTitleID = Convert.ToInt16(NurseTitleID);
                        }
                        else
                        {
                            iNurseTitleID = 0;
                        }
                    }
                    catch
                    {
                        iNurseTitleID = 0;
                    }





                    ManagerName = ProfileDetail[0].ManagerName;
                    FirstName = ProfileDetail[0].FirstName;
                    LastName = ProfileDetail[0].LastName;
                    LoginName = ProfileDetail[0].LoginName;
                    //DeptID = ProfileDetail[0].DeptID.ToString();
                   // iDeptID = Convert.ToInt16(ProfileDetail[0].ReviewerRoleID);
                   

                    IsActive = Convert.ToBoolean(ProfileDetail[0].IsActive);
                    AddBy = ProfileDetail[0].AddBy.ToString();
                    AddDate = ProfileDetail[0].AddDate.ToString();
                    ChangeBy = ProfileDetail[0].ChangeBy.ToString();
                    ChangeDate = ProfileDetail[0].ChangeDate.ToString();

                    //isreviewer


                    ReviewerRoleID = ProfileDetail[0].ReviewerRoleID.ToString();
                    try
                    {
                        isNumeric = int.TryParse(ReviewerRoleID, out iReviewerRoleID);

                        if (isNumeric)
                        {
                            iReviewerRoleID = Convert.ToInt16(ReviewerRoleID);
                        }
                        else
                        {
                            iReviewerRoleID = 1;
                        }
                    }
                    catch
                    {
                        iReviewerRoleID = 1;
                    }


                    ReviewerTypeID = ProfileDetail[0].ReviewerTypeID.ToString();
                    try
                    {
                        isNumeric = Int16.TryParse(ReviewerTypeID, out iReviewerTypeID);

                        if (isNumeric)
                        {
                            iReviewerTypeID = Convert.ToInt16(ReviewerTypeID);
                        }
                        else
                        {
                            iReviewerTypeID = 0;
                        }
                    }
                    catch
                    {
                        iReviewerTypeID = 0;
                    }


                    bProfileStatus = Convert.ToBoolean(ProfileDetail[0].IsActive);
                    if (bProfileStatus)
                    { iProfileStatus = 1; }
                    else
                    { iProfileStatus = 2; }
                }

                bool returnValue = false;

                try   // isDoctor
                {
                    if (iReviewerRoleID == 2)
                    {
                        IsDoctor = true;
                    }
                    else
                    {
                        IsDoctor = false;
                    }
                } catch  
                {
                    IsDoctor = false;
                }

                try   // isNurse
                {
                    if (iReviewerRoleID == 1)
                    {
                        IsNurse = true;
                    }
                    else
                    {
                        IsNurse = false;
                    }
                }
                catch
                {
                    IsNurse = false;
                }

                try   // isReviewer
                {
                    using (CTV_AmilEntities context = new CTV_AmilEntities())
                    {
                        returnValue = Convert.ToBoolean(context.uspGetSystemFunctionIDForUser(iUserDetailID, 2).FirstOrDefault());
                    }

                    if (returnValue)
                    {
                        IsReviewer = true;
                    }
                    else
                    {
                        IsReviewer = false;
                    }
                }
                catch
                {
                    IsReviewer = false;
                }

                try   // isSupervisor
                {
                    using (CTV_AmilEntities context = new CTV_AmilEntities())
                    {
                        returnValue = Convert.ToBoolean(context.uspGetSystemFunctionIDForUser(iUserDetailID, 14).FirstOrDefault());
                    }

                    if (returnValue)
                    {
                        IsSupervisor = true;
                    }
                    else
                    {
                        IsSupervisor = false;
                    }
                }
                catch
                {
                    IsSupervisor = false;
                }

                try   // IsProviderAssigner
                {
                    using (CTV_AmilEntities context = new CTV_AmilEntities())
                    {
                        returnValue = Convert.ToBoolean(context.uspGetSystemFunctionIDForUser(iUserDetailID, 15).FirstOrDefault());
                    }

                    if (returnValue)
                    {
                        IsProviderAssigner = true;
                    }
                    else
                    {
                        IsProviderAssigner = false;
                    }
                }
                catch
                {
                    IsProviderAssigner = false;
                }

                try   // IsCoordinator
                {
                    using (CTV_AmilEntities context = new CTV_AmilEntities())
                    {
                        returnValue = Convert.ToBoolean(context.uspGetSystemFunctionIDForUser(iUserDetailID, 16).FirstOrDefault());
                    }

                    if (returnValue)
                    {
                        IsCoordinator = true;
                    }
                    else
                    {
                        IsCoordinator = false;
                    }
                }
                catch
                {
                    IsCoordinator = false;
                }
            }
            else
            {
                iDeptID = 0;
                iTeamID = 0;
                iRoleID = 0;

                iProfileStatus = 1;
                iManagerID = 0;
                iNurseTitleID = 0;
            }

            return View(new frmAnalystProfileDetail
            {
                Prof_callingUserID = __userid,
                Prof_UserDetailID = iUserDetailID,
                Prof_ManagerID = ManagerID,
                Prof_ManagerName = ManagerName,
                Prof_FirstName = FirstName,
                Prof_LastName = LastName,
                Prof_LoginName = LoginName,
                //SelectDeptID = iDeptID,
                //SelectTeamID = iTeamID,
                //SelectRoleID = iRoleID,
                Prof_AddBy = AddBy,
                Prof_AddDate = AddDate,
                Prof_ChangeBy = ChangeBy,
                Prof_ChangeDate = ChangeDate,
                SelectManagerID = iManagerID,
                SelectProfileStatusID = iProfileStatus,
                SelectReviewerTypeID = iReviewerTypeID,
                //SelectTeamID = iTeamID
                IsDoctor = IsDoctor,
                IsNurse = IsNurse,
                IsReviewer = IsReviewer,
                IsSupervisor = IsSupervisor,
                IsProviderAssigner = IsProviderAssigner,
                IsCoordinator = IsCoordinator,
                SelectNurseTitleID = iNurseTitleID,
                Prof_NurseTitleID = NurseTitleID,
                IsActiveInactive = false 
            });
        }

        public ActionResult GetUserProfile_Result_Read([DataSourceRequest]DataSourceRequest request)
        {
            DataSourceResult result;
            //int __userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                //var Get_UserProfile_Details = context.uspGetUserProfile(__userid).ToList();
                var Get_UserProfile_Details = context.uspGetUserProfile().ToList();
                result = Get_UserProfile_Details.ToDataSourceResult(request);
                return Json(result);
            }
        }

        public JsonResult ProfileStatusList()
        {
            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetProfileStatusList().ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ManagerList()
        {
            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetManagers().ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetUserProviders_Read([DataSourceRequest]DataSourceRequest request)
        {
            string sUserDetailID = Session["ProfileUserDetailID"].ToString();
            int iUserDetailID = 0;
            try
            {
                bool isNumeric = int.TryParse(sUserDetailID, out iUserDetailID);

                if (isNumeric)
                {
                    iUserDetailID = Convert.ToInt16(sUserDetailID);
                }
                else
                {
                    iUserDetailID = 0;
                }
            }
            catch
            {
                iUserDetailID = 0;
            }

            DataSourceResult result;
            int __userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var Get_UserProvider_Details = context.uspGetUserProviders(iUserDetailID,_culture).ToList();
                result = Get_UserProvider_Details.ToDataSourceResult(request);
                return Json(result);
            }
        }
        public JsonResult ReviewerRoleList()
        {
            int __userid = Convert.ToInt32(Session["USER"]);
            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetReviewerRoles().ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }
        
        public JsonResult ReviewTypeIDList()
        {
            int __userid = Convert.ToInt32(Session["USER"]);
            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetReviewTypes().ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public JsonResult TeamList()
        {
            int __userid = Convert.ToInt32(Session["USER"]);
            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetTeams().ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult frmProviderAssignmentsUI()
        {
            int __userid = Convert.ToInt32(Session["USER"]);
            Session.Remove("ProviderID");

            if (__userid > 0)
            {
                ViewBag.ShouldClose = false;
                string txtSearchProvider = string.Empty;
                txtSearchProvider = Convert.ToString(Session["SearchProviderIDObj"]);
                return View(new frmProviderAssignments
                {

                    //txtSearchProvider = txtSearchProvider
                    //SelectCompanyList = companyListString,
                    //SelectGroupList = groupListString,
                    //SuccessMsg = successMsg

                });

            }
            else
            {
                ViewBag.ShouldClose = false;
                return View(new frmProviderAssignments

                {
                    //Prof_RevisorID = RevisorID,
                    //Prof_GerenteID = GerenteID,
                    //Prof_PrimeiroNome = PrimeiroNome,
                    //Prof_UltimoNome = UltimoNome

                });

            } // else
        }

        [HttpPost]
        public ActionResult frmProviderAssignmentsUI(frmProviderAssignments model)
        {
            Session["SearchProviderIDObj"] = model.hdntxtSearchProvider;

           string  txtSearchProvider = Convert.ToString(Session["SearchProviderIDObj"]);

            if (model.SelectReferenceMonthID > 0)
            {
                Session["ProviderAssignmentRefMonthID"] = model.SelectReferenceMonthID;
            }

            if (ModelState.IsValid)
            {
                //Session["SearchProviderIDObj"] = model.hdntxtSearchProvider;
            }
            ViewBag.ShouldClose = false;
            return View();

        }


        
        public ActionResult frmProviderAssignmentDetailUI(string PROVIDERIDSET)
        {
            ViewBag.ShouldClose = false;
            bool isInteger = false;
            Int32 iRefMonthID = 0;

            string ProviderIDs = PROVIDERIDSET;

            string[] ProviderIDArray = ProviderIDs.Split(new Char[] { ',' });

            string sRefMonthID = Convert.ToString(Session["ProviderAssignmentRefMonthID"]);

            try
            {
                isInteger = Int32.TryParse(sRefMonthID, out iRefMonthID);

                if (isInteger)
                {
                    iRefMonthID = Convert.ToInt32(sRefMonthID);
                }
                else
                {
                    iRefMonthID = 0;
                }
            }
            catch
            {
                iRefMonthID = 0;
            }

            return View(new frmProviderAssignmentDetail
            {
                ProviderIDSet = PROVIDERIDSET,
                SelectReferenceMonthID = iRefMonthID,
                hdnSelectReferenceMonthID = iRefMonthID


            });

        } //  

        [HttpPost]
        public ActionResult frmProviderAssignmentDetailUI(frmProviderAssignmentDetail model)
        {
            string UpdateProviderResponse = "0";
            string returnValue = string.Empty;
            int iRefMonthID = 0;
            bool isInteger = false;
            bool errorFound = false;

            string sRefMonthID = Convert.ToString(Session["ProviderAssignmentRefMonthID"]);

            try
            {
                isInteger = Int32.TryParse(sRefMonthID, out iRefMonthID);
                iRefMonthID = Convert.ToInt32(sRefMonthID);
            }
            catch
            {
                iRefMonthID = 0;
            }

            //bool bSelectProfileStatusID = true;

            int _userid = Convert.ToInt32(Session["USER"]);
            
            if (!(string.IsNullOrEmpty(model.ProviderIDSet)) && (model.SelectDoctorID > 0 || model.SelectNurseID > 0) )  //& (ModelState.IsValid))
            {
                ViewBag.ShouldClose = true;
                try
                {
                    // remove duplicates
                    List<string> uniques = model.ProviderIDSet.Split(',').Reverse().Distinct().ToList();
                    string newProviderIDSet = string.Join(",", uniques);
                    try
                    {
                        //model.ProviderIDSet.Replace(" ", string.Empty);
                        newProviderIDSet.Replace(" ", string.Empty);
                    }
                    catch
                    {

                    }


                    if (model.SelectNurseID > 0)
                    {
                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                        {
                            //UpdateProviderResponse = context.uspUpdateProviderUpdateList(_userid, model.DoctorNurseUpdateIndicator, model.SelectNurseID,model.SelectDoctorID, model.ProviderIDSet).FirstOrDefault();

                            // UpdateProviderResponse = context.uspAddOrUpdateSingleUser(model.SelectNurseID, model.ProviderIDSet).ToString();

                            UpdateProviderResponse = context.uspAddOrUpdateSingleUser(model.SelectNurseID, iRefMonthID, newProviderIDSet).FirstOrDefault();

                        }
                    }
                    if (model.SelectDoctorID > 0)
                    {
                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                        {
                            //UpdateProviderResponse = context.uspUpdateProviderUpdateList(_userid, model.DoctorNurseUpdateIndicator, model.SelectNurseID,model.SelectDoctorID, model.ProviderIDSet).FirstOrDefault();

                            UpdateProviderResponse = context.uspAddOrUpdateSingleUser(model.SelectDoctorID, iRefMonthID, newProviderIDSet).FirstOrDefault();
                        }
                    }

                    
                    if ((model.SelectDoctorID > 0) || (model.SelectNurseID > 0))
                    {
                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                        {
                             
                            UpdateProviderResponse = context.uspAssignOpenClaims().ToString();
                        }
                    }



                } // try
                catch (Exception ex)
                {
                    UpdateProviderResponse = "ERRO - " + ex.Message + " Inner ex: " + ex.InnerException;
                    errorFound = true;

                }

                // return Json(new { success = true, message = BulkUpdateResponse }, JsonRequestBehavior.AllowGet);


            } //if
            else
            {
                // insert new profile
                ViewBag.ShouldClose = false;
                //using (CTV_AmilEntities context = new CTV_AmilEntities())
                //{
                //    UpdateProviderResponse = context.uspInsertUserDetail(_userid, model. Prof_FirstName, model.Prof_LastName, model.Prof_LoginName, bSelectProfileStatusID, model.SelectManagerID, model.SelectReviewerTypeID).FirstOrDefault();
                //}
                ViewBag.ShouldClose = true;

            }

            return View();

            //if (errorFound == false)
            //{

            //    return View();
            //}
            //else {
            //    ViewBag.ShouldClose = false;
            //    return View(new frmProviderAssignmentDetail

            //    {
            //        ReturnMsg = UpdateProviderResponse
            //        //hdnProviderUploadMsg = ReturnMsg

            //    });



            //}

        }

        public JsonResult NurseList()
        {
            int __userid = Convert.ToInt32(Session["USER"]);

            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetNurses().ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

     

        public JsonResult DoctorList()
        {
            int __userid = Convert.ToInt32(Session["USER"]);

            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetDoctors().ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }
        public ActionResult frmProviderUploadUI(string ReturnMsg)
        {
            int __userid = Convert.ToInt32(Session["USER"]);
            //string sUserID = Session["USER"].ToString();

            string FirstTimeProviderUpload = Convert.ToString(Session["FirstTimeProviderUpload"]);

            if (FirstTimeProviderUpload == "true")
            {
                Session["FirstTimeProviderUpload"] = "false";
                Session["MissingUserDetailIDs"] = " ";
            }


            Session.Remove("ProviderID");
            string MissingUserDetailIDs = Convert.ToString(Session["MissingUserDetailIDs"]);

            
           

            //Session.Remove("ProviderUpdateMsg");
            //string Msg = Convert.ToString(Session["ProviderUpdateMsg"]);

            //using (CTV_AmilEntities context = new CTV_AmilEntities())
            //{
            //    MissingUserDetailIDs = Convert.ToString(context.uspGetReviewersNotOnUserDetail().FirstOrDefault());
            //}


            if (__userid > 0)
            {
                
                 
                ViewBag.ShouldClose = false;
                return View(new frmProviderUpload
                {
                    ProviderUploadMsg = ReturnMsg,
                    hdnProviderUploadMsg = ReturnMsg,
                    MissingUserDetailIDs = MissingUserDetailIDs,
                    

                });

            }
            else
            {
                ViewBag.ShouldClose = false;
                return View(new frmProviderUpload

                {
                    ProviderUploadMsg = ReturnMsg,
                    hdnProviderUploadMsg = ReturnMsg

                });

            } // else
        }



        //___________________________________________________________

        public ActionResult Basic_Usage_Submit(IEnumerable<HttpPostedFileBase> files, frmProviderUpload model)
        {
            

            string filePath = string.Empty;
            string msg = string.Empty;
            string UpdateProviderResponse = "0";
            string MissingUserDetailIDs = string.Empty;
            string DuplicateNurseIDs = string.Empty;
            string DuplicateDoctorIDs = string.Empty;
            Int16 iSelectReferenceMonthID = 0;
            string sMonthYearReference = string.Empty;
            DateTime MonthYearReference = DateTime.MinValue;
            bool isDate = false;
            string EnglishCulture = "en-US";
            DateTime dMonthYearReference = DateTime.MinValue;
            DateTime MonthYearReference2 = DateTime.MinValue;
            string MonthYearReferenceYYYYMMDD = string.Empty;
            try
            {
                iSelectReferenceMonthID = model.SelectReferenceMonthID;

            }
            catch {
                iSelectReferenceMonthID = 0;

            }
             //get date

            Session.Remove("ProviderUpdateMsg");
            Session["ProviderUpdateMsg"] = msg;
            Session["FirstTimeProviderUpload"] = "false";
            Session["MissingUserDetailIDs"] = " ";
            CultureInfo MyCultureInfo = new CultureInfo("en-US");


            if (iSelectReferenceMonthID > 0)
            {
                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    List<uspGetReferenceMonthByID_Result> ProfileDetail = context.uspGetReferenceMonthByID(_userid, iSelectReferenceMonthID, "en-US").ToList();
                    sMonthYearReference = ProfileDetail[0].MonthYearReference.ToString();


                    try
                    {
                        isDate = DateTime.TryParse(sMonthYearReference, out MonthYearReference);

                        string[] items = sMonthYearReference.Split('/');

                        MonthYearReferenceYYYYMMDD = items[2] + "-" + items[0] + "-" + items[1];

                    }
                    catch
                    {
                        MonthYearReference = DateTime.MinValue;
                        msg = "Falha - Não mês de referência selecionado";
                    }


                }
            }
            else {
                msg = "Falha - Não mês de referência selecionado";
            }
                 

                if ((files != null) && (msg == string.Empty))
            {
                


                foreach (var file in files)
                {
                    // filePath = VirtualPathUtility .GetDirectory(file);   
                    // var fileName = Path.GetDirectoryName(file.FileName);

                    // var filePath = Path.GetFullPath(file.FileName):

                   // string fullPath = Path.Combine(Server.MapPath("Your upload folder"), uploadedFile.GetName());

                    using (XLWorkbook workBook = new XLWorkbook(file.InputStream))
                    {
                        IXLWorksheet workSheet = workBook.Worksheet(1);
                        DataTable dt = new DataTable();
                        bool firstRow = true;
                        foreach (IXLRow row in workSheet.Rows())
                        {
                            if (firstRow)
                            {
                                foreach (IXLCell cell in row.Cells())
                                {
                                    dt.Columns.Add(cell.Value.ToString());
                                }
                                firstRow = false;
                            }
                            else
                            {
                                dt.Rows.Add();
                                int i = 0;
                                try
                                {
                                    //foreach (IXLCell cell in row.Cells())
                                    //{


                                    //    dt.Rows[dt.Rows.Count - 1][i] = cell.Value.ToString();
                                    //    i++;
                                    //}

                                    for (int j = 1; j <= dt.Columns.Count; j++)
                                    {
                                        if (string.IsNullOrEmpty(row.Cell(j).Value.ToString()))
                                            dt.Rows[dt.Rows.Count - 1][i] = "";
                                        else
                                            dt.Rows[dt.Rows.Count - 1][i] = row.Cell(j).Value.ToString();
                                        i++;
                                    }

                                }
                                catch
                                {


                                }

                            }
                        }

                        if (LoadDatatoSQL(dt, "ProviderUpdate"))
                        {
                            try
                            {
                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    var MissingUserDetailIDsList = context.uspGetReviewersNotOnUserDetail().ToList();
                                    MissingUserDetailIDs = string.Join("  ,  ", MissingUserDetailIDsList);

                                    if (MissingUserDetailIDs != string.Empty)
                                    {
                                        msg = "Falha";
                                    }
                                }

                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    var DuplicateDoctorIDsList = context.uspGetDuplicateDoctorsAssignments().ToList();
                                    //DuplicateDoctorNurseIDs = DuplicateDoctorNurseIDsList.ToString();
                                    DuplicateDoctorIDs = string.Join("  ,  ", DuplicateDoctorIDsList);


                                    if (DuplicateDoctorIDs != string.Empty)
                                    {
                                        msg = "Falha";
                                    }
                                }


                                using (CTV_AmilEntities context = new CTV_AmilEntities())
                                {
                                    var DuplicateNurseIDsList = context.uspGetDuplicateNursesAssignments().ToList();

                                    DuplicateNurseIDs = string.Join("  ,  ", DuplicateNurseIDsList);


                                    if (DuplicateNurseIDs != string.Empty)
                                    {
                                        msg = "Falha";
                                    }
                                }



                                try
                                {
                                    isDate = DateTime.TryParse(sMonthYearReference, out dMonthYearReference);

                                    if (isDate)
                                    {

                                        //dMonthYearReference = Convert.ToDateTime(sMonthYearReference);
                                        //dMonthYearReference = DateTime.ParseExact(sMonthYearReference, "D", MyCultureInfo);


                                    }
                                    else
                                    {
                                        dMonthYearReference = DateTime.MinValue;
                                    }
                                }
                                catch
                                {
                                    dMonthYearReference = DateTime.MinValue;
                                }

                                if (msg == string.Empty)
                                {
                                    try
                                    {
                                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                                        {
                                            UpdateProviderResponse = context.uspArchiveProviderUpdate(_userid, dMonthYearReference).ToString();
                                            string sUpdateProviderResponse = UpdateProviderResponse;
                                        }
                                    }
                                    catch
                                    {
                                        msg = "Falha 1 -- uspUpdateProviderCrosswalk  --  Faça uma serigrafia e envie um email para a equipe de TI e CTV da AMIL";
                                    }

                                    try
                                    {
                                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                                        {
                                           UpdateProviderResponse = context.uspUpdateProviderCrosswalk(MonthYearReferenceYYYYMMDD).ToString();
                                           string sUpdateProviderResponse = UpdateProviderResponse;
                                        }
                                    }
                                    catch
                                    {
                                        msg = "Falha 1 -- uspUpdateProviderCrosswalk  --  Faça uma serigrafia e envie um email para a equipe de TI e CTV da AMIL";
                                    }

                                }
                                if (msg == string.Empty)
                                {   
                                    try
                                    {
                                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                                        {
                                            context.Database.CommandTimeout = 600;
                                            UpdateProviderResponse = context.uspAssignOpenClaims().ToString();
                                        }
                                        string sUpdateProviderResponse = UpdateProviderResponse;
                                    }
                                    catch (Exception ex)
                                    {
                                        msg = "Falha 2 -- uspAssignOpenClaims  --  Faça uma serigrafia e envie um email para a equipe de TI e CTV da AMIL";
                                    }
                                }
                            }

                            catch
                            {

                                msg = "Falha";
                            }
                        
                        }
                        else
                        {
                            msg = "Falha";
                        }
                    }
                }
            }

            if (msg == string.Empty)
            {
                msg = "Sucesso";
            }
                Session.Remove("ProviderUpdateMsg");
            Session["ProviderUpdateMsg"] = msg;
            Session.Remove("MissingUserDetailIDs");
            Session["MissingUserDetailIDs"] = MissingUserDetailIDs;

            
            //return RedirectToAction("Result");
            return RedirectToAction("frmProviderUploadUI",new {ReturnMsg = msg } );
        }

        // private static Boolean LoadDatatoSQL(DataTable dt, string tblName)
        private   Boolean LoadDatatoSQL(DataTable dt, string tblName)
         {         
            int _userid = Convert.ToInt32(Session["USER"]);
            Boolean errorFound = false;
            Boolean foundColumn1 = false;
            Boolean foundColumn2 = false;
            Boolean foundColumn3 = false;
            Boolean foundColumn4 = false;


            string TruncateProviderUpdateResponse = "0";
            try
             {
                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {

                  TruncateProviderUpdateResponse = context.uspTruncateProviderUpdate(_userid).FirstOrDefault();

                }
                
                string cs = ConfigurationManager.ConnectionStrings["CTV_ConnectionString"].ConnectionString;
                //using (SqlConnection conn = new SqlConnection("Data Source=dbsed4350;Initial Catalog=CTV_Amil;Persist Security Info=True;user id=sds_ctv_app_test;password='nex@t_25Test';"))
                               
               using (   SqlConnection conn = new SqlConnection(cs))
                
                {
                    conn.Open();
                    SqlBulkCopy copy = new SqlBulkCopy(conn);
                    copy.DestinationTableName = tblName;
                    copy.BulkCopyTimeout = (1000 * 60 * 5);

                    if (tblName == "ProviderUpdate")
                    {
                        if (dt.Columns.Contains("CodPrestador"))
                        {
                            SqlBulkCopyColumnMapping ProviderCode = new SqlBulkCopyColumnMapping("CodPrestador", "ProviderCode");
                            copy.ColumnMappings.Add(ProviderCode);
                            foundColumn1 = true;
                        }
                        if (dt.Columns.Contains("Enfermeira"))
                        {
                            SqlBulkCopyColumnMapping NurseLogin = new SqlBulkCopyColumnMapping("Enfermeira", "NurseLogin");
                                                                                
                            copy.ColumnMappings.Add(NurseLogin);
                            foundColumn2 = true;
                        }
                        if (dt.Columns.Contains("Médico"))
                        {
                            SqlBulkCopyColumnMapping DoctorLogin = new SqlBulkCopyColumnMapping("Médico", "DoctorLogin");
                            copy.ColumnMappings.Add(DoctorLogin);
                            foundColumn3 = true;
                        }

                        if (dt.Columns.Contains("Equipe Fechamento"))
                        {
                            SqlBulkCopyColumnMapping AnalystTeamDesc = new SqlBulkCopyColumnMapping("Equipe Fechamento", "AnalystTeamDesc");
                            copy.ColumnMappings.Add(AnalystTeamDesc);
                            foundColumn4 = true;
                        }
                    }

                    copy.WriteToServer(dt);
                    if (foundColumn1 && foundColumn2 && foundColumn3 && foundColumn4)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
                //error 
            }
        }




        public static Int16 GetUsersRole()
        {
            bool returnValue = false;
            // int _userid = Convert.ToInt32(Session["USER"]);
            int _userid = 0;
            try
            {
                 _userid =  Convert.ToInt32(System.Web.HttpContext.Current.Session["USER"].ToString());
            }
            catch {
                _userid = 0;
            }


            System.Web.HttpContext.Current.Session.Remove("UserRole");
            //HttpContext.Session.Remove["UserRole"];
            Int16 UserRole = 0;

            try
            {

                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    UserRole = Convert.ToInt16(context.uspGetUserHierarchyRole(_userid).FirstOrDefault());
                }
                System.Web.HttpContext.Current.Session["UserRole"] = UserRole;

                returnValue = true;

            }
            catch
            {
                returnValue = false;
                UserRole = 0;

            }

            return UserRole;
        }





        public void GetProviderAssignmentSearchKeys(string ProviderID, string NurseID, string DoctorID, string RefMonthID, [DataSourceRequest]DataSourceRequest request)


        {
                                   
            bool isInteger = false;
           // Session.Remove("SearchProviderIDObj");
            //Session.Remove("ProviderAssignmentSearchKeyObj");

            Int64 SearchByProviderID = 0;
            Int16 SearchByNurseID = 0;
            Int16 SearchByDoctorID = 0;
            Int16 SearchByRefMonthID = 0;

            int _userid = Convert.ToInt32(Session["USER"]);

            if (!string.IsNullOrEmpty(ProviderID) && ProviderID.ToString().ToLower() != "null")
            {
                try
                {
                    isInteger = Int64.TryParse(ProviderID, out SearchByProviderID);
                    SearchByProviderID = Convert.ToInt64(ProviderID);

                }
                catch
                {
                    SearchByProviderID = 0;
                }
            }

           
            if (!string.IsNullOrEmpty(DoctorID) && DoctorID.ToString().ToLower() != "null")
            {
                try
                {
                    isInteger = Int16.TryParse(DoctorID, out SearchByDoctorID);
                    SearchByDoctorID = Convert.ToInt16(DoctorID);

                }
                catch
                {
                    SearchByDoctorID = 0;
                }
            }

            if (!string.IsNullOrEmpty(NurseID) && NurseID.ToString().ToLower() != "null")
            {
                try
                {
                    isInteger = Int16.TryParse(NurseID, out SearchByNurseID);
                    SearchByNurseID = Convert.ToInt16(NurseID);

                }
                catch
                {
                    SearchByNurseID = 0;
                }
            }

            if (!string.IsNullOrEmpty(RefMonthID) && RefMonthID.ToString().ToLower() != "null")
            {
                try
                {
                    isInteger = Int16.TryParse(RefMonthID, out SearchByRefMonthID);
                    SearchByRefMonthID = Convert.ToInt16(RefMonthID);

                }
                catch
                {
                    SearchByRefMonthID = 0;
                }
            }

            if (!string.IsNullOrEmpty(RefMonthID) && RefMonthID.ToString().ToLower() != "null")
            {
                try
                {
                    isInteger = Int16.TryParse(RefMonthID, out SearchByRefMonthID);
                    SearchByRefMonthID = Convert.ToInt16(RefMonthID);

                }
                catch
                {
                    SearchByRefMonthID = 0;
                }
            }


            ProviderAssignmentSearchKey pdsk = new ProviderAssignmentSearchKey();

            try
            {
                pdsk.SearchByProviderID = SearchByProviderID;
                pdsk.SearchByNurseID = SearchByNurseID;
                pdsk.SearchByDoctorID = SearchByDoctorID;
                pdsk.SearchByRefMonthID = SearchByRefMonthID;
            }
            catch
            {
                pdsk.SearchByProviderID = 0;
                pdsk.SearchByNurseID = 0;
                pdsk.SearchByDoctorID = 0;
                pdsk.SearchByRefMonthID = 0;


            }

            //pdsk.SearchByProviderID = SearchByProviderID;
            //pdsk.SearchByNurseID = SearchByNurseID;
            //pdsk.SearchByDoctorID = SearchByDoctorID;

            Session["ProviderAssignmentSearchKeyProviderID"] = pdsk.SearchByProviderID;
            Session["ProviderAssignmentSearchKeyNurseID"] = pdsk.SearchByNurseID;
            Session["ProviderAssignmentSearchKeyDoctorID"] = pdsk.SearchByDoctorID;
            Session["ProviderAssignmentSearchKeyRefMonthID"] = pdsk.SearchByRefMonthID;

            Session["ProviderAssignmentFirstTime"] = "false";
            //Session["ProviderAssignmentSearchKeyObj"] = pdsk;

           

        }


        public ActionResult GetProviderAssignments_Result_Read([DataSourceRequest]DataSourceRequest request)
        {
            DataSourceResult result;
            int __userid = Convert.ToInt32(Session["USER"]);


            ProviderAssignmentSearchKey pdsk = new ProviderAssignmentSearchKey();
            //ProviderAssignmentSearchKey SearchParm = Session["ProviderAssignmentSearchKeyObj"] as ProviderAssignmentSearchKey;


            try
            {
                pdsk.SearchByProviderID = Convert.ToInt64(Session["ProviderAssignmentSearchKeyProviderID"]);
                pdsk.SearchByNurseID = Convert.ToInt16(Session["ProviderAssignmentSearchKeyNurseID"]);
                pdsk.SearchByDoctorID = Convert.ToInt16(Session["ProviderAssignmentSearchKeyDoctorID"]);
                pdsk.SearchByRefMonthID = Convert.ToInt16(Session["ProviderAssignmentSearchKeyRefMonthID"]);
            }
            catch
            {
                pdsk.SearchByProviderID = 0;
                pdsk.SearchByNurseID = 0;
                pdsk.SearchByDoctorID = 0;
                pdsk.SearchByRefMonthID = 0;
            }                              

            // if ((Session["ProviderAssignmentSearchKeyObj"] != null) && (Session["ProviderAssignmentFirstTime"] == "false"))

           // if (Session["ProviderAssignmentSearchKeyObj"] != null)
           if (pdsk.SearchByProviderID >0 || pdsk.SearchByDoctorID >0 || pdsk.SearchByNurseID > 0 || pdsk.SearchByRefMonthID > 0)
                {
                   // ProviderAssignmentSearchKey SearchParm = Session["ProviderAssignmentSearchKeyObj"] as ProviderAssignmentSearchKey;

                    using (CTV_AmilEntities context = new CTV_AmilEntities())
                    {
                        
                        // var Get_UserProfile_Details = context.uspSearchProviderAssignments(_userid, SearchParm.SearchByProviderID, SearchParm.SearchByNurseID, SearchParm.SearchByDoctorID).ToList();

                        var Get_UserProfile_Details = context.uspSearchProviderAssignments(_userid,_culture, pdsk.SearchByProviderID, pdsk.SearchByNurseID, pdsk.SearchByDoctorID, pdsk.SearchByRefMonthID).ToList();

                        result = Get_UserProfile_Details.ToDataSourceResult(request);
                        
                        return Json(result);                  


                    }
                }
                else if (Session["ProviderAssignmentFirstTime"]  == "firstTime")
                {
                    using (CTV_AmilEntities context = new CTV_AmilEntities())
                    {
                        string userName = Environment.UserName;

                        var Get_UserProfile_Details = context.uspSearchProviderAssignments(__userid, _culture,0,0,0,1).ToList();
                        result = Get_UserProfile_Details.ToDataSourceResult(request);
                        //Session["ProviderAssignmentSearchKeyObj"] = null;
                        return Json(result);

                    }
                }
            else
            {
                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    var Get_UserProfile_Details = context.uspSearchProviderAssignments(__userid,_culture ,0, 0, 0,1).ToList();
                    result = Get_UserProfile_Details.ToDataSourceResult(request);
                    //Session["ProviderAssignmentSearchKeyObj"] = null;
                    return Json(result);
                }
            }


        }

       

    public JsonResult NurseTitleList()
        {
           
            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetNurseTitles().ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult frmReferenceMonthUI()
        {
            int __userid = Convert.ToInt32(Session["USER"]);
            //string sUserID = Session["USER"].ToString();
            Session.Remove("ProviderID");

            if (__userid > 0)
            {
                ViewBag.ShouldClose = false;
                string txtSearchProvider = string.Empty;

                txtSearchProvider = Convert.ToString(Session["SearchProviderIDObj"]);

                //Session.Remove("SearchProviderIDObj");

                // Session["SearchProviderIDObj"] = null;

                return View(new frmReferenceMonth
                {

                    //txtSearchProvider = txtSearchProvider
                    //SelectCompanyList = companyListString,
                    //SelectGroupList = groupListString,
                    //SuccessMsg = successMsg

                });

            }
            else
            {
                ViewBag.ShouldClose = false;
                return View(new frmReferenceMonth

                {
                    //Prof_RevisorID = RevisorID,
                    //Prof_GerenteID = GerenteID,
                    //Prof_PrimeiroNome = PrimeiroNome,
                    //Prof_UltimoNome = UltimoNome

                });

            } // else
        }

        [HttpPost]
        public ActionResult frmReferenceMonthUI(frmProviderAssignments model)
        {
            Session["SearchProviderIDObj"] = model.hdntxtSearchProvider;

            string txtSearchProvider = Convert.ToString(Session["SearchProviderIDObj"]);

            if (ModelState.IsValid)
            {
                //Session["SearchProviderIDObj"] = model.hdntxtSearchProvider;
            }
            ViewBag.ShouldClose = false;
            return View();

        }


        //public ActionResult GetReferenceMonths_Result_Read([DataSourceRequest]DataSourceRequest request)
        //{
        //    DataSourceResult result;
        //    using (CTV_AmilEntities context = new CTV_AmilEntities())
        //    {
        //        var Get_ReferenceMonths_Details = context.uspGetReferenceMonthsV2(_culture).ToList();
        //        result = Get_ReferenceMonths_Details.ToDataSourceResult(request);
        //        return Json(result);
        //    }
        //}

        public ActionResult GetReferenceMonths_Result_Read([DataSourceRequest] DataSourceRequest request)
        {
            DataSourceResult result;
            int __userid = Convert.ToInt32(Session["USER"]);

            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var Get_ReferenceMonths_Details = context.uspGetReferenceMonths(__userid, _culture).ToList();
                result = Get_ReferenceMonths_Details.ToDataSourceResult(request);
                return Json(result);
            }



        }

        public ActionResult frmReferenceMonthDetailUI(string ReferenceID)
        {
            ViewBag.ShouldClose = false;
            int iReferenceID   = 0;
            int hdnReferenceID = 0;
            bool isInteger = false;
            bool isDate = false;
            DateTime dStartDate = DateTime.MinValue;
            DateTime dEndDate = DateTime.MinValue;
            DateTime dMonthYearReference = DateTime.MinValue;
            bool isBool = false;
            bool IsActive = false;
            Int16 iIsActive = 0;

            try
            {
                isInteger = Int32.TryParse(ReferenceID, out iReferenceID);
            }
            catch
            {
                iReferenceID = 0;
            }

            if (iReferenceID > 0)
            {

                int _userid = Convert.ToInt32(Session["USER"]);

                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    List<uspGetReferenceMonthByReferenceMonthID_Result> ResultDetail = context.uspGetReferenceMonthByReferenceMonthID(_userid, _culture,iReferenceID).ToList();

                    try
                    {
                        isDate = DateTime.TryParse(ResultDetail[0].StartDate, out dStartDate);
                    }
                    catch
                    {
                        dStartDate = DateTime.MinValue;
                    }
                    try
                    {
                        isDate = DateTime.TryParse(ResultDetail[0].EndDate, out dEndDate);
                    }
                    catch
                    {
                        dEndDate = DateTime.MinValue;
                    }

                    try
                    {
                        isDate = DateTime.TryParse(ResultDetail[0].MonthYearReference, out dMonthYearReference);
                    }
                    catch
                    {
                        dMonthYearReference = DateTime.MinValue;
                    }

                    isInteger = false;
                                      

                    try
                    {
                        IsActive = Convert.ToBoolean(ResultDetail[0].IsActive);
                        if (IsActive)
                        { iIsActive = 1; }
                        else
                        { iIsActive = 2; }
                    }
                    catch
                    {
                        iIsActive = 0;
                    }

                    
                }
            }
            else
            {
                dStartDate = DateTime.MinValue;
                dMonthYearReference = DateTime.MinValue;
                dEndDate = DateTime.MinValue;
                hdnReferenceID = 0;
                iIsActive = 0;
            }
            
            return View(new frmReferenceMonthDetail
            {
                ReferenceID = iReferenceID,
                StartDate = dStartDate,
                EndDate = dEndDate,
                ReferenceMonth = dMonthYearReference,
                hdnReferenceID = iReferenceID,
                SelectActiveInd = iIsActive
            });

        } //  

        [HttpPost]
        public ActionResult frmReferenceMonthDetailUI(frmReferenceMonthDetail model)
        {
            string UpdateReferenceMonthResponse = "0";
            string returnValue = string.Empty;
            string sUserDetailID = string.Empty;
            bool isNumeric = false;
            int iUserDetailID = 0;
            DateTime formatedReferenceMonth = DateTime.MinValue;

            bool bSelectStatusID = true;

            int __userid = Convert.ToInt32(Session["USER"]);

            

                if (model.SelectActiveInd == 1)
                {
                    bSelectStatusID = true;
                }
                else
                {
                    bSelectStatusID = false;
                }


            if ((model.ReferenceID > 0))  //& (ModelState.IsValid))
            {
                ViewBag.ShouldClose = true;
                try
                {
                    if (model.ReferenceID > 0)
                    {  //  update existing profile

                        formatedReferenceMonth =  new DateTime(model.ReferenceMonth.Year, model.ReferenceMonth.Month, 1);

                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                        {
                            UpdateReferenceMonthResponse = context.uspUpdateMonthYearReference(__userid, model.ReferenceID, formatedReferenceMonth, model.StartDate, model.EndDate, bSelectStatusID).FirstOrDefault();

                        }

                    }
                    else
                    {
                        //redirect to login page...?
                        //RedirectToAction("Index");
                        UpdateReferenceMonthResponse = "ERRO - Usuário não encontrado. (ERROR - User not found.)";
                    }
                } // try
                catch (Exception ex)
                {
                    UpdateReferenceMonthResponse = "ERRO - " + ex.Message + " Inner ex: " + ex.InnerException;

                }

                // return Json(new { success = true, message = BulkUpdateResponse }, JsonRequestBehavior.AllowGet);


            } //if
            else
            {

                try
                {
                    // insert new profile
                    ViewBag.ShouldClose = false;
                    using (CTV_AmilEntities context = new CTV_AmilEntities())
                    {
                        UpdateReferenceMonthResponse = context.uspInsertMonthYearReference(__userid,  model.ReferenceMonth, model.StartDate, model.EndDate, bSelectStatusID).FirstOrDefault();
                    }//

                    
                                    

                } // try
                catch (Exception ex)
                {
                    UpdateReferenceMonthResponse = "ERRO - " + ex.Message + " Inner ex: " + ex.InnerException;

                }

                ViewBag.ShouldClose = true;

            }
            
            return View();
        }

        public ActionResult GetDuplicateDoctorsAssignments_Result_Read([DataSourceRequest]DataSourceRequest request)
        {
            DataSourceResult result;
            int __userid = Convert.ToInt32(Session["USER"]);

            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var Get_DuplicateDoctors_Details = context.uspGetDuplicateDoctorsAssignments().ToList();
                result = Get_DuplicateDoctors_Details.ToDataSourceResult(request);
                return Json(result);
            }



        }

        public ActionResult GetDuplicateNursesAssignments_Result_Read([DataSourceRequest]DataSourceRequest request)
        {
            DataSourceResult result;
            int __userid = Convert.ToInt32(Session["USER"]);

            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var Get_DuplicateNurses_Details = context.uspGetDuplicateNursesAssignments().ToList();
                result = Get_DuplicateNurses_Details.ToDataSourceResult(request);
                return Json(result);
            }



        }
        public JsonResult ActiveReferenceMonthList()
        {

            CTV_AmilEntities context = new CTV_AmilEntities();
            var jsonData = context.uspGetActiveReferenceMonthList(_culture).ToList();
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        

             public static bool CheckIfRobotReturnErrors()
        {
            bool returnValue = false;
            // int _userid = Convert.ToInt32(Session["USER"]);
            int _userid = 0;
            try
            {
                _userid = Convert.ToInt32(System.Web.HttpContext.Current.Session["USER"].ToString());
            }
            catch
            {
                _userid = 0;
            }
            try
            {

                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    returnValue =  Convert.ToBoolean(context.CheckIfRobotReturnErrors(_userid).FirstOrDefault());
                }
                

                //returnValue = true;

            }
            catch
            {
                returnValue = false;
                

            }

            return returnValue;
        }
        public ActionResult GetProviderAssignmentsbyProvider_Result_Read([DataSourceRequest]DataSourceRequest request, string ProviderIDSet)
        {
            DataSourceResult result;
            int __userid = Convert.ToInt32(Session["USER"]);
            int iRefMonthID  = 0;
            bool isInteger   = false;
            string newProviderIDSet = string.Empty;

            //ProviderAssignmentSearchKey pdsk = new ProviderAssignmentSearchKey();

            string sRefMonthID = Convert.ToString(Session["ProviderAssignmentRefMonthID"]);

            try
            {
                isInteger = Int32.TryParse(sRefMonthID, out iRefMonthID);

                if (isInteger)
                {
                    iRefMonthID = Convert.ToInt32(sRefMonthID);
                }
                else
                {
                    iRefMonthID = 0;
                }
            }
            catch
            {
                iRefMonthID = 0;
            }

            if (!(string.IsNullOrEmpty(ProviderIDSet)))
            {
                try
                {
                    // remove duplicates
                    List<string> uniques = ProviderIDSet.Split(',').Reverse().Distinct().ToList();
                    newProviderIDSet = string.Join(",", uniques);
                    
                        //model.ProviderIDSet.Replace(" ", string.Empty);
                        newProviderIDSet.Replace(" ", string.Empty);
                        using (CTV_AmilEntities context = new CTV_AmilEntities())
                        {
                            var Get_UserProfile_Details = context.uspGetProviderAssignmentsByProviderIDSet(__userid, _culture, newProviderIDSet, iRefMonthID).ToList();
                            result = Get_UserProfile_Details.ToDataSourceResult(request);
                            return Json(result);

                        }


                    

                }
                catch
                {
                    using (CTV_AmilEntities context = new CTV_AmilEntities())
                    {
                        var Get_UserProfile_Details = context.uspGetProviderAssignmentsByProviderIDSet(__userid, _culture, string.Empty, iRefMonthID).ToList();
                        result = Get_UserProfile_Details.ToDataSourceResult(request);
                        return Json(result);

                    }
                }

               
            }
            else
            {
                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    var Get_UserProfile_Details = context.uspGetProviderAssignmentsByProviderIDSet(__userid, _culture, string.Empty, iRefMonthID).ToList();
                    result = Get_UserProfile_Details.ToDataSourceResult(request);
                    return Json(result);

                }


            }

             
        
        }

        //public static string GetLoginName()

        //{
        //    string LoginName = string.Empty;
        //    //int __userid = Convert.ToInt32(Session["USER"]);

        //    //LoginName =    System.Web.HttpContext.Current.Session["USERNAME"].ToString();

        //    try
        //    {
        //        LoginName = System.Web.HttpContext.Current.Session["USERNAME"].ToString();
        //        return LoginName;
        //    }
        //    catch
        //    {
        //        return LoginName =string.Empty;
        //    }
        //}


        public ActionResult Manage()
        {
            ViewBag.Message = "Mgt page.";

            return View();
        }

        public ActionResult Metrics()
        {
            ViewBag.Message = "Metrics page.";
            if (Session["AUTH"] != null)
            {
                if (Session["AUTH"].ToString() == "True")
                {
                    return View();
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public ActionResult Logs()
        {
            if (Session["AUTH"] != null)
            {
                if (Session["AUTH"].ToString() == "True")
                {
                    if (GetUsersRole() >= 14)
                    {
                        var logDmlService = new LogDMLService();
                        ViewBag.ClaimRules = logDmlService.ListarRegras()
                            .OrderBy(r => r.Abbreviation)
                            .ToList();

                        return View();
                    }

                    return RedirectToAction("Login", "Home");
                }

                return RedirectToAction("Login", "Home");
            }

            return RedirectToAction("Login", "Home");
        }

        public ActionResult GetLogDMLList(
            [DataSourceRequest] DataSourceRequest request,
            DateTime? dataProcessamentoInicial,
            DateTime? dataProcessamentoFinal,
            int? claimRuleId,
            string claimRuleObjectId)
        {
            var logDmlService = new LogDMLService();
            var logs = logDmlService.Listar(
                dataProcessamentoInicial,
                dataProcessamentoFinal,
                claimRuleId,
                ParseClaimRuleObjectId(claimRuleObjectId));

            DataSourceResult result = logs.ToDataSourceResult(request);
            JsonResult jsonResponse = Json(result, JsonRequestBehavior.AllowGet);
            jsonResponse.MaxJsonLength = int.MaxValue;
            return jsonResponse;
        }

        [HttpPost]
        public ActionResult ExportLogDMLSelecionados(LogDMLExportRequest request)
        {
            if (request == null || request.ProcessLogIds == null || !request.ProcessLogIds.Any())
            {
                return Json(new { sucesso = false, mensagem = "Selecione pelo menos uma linha para exportar." }, JsonRequestBehavior.AllowGet);
            }

            var processLogIds = request.ProcessLogIds.Distinct().ToList();
            var logDmlService = new LogDMLService();
            var dadosInseridos = logDmlService.ListarInseridosParaExportacao(processLogIds);
            var dadosAlterados = logDmlService.ListarAlteradosParaExportacao(processLogIds);
            var dadosExcluidos = logDmlService.ListarExcluidosParaExportacao(processLogIds);

            if (dadosInseridos.Rows.Count == 0 && dadosAlterados.Rows.Count == 0 && dadosExcluidos.Rows.Count == 0)
            {
                return Json(new { sucesso = false, mensagem = "Nenhuma procedure retornou dados para os IDs selecionados." }, JsonRequestBehavior.AllowGet);
            }

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                workbook.Worksheets.Add(dadosInseridos, "Inseridos");
                workbook.Worksheets.Add(dadosAlterados, "Alterados");
                workbook.Worksheets.Add(dadosExcluidos, "Excluidos");

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Logs_DML_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx");
                }
            }
        }

        private static int? ParseClaimRuleObjectId(string claimRuleObjectId)
        {
            if (string.IsNullOrWhiteSpace(claimRuleObjectId))
            {
                return null;
            }

            int parsedValue;
            if (int.TryParse(claimRuleObjectId.Trim(), out parsedValue))
            {
                return parsedValue;
            }

            return null;
        }

        public class LogDMLExportRequest
        {
            public List<long> ProcessLogIds { get; set; }
        }

        public ActionResult Rules()
        {
            if (Session["AUTH"] != null)
            {
                if (Session["AUTH"].ToString() == "True")
                {
                    if (Convert.ToInt32(Session["UserRole"]) >= 14)
                    {

                        ViewData["tipoDeGuias"] = new CTV_AmilEntities()
                            .TipoDeGuias
                            .Select(e => new TipoDeGuia
                            {
                                TipoDeGuiaValue = e.TipoDeGuiaValue,
                                TipoDeGuiaText = e.TipoDeGuiaText
                            })
                            .OrderBy(e => e.TipoDeGuiaValue);

                        return View();
                    }
                    else
                    {
                        return RedirectToAction("Login", "Home");
                    }
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public ActionResult GetRules([DataSourceRequest]DataSourceRequest request)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspGetRules_Result> rules = context.uspGetRules().ToList();

                //var rules = context.uspGetRules().ToList();
                DataSourceResult result = rules.ToDataSourceResult(request);
                return Json(result);
            }
        }

        [HttpPost]
        public ActionResult UpdateRule(RuleDetails data)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            string updateResponse = "";
            int userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                updateResponse = context.uspUpdateRuleDetails(data.ClaimRuleID,data.ClaimRuleName, data.IsActive, userid, data.IsRobotEligible, data.Instructions).FirstOrDefault();
            }
            return Json(updateResponse, JsonRequestBehavior.AllowGet);
        }

        public class RuleDetails
        {
            public int ClaimRuleID { get; set; }
            public string ClaimRuleName { get; set; }
            public bool IsActive { get; set; }
            public byte SortOrder { get; set; }
            public bool IsRobotEligible { get; set; }
            public string Instructions { get; set; }
        }

        [HttpPost]
        public ActionResult GetRuleEntities(RuleEntities data)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var rulesEntities = context.uspGetRuleEntities(data.RuleID, data.RuleEntity).ToList();
                return Json(rulesEntities, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DeactivateRuleEntity(RuleEntities data)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var entityResult = context.uspInsertUpdateRuleEntities(data.RuleID, data.EntityItemID, data.RuleEntity, data.EntityCode, data.EntityAction).FirstOrDefault();
                return Json(entityResult, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult AddRuleEntity(RuleEntities data)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var entityResult = context.uspInsertUpdateRuleEntities(data.RuleID, data.EntityItemID, data.RuleEntity, data.EntityCode, data.EntityAction).FirstOrDefault();
                return Json(entityResult, JsonRequestBehavior.AllowGet);
            }
        }

        public class RuleEntities
        {
            public int RuleID { get; set; }
            public string RuleEntity { get; set; }
            public int EntityItemID { get; set; }
            public int EntityCode { get; set; }
            public string EntityAction { get; set; }
        }

        public ActionResult Error()
        {
            return View();
        }

        public ActionResult GetExcludedProviders([DataSourceRequest] DataSourceRequest request, int RuleID)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var excludedProviders = context.uspProviderExclusions(RuleID).ToList();
                //var excludedProviders = context.uspSearchProvider(RuleID, "", "ex").ToList();
                DataSourceResult result = excludedProviders.ToDataSourceResult(request);
                return Json(result);
            }
        }
        [HttpPost]
        public ActionResult SearchProviders([DataSourceRequest] DataSourceRequest request, int? RuleID, string SearchPhrase, string GridType)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var matchedProviders = context.uspSearchProvider(RuleID, SearchPhrase, GridType).ToList();
                DataSourceResult result = matchedProviders.ToDataSourceResult(request);
                return Json(result);
            }
        }

        [HttpPost]
        public ActionResult MergeProviders(RuleProviders data)
        {
            string mergeResponse = "";
            int userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                mergeResponse = context.uspMergeProviderRuleCrosswalk(data.ProviderCodes, data.RuleID, data.IsActive, userid).FirstOrDefault();
            }
            return Json(mergeResponse, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateAllProviderExclusions(RuleProviders data)
        {
            string mergeResponse = "";
            int userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                mergeResponse = context.uspUpdateAllProviderRuleCrosswalk(data.RuleID, data.IsActive, userid).FirstOrDefault();
            }
            return Json(mergeResponse, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetExcludedProviderCounts(RuleProviders data)
        {
            //string excludedCountResponse = "";
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var excludedCountResponse = context.uspGetExcludedProviderCountByRule(data.RuleID).ToList();
                return Json(excludedCountResponse, JsonRequestBehavior.AllowGet);
            }
        }

        public class RuleProviders
        {
            public string ProviderCodes { get; set; }
            public int RuleID { get; set; }
            public bool IsActive { get; set; }
            
        }

        private CTV_AmilEntities db = new CTV_AmilEntities();

        //GET: QuantityVsMultipleCodes
        public ActionResult GetQuantityVsMultipleCodes([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                var quantityVsMultipleCodes = db.QuantityVsMultipleCodes.ToList();
                JsonResult jsonResponse = Json(quantityVsMultipleCodes.ToDataSourceResult(request));
                return jsonResponse;
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // UPDATE: QuantityVsMultipleCodes  
        public ActionResult UpdateQuantityVsMultipleCodes([DataSourceRequest] DataSourceRequest request, QuantityVsMultipleCode qvmc)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                if (ModelState.IsValid)
                {
                    db.Entry(qvmc).State = EntityState.Modified;
                    db.SaveChanges();
                    return Json(new[] { qvmc }.ToDataSourceResult(request, ModelState));
                }
                else
                {
                    return Json(db.QuantityVsMultipleCodes.ToList());
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // ADD: QuantityVsMultipleCode  
        public ActionResult AddQuantityVsMultipleCode([DataSourceRequest] DataSourceRequest request, QuantityVsMultipleCode qvmc)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                if (ModelState.IsValid)
                {
                    db.QuantityVsMultipleCodes.Add(qvmc);
                    db.SaveChanges();
                    //var _emplist = db.QuantityVsMultipleCodes.ToList();
                    return Json(new[] { qvmc }.ToDataSourceResult(request, ModelState));
                }
                else
                {
                    return Json(db.QuantityVsMultipleCodes.ToList());
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // DELETE: QuantityVsMultipleCode  
        public ActionResult DeleteQuantityVsMultipleCode([DataSourceRequest] DataSourceRequest request, QuantityVsMultipleCode qvmc)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                QuantityVsMultipleCode quantityVsMultipleCode = db.QuantityVsMultipleCodes.Find(qvmc.Rule02ID);
                if (quantityVsMultipleCode == null)
                {
                    return Json("Code Not Found");
                }

                db.QuantityVsMultipleCodes.Remove(quantityVsMultipleCode);
                db.SaveChanges();
                return Json(db.QuantityVsMultipleCodes.ToList());
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        //GET: OutpatientDialysis
        public ActionResult GetOutpatientDialysis([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                var outpatientDialysis = db.OutpatientDialysis.ToList();
                JsonResult jsonResponse = Json(outpatientDialysis.ToDataSourceResult(request));
                return jsonResponse;
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // UPDATE: OutpatientDialysis  
        public ActionResult UpdateOutpatientDialysis([DataSourceRequest] DataSourceRequest request, OutpatientDialysi opd)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                if (ModelState.IsValid)
                {
                    db.Entry(opd).State = EntityState.Modified;
                    db.SaveChanges();
                    return Json(new[] { opd }.ToDataSourceResult(request, ModelState));
                }
                else
                {
                    return Json(db.OutpatientDialysis.ToList());
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // ADD: OutpatientDialysis  
        public ActionResult AddOutpatientDialysis([DataSourceRequest] DataSourceRequest request, OutpatientDialysi opd)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                if (ModelState.IsValid)
                {
                    db.OutpatientDialysis.Add(opd);
                    db.SaveChanges();
                    //var _emplist = db.OutpatientDialysis.ToList();
                    return Json(new[] { opd }.ToDataSourceResult(request, ModelState));
                }
                else
                {
                    return Json(db.OutpatientDialysis.ToList());
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // DELETE: OutpatientDialysis  
        public ActionResult DeleteOutpatientDialysis([DataSourceRequest] DataSourceRequest request, OutpatientDialysi opd)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                OutpatientDialysi outpatientDialysis = db.OutpatientDialysis.Find(opd.Rule01_AmbulatorioID);
                if (outpatientDialysis == null)
                {
                    return Json("Code Not Found");
                }

                db.OutpatientDialysis.Remove(outpatientDialysis);
                db.SaveChanges();
                return Json(db.OutpatientDialysis.ToList());
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        //GET: DialysisFilter
        public ActionResult GetDialysisFilter([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                var dialysisFilter = db.DialysisFilters.ToList();
                JsonResult jsonResponse = Json(dialysisFilter.ToDataSourceResult(request));
                return jsonResponse;
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // UPDATE: DialysisFilter
        public ActionResult UpdateDialysisFilter([DataSourceRequest] DataSourceRequest request, DialysisFilter df)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                if (ModelState.IsValid)
                {
                    db.Entry(df).State = EntityState.Modified;
                    db.SaveChanges();
                    return Json(new[] { df }.ToDataSourceResult(request, ModelState));
                }
                else
                {
                    return Json(db.DialysisFilters.ToList());
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // ADD: DialysisFilter  
        public ActionResult AddDialysisFilter([DataSourceRequest] DataSourceRequest request, DialysisFilter df)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                if (ModelState.IsValid)
                {
                    db.DialysisFilters.Add(df);
                    db.SaveChanges();
                    return Json(new[] { df }.ToDataSourceResult(request, ModelState));
                }
                else
                {
                    return Json(db.DialysisFilters.ToList());
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // DELETE: DialysisFilter  
        public ActionResult DeleteDialysisFilter([DataSourceRequest] DataSourceRequest request, DialysisFilter df)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                DialysisFilter dialysisFilter = db.DialysisFilters.Find(df.Rule02_FiltroID);
                if (dialysisFilter == null)
                {
                    return Json("Code Not Found");
                }

                db.DialysisFilters.Remove(dialysisFilter);
                db.SaveChanges();
                return Json(db.DialysisFilters.ToList());
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        public JsonResult TipoDeGuiaOptions()
        {
            List<SelectListItem> TipoDeGuiaOptionsList = new List<SelectListItem>()
            {
                new SelectListItem() { Text = "Consulta", Value ="Consulta" },
                new SelectListItem() { Text = "H Individual", Value ="H Individual" },
                new SelectListItem() { Text = "Resumo Internacao", Value ="Resumo Internacao" },
                new SelectListItem() { Text = "SP / SADT", Value ="SP / SADT" }
            };
            return Json(TipoDeGuiaOptionsList, JsonRequestBehavior.AllowGet);
        }


        public ActionResult Documents()
        {
            CTV_AmilEntities entities = new CTV_AmilEntities();
            return View(entities.Documents.Select(d => new { d.Name, d.Filename, d.ContentType, d.URL, d.MenuSequence, d.IsActive, d.AddBy, d.AddDate, d.UpdateBy, d.UpdateDate, d.Description, d.Divider }).ToList());
        }

        //GET: Document
        public ActionResult GetDocument([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                using (var db = new Models.CTV_AmilEntities())
                {
                    var document = db.Documents
                        .Select(d => new { d.Name, d.Filename, d.ContentType, d.URL, d.MenuSequence, d.IsActive, d.AddBy, d.AddDate, d.UpdateBy, d.UpdateDate, d.Description, d.Divider });
                    JsonResult jsonResponse = Json(document.ToDataSourceResult(request));
                    jsonResponse.MaxJsonLength = int.MaxValue;
                    return jsonResponse;
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // UPDATE: Document
        public ActionResult UpdateDocumentORIG([DataSourceRequest] DataSourceRequest request, Document doc)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                //if (ModelState.IsValid)
                //{
                //    //db.Entry(doc).Property("Name").IsModified = false;
                //    //db.Entry(doc).Property("MenuSequence").IsModified = false;
                //    //db.Entry(doc).Property("IsActive").IsModified = false;
                //    //db.Entry(doc).Property("UpdateBy").IsModified = false;
                //    //db.Entry(doc).Property("UpdateDate").IsModified = false;
                //    //db.Entry(doc).Property("Description").IsModified = false;
                //    db.Entry(doc).Property("Data").IsModified = false;
                //    db.Entry(doc).Property("Filename").IsModified = false;
                //    db.Entry(doc).Property("ContentType").IsModified = false;
                //    db.Entry(doc).State = EntityState.Modified;
                //    db.SaveChanges();
                //    return Json(new[] { doc }.ToDataSourceResult(request, ModelState));
                //}
                //else
                //{
                //    return Json(db.Documents.ToList());
                //}

                //Note: This method is using a second copy of the documents table that has only one small row. When using the 
                // actual documents table in this method, errors occurred:
                // "Exception message: Error during serialization or deserialization using the JSON 
                //  JavaScriptSerializer. The length of the string exceeds the value set on the maxJsonLength property."
                // This method (UpdateDocumentORIG) is not doing any actual work but needs to exist for the "Edit" command in the documents grid.
                // The method that does the actual update (UpdateDocument, below) was rewritten to use a proc to get around the issue 
                // of the file data value being null when updating inline from the grid. Now the grid also calls a 2nd action method
                // using the grid's "Update" event, calling the action method below via ajax on the grid page.

                JsonResult result = Json(db.Documents.ToList());
                //JsonResult result = Json(db.DocumentPlaceholders.ToList());
                result.MaxJsonLength = 2147483644;
                return result;
                //return Json(db.Documents.ToList());
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // UPDATE: Document V2
        [HttpPost]
        public ActionResult UpdateDocument(DocumentDetails data)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            string updateResponse = "";
            int userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                updateResponse = context.uspUpdateDocument(data.DocumentID, data.Name, data.Filename, data.MenuSequence, data.IsActive, userid, data.Description, data.Divider).FirstOrDefault();
            }
            return Json(updateResponse, JsonRequestBehavior.AllowGet);
        }

        public class DocumentDetails
        {
            public int DocumentID { get; set; }
            public string Name { get; set; }
            public string Filename { get; set; }
            public byte MenuSequence { get; set; }
            public bool IsActive { get; set; }
            public int UpdateBy { get; set; }
            public string Description { get; set; }
            public bool Divider { get; set; }
        }

        // ADD: Document  
        public ActionResult AddDocument([DataSourceRequest] DataSourceRequest request, Document doc)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                if (ModelState.IsValid)
                {
                    db.Documents.Add(doc);
                    db.SaveChanges();
                    return Json(new[] { doc }.ToDataSourceResult(request, ModelState));
                }
                else
                {
                    return Json(db.Documents.ToList());
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        // DELETE: Document  
        public ActionResult DeleteDocument([DataSourceRequest] DataSourceRequest request, Document doc)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                Document document = db.Documents.Find(doc.DocumentID);
                if (document == null)
                {
                    return Json("Document Not Found");
                }

                db.Documents.Remove(document);
                db.SaveChanges();
                return Json(db.Documents.ToList());
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        public ActionResult zWS()
        {
            ViewBag.Message = "";
            int uid = Convert.ToInt32(Session["USER"]);
            if (Session["AUTH"] != null)
            {
                if (Session["AUTH"].ToString() == "True")
                {
                    var amilED = new AmilED();
                    string domainKey = amilED.Decrypt(System.Web.Configuration.WebConfigurationManager.AppSettings["DomainKey"].ToString(), System.Web.Configuration.WebConfigurationManager.AppSettings["DomainS1"].ToString());
                    if (domainKey.Contains(Session["USERNAME"].ToString().ToUpper()))
                    {
                        return View();
                    }
                    else
                    {
                        return RedirectToAction("Login", "Home");
                    }
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }


        public ActionResult ReadWhatever([DataSourceRequest] DataSourceRequest request, string q)
        {
            var _q = string.IsNullOrEmpty(q) ? "SELECT ERROR = 'Please input a valid query.(3612)'" : q;
            DataTable results = Whatever(_q);
            if (results.Columns.Count == 0 && ErrMsg != "")
            {
                DataTable errResults = Whatever("SELECT ERROR = '" + ErrMsg.Replace("'", "*") + "'");
                return Json(errResults.ToDataSourceResult(request));
            }
            else
            {
                return Json(results.ToDataSourceResult(request));
            }
        }

        private string ErrMsg = "";

        private DataTable Whatever(string sqlquery)
        {
            var connection = ConfigurationManager.ConnectionStrings["CTV_ConnectionString"].ConnectionString;
            using (var dataAdapter = new SqlDataAdapter(sqlquery, connection))
            {
                var dataTable = new DataTable();
                try
                {
                    dataAdapter.Fill(dataTable);
                    dataAdapter.FillSchema(dataTable, SchemaType.Mapped);
                }
                catch (Exception ex)
                {
                    ErrMsg = ex.Message;
                }
                return dataTable;
            }
        }

        public ActionResult GetWSRequestResponse([DataSourceRequest] DataSourceRequest request)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspGetAmilWSRequestResponse_Result> records = context.uspGetAmilWSRequestResponse().ToList();
                DataSourceResult result = records.ToDataSourceResult(request);
                return Json(result);
            }
        }

        public ActionResult GetWSExceptions([DataSourceRequest] DataSourceRequest request)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspGetAmilWSExceptions_Result> records = context.uspGetAmilWSExceptions().ToList();
                DataSourceResult result = records.ToDataSourceResult(request);
                return Json(result);
            }
        }

        public ActionResult GetWSGlosasInProcess([DataSourceRequest] DataSourceRequest request)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                List<uspGetAmilWSGlosasInProcess_Result> records = context.uspGetAmilWSGlosasInProcess().ToList();
                DataSourceResult result = records.ToDataSourceResult(request);
                return Json(result);
            }
        }

        [HttpPost]
        public int Add()
        {
            return 211;
        }

        [HttpPost]
        public ActionResult GetRuleCountSummary()
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var ruleCountSummary = context.uspGetRuleCountSummary().ToList();
                return Json(ruleCountSummary, JsonRequestBehavior.AllowGet);
            }
        }

        public void addActivityEvent(Int32 UserID, string Event, string Comment)
        {
            string _sessionID = Session.SessionID.ToString();
            try
            {
                using (CTV_AmilEntities context = new CTV_AmilEntities())
                {
                    string addActivityEventResult = context.uspAddActivityEvent(UserID, Event, Comment, _sessionID).FirstOrDefault();
                    //return addActivityEventResult;
                }
            }
            catch (Exception ex)
            {
                //add future error logging here.
                //return "ERROR: " + ex.Message;
            }
        }

        [HttpPost]
        public ActionResult GetDecisionValues(DecisionParams data)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var DecisionValues = context.uspGetDecisionValues(data.DetailIDs, data.ClaimheaderID, data.Culture).FirstOrDefault();
                return Json(DecisionValues, JsonRequestBehavior.AllowGet);
            }
        }

        public class DecisionParams
        {
            public string DetailIDs { get; set; }
            public long ClaimheaderID { get; set; }
            public string Culture { get; set; }
        }

        [HttpPost]
        public ActionResult GetNewNextClaim(NextClaimParams data)
        {
            int userid = Convert.ToInt32(Session["USER"]);
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var ClaimID = context.uspGetNewNextClaim(userid, data.DetailIDs, data.ClaimheaderID).FirstOrDefault();
                return Json(ClaimID, JsonRequestBehavior.AllowGet);
            }
        }

        public class NextClaimParams
        {
            public string DetailIDs { get; set; }
            public long ClaimheaderID { get; set; }

        }

        [HttpPost]
        public ActionResult CheckForCodGlosaItem(string ClaimDetailIDs)
        {
            using (CTV_AmilEntities context = new CTV_AmilEntities())
            {
                var ClaimID = context.uspCheckForCodGlosaItem(ClaimDetailIDs).FirstOrDefault();
                return Json(ClaimID, JsonRequestBehavior.AllowGet);
            }
        }


    }
}