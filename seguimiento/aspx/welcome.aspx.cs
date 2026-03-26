using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using wlibrary1;

namespace seguimiento.aspx
{
    public partial class welcome : System.Web.UI.Page
    {
        DataTable dt, aux1, aux2;
        String error;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsPostBack)
                {
                    if (cmd.Value == "guardar") guardar();
                }
                else
                {
                    if (Request.QueryString["id"] != null)
                    {
                        String tic = "";
                        int i;
                        ident.Value = Request.QueryString["id"];
                        if (get_dato("select * from Ttickets8 where id='" + ident.Value + "'"))
                        {
                            for (i = 0; i < dt.Columns.Count; i++) tic += dt.Rows[0][i] + "%&";
                            tic = tic.Substring(0, (tic.Length - 2));
                        }
                        ticket.Value = tic;
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        protected void pedazo1()
        {
            try
            {
                String cad = "";
                int i, j, z = 1;

                String[] pedazos1 = Regex.Split(ticket.Value, "%&");

                string lo = "select * from Tpreguntas2 where marca='" + pedazos1[6] + "' and tipo='" + pedazos1[8] + "' order by posicion";

                if (get_dato("select * from Tpreguntas2 where marca='" + pedazos1[6] + "' and tipo='" + pedazos1[8] + "' order by posicion"))
                {
                    aux1 = dt.Copy();
                    for (i = 0; i < aux1.Rows.Count; i++)
                    {
                        cad += "<fieldset class=' question-fieldset' data-radio-button-group='' >\n";
                        cad += "<h4 id='question-title-816018084' class='question-title-container'>\n";
                        cad += "<span class='required-asterisk notranslate'>*</span>\n";
                        cad += "<span class='question-number notranslate'>" + aux1.Rows[i][3].ToString() + ".&nbsp;</span>\n";
                        cad += "<span class='user-generated notranslate'>" + aux1.Rows[i][4].ToString() + "</span>\n\n";
                        cad += "</h4>";

                        if (get_dato("select * from Ttiposresp2 where clave='" + aux1.Rows[i][5].ToString() + "' order by posicion"))
                        {
                            aux2 = null;
                            aux2 = dt.Copy();

                            for (j = 0; j < aux2.Rows.Count; j++)
                            {
                                if (aux2.Rows[j][1].ToString() == "comen")
                                {
                                    cad += "<textarea name='rc" + adecuar(z.ToString()) + "' rows='2' cols='20' id='rc" + adecuar(z.ToString()) + "' style='height:78px;resize:none;'></textarea><br />\n\n";
                                }
                                else if ((aux2.Rows[j][1].ToString() == "10b") || (aux2.Rows[j][1].ToString() == "y/n"))
                                {
                                    cad += "<div id='answer" + z + "' class='answer-option-cell'>\n";
                                    cad += "<div data-sm-radio-button='' class='radio-button-container'>\n";
                                    if (j == 0) cad += "<input id='r" + adecuar(z.ToString()) + "' name='q" + aux1.Rows[i][3].ToString() + "' type='radio' value='" + aux2.Rows[j][4] + "' checked />\n";
                                    else cad += "<input id='r" + adecuar(z.ToString()) + "' name='q" + aux1.Rows[i][3].ToString() + "' type='radio' value='" + aux2.Rows[j][4] + "' />\n";
                                    cad += "<span style='color: #008000;'><strong>&nbsp;&nbsp;" + aux2.Rows[j][4] + "</strong></span>\n";
                                    cad += "</div></div>\n\n";
                                }

                                z++;
                            }
                        }

                        cad += "</fieldset>\n\n\n\n";
                    }

                    Response.Write(cad);
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private String adecuar(string valor)
        {
            if (valor.Length < 2) return "0" + valor;
            else return valor;
        }

        private void guardar()
        {
            try
            {
                int i;
                String laenc = "", valores;

                String[] elticket = Regex.Split(ticket.Value, "%&");
                String[] encuesta = Regex.Split(data.Value, "&");

                for (i = 0; i < 20; i++)
                {
                    if (i < encuesta.Length) laenc += "'" + encuesta[i] + "',";
                    else laenc += "'',";
                }

                wfunciones1 obj = new wfunciones1();

                valores = "'" + elticket[2] + "','" + elticket[3] + "','" + elticket[6] + "','" + elticket[7] + "','" + elticket[8] + "'," + laenc + "'" + DateTime.Now.ToString("dd/MM/yyyy") + "','" + DateTime.Now.ToString("HH:mm") + "'";

                if (obj.data("insert", "", valores, "Tencuestas2", ""))
                {
                    obj.data("update", "", "status='no'", "ttickets8", "id=" + ident.Value);
                    Response.Redirect("~/aspx/gracias.aspx", false);
                }
                else
                {
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private Boolean get_dato(String cad)
        {
            wfunciones1 obj = new wfunciones1();
            try
            {
                if (obj.show_sql(cad))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        this.dt = null;
                        this.dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }
        }






    }
}