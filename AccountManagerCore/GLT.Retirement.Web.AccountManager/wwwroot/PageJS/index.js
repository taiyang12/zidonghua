
var _menus;
window.onload = function () {
    //$('#loading-mask').fadeOut();
    //定时器每秒调用一次fnDate()
    setInterval(function () {
        fnDate();
    }, 1000); 
}

var onlyOpenTitle = "欢迎使用";//不允许关闭的标签的标题

$(function () {
    //Get();
    GetTopMenu();
    //InitLeftMenu();
    tabClose();
    tabCloseEven();
    $('#tabs').tabs({
        onSelect: function (title) {
            var currTab = $('#tabs').tabs('getTab', title);
            var iframe = $(currTab.panel('options').content);
            //控制切换tabs是否刷新
            //var src = iframe.attr('src');
            //if (src)
            //    $('#tabs').tabs('update', { tab: currTab, options: { content: createFrame(src) } });
            $("#tabs .tabs ").attr("style", "height:33px;line-height:33px");
            $("#tabs .tabs li").find("a:first").attr("style", "height:32px;line-height:32px");
        }
    });

    //addTab("快捷", '/General/Desktop/Des/Main.aspx', 'fa fa-user-o');
})

//js 获取当前时间
function fnDate() {
    var today = new Date(); //新建一个Date对象
    var date = today.getDate();//查询当月日期
    var day = today.getDay();//查询当前星期几
    var month = today.getMonth() + 1;//查询月份
    var year = today.getFullYear();//查询年份  
    var hour = fnW(today.getHours());
    var min = fnW(today.getMinutes());
    var sec = fnW(today.getSeconds());
    var week = "";
    if (day == 0) week = '星期日';
    if (day == 1) week = '星期一';
    if (day == 2) week = '星期二';
    if (day == 3) week = '星期三';
    if (day == 4) week = '星期四';
    if (day == 5) week = '星期五';
    if (day == 6) week = '星期六';

    Time.innerHTML = year + "年" + month + "月" + date + "日 " + week + " " + "(" + hour + ":" + min + ":" + sec + ")";
}
//补位 当某个字段不是两位数时补0
function fnW(num) {
    if (num <= 9) {
        return "0" + num;
    } else {
        return num;
    }
}

function getIcon(menuid) {
    var icon = 'icon ';
    $.each(_menus.menus, function (i, n) {
        $.each(n.menus, function (j, o) {
            if (o.menuid == menuid) {
                icon += o.icon;
            }
        })
    })

    return icon;
}

function find(menuid) {
    var obj = null;
    $.each(_menus.menus, function (i, n) {
        $.each(n.menus, function (j, o) {
            if (o.menuid == menuid) {
                obj = o;
            }
        });
    });

    return obj;
}

function addTab(subtitle, url, icon) {
    if (!$('#tabs').tabs('exists', subtitle)) {
        $('#tabs').tabs('add', {
            title: subtitle,
            content: '<iframe frameborder="0" src="' + url + '" scrolling="auto" style="width:100%; height:100%;overflow:hidden"></iframe>',
            closable: true,
            icon: icon
        });
    } else {
        $('#tabs').tabs('select', subtitle);

        var selTab = $('#tabs').tabs('getSelected');

        $('#tabs').tabs('update', {
            tab: selTab,
            options: {
                content: createFrame(url)
            }
        })

        $('#mm').click();
    }
    tabClose();
}
//function addTab(subtitle, url, icon) {
//    if (!$("#mainTab").tabs('exists', subtitle)) {
//        var closableFlag = true;
//        if (url.indexOf("/Home/Main") > -1) {
//            closableFlag = false;
//        }


//        $("#mainTab").tabs('add', {
//            title: subtitle,
//            content: '<iframe frameborder="0" src="' + url + '" scrolling="auto" style="width:100%; height:100%;overflow:hidden"></iframe>',
//            closable: closableFlag,
//            icon: icon
//        });
//    } else {
//        $("#mainTab").tabs('select', subtitle);
//        $("#tab_menu-tabrefresh").trigger("click");
//    }
//    //$(".layout-button-left").trigger("click");
//    //tabClose();
//}



function createFrame(url) {
    var s = '<iframe scrolling="auto" frameborder="0"  src="' + url + '" style="width:100%;height:100%;"></iframe>';
    return s;
}

function tabClose() {
    /*双击关闭TAB选项卡*/
    $(".tabs-inner1").dblclick(function () {
        var subtitle = $(this).children(".tabs-closable").text();
        $('#tabs').tabs('close', subtitle);
    })
    /*为选项卡绑定右键*/
    $(".tabs-inner1").bind('contextmenu', function (e) {
        $('#mm').menu('show', {
            left: e.pageX,
            top: e.pageY
        });

        var subtitle = $(this).children(".tabs-closable").text();

        $('#mm').data("currtab", subtitle);
        $('#tabs').tabs('select', subtitle);
        return false;
    });
}


//绑定右键菜单事件
function tabCloseEven() {

    $('#mm').menu({
        onClick: function (item) {
            closeTab(item.id);
        }
    });

    return false;
}

