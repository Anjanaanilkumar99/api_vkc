<%@ Page Language="C#" AutoEventWireup="true" CodeFile="winners.aspx.cs" Inherits="customer_scheme_luckydraw_winners" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <!-- style -->
    <link rel="stylesheet" href="lucky/animate/animate.css">
    <link rel="stylesheet" href="lucky/jquery-ui.css">
    <link rel="stylesheet" href="lucky/bootstrap.css">
    <link rel="stylesheet" href="lucky/style.css">
    <!-- font -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Roboto+Condensed:ital,wght@0,300;0,400;0,700;1,300;1,400&display=swap" rel="stylesheet">
    <!-- font -->
</head>
<body>
    <form id="form1" runat="server">
          <input id="hf_scheme" runat="server" value="" type="hidden" />
        <input id="hf_draw" runat="server" value="" type="hidden" />
        <div>
            <div class="text-center">
                <h3 class="clshead">Winners</h3>
            </div>
            <ul class="pricelist_panel">
                <asp:Literal ID="ltl_content" runat="server"></asp:Literal>



                <div style="clear:both;"><a href="../luckydraw_list.aspx" style="color:#fff;background-color:#000;padding:10px 20px;text-decoration:none;border-radius:10px;">Back To Home</a></div>

                <%--<li>
                    <div class="price_box text_flip">
                        <img src="lucky/all-price/bike.png" alt="">
                        <div class="footer text-center">
                            <h3>1xHero Passion Pro</h3>
                            <div class="coupon_code">
                                Coupon Code               
                            </div>
                            <ol class="coupon_list">
                                <li>KL/0000120</li>
                            </ol>
                        </div>
                    </div>
                </li>--%>

                <%--<li>
                    <div class="price_box text_flip">
                        <img src="lucky/all-price/Artboard30@3x(1).png" alt="">
                        <div class="footer text-center">
                            <h3>1xHero Passion Pro</h3>
                            <div class="coupon_code">
                                Coupon Code
               
                            </div>

                            <ol class="coupon_list">
                                <li>KL/0000120</li>

                            </ol>


                        </div>
                    </div>
                </li>
                <li>
                    <div class="price_box text_flip">
                        <img src="lucky/all-price/bike.png" alt="">
                        <div class="footer text-center">
                            <h3>1xHero Passion Pro</h3>
                            <div class="coupon_code">
                                Coupon Code
               
                            </div>

                            <ol class="coupon_list">
                                <li>KL/0000120</li>

                            </ol>


                        </div>
                    </div>
                </li>


                <li>
                    <div class="price_box text_flip">
                        <img src="lucky/all-price/bike.png" alt="">
                        <div class="footer text-center">
                            <h3>1xHero Passion Pro</h3>
                            <div class="coupon_code">
                                Coupon Code
               
                            </div>

                            <ol class="coupon_list">
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                            </ol>


                        </div>
                    </div>
                </li>

                <li>
                    <div class="price_box text_flip">
                        <img src="lucky/all-price/bike.png" alt="">
                        <div class="footer text-center">
                            <h3>1xHero Passion Pro</h3>
                            <div class="coupon_code">
                                Coupon Code
               
                            </div>

                            <ol class="coupon_list">
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                            </ol>


                        </div>
                    </div>
                </li>

                <li class="cl6">
                    <div class="price_box text_flip">
                        <img src="lucky/all-price/bike.png" alt="">
                        <div class="footer text-center">
                            <h3>1xHero Passion Pro</h3>
                            <div class="coupon_code">
                                Coupon Code
               
                            </div>

                            <ol class="coupon_list">
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                            </ol>


                        </div>
                    </div>
                </li>
                <li class="cl7">
                    <div class="price_box text_flip">
                        <img src="lucky/all-price/bike.png" alt="">
                        <div class="footer text-center">
                            <h3>1xHero Passion Pro</h3>
                            <div class="coupon_code">
                                Coupon Code
               
                            </div>

                            <ol class="coupon_list">
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                                <li>KL/0000120</li>
                            </ol>


                        </div>
                    </div>
                </li>--%>
            </ul>
        </div>
    </form>
</body>
</html>
