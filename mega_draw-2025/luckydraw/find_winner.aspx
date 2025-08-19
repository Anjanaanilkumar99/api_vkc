<%@ Page Language="C#" AutoEventWireup="true" CodeFile="find_winner.aspx.cs" Inherits="customer_scheme_luckydraw_find_winner" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="Pragma" content="no-cache">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="Description" content="VKC">
    <meta name="google-site-verification" content="" />
    <title>VKC Lucky Draw</title>
    <meta name="robots" content="noindex,nofollow">


    <meta name="description" content="">
    <link rel="apple-touch-icon" sizes="180x180" href="assets/img/favicon/apple-touch-icon.png">
    <link rel="icon" type="image/png" sizes="32x32" href="assets/img/favicon/favicon-32x32.png">
    <link rel="icon" type="image/png" sizes="16x16" href="assets/img/favicon/favicon-16x16.png">
    <link rel="manifest" href="assets/img/favicon/site.webmanifest">

    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/bootstrap.min.css">
    <link rel="stylesheet" href="assets/plugin/animate/animate.css">
    <link rel="stylesheet" href="assets/css/line-icons.css">

    <!-- swipe slider -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Roboto+Condensed:ital,wght@0,300;0,400;0,700;1,300;1,400&display=swap" rel="stylesheet">

    <style>
        html {
            height: 100%;
        }

        body {
            background: #fff;
            /* Permalink - use to edit and share this gradient: https://colorzilla.com/gradient-editor/#fff7f7+0,e5e5e5+97 */
            background: rgb(255,247,247); /* Old browsers */
            background: -moz-radial-gradient(center, ellipse cover, rgba(255,247,247,1) 0%, rgba(229,229,229,1) 97%); /* FF3.6-15 */
            background: -webkit-radial-gradient(center, ellipse cover, rgba(255,247,247,1) 0%,rgba(229,229,229,1) 97%); /* Chrome10-25,Safari5.1-6 */
            background: radial-gradient(ellipse at center, rgba(255,247,247,1) 0%,rgba(229,229,229,1) 97%); /* W3C, IE10+, FF16+, Chrome26+, Opera12+, Safari7+ */
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#fff7f7', endColorstr='#e5e5e5',GradientType=1 ); /* IE6-9 fallback on horizontal gradient */
            font-family: 'Roboto Condensed', sans-serif;
        }


        a {
            text-decoration: none;
        }

            a:hover {
                color: #fff;
                text-decoration: none;
            }

        .logo {
            margin-top: 20px;
            margin-bottom: 30px;
        }

        .btn-lucky {
            background: #eb262d;
            padding: 15px 30px;
            border-radius: 30px;
            color: #fff;
            text-transform: uppercase;
            font-weight: bold;
            letter-spacing: 1px;
            box-shadow: rgba(50, 50, 93, 0.25) 0px 6px 12px -2px, rgba(0, 0, 0, 0.3) 0px 3px 7px -3px;
        }

        .price_name {
            background: #ec282d;
            padding: 11px 50px;
            font-size: 18px;
            border-radius: 21px;
            color: #fff;
        }

        .text_1 {
            margin-top: 28px;
            font-size: 35px;
            font-weight: bold;
            margin-bottom: 20px;
        }


        a:hover {
            color: #fff;
            text-decoration: none;
        }

        .btn-lucky {
            background: #eb262d;
            padding: 15px 30px;
            border-radius: 30px;
            color: #fff;
            text-transform: uppercase;
            font-weight: bold;
            letter-spacing: 1px;
            box-shadow: rgba(50, 50, 93, 0.25) 0px 6px 12px -2px, rgba(0, 0, 0, 0.3) 0px 3px 7px -3px;
        }









        .flip-vertical-right {
            -webkit-animation: flip-vertical-right 2s ease-in infinite alternate;
            animation: flip-vertical-right 2s ease-in infinite alternate;
        }

        @-webkit-keyframes flip-vertical-right {
            0% {
                -webkit-transform: rotateY(0);
                transform: rotateY(0);
            }

            100% {
                -webkit-transform: rotateY(180deg);
                transform: rotateY(180deg);
            }
        }

        @keyframes flip-vertical-right {
            0% {
                -webkit-transform: rotateY(0);
                transform: rotateY(0);
            }

            100% {
                -webkit-transform: rotateY(180deg);
                transform: rotateY(180deg);
            }
        }

        .btn_find img {
            transform: translateY(0px);
            transition: ease-in 0.3s;
        }

            .btn_find img:hover, .btn_find img:focus, .btn_find img:active {
                transition: ease-in 0.3s;
                transform: translateY(4px);
            }

        .lucky_ope {
            opacity: 0.1;
        }

        .luckY-count {
            position: absolute;
            top: 40%;
            left: 10%;
            right: 10%;
            margin: 0 auto;
        }

        .coupons {
            margin: 0;
            padding: 0;
            float: left;
            width: 100%;
            margin-top: 30px;
        }

            .coupons li {
                display: inline-block;
            }

                .coupons li span {
                    background: #dfdfdf;
                    margin: 5px;
                    border-radius: 10px;
                    padding: 10px 15px;
                    color: #040404;
                    font-size: 17px;
                    display: block;
                }

        .img_cong {
            width: 300px;
        }

        @media only screen and (max-width: 960px) {
            .price {
                width: 400px;
            }

            .logo {
                margin-top: 50px;
                margin-bottom: 30px;
            }

            .text_1 {
                font-size: 25px;
            }

            .price_name {
                font-size: 18px;
                padding: 11px 30px;
            }
        }

        @media only screen and (max-width: 460px) {
            .price {
                width: 80%;
            }
        }
    </style>


    <style>
        .incremental-counter .num {
            background: #f8f8f8 none repeat scroll 0 0;
            border: 1px solid #fff;
            border-radius: 4px;
            color: #00aae6;
            display: inline-block;
            height: 64px;
            line-height: 62px;
            margin: 0 4.5px;
            position: relative;
            text-align: center;
            top: -1px;
            width: 50px;
            font-size: 45px;
            font-size: 3.72625em;
            font-weight: 700;
            box-shadow: 0 2px 3px rgba(0, 0, 0, 0.45);
            font-family: "Open Sans", Arial, Helvetica, sans-serif;
        }

            .incremental-counter .num::before {
                background: #00aae6;
                content: "";
                display: block;
                height: 1px;
                left: -1px;
                margin: -0.5px 0 0;
                position: absolute;
                right: -1px;
                top: 50%;
                width: auto;
            }
    </style>
    <script src="assets/jquery.min.js"></script>
    <script src="assets/bootstrap.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
    <script src="assets/jquery.incremental-counter.js"></script>
    <script>
        $(".incremental-counter").incrementalCounter();
    </script>
    <script type="text/javascript">
        function openModal() {
            //alert();
            $('#staticBackdrop').modal('show');
        };
    </script>
    <script type="text/javascript">
        function preventMultipleSubmissions() {
            $('#<%=btn_submit.ClientID %>').prop('disabled', true);
        }
        window.onbeforeunload = preventMultipleSubmissions;
    </script>
