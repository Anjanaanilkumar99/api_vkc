using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

//using System.ServiceModel.Channels;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class api_country_add : System.Web.UI.Page
{
    Country_DAL cc = new Country_DAL();
    SafeSqlLiteral safesql = new SafeSqlLiteral();
    string json;
    static string querry;
    protected void Page_Load(object sender, EventArgs e)
    {
        // chk_tocken();

        insert();
    }
    public void chk_tocken()
    {
        CommFuncs CommFuncs = new CommFuncs();

        string id = "";
        if (Request.Headers["Authorization"] != null)
        {
            id = CommFuncs.get_tocken_details(Request.Headers["Authorization"].ToString().Replace("Bearer ", ""));
        }


        if (id == "Oops! Tocken Expired!")
        {
            json = "{'status':false,'Message' :'Oops! Tocken Expired!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
        else if (id != "")
        {

        }
        else
        {
            json = "{'status':false,'Message' :'Oops! Unauthorised Access!'}";
            json = json.Replace("'", "\"");
            Response.ContentType = "application/json";
            Response.StatusCode = 403;
            Response.Write(json);
            Response.End();
            return;
        }
    }

    public class ProductData
    {
        public string productname;
        public string artno;
        public int category;
        public string category_sapcode;
        public int construction;
        public int brand;
        public string brand_sapcode;
        public List<AttributeData> attributes;
    }

    public class AttributeData
    {
        public int color;
        public string color_sapcode;
        public int size;
        public string size_sapcode;
        public int subcategory;
        public string mrp;
        public string image1;
        public string image2;
        public string image3;
        public string image4;
        public string image5;
        public string state;
    }

    public void insert()
    {
        var bodyStream = new StreamReader(HttpContext.Current.Request.InputStream);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        var bodyText = bodyStream.ReadToEnd();

        List<ProductData> productList = JsonConvert.DeserializeObject<List<ProductData>>(bodyText);
        string json = "";

        foreach (var product in productList)
        {
            // Insert into tbl_catlog_product
            querry = "INSERT INTO tbl_catlog_product (name, art_no, category_id, construction_id, brand_id, addedon) " +
                     "VALUES ('" + product.productname + "', '" + product.artno + "', 1, 1, 1, GETDATE());";

            cc.Insert(querry);  // Execute insert query

            // Retrieve the last inserted ID
            querry = "SELECT TOP 1 id FROM tbl_catlog_product ORDER BY id DESC";
            DataSet dss = cc.joinselect(querry);

            if (dss.Tables[0].Rows.Count > 0)
            {
                int productId = Convert.ToInt32(dss.Tables[0].Rows[0]["id"]); // Get last inserted product ID

                foreach (var attr in product.attributes)
                {
                    // Insert into tbl_catlog_product_attribute using retrieved productId
                    querry = "INSERT INTO tbl_catlog_product_attribute (product_id, color_id, color_sap, size_id, size_sap, subcategory_id, mrp, image1, image2, image3, image4, image5, state) " +
                             "VALUES (" + productId + ", 1, '" + attr.color_sapcode + "', 1, '" + attr.size_sapcode + "', " +
                             "1, '" + attr.mrp + "', '" + attr.image1 + "', '" + attr.image2 + "', '" + attr.image3 + "', " +
                             "'" + attr.image4 + "', '" + attr.image5 + "', '" + attr.state + "');";

                    cc.Insert(querry);
                }

                json = "{'status':true,'Message' :'Success.'}";
            }
            else
            {
                json = "{'status':false,'Message' :'Oops! Something went wrong'}";
            }
        }

        json = json.Replace("'", "\"");
        Response.ContentType = "application/json";
        Response.Write(json);
        Response.End();


    }
}