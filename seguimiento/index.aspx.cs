using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Web.SessionState;
using System.Data;
using System.Data.SqlClient;
using wlibrary1;

namespace seguimiento
{
    public partial class index : System.Web.UI.Page
    {
        DataTable dt;
        String error, id;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
            }
            else
            {
                if ((Request.QueryString["ticket"] == null) || (Request.QueryString["ticket"] == "")) return;
                else
                {
                    if (acces_me(Request.QueryString["ticket"]))
                    {
                        FormsAuthentication.RedirectFromLoginPage("invitado", false);
                        Response.Redirect("~/aspx/welcome.aspx?id=" + id, false);
                    }
                    else Response.Redirect("~/aspx/welcome.aspx", true);
                }
            }
        }

        public bool acces_me(String ticket)
        {
            string[] pedazos;
            string lsec, lmin, lhor, ldia, lmes, tshow;

            try
            {
                pedazos = ticket.Split(':');
                lsec = adecuar((int.Parse(pedazos[0]) - 3));
                lmin = adecuar((int.Parse(pedazos[1]) / 3));
                lhor = adecuar((int.Parse(pedazos[2]) - 4));
                ldia = adecuar((int.Parse(pedazos[3]) + 1));
                lmes = adecuar((int.Parse(pedazos[4]) - 8));
                tshow = ldia + "-" + lmes + "-" + DateTime.Now.Year.ToString() + "&" + lhor + ":" + lmin + ":" + lsec;

                if (get_dato("select * from Ttickets8 where tshow='" + tshow + "' and status='si'"))
                {
                    id = dt.Rows[0][0].ToString();
                    dt.Dispose();
                    return true;
                }
                else
                {
                    Response.Write(error);
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                return false;
            }
        }

        private String adecuar(int valor)
        {
            if (valor.ToString().Length < 2) return "0" + valor.ToString();
            else return valor.ToString();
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