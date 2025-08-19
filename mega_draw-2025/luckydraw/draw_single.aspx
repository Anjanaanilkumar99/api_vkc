<%@ Page Language="C#" AutoEventWireup="true" CodeFile="draw_single.aspx.cs" Inherits="customer_scheme_luckydraw_draw_single" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <!-- style -->
    <link rel="stylesheet" href="lucky/animate/animate.css">
    <link rel="stylesheet" href="lucky/style.css">
    <!-- font -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Roboto+Condensed:ital,wght@0,300;0,400;0,700;1,300;1,400&display=swap" rel="stylesheet">
    <!-- font -->

    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="lucky/animate/wow.js"></script>

    <%--toast message start--%>
    <script src="../../sweetalert/toast/toastr.min.js"></script>
    <link rel="stylesheet" href="../../sweetalert/toast/toastr.min.css">
    <script src="../../sweetalert/toast/toast.js"></script>
    <%--toast message end--%>

    <script>
        $(document).ready(function () {
            //StartCounter();
        });

        function vv(d) {

            let $randomnbr = $('.nbr'),
                $timer = 60,
                $it,
                $change,
                $index,
                $data = 0,
                $letters = [$(".l1").html(), $(".l2").html()];
            //$letters = [$(".l1").html(),$(".l2").html()];

            $randomnbr.each(function () {
                $change = Math.round(Math.random() * 100);
                $(this).attr('data-change', $change)
            });

            function random() {
                //var characters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
                var ff = $("[id*=hf_state_code]").val();
                var characters = ff.split(',');
                var charactersLength = characters.length;
                return characters[Math.floor(Math.random() * charactersLength)]
                //return characters.charAt(Math.floor(Math.random() * charactersLength));;//Math.round(Math.random() * 9);
            }

            function select() {
                return Math.round(Math.random() * $randomnbr.length + 1);
            }

            $('.nbr').on('DOMSubtreeModified', function () {
                var a = $(".nbr").html();

                $('.l1').html(a.substr(0, 1));
                $('.l2').html(a.substr(1, 1));
            })


            function value() {
                var a = random();
                var randomIndex = select();
                $('.nbr:nth-child(' + randomIndex + ')').html('' +a + '');
                $('.nbr:nth-child(' + randomIndex + ')').attr('data-number', $data);

                $data++;
                //alert("aa");
                $randomnbr.each(function () {

                    if (parseInt($(this).attr('data-number')) > parseInt($(this).attr('data-change'))) {
                        $index = $('.ltr').index(this);
                        $(this).html($letters[$index]);
                        $(this).removeClass('nbr');
                        cv();
                    }
                    else {
                        $('.l1').html(a.substr(0, 1));
                        $('.l2').html(a.substr(1, 1));
                    }
                });

                // Add a condition to clear interval if needed
                //if ($data >= 100) { // example condition: stop after 10 iterations
                //    clearInterval($it); // Stop the interval
                //}

            }

            function cv() {
                //alert(d.substr(0, 1));
                $('.l1').html(d.substr(0, 1));
                $('.l2').html(d.substr(1, 1));
                return;
            }

            
            it = setInterval(value, $timer);
        }

        function StartCounter(d, couponlength) {

            //if ($("[id*=hf_state_count]").val() != "1") {//more than 1 state the state code also rotate
            //    vv();
            //}


            vv(d);

            $('.count').show();
            $('.count').each(function () {
                $(this).prop('Counter', 1000000000).animate({
                    Counter: $(this).text()
                }, {
                    duration: 5000,
                    easing: 'swing',
                    step: function (now) {
                        var val = Math.ceil(now);
                        //alert(val);
                        val = val.toString().substr(-couponlength);
                        val = ('' + val).slice(-couponlength);
                        //val = ('0000000000' + val).slice(-couponlength);
                        
                        var chars = $.trim(val).split("");
                        chars = '<span class="num">' + chars.join('</span><span class="num">') + '</span>';
                        $(this).html(chars);
                        //alert(chars);
                    },
                    complete: function () {
                        //$(".num1").addClass("text_flip");
                        //$(".num").addClass("text_flip");
                    }
                });
            });
            setTimeout(function () {
                finish(d);
            }, 5100);
        }

        function finish(d) {
     
            $("[id*=btn_start]").hide();
            $("[id*=btn_processing]").hide();
            $("[id*=btn_next]").show();
            $("[id*=lbl_winners]").text(parseInt($("[id*=lbl_winners]").text()) + 1);
            ToastMessage("success", "Congratulations!!!");
        }

        function Start() {

            $("[id*=btn_start]").hide();
            $("[id*=btn_processing]").show();
            $("[id*=btn_next]").hide();

           

            var prize_id = $("[id*=hf_prize_id]").val();
            var scheme_id = $("[id*=hf_scheme]").val();
            var draw = $("[id*=hf_draw]").val();
            var last_num = $("[id*=txt_last_num]").val();
            
            $.ajax({
                type: "POST",
                url: "draw_single.aspx/Getlist",
                data: '{prize_id:"' + prize_id + '",scheme_id:"' + scheme_id + '",draw:"' + draw + '",last_num:"' + last_num + '"}',
                contentType: "application/json; charset=utf-8",
                //async: "true",
                dataType: "json",
                chache: false,
                success: function OnSuccess(response) {
                    //alert("asd");
                    var Status = response.d.Status;
                    var Message = response.d.Message;
                    var DataTable = response.d.DataTable;
                    var couponlength = response.d.couponlength;

                    if (Status == true) {
                        $("#var1").hide();
                        $("#var").append(DataTable);
                        $("[id*=l1]").html($(".l1").html() + "" + $(".l2").html());

                        var d = $(".l1").html() + "" + $(".l2").html();
                        StartCounter(d, couponlength);
                        $('#carteSoudCtrl2')[0].play();

                    }
                    else {
                        ToastMessage("warning", Message);
                        //alert(Message);

                        $("[id*=btn_start]").show();
                        $("[id*=btn_processing]").hide();
                        $("[id*=btn_next]").hide();
                    }

                },
                failure: function (response) {
                    alert(response.d);
                }
            });


        }

        new WOW().init();

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <input id="hf_prize_id" runat="server" value="" type="hidden" />
          <input id="hf_scheme" runat="server" value="" type="hidden" />
        <input id="hf_draw" runat="server" value="" type="hidden" />
          <input id="hf_state_count" runat="server" value="" type="hidden" />
        <input id="hf_state_code" runat="server" value="" type="hidden" />
         <input id="l1" runat="server" value="" type="hidden" />
         <input id="l2" runat="server" value="KL,TN,WB" type="hidden" />
        <%--  <input id="hf_quantity" runat="server" value="" type="hidden" />
          <input id="hf_draw" runat="server" value="" type="hidden" />--%>
        <div>
            <div class="wrap_right">
                <%--<div class="price">Flowers Top Singer 2 - 5 Families</div>--%>
                <div class="count_lp_outer">
                    <div class="count_lp">
                        <asp:Label ID="lbl_winners" runat="server"></asp:Label>/<asp:Label ID="lbl_weekly_quantity" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
            <%-- <div class="count_lp_outer">
                <div class="count_lp">
                    <asp:Label ID="lbl_weekly_quantity" runat="server"></asp:Label>/<asp:Label ID="lbl_winners" runat="server"></asp:Label></div>
            </div>--%>
            <audio id="carteSoudCtrl2">
                <source src="lucky/countermusic.mp3" type="audio/mpeg">
            </audio>
            <div class="vk-pride-logo">
                   <asp:Label ID="lbl_content" runat="server" />
            </div>
            <div class="inner">
                <div class="loader">
                    
                    <div id="var1"><span class="num1">X</span><span class="num1">X</span><span class="num1">X</span><span class="num1">X</span><span class="num1">X</span><span class="num1">X</span><span class="num1">X</span><span class="num1">X</span><span class="num1">X</span></div>
                    <div id="var"></div>
                </div>
            </div>

            <div class="counter_wraper">

                <div class="lot_outer">
                    <div class="lot_div  wow fadeInUp animate" ata-wow-duration="4s" data-wow-delay=".8s">
                        <div class="text">Enter last Number </div>
                        <div>
                            <input type="text" name="" id="txt_last_num" maxlength="1" autocomplete="off" autofocus>
                        </div>

                    </div>


                </div>
                <%--<div style="text-align: center;">
                    <div class="error">sorry there is no such coupon exist in this combination, try again</div>
                </div>--%>
                <div style="margin-top: 3em; text-align: center;">
                    <div class=" wow fadeInDown animate" ata-wow-duration="4s" data-wow-delay=".8s">
                        <a id="btn_start" class="btn_find" onclick="Start();">
                            <img src="lucky/button.png" alt=""></a>
                        <a id="btn_processing" class="btn_find" style="display: none">
                            <img src="lucky/button-processing.png" alt=""></a>
                        <a id="btn_next" class="btn_find" href="javascript:window.location.reload(true)" style="display: none">
                            <img src="lucky/button-next.png" alt=""></a>
                    </div>


                </div>
                <!-- end -------------------------------------->


                <%--<div class="count_panel-pop" style="display: none;">



                    <!-- end counter -->
                    <div style="margin-top: 3em; text-align: center;">
                        <a id="btn_submit" class="btn_find" href="javascript:__doPostBack("btn_submit","")">
                            <img src="lucky/button-next.png" alt=""></a>



                    </div>
                </div>--%>
            </div>


        </div>
    </form>
</body>
</html>
