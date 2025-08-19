<%@ Page Language="C#" AutoEventWireup="true" CodeFile="thankyou.aspx.cs" Inherits="customer_scheme_luckydraw_thankyou" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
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
            background-size: cover;
            font-family: 'Roboto Condensed', sans-serif;
        }


        a {
            text-decoration: none;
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
    </style>
    <style>
        .box_thakyou {
            background: #fff;
            border-radius: 30px;
            max-width: 400px;
            height: 350px;
            margin: 10% auto;
            box-shadow: rgba(0, 0, 0, 0.25) 0px 25px 50px -12px;
        }

            .box_thakyou .top {
                border-radius: 30px 30px 0 0;
                background: #eb262d;
                padding: 30px;
            }

        .bottom {
            font-size: 48px;
            text-transform: uppercase;
            padding: 30px;
            margin-top: 28px;
            font-weight: bold;
        }
    </style>

    <script src="assets/jquery.min.js"></script>
    <script src="assets/bootstrap.min.js"></script>
    <script src="assets/jquery.incremental-counter.js"></script>
    <script>
        $(".incremental-counter").incrementalCounter();
    </script>
</head>
<body class="" id="style-scroll">
    <form id="form1" runat="server">
        <div>
            <div class="container text-center">
                <div class="box_thakyou">
                    <div class="top">

                        <img src="images/check.png" alt="">
                    </div>
                    <div class="bottom">
                        thank you
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
