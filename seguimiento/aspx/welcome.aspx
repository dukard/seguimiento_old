<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="welcome.aspx.cs" Inherits="seguimiento.aspx.welcome" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link type="text/css" rel="stylesheet" href="../css/estilo1.css" />
    <link type="text/css" rel="stylesheet" href="../css/estilo2.css" />
    <link id="themeCssLink" rel="stylesheet" href="../css/estilo3.css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $(".answer-option-cell").click(evento);
            //$("[id^='comen']").width((((screen.width) * 73) / 100));
            $("[id^='rc']").width(500);
            $("[id^='rc']").height(78);
        }

        function evento() {
            var cadena = $(this).attr("id").substr(6);
            if (cadena.length < 2) cadena = "0" + cadena;
            $("#r" + cadena).attr("checked", true);
        }

        function evento2() {
            var i,cad="";

            for (i = 1; i < 21; i++) {                
                if (typeof $("input:radio[name=q" + i + "]:checked").val() == "undefined") {
                    if (typeof $("[id^='rc" + adecuar(i) + "']").val() == "undefined") {
                    }
                    else {
                        cad += $.trim($("[id^='rc" + adecuar(i) + "']").val()) + "&";
                    }
                }
                else {
                    cad += $.trim($("input:radio[name=q" + i + "]:checked").val()) + "&";
                }                
            }
                     
            cad=cad.substr(0,(cad.length-1));
            $("#cmd").val("guardar");
            $("#data").val(cad);
            document.forms[0].submit();
        }

        function adecuar(valor) {
            if (valor.toString().length < 2) return "0" + valor;
            else return valor;
        }

    </script>
</head>
<body class="translate step2 basic modern-browser smartling-es sticky" id="create" style="margin-top: 87px;">
    <div class="content-wrapper">  
    <article class="survey-page survey-page-white">
    <header class="survey-page-header">
    <div class="survey-title-container clearfix survey-title-align-left has-survey-title" title="">        
            <table role="presentation" class="survey-title-table table-reset">
                <tbody>
                    <tr>
                        <td class="survey-title-cell">
                                <h1 class="survey-title user-generated notranslate">
                                    <span class="title-text">
                                        Servicio VW Gonzalitos
                                    </span>
                                </h1>
                            </td>                        
                    </tr>
                </tbody>
            </table>
    </div>

    <div class="page-title-container clearfix">
            <div class="notranslate">
                <h2 class="page-title-wrapper clearfix">
                    <span class="page-number">
                    </span>
                    <span class="page-title user-generated">                    
                        <span style="color: #000080;"><strong>Agradecemos su visita que realizo a nuestro taller.</strong></span>                    
                    </span>
                </h2>
            </div>
    </div>

        </header>
        <section class="survey-page-body">            
        
        <div class="questions clearfix ui-sortable">
        <div class="question-row clearfix">
        <div data-question-type="presentation_image" class="question-container">
        <div id="question-field-816033652" data-qnumber="1" data-question-id="816033652" class="question-presentation-image qn question image">
            <img class="user-generated notranslate" src="../img/cabeza.jpg" alt="" />
        </div>
        </div></div></div>
        
        </section>
     
</article>
</div>

          <br /><br /><br />
              
    <div id="pageid-205902908" class="page">
    <article class="survey-page survey-page-white">
        <header class="survey-page-header">
    <div class="survey-title-container clearfix survey-title-align-left has-survey-title " title="">
        
            <table role="presentation" class="survey-title-table table-reset">
                <tbody>
                    <tr>                     
                        
                            <td class="survey-title-cell">
                                <h1 class="survey-title user-generated notranslate">
                                    <span class="title-text">
                                        Encuesta
                                    </span>
                                </h1>
                            </td>
                    </tr>
                </tbody>
            </table>
    </div>

        </header>
        <section class="survey-page-body">
            <div class="progress-container hide"></div>
                <div class="indicators pageIndicators">
                    <a class="page-skip-logic" title="Lógica de exclusión de páginas aplicada" data-help="page-skip-indicator"><span class="notranslate">«</span></a> <a class="page-random hasFont2" title="Distribución al azar de páginas aplicada" data-help="page-random-indicator"><span class="notranslate">D</span></a> <a class="page-block hasFont2" title="Página en bloque" data-help="page-block-indicator"><span class="notranslate">E</span></a>
                </div>

            <h3 class="page-subtitle editable user-generated notranslate">
                <span><div style="text-align: right;"><strong><span style="color: #000080;">Con base a su experiencia durante la última visita al taller:</span></strong></div></span>
            </h3>

    <form id="form1" runat="server">
    <asp:HiddenField ID="data" runat="server" />
    <asp:HiddenField ID="cmd" runat="server" />
    <asp:HiddenField ID="ident" runat="server" />
    <asp:HiddenField ID="ticket" runat="server" />   
        
    <% pedazo1(); %>
        
        
        <br />
    
        <center>
            <input id="boton" value="Enviar Encuesta" type="button" onclick="evento2();" />    
                </center>
        <br />
    </form>


             </section>
    </article>
    </div>

          
              
    <div id="pageid-205905929" class="page           last-page">
    <article class="survey-page survey-page-white">
        <header class="survey-page-header">
    <div class="survey-title-container clearfix                 survey-title-align-left has-survey-title" title="">
           <table role="presentation" class="survey-title-table table-reset">
                <tbody>
                    <tr>
                            <td class="survey-title-cell">
                                <h1 class="survey-title user-generated notranslate">
                                    <span class="title-text">
                                        Gracias por participar en nuestra encuesta de satisfacción.
                                    </span>
                                </h1>
                            </td>
                    </tr>
                </tbody>
            </table>        
    </div>
        </header>
        
</article>
</div>   
</body>
</html>