function closeTab(action) {
    var alltabs = $('#tabs').tabs('tabs');
    var currentTab = $('#tabs').tabs('getSelected');
    var allTabtitle = [];
    $.each(alltabs, function (i, n) {
        allTabtitle.push($(n).panel('options').title);
    })


    switch (action) {
        case "tabupdate":
            var iframe = $(currentTab.panel('options').content);
            var src = iframe.attr('src');
            $('#tabs').tabs('update', {
                tab: currentTab,
                options: {
                    content: createFrame(src)
                }
            })
            break;
        case "close":
            var currtab_title = currentTab.panel('options').title;
            $('#tabs').tabs('close', currtab_title);
            break;
        case "closeall":
            $.each(allTabtitle, function (i, n) {
                if (n != onlyOpenTitle) {
                    $('#tabs').tabs('close', n);
                }
            });
            break;
        case "closeother":
            var currtab_title = currentTab.panel('options').title;
            $.each(allTabtitle, function (i, n) {
                if (n != currtab_title && n != onlyOpenTitle) {
                    $('#tabs').tabs('close', n);
                }
            });
            break;
        case "closeright":
            var tabIndex = $('#tabs').tabs('getTabIndex', currentTab);

            if (tabIndex == alltabs.length - 1) {
                alert('后面已经没有页面');
                return false;
            }
            $.each(allTabtitle, function (i, n) {
                if (i > tabIndex) {
                    if (n != onlyOpenTitle) {
                        $('#tabs').tabs('close', n);
                    }
                }
            });

            break;
        case "closeleft":
            var tabIndex = $('#tabs').tabs('getTabIndex', currentTab);
            if (tabIndex == 1) {
                alert('主页不允许关闭');
                return false;
            }
            $.each(allTabtitle, function (i, n) {
                if (i < tabIndex) {
                    if (n != onlyOpenTitle) {
                        $('#tabs').tabs('close', n);
                    }
                }
            });

            break;
        case "exit":
            $('#closeMenu').menu('hide');
            break;
    }
}


//弹出信息窗口 title:标题 msgString:提示信息 msgType:信息类型 [error,info,question,warning]
function msgShow(title, msgString, msgType) {
    $.messager.alert(title, msgString, msgType);
}

function GetTopMenu() {
    $.post("../../Home/TopMenu", function (data) {
        //开启顶部菜单模式
        var URL = "";
        var parentId = "1";
        var topmenuHtml = "";
        for (var i = 0; i < JSON.parse(data).length; i++) {
            var s = JSON.parse(data)
            topmenuHtml = topmenuHtml + '<td id="' + s[i].ModID + '" class="topmenu  ' + (i == 0 ? 'selected' : '') + '" ><a onclick="loadAccordionMenu(\'' + s[i].ModID + '\',\'' + s[i].Link + '\')"  title="' + s[i].ModName + '" class="l-btn-text bannerMenu" href="#"><lable class="' + s[i].Icon + '"></lable><br /><span style="white-space:nowrap;">' + s[i].ModName + '</span></a></td>';
        }
        //填充顶部菜单
        $("#topmenucontent").html(topmenuHtml);
        //加载左侧菜单
        loadAccordionMenu(parentId, URL);
    }, "json");
    $("#RightAccordion ").parent().css("overflow", "hidden");//外部隐藏
}

function loadAccordionMenu(id, url) {
    //addTab("首页", url, 'fa fa-user-o');

    $(".topmenu").removeClass("selected");
    $("#" + id).addClass("selected");
    $.post("../../Home/TreeMenu", { TopID: id }, function (data) {
        //获取第一层目录并 清空
        data = JSON.parse(data);
        var rcount = $('#RightAccordion .panel').length;
        for (var i = 0; i < rcount; i++) {
            $('#RightAccordion').accordion("remove", 0);
        }
        var fristTitle;
        if (data == "0") {
            window.location = "/Account";
        }
        $.each(data, function (i, e) { //循环创建手风琴的项
            if (i == 0) fristTitle = e.menuname;
            var pid = e.menuid;
            $('#RightAccordion').accordion('add', {
                title: e.menuname,
                content: "<ul id='tree" + pid + "'></ul>",
                selected: true,
                //必须展开之后填充
                iconCls: e.Icon //e.Icon
            });

            $.post("../../Home/GetSubMenu", { TopID: pid }, function (data) { ///循环创建树的项
                data = JSON.parse(data);
                $("#tree" + pid).tree({
                    data: data,
                    onBeforeExpand: function (node, param) {
                        $("#tree" + id).tree('options').url = "../../Home/GetSubMenu?TopID=" + node.id;
                    },
                    onClick: function (node) {
                        if (node.state == 'closed') {
                            $(this).tree('expand', node.target);
                        } else if (node.state == 'open') {
                            $(this).tree('collapse', node.target);
                            if (node.children == undefined) {
                                var tabTitle = node.text;
                                var url = node.attributes.url
                                var icon = node.iconCls;
                                addTab(tabTitle, url, icon);
                            }
                        }
                    }
                });
            }, 'json');
            $('#RightAccordion').accordion('select', fristTitle); //选中第一个


            $("#tree" + id + "").parent().css("overflow-y", "auto");
        });
    }, "json");
}

//function refreshTab() {
//    var index = $('#tabs').tabs('getTabIndex', $('#tabs').tabs('getSelected'));
//    $('#tabs').tabs('getTab', index).panel('refresh');
//}

function closeTab() {
    var index = $('#tabs').tabs('getTabIndex', $('#tabs').tabs('getSelected'));
    $('#tabs').tabs('close', index);
}
function SignOut() {
    //$.messager.confirm("", "退出系统?", function (r) {
    //    if (r) {
    //        $.post("/Home/LogOut", function (data) {

    //        }, "json");
    //        window.location.href = '/Login/Index';
    //    }
    //});
    $.messager.confirm('提示', '退出系统?', function (r) {
    if (r) {
            $.post("/Home/LogOut", function (data) {

            }, "json");
            window.location.href = '/Login/Index';
        }
    }, { iHeaderColor: "blue" });
}

//function SignOut() {
//    $.messager.confirm('提示', '你确定要退出系统吗?', function (r) {
//        if (r) {
//            $.post("/Home/LogOut", function (data) {

//            }, "json");
//            window.location.href = '/Login/Index';
//        }
//    });

//}