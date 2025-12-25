var cins;
var Items = new Array();
var btnid = new Array();
var quanju = new Array();//全局

layui.use(['jquery', 'table', 'form', 'laydate', 'RequestTool', 'LayerTool', 'xmSelect',], function () {
    var form = layui.form,
        $ = layui.$,
        laydate = layui.laydate,
        Table = layui.table,
        layer = layui.layer,
        RequestTool = layui.RequestTool,
        LayerTool = layui.LayerTool,
        xmSelect = layui.xmSelect;

    let parentId = layui.url().search.Key;

    RequestTool.PostRequest("/TestPlan/GetPlan?key=" + parentId, {}, (res) => {
        if (res.Succeed) {
            $("#MachineName").html(res.data.MachineName);
            $("#SeriesNo").html(res.data.SeriesNo);
            $("#Code").html(res.data.Code);
            $("#Name").html(res.data.Name);

            //开始插入数据

            //循环出表格
            Table.reload('CommandTable', {
                data: []
            });
            Table.reload('OwnerTable', {
                data: []
            });

            let CommandTable = res.data.commandsModels;
            var oldCommandTable = Table.cache.CommandTable || [];
            for (var i = 0; i < CommandTable.length; i++) {

                // 添加新行
                var newRow = {
                    Name: CommandTable[i].Name,
                    SeriesNo: CommandTable[i].SeriesNo,
                    ActName: CommandTable[i].ActName,
                    CommandType: CommandTable[i].CommandType,
                    CheckValue: CommandTable[i].CheckValue,
                    CheckBit: CommandTable[i].CheckBit,
                    Sort: CommandTable[i].Sort,
                };
                oldCommandTable.push(newRow);
            }
            Table.reload('CommandTable', {
                data: oldCommandTable
            });

            let usermodel = res.data.mainUserModels;
            var oldData = Table.cache.OwnerTable || [];
            for (var i = 0; i < usermodel.length; i++) {

                // 添加新行
                var newRow = {
                    UserCode: usermodel[i].UserCode,
                    UserName: usermodel[i].UserName,
                    UserGender: usermodel[i].UserGender,
                    UserMobile: usermodel[i].UserMobile,
                    UserAddress: usermodel[i].UserAddress,
                    UserIDCard: usermodel[i].UserIDCard,
                    UserMail: usermodel[i].UserMail,
                    UserState: usermodel[i].UserState,
                };
                oldData.push(newRow);
            }
            Table.reload('OwnerTable', {
                data: oldData
            });
        }
    });

    //账单信息
    Table.render({
        elem: '#CommandTable',
        data: [],
        css: [ // 设置单元格样式

            // 取消默认的溢出隐藏，并设置适当高度
            '.layui-table-cell{height: 50px; line-height: 40px;}',
            '.layui-table-cell .layui-colorpicker{width: 38px; height: 38px;}',
            '.layui-table-cell select{height: 36px; padding: 0 5px;}'
        ].join(''),
        cols: [[
            { field: "ID", title: "序号", width: 150, hide: "true" },
            { field: "Name", title: "指令名称", width: 150 },
            { field: "SeriesNo", title: "系列名称", width: 50 },
            { field: "ActName", title: "指令", width: 150 },
            {
                field: "CommandType", title: "指令类型", width: 150, templet: function (d) {
                    return d.CommandType == "1" ? "提示型" : "指令型";
                }
            },
            { field: "CheckValue", title: "校验值", width: 150 },
            { field: "CheckBit", title: "校验位", width: 150 },
            { field: "Sort", title: "排序", width: 150 },
        ]],
        done: function (res, curr, count) {
        },
    });

    Table.render({
        elem: '#OwnerTable',
        data: [],
        css: [ // 设置单元格样式

            // 取消默认的溢出隐藏，并设置适当高度
            '.layui-table-cell{height: 50px; line-height: 40px;}',
            '.layui-table-cell .layui-colorpicker{width: 38px; height: 38px;}',
            '.layui-table-cell select{height: 36px; padding: 0 5px;}'
        ].join(''),
        cols: [[
            { field: "UserID", title: "序号", hide: "true" },
            { title: '用户名', field: 'UserCode', align: 'center' },
            { title: '姓名', field: 'UserName', align: 'center' },
            { title: '性别', field: 'UserGender', align: 'center', templet: function (d) { return sexIntFormatter(d.UserSex) } },
            { title: '手机号', field: 'UserMobile', align: 'center' },
            { title: '身份证', field: 'UserIDCard', align: 'center' },
            { title: '地址', field: 'UserAddress', align: 'center' },
            { title: '邮箱', field: 'UserMail', align: 'center' },
            { title: '状态', field: 'UserState', align: 'center', templet: function (d) { return UserStateIntFormatter(d.UserState) } }
        ]],
        done: function (res, curr, count) {
        },
    });

    // 已选择

    form.render();  //重新渲染表单

    $('#closeBtn').click(function () {
        LayerTool.CloseChildrenPage();
    });
});