using System;
using System.Collections.Generic;

public partial class Controls_AusentismoPart : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
        }
    }

    private void BindData()
    {
        var data = new List<dynamic>
        {
            new { Area = "Operaciones", Tasa = "2.3%" },
            new { Area = "Ventas", Tasa = "1.7%" },
            new { Area = "Tecnología", Tasa = "1.2%" },
            new { Area = "Finanzas", Tasa = "0.9%" }
        };

        rptAusentismo.DataSource = data;
        rptAusentismo.DataBind();
    }
}
