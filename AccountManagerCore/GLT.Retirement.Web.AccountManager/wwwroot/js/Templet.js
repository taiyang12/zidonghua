//****************************************************************************
//各种Formatter  开始 Diff
//**************************************************************************

function ReserveTemplet(rowData) {
    if (rowData == '2') {
        return '<span class="layui-badge layui-bg-green">已处理</span>';
    } else if (rowData == '99') {
        return '<span class="layui-badge layui-bg-red">已作废</span>';
    } else {
        return '<span class="layui-badge layui-bg-orange">待处理</span>';
    }
}
function StockState(val) {
    switch (val) {
        case 1:
            return '<span class="layui-badge layui-bg-green">已入库</span>';
            break;
        case 0:
            return '<span class="layui-badge layui-bg-orange">待入库</span>';
            break;
        case 3:
            return '<span class="layui-badge layui-bg-red">作废</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-black">未知</span>';
            break;
    }
}

//注射类型(1首次,2加强,3次,4驱虫,5体外 6体内,7体外同步 等)
function ActiveType(val) {
    switch (val) {
        case 1:
            return '<span class="layui-badge layui-bg-green">首次</span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-green">二次</span>';
            break;
        case 3:
            return '<span class="layui-badge layui-bg-green">三次</span>';
            break;
        case 4:
            return '<span class="layui-badge layui-bg-green">加强</span>';
            break;
        case 5:
            return '<span class="layui-badge layui-bg-green">狂犬</span>';
            break;
        case 6:
            return '<span class="layui-badge layui-bg-green">内驱虫</span>';
            break;
        case 7:
            return '<span class="layui-badge layui-bg-green">外驱虫</span>';
            break;
        case 8:
            return '<span class="layui-badge layui-bg-green">内外同驱</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-red">未知</span>';
            break;
    }
}
function NoticeStateFormatter(val) {
    switch (val) {
        case 0:
            return '<span class="layui-badge layui-bg-orange">未发布</span>';
            break;
        case 1:
            return '<span class="layui-badge layui-bg-green">已发布</span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-green">作废</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-green">未发布</span>';
            break;
    }
};
function NewTypeIntFormatter(val) {
    switch (val) {
        case 1:
            return '<span class="layui-badge layui-bg-green">公告</span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-green">养猫常识</span>';
            break;
        case 3:
            return '<span class="layui-badge layui-bg-green">养狗常识</span>';
            break;
        case 4:
            return '<span class="layui-badge layui-bg-green">明星美容师</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-green">未知</span>';
            break;
    }
}
function checkNumberInRangeByInt(range, number) {

    // 解析范围值
    const [minStr, maxStr] = range.split('-');
    const min = parseFloat(minStr, 10);
    const max = parseFloat(maxStr, 10);

    // 判断数字的范围
    if (number < min) {
        return 0; // 小于最低值
    } else if (number > max) {
        return 2; // 高于最大值
    } else {
        return 1; // 在范围内
    }
}
function checkNumberInRange(range, number) {

    // 解析范围值
    const [minStr, maxStr] = range.split('-');
    const min = parseFloat(minStr, 10);
    const max = parseFloat(maxStr, 10);

    // 判断数字的范围
    if (number < min) {
        return '<i class="fa fa-arrow-down"></i>'; // 小于最低值
    } else if (number > max) {
        return '<i class="fa fa-arrow-up"></i>'; // 高于最大值
    } else {
        return '<i class="fa fa-minus"></i>';//'<i class=fa fa-minus ></i>'; // 在范围内fa-minus
    }
}
function FlowSettleEnum(val) {
    switch (val) {
        case 1:
            return '<span class="layui-badge layui-bg-green">寄养</span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-green">住院</span>';
            break;
        case 3:
            return '<span class="layui-badge layui-bg-green">美容</span>';
            break;
        case 4:
            return '<span class="layui-badge layui-bg-green">医疗</span>';
            break;
        case 5:
            return '<span class="layui-badge layui-bg-green">疫苗</span>';
            break;
        case 6:
            return '<span class="layui-badge layui-bg-green">充值</span>';
            break;
        case 7:
            return '<span class="layui-badge layui-bg-green">办卡</span>';
            break;
        case 8:
            return '<span class="layui-badge layui-bg-green">挂号</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-red">未知</span>';
            break;
    }
}
function projectFormatter(val, row, index) {
    if (val == 0) {
        return '草稿';
    }
    else if (val == 1) {
        return '已开始';
    }
    else if (val == 2) {
        return '进行中';
    }
    else {
        return '<span style="color:red;">已终止</span>';
    }
}
function CommandFormatter(val) {
    if (val == 1) {
        return '提示型';
    }
    else if (val == 2) {
        return '指令型';
    }
    else if (val == 3) {
        return '网络型';
    }
    else if (val == 4) {
        return '复合型';
    }
    else {
        return '<span style="color:red;">已终止</span>';
    }
}
//性别
function sexFormatter(val) {
    return val == "True" ? '女' : '男';
}

