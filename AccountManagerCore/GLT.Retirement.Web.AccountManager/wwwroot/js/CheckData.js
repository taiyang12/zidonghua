/**
 * 
 * JS验证类 不停补充即可
 */
/*
用途：检查输入手机号码是否正确
输入：
s：字符串
返回：
如果通过验证返回true,否则返回false
 如果通过验证返回true,否则返回false
///2018-07-16
增加了3 4 5 7 8的手机号验证 如果以后有增加2的手机号
比如123******** 在中间加上2即可
验证通过返回false
不通过返回true

 
*/
function checkMobile(s) {
    var regu = /^[1][3,4,5,7,8][0-9]{9}$/;
    var re = new RegExp(regu);
    if (re.test(s)) {
        return false;
    } else {
        return true;
    }
}
///layui日期格式化
function RiQI(obj) {
    var fulLYEAR = obj.year;
    var Month = obj.month;
    var Day = obj.date;

    return fulLYEAR + "-" + Month + "-" + Day;
}
/**
* 检查输入的身份证号是否正确
* 输入:str  字符串
*  返回:true 或 flase; true表示格式正确
*/
function checkCard(str) {
    //15位数身份证正则表达式
    var arg1 = /^[1-9]\d{7}((0\d)|(1[0-2]))(([0|1|2]\d)|3[0-1])\d{3}$/;
    //18位数身份证正则表达式
    var arg2 = /^[1-9]\d{5}[1-9]\d{3}((0\d)|(1[0-2]))(([0|1|2]\d)|3[0-1])((\d{4})|\d{3}[A-Z])$/;
    if (str.match(arg1) == null && str.match(arg2) == null) {
        return false;
    }
    else {
        return true;
    }
}

/**
* 检查输入的字符是否具有特殊字符
* 输入:str  字符串
* 返回:true 或 flase; true表示包含特殊字符
* 主要用于注册信息的时候验证
*/
function checkQuote(str) {
    var items = new Array("~", "`", "!", "@", "#", "$", "%", "^", "&", "*", "{", "}", "[", "]", "(", ")");
    items.push(":", ";", "'", "|", "\\", "<", ">", "?", "/", "<<", ">>", "||", "//");
    items.push("admin", "administrators", "administrator", "管理员", "系统管理员");
    items.push("select", "delete", "update", "insert", "create", "drop", "alter", "trancate");
    str = str.toLowerCase();
    for (var i = 0; i < items.length; i++) {
        if (str.indexOf(items[i]) >= 0) {
            return true;
        }
    }
    return false;
}

/**
* 检查输入的URL地址是否正确
* 输入:str  字符串
*  返回:true 或 flase; true表示格式正确
*/
function checkURL(str) {
    if (str.match(/(http[s]?|ftp):\/\/[^\/\.]+?\..+\w$/i) == null) {
        return false
    }
    else {
        return true;
    }
}

/*
用途：检查输入的电话号码格式是否正确
输入：
strPhone：字符串
返回：
如果通过验证返回true,否则返回false
*/
function checkPhone(strPhone) {
    var phoneRegWithArea = /^[0][1-9]{2,3}-[0-9]{5,10}$/;
    var phoneRegNoArea = /^[1-9]{1}[0-9]{5,8}$/;
    //var prompt = "您输入的电话号码不正确!"
    if (strPhone.length > 9) {
        if (phoneRegWithArea.test(strPhone)) {
            return true;
        } else {
            //alert( prompt );
            return false;
        }
    } else {
        if (phoneRegNoArea.test(strPhone)) {
            return true;
        } else {
            //alert(prompt);
            return false;
        }

    }
}

/**用途：校验ip地址的格式
 
输入：strIP：ip地址
返回：如果通过验证返回true,否则返回false；
**/

function isIP(strIP) {
    if (isNull(strIP)) return false;
    var re = /^(\d+)\.(\d+)\.(\d+)\.(\d+)$/g //匹配IP地址的正则表达式
    if (re.test(strIP)) {
        if (RegExp.$1 < 256 && RegExp.$2 < 256 && RegExp.$3 < 256 && RegExp.$4 < 256) return true;
    }
    return false;
}
/*
用途：检查输入字符串是否为空或者全部都是空格
输入：str
返回：
如果全是空返回true,否则返回false
*/
function isNull(str) {
    if (str == "") return true;
    var regu = "^[ ]+$";
    var re = new RegExp(regu);
    return re.test(str);
}

/*
用途：检查输入对象的值是否符合整数格式
输入：str 输入的字符串
返回：如果通过验证返回true,否则返回false
*/
function isInteger(str) {
    var regu = /^[-]{0,1}[0-9]{1,}$/;
    return regu.test(str);
}
//function isInteger(obj) {

//    return (parseInt(obj) | 0) === parseInt(obj)
//}