</head>
<body class="" id="style-scroll">
    <form id="form1" runat="server">
        <input id="hf_scheme" runat="server" value="" type="hidden" />
        <input id="hf_draw" runat="server" value="" type="hidden" />
        <div>


            <div class="container text-center">
                <div>
                    <!-- <img class="logo" src="images/logo.png" alt=""> -->

                    <h1 class="text_1">  <asp:Label ID="lbldrw" runat="server" /></h1>
                    <div style="margin-bottom: 40px;">
                        <span class="price_name">
                            <asp:Label ID="lbl_prizename" runat="server" /></span>
                    </div>
                    <div>

                        <asp:Label ID="lbl_prizeimage" runat="server" />


                        <!-- <div class="incremental-counter luckY-count" data-value="1000"></div> -->

                    </div>

                    <div style="margin-top: 3em;">
                        <asp:LinkButton ID="btn_submit" runat="server" OnClick="btn_submit_Click" class="btn_find"><img src="images/button.png" alt=""></asp:LinkButton>
                        <%--<a href="" class="btn_find"> <img src="images/button.png" alt=""></a>--%>

                        <!-- <a class="btn-lucky" href="">week 1 lucky draw</a> -->
                    </div>
                </div>
            </div>

            <%--   <button type="button" class="btn btn-primary" data-toggle="modal" data-target="#staticBackdrop">
                Launch static backdrop modal
            </button>--%>
            <style>
                .lg_model .modal-dialog {
                    max-width: 700px;
                }
            </style>
            <!-- Modal -->
            <div class="modal fade lg_model" id="staticBackdrop" data-keyboard="false" data-backdrop="static" tabindex="-1" role="dialog" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                <div class="modal-dialog" role="document">
                    <div class="modal-content">


                        <div class="modal-body text-center">
                            <img class="img_cong" src="images/riLnyykoT.gif" alt="">
                            <h3 style="font-size: 35px; color: #28a745;">Congratulations 

                            </h3>
                            <div style="font-size: 28px;">
                                Winner for
                                <asp:Label ID="lbl_prizename_modal" runat="server" />
                                is
                            </div>

                            <ul class="coupons">
                                <asp:Literal ID="ltl_winners" runat="server" />


                            </ul>
                        </div>
                        <div class="modal-footer">

                            <a class="btn-lucky" href="find_winner.aspx">Next</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>






</body>
</html>