//性别
function sexNoFormatter(val) {
    return val == "0" ? '女' : '男';
}

//性别
function sexIntFormatter(val) {
    return val == 0 ? '女' : '男';
}
function sexIntFormatter(val) {
    return val == 0 ? '女' : '男';
}
function StateIntFormatter(val) {
    return val == 0 ? '注销' : '正常';
}
function UserStateIntFormatter(val) {
    return val == 0 ? '禁用' : '启用';
}
function ButtonIntFormatter(val) {
    return val == 1 ? '工具栏按钮' : '列表按钮';
}
function IsSysFormatter(val) {
    return val == "0" ? '否' : '是';
}
function IsValJY(val) {
    return val == 0 ? '<span class="layui-badge layui-bg-orange">否</span>' : '<span class="layui-badge layui-bg-green">是</span>';
};
function IsValIsQuChong(val) {
    return val == 0 ? '<span class="layui-badge layui-bg-orange">否</span>' : '<span class="layui-badge layui-bg-green">是</span>';
};
function IsValIsInoculate(val) {
    return val == 0 ? '<span class="layui-badge layui-bg-orange">否</span>' : '<span class="layui-badge layui-bg-green">是</span>';
};

//function IsValFormatter(val) {
//    return val == 0 ? '否' : '是';
//};
function GenderFormatter(val) {
    return val == "0" ? '<span class="layui-badge layui-bg-green">母</span>' : '<span class="layui-badge layui-bg-green">公</span>';
}
function ConfigTemplet(rowData) {
    if (rowData == '1') {
        return '<span class="layui-badge layui-bg-green">可以</span>';
    } else if (rowData == '0') {
        return '<span class="layui-badge layui-bg-orange">不可以</span>';
    } else {
        return "未知状态[" + rowData + "]";
    }
}
function RegFormatter(val) {
    switch (val) {
        case "0":
            return '<span class="layui-badge layui-bg-green">已挂号</span>';
            break;
        case "1":
            return '<span class="layui-badge layui-bg-blue">接诊中</span>';
            break;
        case "2":
            return '<span class="layui-badge layui-bg-orange">已结束</span>';
            break;
        case "-1":
            return '<span class="layui-badge layui-bg-red">已预约</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-red">未知</span>';
            break;
    }
}

//是否提交状态
function submitFormatter(val) {
    return val == "True" ? '<span class="badge color-green">提交</span>' : '未提交';
}
function LevelTypeFormatter(val) {
    switch (val) {
        case 1:
            return '<span class="layui-badge layui-bg-green">寄养</span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-green">护理</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-black">未知</span>';
            break;
    }
}