/*
用途：检查输入字符串是否符合正整数格式
输入：
s：字符串
返回：
如果通过验证返回true,否则返回false
*/
function isNumber(s) {
    var regu = "^[0-9]+$";
    var re = new RegExp(regu);
    if (s.search(re) != -1) {
        return true;
    } else {
        return false;
    }
}
/*
用途：检查输入字符串是否是带小数的数字格式,可以是负数
输入：
s：字符串
返回：
如果通过验证返回true,否则返回false
*/
function isDecimal(str) {
    if (isInteger(str)) return true;
    var re = /^[-]{0,1}(\d+)[\.]+(\d+)$/;
    if (re.test(str)) {
        if (RegExp.$1 == 0 && RegExp.$2 == 0) return false;
        return true;
    } else {
        return false;
    }
}
/*
用途：检查输入对象的值是否符合端口号格式
输入：str 输入的字符串
返回：如果通过验证返回true,否则返回false
*/
function isPort(str) {
    return (isNumber(str) && str < 65536);
}
/*
用途：检查输入对象的值是否符合E-Mail格式
输入：str 输入的字符串
返回：如果通过验证返回true,否则返回false
*/
function isEmail(str) {
    var myReg = /^[-_A-Za-z0-9]+@([_A-Za-z0-9]+\.)+[A-Za-z0-9]{2,3}$/;
    if (myReg.test(str)) return true;
    return false;
}
/*
用途：检查输入字符串是否符合金额格式
格式定义为带小数的正数，小数点后最多三位
输入：
s：字符串
返回：
如果通过验证返回true,否则返回false
*/
function isMoney(s) {
    var regu = "^[0-9]+[\.][0-9]{0,3}$";
    var re = new RegExp(regu);
    if (re.test(s)) {
        return true;
    } else {
        return false;
    }
}
/*
用途：检查输入字符串是否只由英文字母和数字和下划线组成
输入：
s：字符串
返回：
如果通过验证返回true,否则返回false
*/
function isNumberOr_Letter(s) {//判断是否是数字或字母
    var regu = "^[0-9a-zA-Z\_]+$";
    var re = new RegExp(regu);
    if (re.test(s)) {
        return true;
    } else {
        return false;
    }
}
/*
用途：检查输入字符串是否只由英文字母和数字组成
输入：
s：字符串
返回：
如果通过验证返回true,否则返回false
*/
function isNumberOrLetter(s) {//判断是否是数字或字母
    var regu = "^[0-9a-zA-Z]+$";
    var re = new RegExp(regu);
    if (re.test(s)) {
        return true;
    } else {
        return false;
    }
}
/*
用途：检查输入字符串是否只由汉字、字母、数字组成
输入：
value：字符串
返回：
如果通过验证返回true,否则返回false
*/
function isChinaOrNumbOrLett(s) {//判断是否是汉字、字母、数字组成
    var regu = "^[0-9a-zA-Z\u4e00-\u9fa5]+$";
    var re = new RegExp(regu);
    if (re.test(s)) {
        return true;
    } else {
        return false;
    }
}
/*
用途：判断是否是日期
输入：date：日期；fmt：日期格式
返回：如果通过验证返回true,否则返回false
*/
function isDate(date, fmt) {
    if (fmt == null) fmt = "yyyyMMdd";
    var yIndex = fmt.indexOf("yyyy");
    if (yIndex == -1) return false;
    var year = date.substring(yIndex, yIndex + 4);
    var mIndex = fmt.indexOf("MM");
    if (mIndex == -1) return false;
    var month = date.substring(mIndex, mIndex + 2);
    var dIndex = fmt.indexOf("dd");
    if (dIndex == -1) return false;
    var day = date.substring(dIndex, dIndex + 2);
    if (!isNumber(year) || year > "2100" || year < "1900") return false;
    if (!isNumber(month) || month > "12" || month < "01") return false;
    if (day > getMaxDay(year, month) || day < "01") return false;
    return true;
}
function getMaxDay(year, month) {
    if (month == 4 || month == 6 || month == 9 || month == 11)
        return "30";
    if (month == 2)
        if (year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
            return "29";
        else
            return "28";
    return "31";
}
/*
用途：字符1是否以字符串2结束
输入：str1：字符串；str2：被包含的字符串
返回：如果通过验证返回true,否则返回false
*/
function isLastMatch(str1, str2) {
    var index = str1.lastIndexOf(str2);
    if (str1.length == index + str2.length) return true;
    return false;
}

/*
用途：字符1是否以字符串2开始
输入：str1：字符串；str2：被包含的字符串
返回：如果通过验证返回true,否则返回false
*/
function isFirstMatch(str1, str2) {
    var index = str1.indexOf(str2);
    if (index == 0) return true;
    return false;
}
/*
用途：字符1是包含字符串2
输入：str1：字符串；str2：被包含的字符串
返回：如果通过验证返回true,否则返回false
*/
function isMatch(str1, str2) {
    var index = str1.indexOf(str2);
    if (index == -1) return false;
    return true;
}

/*
用途：检查输入的起止日期是否正确，规则为两个日期的格式正确，
且结束如期>=起始日期
输入：
startDate：起始日期，字符串
endDate：结束如期，字符串
返回：
如果通过验证返回true,否则返回false
*/
function checkTwoDate(startDate, endDate) {
    if (!isDate(startDate)) {
        alert("起始日期不正确!");
        return false;
    } else if (!isDate(endDate)) {
        alert("终止日期不正确!");
        return false;
    } else if (startDate > endDate) {
        alert("起始日期不能大于终止日期!");
        return false;
    }
    return true;
}
/*
用途：检查输入的Email信箱格式是否正确
输入：
strEmail：字符串
返回：
如果通过验证返回true,否则返回false
*/
function checkEmail(strEmail) {
    //var emailReg = /^[_a-z0-9]+@([_a-z0-9]+\.)+[a-z0-9]{2,3}$/;
    var emailReg = /^[\w-]+(\.[\w-]+)*@[\w-]+(\.[\w-]+)+$/;
    if (emailReg.test(strEmail)) {
        return true;
    } else {
        alert("您输入的Email地址格式不正确！");
        return false;
    }
}


/*
用途：检查复选框被选中的数目
输入：
checkboxID：字符串
返回：
返回该复选框中被选中的数目
*/
function checkSelect(checkboxID) {
    var check = 0;
    var i = 0;
    if (document.all(checkboxID).length > 0) {
        for (i = 0; i < document.all(checkboxID).length; i++) {
            if (document.all(checkboxID).item(i).checked) {
                check += 1;
            }


        }
    } else {
        if (document.all(checkboxID).checked)
            check = 1;
    }
    return check;
}
function getTotalBytes(varField) {
    if (varField == null)
        return -1;
    var totalCount = 0;
    for (i = 0; i < varField.value.length; i++) {
        if (varField.value.charCodeAt(i) > 127)
            totalCount += 2;
        else
            totalCount++;
    }
    return totalCount;
}
function getFirstSelectedValue(checkboxID) {
    var value = null;
    var i = 0;
    if (document.all(checkboxID).length > 0) {
        for (i = 0; i < document.all(checkboxID).length; i++) {
            if (document.all(checkboxID).item(i).checked) {
                value = document.all(checkboxID).item(i).value;
                break;
            }
        }
    } else {
        if (document.all(checkboxID).checked)
            value = document.all(checkboxID).value;
    }
    return value;
}

function getFirstSelectedIndex(checkboxID) {
    var value = -2;
    var i = 0;
    if (document.all(checkboxID).length > 0) {
        for (i = 0; i < document.all(checkboxID).length; i++) {
            if (document.all(checkboxID).item(i).checked) {
                value = i;
                break;
            }
        }
    } else {
        if (document.all(checkboxID).checked)
            value = -1;
    }
    return value;
}
function selectAll(checkboxID, status) {
    if (document.all(checkboxID) == null)
        return;
    if (document.all(checkboxID).length > 0) {
        for (i = 0; i < document.all(checkboxID).length; i++) {
            document.all(checkboxID).item(i).checked = status;
        }
    } else {
        document.all(checkboxID).checked = status;
    }
}
function selectInverse(checkboxID) {
    if (document.all(checkboxID) == null)
        return;
    if (document.all(checkboxID).length > 0) {
        for (i = 0; i < document.all(checkboxID).length; i++) {
            document.all(checkboxID).item(i).checked = !document.all(checkboxID).item(i).checked;
        }
    } else {
        document.all(checkboxID).checked = !document.all(checkboxID).checked;
    }
}
function checkDate(value) {
    if (value == '') return true;
    if (value.length != 8 || !isNumber(value)) return false;
    var year = value.substring(0, 4);
    if (year > "2100" || year < "1900")
        return false;
    var month = value.substring(4, 6);
    if (month > "12" || month < "01") return false;
    var day = value.substring(6, 8);
    if (day > getMaxDay(year, month) || day < "01") return false;
    return true;
}
/*
用途：检查输入的起止日期是否正确，规则为两个日期的格式正确或都为空
且结束日期>=起始日期
输入：
startDate：起始日期，字符串
endDate： 结束日期，字符串
返回：
如果通过验证返回true,否则返回false
*/
function checkPeriod(startDate, endDate) {
    if (!checkDate(startDate)) {
        alert("起始日期不正确!");
        return false;
    } else if (!checkDate(endDate)) {
        alert("终止日期不正确!");
        return false;
    } else if (startDate > endDate) {
        alert("起始日期不能大于终止日期!");
        return false;
    }
    return true;
}
/*
用途：检查证券代码是否正确
输入：
secCode:证券代码
返回：
如果通过验证返回true,否则返回false
*/
function checkSecCode(secCode) {
    if (secCode.length != 6) {
        alert("证券代码长度应该为6位");
        return false;
    }
    if (!isNumber(secCode)) {
        alert("证券代码只能包含数字");

        return false;
    }
    return true;
}

//比较日期大小
function tab(date1, date2) {
    var oDate1 = new Date(date1);
    var oDate2 = new Date(date2);
    if (oDate1.getTime() > oDate2.getTime()) {
        return false;
    } else {
        return true;
    }
}
//计算日期之间的月数
function datemonth(date1, date2) {
    // 拆分年月日
    date1 = date1.split('-');
    // 得到月数
    date1 = parseInt(date1[0]) * 12 + parseInt(date1[1]);
    // 拆分年月日
    date2 = date2.split('-');
    // 得到月数
    date2 = parseInt(date2[0]) * 12 + parseInt(date2[1]);
    var m = Math.abs(date1 - date2);
    return m;
}
/****************************************************
function:cTrim(sInputString,iType)
description:字符串去空格的函数
parameters:iType：1=去掉字符串左边的空格
2=去掉字符串左边的空格
0=去掉字符串左边和右边的空格
return value:去掉空格的字符串
****************************************************/
function cTrim(sInputString, iType) {
    var sTmpStr = ' ';
    var i = -1;
    if (iType == 0 || iType == 1) {
        while (sTmpStr == ' ') {
            ++i;
            sTmpStr = sInputString.substr(i, 1);
        }
        sInputString = sInputString.substring(i);
    }
    if (iType == 0 || iType == 2) {
        sTmpStr = ' ';
        i = sInputString.length;
        while (sTmpStr == ' ') {
            --i;
            sTmpStr = sInputString.substr(i, 1);
        }
        sInputString = sInputString.substring(0, i + 1);
    }
    return sInputString;
}

function compareDates(date1, date2) {
    var timestamp1 = new Date(date1).getTime();
    var timestamp2 = new Date(date2).getTime();
    return timestamp1 >= timestamp2;
}
//获取当前日期函数
function getNowFormatDate() {
    let date = new Date(),
        year = date.getFullYear(), //获取完整的年份(4位)
        month = date.getMonth() + 1, //获取当前月份(0-11,0代表1月)
        strDate = date.getDate() // 获取当前日(1-31)
    if (month < 10) month = `0${month}` // 如果月份是个位数，在前面补0
    if (strDate < 10) strDate = `0${strDate}` // 如果日是个位数，在前面补0

    return `${year}-${month}-${strDate}`
}
/*
计算两个日期毫秒数的差值，最后将差值转换为天数。
// 示例用法：
const date1 = new Date('2021-01-01');
const date2 = new Date('2021-01-10');
const diffDays = getDaysDiff(date1, date2); // 9
*/
function getDaysDiff(date1, date2) {
    const oneDay = 24 * 60 * 60 * 1000; // 一天的毫秒数
    const diffMilliseconds = Math.abs(new Date(date1).getTime() - new Date(date2).getTime()); // 两个日期毫秒数的差值
    const diffDays = Math.round(diffMilliseconds / oneDay); // 差值转换为天数并四舍五入
    return diffDays;
}

/*
 * 提交JSON数据格式
 */

function GetJsonData(TableName, fieldkeys) {
    var where = "";
    var obj = {
        TableName: TableName,
        fieldkeys: fieldkeys,
        page: 1,
        rp: 20,
        DESC: 0,
        strWhere: where
    }

    return JSON.stringify(obj);
}
/*
 * 提示框 tooltip
 * 鼠标放上去 进行提示 此处做什么
 * 参数是 名称(ID),提示内容(此处做什么),方向(top,right)
 */
function tooltip(TooltipName, msg, position) {
    $('#' + TooltipName).tooltip({
        position: position,
        content: '<span style="color:#666">"' + msg + '"</span>',
        onShow: function () {
            $(this).tooltip('tip').css({
                backgroundColor: '#fff',
                borderColor: '#fff'
            });
        }
    });
}

/*
消息弹出框 
参数是 消息标题,消息内容,消息类型,消息颜色
 */
function MessageBoxSuccess(MessgaeContent) {
    //$.messager.alert('提示', MessgaeContent, 'success', function () { }, { iHeaderColor: 'green' });
    $.inotice.prompt({ content: MessgaeContent, type: 'success', color: 'green', closable: true, width: 400 });
}
/*
出错消息弹出框
 */
function MessageBoxError(MessgaeContent) {
    //$.messager.alert('错误', MessgaeContent, 'error', function () { }, { iHeaderColor: 'red' });
    $.inotice.prompt({ content: MessgaeContent, type: 'error', color: 'red', closable: true, width: 400 });
}
/*
消息确认框
参数是 消息标题,消息内容,消息颜色,回调函数(当选择为True的时候 执行方法)
 */
function MessageConfirm(TitleName, MessgaeContent, MessageColor, fn) {
    $.messager.confirm(TitleName, MessgaeContent, function (r) {
        if (r) {
            if (fn != "" && fn != undefined) {
                eval("" + fn + "();");
            }
        }
    }, { iHeaderColor: MessageColor });
}
/*
消息确认框
参数是 消息标题,消息内容,消息颜色,回调函数(当选择为True的时候 执行方法)
 */
function MessagePrompt(TitleName, MessgaeContent, MessageColor, fn) {
    $.messager.prompt(TitleName, MessgaeContent, function (r) {
        if (r) {
            if (r != "" && r != undefined) {
                eval("" + fn + "();");
            }
        }
        else {
            MessageBoxError("请输入理由");
        }
    }, { iHeaderColor: MessageColor });
}

function OpenNew(url, title, width, height, cls) {
    openTopWin(url, title, width, height, cls != null ? cls : 'icon-chart_organisation_add');
}
//编辑数据
function editData(url, title, width, height, cls) {
    var row = $("#Client").datagrid("getSelected");
    if (row == null) {
        MessageBoxError('请选择数据！');
        return false;
    }
    if (!cls) {
        cls = 'icon-edit';
    }
    var idField = row.ID;
    openTopWin(url + "/" + idField, title, width, height, cls != null ? cls : 'icon-edit');
}
//在父页面弹出窗口
function openTopWin(url, title, width, height, iconCls, maximizable) {
    var _width = 800;
    var _height = 500;
    var _maximizable = false;
    if (width != null) {
        _width = width;
    }
    if (height != null) {
        _height = height;
    }
    if (maximizable != null) {
        _maximizable = maximizable;
    }
    parent.$("<div id='topWin'></div>").window({
        title: title,
        iconCls: iconCls,
        border: 'thin',
        href: url,
        modal: true,
        width: _width,
        height: _height,
        top: ($(parent.window).height() - _height) * 0.5,
        left: ($(parent.window).width() - _width) * 0.5,
        openAnimation: 'slide',
        closeAnimation: 'show',
        //closeDuration:1000,
        minimizable: false,
        maximizable: _maximizable,
        collapsible: false,
        resizable: false,
        cache: false,
        onClose: function () {
            parent.$("#topWin").window("destroy");
        }
    })
    return false;
}
/**
 * 
 * @param {any} date 传入日期
 */
function DateTimeformatter(date) {
    var y = date.getFullYear();
    var m = date.getMonth() + 1;
    var d = date.getDate();
    return y + '-' + (m < 10 ? ('0' + m) : m) + '-' + (d < 10 ? ('0' + d) : d);
}

function myparser(s) {
    if (!s) return new Date();
    var ss = (s.split('-'));
    var y = parseInt(ss[0], 10);
    var m = parseInt(ss[1], 10);
    var d = parseInt(ss[2], 10);
    if (!isNaN(y) && !isNaN(m) && !isNaN(d)) {
        return new Date(y, m - 1, d);
    } else {
        return new Date();
    }
}
//生成流水号
function randomNumber() {
    var todayDate = new Date();
    var year = todayDate.getFullYear();
    var date = todayDate.getDate();
    var month = todayDate.getMonth() + 1;
    var hour = todayDate.getHours();
    var mininutes = todayDate.getMinutes();
    var seconds = todayDate.getSeconds();
    var ran = Math.round((Math.random()) * 10000);
    return year.toString() + month.toString() + date.toString() + hour.toString() + mininutes.toString() + seconds.toString() + ran;
}
//combogrid
function combogridEx(cmb, options, callback, keyword) {
    cmb.combogrid({
        panelWidth: options.panelWidth,
        panelHeight: options.panelHeight,
        idField: options.idField,        //ID字段  
        textField: options.textField,    //显示的字段 
        loadMsg: '数据加载中...',
        method: 'post',
        url: options.url,
        singleSelect: true,
        fitColumns: true,
        //striped: true,
        //editable: true,
        pagination: true,           //是否分页
        rownumbers: true,           //序号
        collapsible: false,         //是否可折叠的
        fit: true,                  //自动大小
        pageSize: options.pageSize,
        pageList: options.pageList, //[12, 10, 8, 5],
        queryParams: options.queryParams,
        columns: options.columns,
        delay: 680,
        onLoadSuccess: function (data) {
            var me = cmb;
            var grid = me.combogrid('grid');

            var gridoptions = grid.datagrid('getPager').data("pagination").options;
            var total = parseInt(gridoptions.total);
            //alert(total);
            if (total > 0) {
                var pageIndex = parseInt(gridoptions.pageNumber);
                var maxNum = parseInt(gridoptions.pageSize);
                var num = maxNum * pageIndex - maxNum;
                //  alert(total);                
                if (total === 1) {
                    grid.datagrid("selectRow", num);
                    var row = grid.datagrid("getSelected");
                    callback(row);

                    me.combogrid("hidePanel");
                }
            }
            else {
                //callback(null);
            }
        },
        keyHandler: {
            //======================================================================
            up: function () {               //【向上键】押下处理
                var me = cmb;
                var pClosed = me.combogrid("panel").panel("options").closed;
                if (pClosed) {
                    me.combogrid("showPanel");
                }
                //----------------------------------------------------------------
                //取得选中行
                var grid = me.combogrid('grid');
                var selected = grid.datagrid('getSelected');
                if (selected) {
                    //取得选中行的rowIndex
                    var index = grid.datagrid('getRowIndex', selected);
                    var gridoptions = grid.datagrid('getPager').data("pagination").options;
                    var pageIndex = gridoptions.pageNumber;
                    if (index === 0 && pageIndex > 1) {
                        pageIndex--;
                        grid.datagrid({
                            pageNumber: pageIndex
                        });
                        grid.datagrid("unselectAll");
                    } else {
                        //向上移动到第一行为止
                        if (index > 0) {
                            grid.datagrid('selectRow', index - 1);
                        }
                    }
                } else {
                    var rows = grid.datagrid('getRows');
                    grid.datagrid('selectRow', rows.length - 1);
                }
            },
            //======================================================================
            down: function () {             //【向下键】押下处理
                var me = cmb;
                var pClosed = me.combogrid("panel").panel("options").closed;
                if (pClosed) {
                    me.combogrid("showPanel");
                }
                //----------------------------------------------------------------
                //取得选中行
                var grid = me.combogrid('grid');
                var gridoptions = grid.datagrid('getPager').data("pagination").options;
                var pageIndex = gridoptions.pageNumber;
                var total = gridoptions.total;
                var maxNum = gridoptions.pageSize;
                var max = Math.ceil(total / maxNum);

                var selected = grid.datagrid('getSelected');
                if (selected) {
                    //取得选中行的rowIndex
                    var index = grid.datagrid('getRowIndex', selected);
                    if (index === maxNum - 1 && pageIndex < max) {
                        pageIndex++;
                        grid.datagrid({
                            pageNumber: pageIndex
                        });
                        grid.datagrid("unselectAll");
                    } else {
                        //向下移动到当页最后一行为止
                        if (index < grid.datagrid('getData').rows.length - 1) {
                            grid.datagrid('selectRow', index + 1);
                        }
                    }
                } else {
                    grid.datagrid('selectRow', 0);
                }
            },
            //======================================================================
            enter: function () {             //【回车键】押下处理
                var me = cmb;
                var grid = me.combogrid('grid');
                //设置字段内容
                callback(grid.datagrid('getSelected'));
                //选中后让下拉表格消失
                me.combogrid('hidePanel');
            },
            //======================================================================
            query: function (q) {     //【动态搜索】处理
                var me = cmb;
                var grid = me.combogrid('grid');

                //设置查询参数
                var queryParams = grid.datagrid('options').queryParams;
                queryParams[keyword] = q;
                grid.datagrid('options').queryParams = queryParams;
                //重新加载
                grid.datagrid("reload");

                me.combogrid("setValue", q);
            }
        },
        //======================================================================
        onClickRow: function () {//点击赋值
            //alert('onClickRow');
            var me = cmb;
            callback(me.combogrid('grid').datagrid('getSelected'));
        },
        //======================================================================
        //onDblClickRow: function (rowIndex, rowData) {
        //    var me = cmb;
        //    callback(me.combogrid('grid').datagrid('getSelected'));
        //},
        //onSelect: function () {              //选中处理
        //    var me = cmb;
        //    callback(me.combogrid('grid').datagrid('getSelected'));
        //}
    });
}
/**
 * 计算年龄
 * @param {any} str
 */
function ages(str) {
    var r = str.match(/^(\d{1,4})(-|\/)(\d{1,2})\2(\d{1,2})$/);
    if (r == null) return false;
    var d = new Date(r[1], r[3] - 1, r[4]);
    if (d.getFullYear() == r[1] && (d.getMonth() + 1) == r[3] && d.getDate() == r[4]) {
        var Y = new Date().getFullYear();
        return ("年龄   =   " + (Y - r[1]) + "   周岁");
    }
    return ("输入的日期格式错误！");
}
/**
 * 计算年龄
 * @param {any} str
 */
function age(str) {
    var r = str.match(/^(\d{1,4})(-|\/)(\d{1,2})\2(\d{1,2})$/);
    if (r == null) return false;
    var d = new Date(r[1], r[3] - 1, r[4]);
    if (d.getFullYear() == r[1] && (d.getMonth() + 1) == r[3] && d.getDate() == r[4]) {
        var Y = new Date().getFullYear();
        return ((Y - r[1]));
    }
    return ("输入的日期格式错误！");
}

function AgeJS(strBirthday) {
    //strBirthday = util.formatTime(strBirthday);转换成yyyy-MM-dd形式
    var returnAge
    var strBirthdayArr = strBirthday.split('-')
    var birthYear = strBirthdayArr[0]
    var birthMonth = strBirthdayArr[1]
    var birthDay = strBirthdayArr[2]
    var d = new Date()
    var nowYear = d.getFullYear()
    var nowMonth = d.getMonth() + 1
    var nowDay = d.getDate()
    if (nowYear == birthYear) {
        returnAge = 0 //同年 则为0岁
    } else {
        var ageDiff = nowYear - birthYear //年之差
        if (ageDiff > 0) {
            if (nowMonth == birthMonth) {
                var dayDiff = nowDay - birthDay //日之差
                if (dayDiff < 0) {
                    returnAge = ageDiff - 1
                } else {
                    returnAge = ageDiff
                }
            } else {
                var monthDiff = nowMonth - birthMonth //月之差
                if (monthDiff < 0) {
                    returnAge = ageDiff - 1
                } else {
                    returnAge = ageDiff
                }
            }
        } else {
            returnAge = -1 //返回-1 表示出生日期输入错误 晚于今天
        }
    }
    return returnAge //返回周岁年龄
}
/*
 * 判断数组是否存在重复数据
 * 重复返回false
 * 不重复返回true;
 */
function isRepeat(arr) {
    var nary = arr.sort();
    for (var i = 0; i < nary.length - 1; i++) {
        if (nary[i] != nary[i + 1]) {
            return false;//存在重复数据
        }
    }
    return true;//不存在
}

function IsDedupes(ARR) {
    return Array.from(new Set(ARR));
}

/**
 * 
 * @param {any} beginStr
 * @param {any} endStr
 */
function getAge(beginStr, endStr) {
    var reg = new RegExp(
        /^(\d{1,4})(-|\/)(\d{1,2})\2(\d{1,2})(\s)(\d{1,2})(:)(\d{1,2})(:{0,1})(\d{0,2})$/);
    var beginArr = beginStr.match(reg);
    var endArr = endStr.match(reg);

    var days = 0;
    var month = 0;
    var year = 0;

    days = endArr[4] - beginArr[4];
    if (days < 0) {
        month = -1;
        days = 30 + days;
    }

    month = month + (endArr[3] - beginArr[3]);
    if (month < 0) {
        year = -1;
        month = 12 + month;
    }

    year = year + (endArr[1] - beginArr[1]);

    var yearString = year > 0 ? year + "岁" : "";
    var mnthString = month > 0 ? month + "月" : "";
    var dayString = days > 0 ? days + "天" : "";

    /*
     * 1 如果岁 大于等于1 那么年龄取 几岁 2 如果 岁等于0 但是月大于1 那么如果天等于0 
天小于3天 取小时
     * 例如出生2天 就取 48小时
     */
    var result = "";
    if (year >= 1) {
        result = yearString + mnthString;
    } else {
        if (month >= 1) {
            result = days > 0 ? mnthString + dayString : mnthString;
        } else {
            var begDate = new Date(beginArr[1], beginArr[3] - 1,
                beginArr[4], beginArr[6], beginArr[8], beginArr[10]);
            var endDate = new Date(endArr[1], endArr[3] - 1, endArr[4],
                endArr[6], endArr[8], endArr[10]);

            var between = (endDate.getTime() - begDate.getTime()) / 1000;
            days = Math.floor(between / (24 * 3600));
            var hours = Math.floor(between / 3600 - (days * 24));
            var dayString = days > 0 ? days + "天" : "";
            result = days >= 3 ? dayString : days * 24 + hours + "小时";
        }
    }

    return result;
}

function GetNowTime() {
    var date = new Date();

    var year = date.getFullYear();        //年 ,从 Date 对象以四位数字返回年份
    var month = date.getMonth() + 1;      //月 ,从 Date 对象返回月份 (0 ~ 11) ,date.getMonth()比实际月份少 1 个月
    var day = date.getDate();             //日 ,从 Date 对象返回一个月中的某一天 (1 ~ 31)

    var hours = date.getHours();          //小时 ,返回 Date 对象的小时 (0 ~ 23)
    var minutes = date.getMinutes();      //分钟 ,返回 Date 对象的分钟 (0 ~ 59)
    var seconds = date.getSeconds();      //秒 ,返回 Date 对象的秒数 (0 ~ 59)   


    //修改月份格式
    if (month >= 1 && month <= 9) {
        month = "0" + month;
    }

    //修改日期格式
    if (day >= 0 && day <= 9) {
        day = "0" + day;
    }

    //修改小时格式
    if (hours >= 0 && hours <= 9) {
        hours = "0" + hours;
    }

    //修改分钟格式
    if (minutes >= 0 && minutes <= 9) {
        minutes = "0" + minutes;
    }

    //修改秒格式
    if (seconds >= 0 && seconds <= 9) {
        seconds = "0" + seconds;
    }

    //获取当前系统时间  格式(yyyy-mm-dd hh:mm:ss)
    var currentFormatDate = year + "-" + month + "-" + day + " " + hours + ":" + minutes + ":" + seconds;
    return currentFormatDate;
}
function GetTime() {
    var date = new Date();

    var year = date.getFullYear();        //年 ,从 Date 对象以四位数字返回年份
    var month = date.getMonth() + 1;      //月 ,从 Date 对象返回月份 (0 ~ 11) ,date.getMonth()比实际月份少 1 个月
    var day = date.getDate();             //日 ,从 Date 对象返回一个月中的某一天 (1 ~ 31)




    //修改月份格式
    if (month >= 1 && month <= 9) {
        month = "0" + month;
    }

    //修改日期格式
    if (day >= 0 && day <= 9) {
        day = "0" + day;
    }


    //获取当前系统时间  格式(yyyy-mm-dd hh:mm:ss)
    var currentFormatDate = year + "-" + month + "-" + day;
    return currentFormatDate;
}
/**
 * 日期转换成 2016-8-31形式
 * @param date
 * @returns {string}
 */
var dateToString = function (date) {
    return date.getFullYear() + '-' + (date.getMonth() + 1) + '-' + date.getDate();
};

// 字符串转日期 2030-01-01形式
var StringTodate = function (date) {
    var d = new Date(date),
        month = '' + (d.getMonth() + 1),
        day = '' + d.getDate(),
        year = d.getFullYear();

    if (month.length < 2) month = '0' + month;
    if (day.length < 2) day = '0' + day;

    return [year, month, day].join('-');
}


/**
 * 日期加上任意天数或减去任意天数
 * @param date
 * @param dayCount
 * @returns {Date}
 */
var dateAddDate = function (date, dayCount) {
    var tempDate = dateToDate(date);
    var count = parseInt(dayCount);
    var oldYear = tempDate.getFullYear();
    var oldMonth = tempDate.getMonth();
    var oldDate = tempDate.getDate();
    var newDate = oldDate + count;
    return new Date(oldYear, oldMonth, newDate);
};

/**
 * 把字符串转换成Date，如果是Date类型，则不转换。2016-8-31
 * @param date
 * @returns {Date}
 */
function dateToDate(date) {
    var sDate = new Date();
    if (typeof date == 'object' && typeof new Date().getMonth == "function") {
        sDate = date;
    } else if (typeof date == "string") {
        var arr = date.split('-');
        if (arr.length == 3) {
            sDate = new Date(arr[0] + '-' + arr[1] + '-' + arr[2]);
        }
    }
    return sDate;
};

/**
 * 日期加上任意月份
 * @param date
 * @param monthCount
 * @returns {Date}
 */
var dateAddMonth = function (date, monthCount) {
    var tempDate = dateToDate(date);
    var count = parseInt(monthCount);
    if (count < 0) {
        return new Date();
    }
    var oldYear = tempDate.getFullYear();
    var oldMonth = tempDate.getMonth();
    var oldDate = tempDate.getDate();
    var newMonth = oldMonth - count;
    var newDate = new Date(oldYear, newMonth, oldDate);
    //防止月份数不一致，进行微调
    //while (newDate.getMonth() != (newMonth % 12)) {
    //    oldDate--;
    //    newDate = new Date(oldYear, newMonth, oldDate);
    //}
    return newDate;
};

/**
 * 日期加减年
 * @param date
 * @param yearCount
 * @returns {Date}
 */
var dateAddYear = function (date, yearCount) {
    var tempDate = dateToDate(date);
    var count = parseInt('-' + yearCount);
    var oldYear = tempDate.getFullYear();
    var oldMonth = tempDate.getMonth();
    var oldDate = tempDate.getDate();
    var newYear = oldYear + count;
    var newDate = new Date(newYear, oldMonth, oldDate);
    //防止月份数不一致，进行微调
    while (newDate.getMonth() != oldMonth) {
        oldDate--;
        newDate = new Date(newYear, oldMonth, oldDate);
    }
    return newDate;
};

function base64ToBlob(base64, type = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet') {
    // 去掉 Base64 字符串的头部信息，例如 data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,
    const byteCharacters = atob(base64);
    const byteNumbers = new Array(byteCharacters.length);
    for (let i = 0; i < byteCharacters.length; i++) {
        byteNumbers[i] = byteCharacters.charCodeAt(i);
    }
    const byteArray = new Uint8Array(byteNumbers);
    return new Blob([byteArray], { type: type });
}
function base64TowordBlob(base64, type = 'application/vnd.openxmlformats-officedocument.wordprocessingml.document') {
    // 去掉 Base64 字符串的头部信息，例如 data:application/vnd.openxmlformats-officedocument.wordprocessingml.document;base64,
    const byteCharacters = atob(base64);
    const byteNumbers = new Array(byteCharacters.length);
    for (let i = 0; i < byteCharacters.length; i++) {
        byteNumbers[i] = byteCharacters.charCodeAt(i);
    }
    const byteArray = new Uint8Array(byteNumbers);
    return new Blob([byteArray], { type: type });
}
///折扣金额
function calculateDiscountedPrice(originalPrice, discountRate) {
    // 将折扣率转换为小数形式
    const discountDecimal = discountRate / 100;
    // 计算折扣金额
    const discountAmount = originalPrice * discountDecimal;
    return discountAmount;
}
///折扣率
function calculateDiscountRate(originalPrice, finalPrice) {
    // 计算折扣率
    const discountRate = (finalPrice / originalPrice) * 100;
    console.log(discountRate)
    return discountRate;
}