function CheckFormatter(val) {
    switch (val) {
        case 1:
            return '<span class="layui-badge layui-bg-green">已检测</span>';
            break;
        case 0:
            return '<span class="layui-badge layui-bg-green">待检测</span>';
            break;
        case 99:
            return '<span class="layui-badge layui-bg-green">已废弃</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-black">未知</span>';
            break;
    }
}
function RoleScopeFormatter(val) {
    switch (val) {
        case "1":
            return '<span class="layui-badge layui-bg-green">允许手工测试</span>';
            break;
        case "0":
            return '<span class="layui-badge layui-bg-orange">拒绝手工测试</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-orange">拒绝手工测试</span>';
            break;
    }
}

//状态int类型
function StateNoFormatter(val) {
    switch (val) {
        case 1:
            return '<span class="layui-badge layui-bg-green">启用</span>';
            break;
        case 0:
            return '<span class="layui-badge layui-bg-orange">禁用</span>';
            break;
        case 3:
            return '<span class="layui-badge layui-bg-red">删除</span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-green">不显示</span>';
            break;
        case "0":
            return '<span class="layui-badge layui-bg-orange">禁用</span>';
            break;
        case "1":
            return '<span class="layui-badge layui-bg-green">启用</span>';
            break;
        case "3":
            return '<span class="layui-badge layui-bg-red">删除</span>';
            break;
        case "2":
            return '<span class="layui-badge layui-bg-green">不显示</span>';
            break;
        case "10":
            return '<span class="layui-badge layui-bg-orange">未审核</span>';
            break;
        case "11":
            return '<span class="layui-badge layui-bg-green">已审核</span>';
            break;
        case "12":
            return '<span class="layui-badge layui-bg-red">已拒绝</span>';
            break;
        case "20":
            return '<span class="layui-badge layui-bg-orange">待审</span>';
            break;
        case "21":
            return '<span class="layui-badge layui-bg-orange">待审</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-black">未知</span>';
            break;
    }
}
function BeautyState(val) {
    switch (val) {
        case 0:
            return '<span class="layui-badge layui-bg-green">正常</span>';
            break;
        case 1:
            return '<span class="layui-badge layui-bg-blue"></span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-red">结束</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-red">未知</span>';
            break;
    }
}
function VaccineState(val) {
    switch (val) {
        case 1:
            return '<span class="layui-badge layui-bg-green">正常</span>';
            break;
        case -1:
            return '<span class="layui-badge layui-bg-blue">待确认</span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-red">结束</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-red">未知</span>';
            break;
    }
}

function LayuiAlter(msg) {
    layer.alert(msg, {
        skin: 'layui-layer-molv' //样式类名
        , closeBtn: 0
    });
}

function LimitFormatter(val) {
    return '<span class="layui-badge layui-bg-orange">' + val + '</span>';
}
function IConFormatter(val, row, index) {
    return '<span class="' + row.val + ';"></span>';
}

//支付状态
function FlowStatus(val) {
    switch (val) {
        case 0:
            return '<span class="layui-badge layui-bg-red">未支付</span>';
            break;
        case 1:
            return '<span class="layui-badge layui-bg-green">已支付</span>';
            break;
        case 2:
            return '<span class="layui-badge layui-bg-orange">挂账</span>';
            break;
        case 99:
            return '<span class="layui-badge layui-bg-orange">取消</span>';
            break;
        default:
            return '<span class="layui-badge layui-bg-red">未知</span>';
            break;
    }
};

//****************************************************************************
//各种Formatter  结束
//**************************************************************************

//处理键盘事件 禁止后退键（Backspace）密码或单行、多行文本框除外
function banBackSpace(e) {
    var ev = e || window.event;//获取event对象
    var obj = ev.target || ev.srcElement;//获取事件源

    var t = obj.type || obj.getAttribute('type');//获取事件源类型

    //获取作为判断条件的事件类型
    var vReadOnly = obj.getAttribute('readonly');
    var vEnabled = obj.getAttribute('enabled');

    //处理null值情况
    vReadOnly = (vReadOnly == null) ? false : vReadOnly;
    vEnabled = (vEnabled == null) ? true : vEnabled;

    //当敲Backspace键时，事件源类型为密码或单行、多行文本的，
    //并且readonly属性为true或enabled属性为false的，则退格键失效
    var flag1 = (ev.keyCode == 8 && (t == "password" || t == "text" || t == "textarea")
        && (vReadOnly == true || vEnabled != true)) ? true : false;

    //当敲Backspace键时，事件源类型非密码或单行、多行文本的，则退格键失效
    var flag2 = (ev.keyCode == 8 && t != "password" && t != "text" && t != "textarea")
        ? true : false;

    //判断
    if (flag2) {
        return false;
    }
    if (flag1) {
        return false;
    }
}

//格式化适用于EasyUI的Columns
function EasyUICol(col) {
    var strjson = JSON.stringify(col);
    var reCol = /"formatter":"\w*"/g;
    var arrMactches = strjson.match(reCol);
    if (arrMactches) {
        for (var i = 0; i < arrMactches.length; i++) {
            strjson = strjson.replace(arrMactches[i], arrMactches[i].substring(0, arrMactches[i].length - 1).replace(':\"', ':'));
        }
    }
    return eval("(" + strjson + ")");
}

//根据code代码显示界面帮助信息
function ShowTip(code) {
    var container = $('<div id="wtip" class="easyui-window" title="帮助" style="width: 500px; height: 200px; padding: 10px"></div>');
    if ($("#wtip").length == 0) {
        $('body').append(container);
    }
    $('#wtip').window({
        collapsible: false,
        minimizable: false,
        maximizable: false,
        iconCls: 'icon-tip'
    });

    $('#wtip').window('open');
    $('#wtip').window('refresh', '/getdata/tooltip.aspx?code=' + code);
}

/* 密码由字母和数字组成，至少6位 */
var safePassword = function (value) {
    return !(/^(([A-Z]*|[a-z]*|\d*|[-_\~!@#\$%\^&\*\.\(\)\[\]\{\}<>\?\\\/\'\"]*)|.{0,5})$|\s/.test(value));
}

// 新增：计算一个月前的日期函数
function LastMonthDate() {
    const date = new Date();

    // 月份减1（注意：getMonth()返回0-11，代表1-12月）
    date.setMonth(date.getMonth() - 1);

    // 处理特殊情况：比如3月31日减一个月应该是2月最后一天
    // 当设置月份后，如果日期变成了下个月（如3月31日→2月31日会自动转为3月），则需要调整为当月最后一天
    if (date.getMonth() !== new Date().getMonth() - 1 && new Date().getMonth() - 1 !== -1) {
        date.setDate(0); // 设置为当月最后一天
    }

    // 格式化日期（与NowDate保持一致）
    const year = date.getFullYear();
    const month = date.getMonth() + 1; // 转换为1-12月
    const day = date.getDate();

    return [
        year,
        month < 10 ? '0' + month : month,
        day < 10 ? '0' + day : day
    ].join('-');
}
function DateNow() {
    var d, s = "";
    d = new Date();
    s += d.getFullYear() + "-";
    s += (d.getMonth() + 1) + "-";
    s += d.getDate();
    return (s);
}

//当前日期
function NowDate() {
    return new Date().toLocaleDateString().split('/').map(item => { if (item < 10) { return '0' + item } else { return item } }).join('-')
}

function DateString(inputDate) {

    // 创建一个 Date 对象
    const date = new Date(inputDate);

    // 提取年份、月份和日期
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0'); // 个月从0开始，所以要加1
    const day = String(date.getDate()).padStart(2, '0');

    // 组合成 "YYYY-MM-DD" 格式
    const formattedDate = `${year}-${month}-${day}`;
    return formattedDate;
};
function DateToCompare(inputDate) {

    // 获取当前日期
    const currentDate = new Date(); // 当前日期和时间

    // 创建 Date 对象
    const dateToCompare = new Date(inputDate);

    // 比较日期
    if (dateToCompare > currentDate) {
        return true;
    }
}